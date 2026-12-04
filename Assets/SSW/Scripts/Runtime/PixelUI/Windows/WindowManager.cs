using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace SSW.PixelUI
{
    [DefaultExecutionOrder(-100)]
    public sealed class WindowManager : MonoBehaviour, IPixelKeyHandler
    {
        private const int DefaultMinimizeWidth = 160;
        private const int DefaultMinimizeHeight = 22;

        private readonly List<OsWindow> windows = new List<OsWindow>(8);
        private readonly List<OsWindow> modals = new List<OsWindow>(2);
        private readonly Dictionary<Transform, OsWindow> windowByTransform = new Dictionary<Transform, OsWindow>(8);
        private readonly List<RaycastResult> raycastHits = new List<RaycastResult>(16);

        private PixelScreen screen;
        private PixelKit kit;
        private PixelKeyboard keys;
        private EventSystem eventSystem;
        private PointerEventData pointerData;
        private RectTransform windowLayer;
        private RectTransform modalLayer;
        private RectTransform overlayLayer;
        private RectTransform desktopLayer;
        private RectTransform backgroundLayer;
        private OsWindow active;
        private int insetLeft;
        private int insetTop;
        private int insetRight;
        private int insetBottom;

        public event Action<OsWindow> WindowOpened;
        public event Action<OsWindow> WindowClosed;
        public event Action<OsWindow> WindowMinimized;
        public event Action<OsWindow> WindowRestored;
        public event Action<OsWindow> ActiveWindowChanged;

        public Func<OsWindow, RectInt> MinimizeTargetProvider { get; set; }
        public IReadOnlyList<OsWindow> Windows => windows;
        public OsWindow ActiveWindow => active;
        public bool HasModal => modals.Count > 0;
        public bool SpacePressesControls { get; set; } = true;

        public RectInt WorkArea
        {
            get
            {
                Vector2Int size = screen.VirtualSize;
                return new RectInt(insetLeft, insetTop, size.x - insetLeft - insetRight, size.y - insetTop - insetBottom);
            }
        }

        internal static WindowManager Install(PixelScreen screen, PixelKit kit, PixelKeyboard keys)
        {
            WindowManager manager = screen.gameObject.AddComponent<WindowManager>();
            manager.screen = screen;
            manager.kit = kit;
            manager.keys = keys;
            manager.eventSystem = screen.EventSystem;
            manager.pointerData = new PointerEventData(screen.EventSystem);
            manager.windowLayer = screen.GetLayer(PixelLayer.Windows);
            manager.modalLayer = screen.GetLayer(PixelLayer.Modal);
            manager.overlayLayer = screen.GetLayer(PixelLayer.Overlay);
            manager.desktopLayer = screen.GetLayer(PixelLayer.Desktop);
            manager.backgroundLayer = screen.GetLayer(PixelLayer.Background);
            screen.MetricsChanged += manager.HandleMetricsChanged;
            keys.PushBase(manager);
            return manager;
        }

        public OsWindow Create(OsWindowSpec spec)
        {
            RectTransform layer = spec.Modal ? modalLayer : windowLayer;
            OsWindow window = OsWindow.Create(this, kit, new PixelFocusScope(eventSystem), layer, spec);
            Vector2Int size = window.Bounds.size;
            Vector2Int position = spec.Position ?? PixelRectMath.CenterIn(size, WorkArea);
            window.ApplyBounds(PixelRectMath.ClampInside(new RectInt(position, size), WorkArea));
            return window;
        }

        public OsWindow Open(OsWindowSpec spec, Action<OsWindow> build, RectInt? zoomFrom = null)
        {
            OsWindow window = Create(spec);
            build(window);
            Show(window, zoomFrom);
            return window;
        }

        public void Show(OsWindow window, RectInt? zoomFrom = null)
        {
            if (window.IsShown || window.IsClosing)
            {
                return;
            }

            window.MarkShown();
            window.ZoomOrigin = zoomFrom;
            windows.Add(window);
            windowByTransform[window.transform] = window;
            if (window.IsModal)
            {
                PixelRaycastBlocker blocker = PixelRaycastBlocker.Create("ModalBlocker", modalLayer);
                blocker.Pressed += HandleBlockerPressed;
                window.Blocker = blocker;
                modals.Add(window);
                blocker.transform.SetAsLastSibling();
                window.transform.SetAsLastSibling();
            }

            if (window.OpenSound.HasValue)
            {
                kit.Sound.Play(window.OpenSound.Value);
            }

            WindowOpened?.Invoke(window);
            if (zoomFrom.HasValue)
            {
                ZoomRectEffect.Play(kit, overlayLayer, zoomFrom.Value, window.Bounds, () => Reveal(window));
                return;
            }

            Reveal(window);
        }

        public void Activate(OsWindow window)
        {
            if (window.IsClosing || !window.IsShown)
            {
                return;
            }

            if (window.IsMinimized)
            {
                Restore(window);
                return;
            }

            if (!window.gameObject.activeSelf)
            {
                return;
            }

            if (modals.Count > 0 && window != modals[modals.Count - 1])
            {
                DenyModal();
                return;
            }

            BringToFront(window);
            if (active == window)
            {
                return;
            }

            DeactivateCurrent();
            active = window;
            window.SetActiveVisual(true);
            window.Focus.Restore();
            window.RaiseActivated();
            ActiveWindowChanged?.Invoke(window);
        }

        public void DeactivateAll()
        {
            if (modals.Count > 0 || active == null)
            {
                return;
            }

            DeactivateCurrent();
            ActiveWindowChanged?.Invoke(null);
        }

        public void ToggleFromTaskbar(OsWindow window)
        {
            if (window.IsMinimized)
            {
                Restore(window);
                return;
            }

            if (window == active)
            {
                Minimize(window);
                return;
            }

            Activate(window);
        }

        public void SetWorkAreaInsets(int left, int top, int right, int bottom)
        {
            insetLeft = left;
            insetTop = top;
            insetRight = right;
            insetBottom = bottom;
            ReflowWindows();
        }

        public PixelTweenHandle PlayZoom(RectInt from, RectInt to, Action onComplete = null)
        {
            return ZoomRectEffect.Play(kit, overlayLayer, from, to, onComplete);
        }

        public void HandleKeys(Keyboard keyboard)
        {
            if (active != null && !active.IsMinimized && !active.IsClosing)
            {
                active.Focus.HandleKeys(keyboard, SpacePressesControls);
            }
        }

        public bool IsControlUnder(Vector2 screenPosition)
        {
            GameObject top = RaycastTop(screenPosition);
            return top != null
                && (ExecuteEvents.GetEventHandler<IPointerDownHandler>(top) != null
                    || ExecuteEvents.GetEventHandler<IPointerClickHandler>(top) != null
                    || ExecuteEvents.GetEventHandler<IBeginDragHandler>(top) != null);
        }

        internal void Move(OsWindow window, Vector2Int topLeft)
        {
            window.ApplyBounds(PixelRectMath.ClampTitleInside(new RectInt(topLeft, window.Bounds.size), WorkArea, OsWindowMetrics.ClientTop));
        }

        internal void Place(OsWindow window, RectInt target)
        {
            window.ApplyBounds(PixelRectMath.ClampInside(target, WorkArea));
        }

        internal void Close(OsWindow window)
        {
            if (window.IsClosing)
            {
                return;
            }

            window.MarkClosing();
            window.Focus.ClearFocus();
            RemoveModal(window);
            bool wasActive = active == window;
            if (wasActive)
            {
                active = null;
            }

            bool visible = window.IsShown && !window.IsMinimized && window.gameObject.activeSelf;
            if (window.IsShown)
            {
                kit.Sound.Play(UiSound.WindowClose);
            }

            if (visible)
            {
                RectInt target = window.ZoomOrigin ?? PixelRectMath.CenterPoint(window.Bounds);
                PlayZoom(window.Bounds, target);
            }

            windows.Remove(window);
            windowByTransform.Remove(window.transform);
            window.RaiseClosed();
            WindowClosed?.Invoke(window);
            Destroy(window.gameObject);
            if (wasActive || active == null)
            {
                ActivateTopmost();
            }
        }

        internal void Minimize(OsWindow window)
        {
            if (window.IsMinimized || window.IsClosing || window.IsModal || !window.IsShown)
            {
                return;
            }

            window.Focus.Remember();
            window.MarkMinimized(true);
            window.gameObject.SetActive(false);
            kit.Sound.Play(UiSound.Minimize);
            PlayZoom(window.Bounds, MinimizeTarget(window));
            if (active == window)
            {
                window.SetActiveVisual(false);
                window.RaiseDeactivated();
                active = null;
                ActivateTopmost();
            }

            window.RaiseMinimized();
            WindowMinimized?.Invoke(window);
        }

        internal void Restore(OsWindow window)
        {
            if (!window.IsMinimized || window.IsClosing)
            {
                return;
            }

            if (modals.Count > 0)
            {
                DenyModal();
                return;
            }

            window.MarkMinimized(false);
            kit.Sound.Play(UiSound.WindowOpen);
            window.RaiseRestored();
            WindowRestored?.Invoke(window);
            PlayZoom(MinimizeTarget(window), window.Bounds, () =>
            {
                if (window == null || window.IsClosing || window.IsMinimized)
                {
                    return;
                }

                window.gameObject.SetActive(true);
                Activate(window);
            });
        }

        private void Reveal(OsWindow window)
        {
            if (window == null || window.IsClosing)
            {
                return;
            }

            window.gameObject.SetActive(true);
            Activate(window);
            window.RaiseOpened();
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || !(mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame))
            {
                return;
            }

            OsWindow hit = FindWindowUnder(mouse.position.ReadValue(), out bool onDesktop);
            if (hit != null)
            {
                Activate(hit);
            }
            else if (onDesktop)
            {
                DeactivateAll();
            }
        }

        private void OnDestroy()
        {
            if (screen != null)
            {
                screen.MetricsChanged -= HandleMetricsChanged;
            }

            if (keys != null)
            {
                keys.Remove(this);
            }
        }

        private GameObject RaycastTop(Vector2 screenPosition)
        {
            pointerData.position = screenPosition;
            raycastHits.Clear();
            eventSystem.RaycastAll(pointerData, raycastHits);
            return raycastHits.Count > 0 ? raycastHits[0].gameObject : null;
        }

        private OsWindow FindWindowUnder(Vector2 screenPosition, out bool onDesktop)
        {
            onDesktop = false;
            GameObject top = RaycastTop(screenPosition);
            if (top == null)
            {
                onDesktop = true;
                return null;
            }

            Transform current = top.transform;
            while (current != null)
            {
                if (windowByTransform.TryGetValue(current, out OsWindow window))
                {
                    return window;
                }

                if (current == desktopLayer || current == backgroundLayer)
                {
                    onDesktop = true;
                    return null;
                }

                current = current.parent;
            }

            return null;
        }

        private void BringToFront(OsWindow window)
        {
            if (window.Blocker != null)
            {
                window.Blocker.transform.SetAsLastSibling();
            }

            window.transform.SetAsLastSibling();
        }

        private void DeactivateCurrent()
        {
            if (active == null)
            {
                return;
            }

            OsWindow previous = active;
            active = null;
            previous.Focus.Remember();
            previous.Focus.ClearFocus();
            previous.SetActiveVisual(false);
            previous.RaiseDeactivated();
        }

        private void ActivateTopmost()
        {
            OsWindow next = modals.Count > 0 ? modals[modals.Count - 1] : TopmostWindow();
            if (next != null)
            {
                Activate(next);
                return;
            }

            ActiveWindowChanged?.Invoke(null);
        }

        private OsWindow TopmostWindow()
        {
            for (int i = windowLayer.childCount - 1; i >= 0; i--)
            {
                if (windowByTransform.TryGetValue(windowLayer.GetChild(i), out OsWindow window) && !window.IsMinimized && !window.IsClosing && window.gameObject.activeSelf)
                {
                    return window;
                }
            }

            return null;
        }

        private void RemoveModal(OsWindow window)
        {
            if (!modals.Remove(window))
            {
                return;
            }

            window.Blocker.Pressed -= HandleBlockerPressed;
            Destroy(window.Blocker.gameObject);
            window.Blocker = null;
        }

        private void HandleBlockerPressed(PointerEventData eventData)
        {
            DenyModal();
        }

        private void DenyModal()
        {
            OsWindow modal = modals[modals.Count - 1];
            kit.Sound.Play(UiSound.Deny);
            if ((modal.DenyFeedback & DenyFeedback.Flash) != 0)
            {
                modal.FlashTitle();
            }

            if ((modal.DenyFeedback & DenyFeedback.Shake) != 0)
            {
                modal.Shake();
            }
        }

        private RectInt MinimizeTarget(OsWindow window)
        {
            if (MinimizeTargetProvider != null)
            {
                return MinimizeTargetProvider(window);
            }

            RectInt area = WorkArea;
            return new RectInt(area.xMin, area.yMax - DefaultMinimizeHeight, DefaultMinimizeWidth, DefaultMinimizeHeight);
        }

        private void HandleMetricsChanged(PixelScreenMetrics metrics)
        {
            ReflowWindows();
        }

        private void ReflowWindows()
        {
            RectInt area = WorkArea;
            foreach (OsWindow window in windows)
            {
                RectInt target = window.IsMaximized ? area : window.Bounds;
                window.ApplyBounds(PixelRectMath.ClampInside(target, area));
            }
        }
    }
}
