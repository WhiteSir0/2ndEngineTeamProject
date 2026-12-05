using System;
using SSW.Core.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class OsWindow : MonoBehaviour
    {
        private const float ShakeDuration = 0.4f;
        private const int ShakeAmplitude = 4;
        private const float ShakeCycles = 4f;
        private const int FlashCount = 4;
        private const float FlashInterval = 0.07f;
        private const int DragOutlineThickness = 1;
        private const string NotRespondingSuffix = " (응답 없음)";
        private const string TitleEllipsis = "...";
        private static readonly Color NotRespondingWash = new Color(1f, 1f, 1f, 0.42f);

        private WindowManager manager;
        private PixelKit kit;
        private OsWindowSpec spec;
        private PixelFocusScope focus;
        private RectTransform rect;
        private Image titleBar;
        private Image titleIcon;
        private PixelLabel titleLabel;
        private RectTransform client;
        private PixelButton defaultButton;
        private PixelButton cancelButton;
        private PixelTweenHandle shake;
        private PixelTweenHandle flash;
        private RectTransform dragOutline;
        private Image notRespondingWash;
        private string respondingTitle;
        private RectInt bounds;
        private RectInt restoreBounds;
        private Vector2Int dragGrab;
        private bool dragging;
        private bool active;

        public event Action<OsWindow> Opened;
        public event Action<OsWindow> Activated;
        public event Action<OsWindow> Deactivated;
        public event Action<OsWindow> Minimized;
        public event Action<OsWindow> Restored;
        public event Action<OsWindow> CloseRequested;
        public event Action<OsWindow> Closed;
        public event Action<OsWindow> HelpRequested;

        public string Title => titleLabel.Content.Plain;
        public Sprite Icon => titleIcon != null ? titleIcon.sprite : null;
        public RectTransform Client => client;
        public RectTransform Rect => rect;
        public PixelFocusScope Focus => focus;
        public RectInt Bounds => bounds;
        public bool IsActive => active;
        public bool IsModal => spec.Modal;
        public bool IsMinimized { get; private set; }
        public bool IsMaximized { get; private set; }
        public bool IsClosing { get; private set; }
        public bool IsShown { get; private set; }
        public bool IsDragging => dragging;
        public bool IsMovable => spec.Movable;
        public bool IsResponding { get; private set; } = true;

        public PixelButton DefaultButton
        {
            get => defaultButton;
            set
            {
                if (defaultButton != null)
                {
                    defaultButton.IsDefault = false;
                }

                defaultButton = value;
                focus.DefaultTarget = value;
                if (value != null)
                {
                    value.IsDefault = true;
                }
            }
        }

        public PixelButton CancelButton
        {
            get => cancelButton;
            set => cancelButton = value;
        }

        internal RectInt? ZoomOrigin { get; set; }
        internal PixelRaycastBlocker Blocker { get; set; }
        internal DenyFeedback DenyFeedback => spec.DenyFeedback;
        internal UiSound? OpenSound => spec.OpenSound;

        internal static OsWindow Create(WindowManager manager, PixelKit kit, PixelFocusScope scope, RectTransform layer, OsWindowSpec spec)
        {
            Vector2Int size = OsWindowMetrics.FrameSize(spec.ClientSize);
            RectTransform rect = PixelNode.CreateInactive("Window", layer);
            PixelNode.Place(rect, 0, 0, size.x, size.y);
            PixelNode.AddImage(rect, kit.Sprites.WindowFrame, Color.white, true);

            RectTransform bar = PixelNode.Create("TitleBar", rect);
            PixelNode.StretchTop(bar, OsWindowMetrics.TitleInset, OsWindowMetrics.TitleInset, OsWindowMetrics.TitleInset, OsWindowMetrics.TitleHeight);
            Image barImage = PixelNode.AddImage(bar, kit.Sprites.TitlebarActive, Color.white, true);
            barImage.type = Image.Type.Simple;

            OsWindow window = rect.gameObject.AddComponent<OsWindow>();
            window.manager = manager;
            window.kit = kit;
            window.spec = spec;
            window.focus = scope;
            window.rect = rect;
            window.titleBar = barImage;
            window.bounds = new RectInt(0, 0, size.x, size.y);
            window.BuildTitle(bar, size.x);
            window.client = PixelNode.Create("Client", rect);
            PixelNode.Stretch(window.client, OsWindowMetrics.ClientInset, OsWindowMetrics.ClientTop, OsWindowMetrics.ClientInset, OsWindowMetrics.ClientInset);
            scope.Cancelled = window.HandleEscape;

            PixelPointerRelay relay = PixelPointerRelay.Attach(bar.gameObject);
            relay.DragStarted += window.BeginDrag;
            relay.Dragged += window.Drag;
            relay.DragEnded += window.EndDrag;
            relay.Clicked += window.HandleTitleClick;
            return window;
        }

        public void SetTitle(string title)
        {
            titleLabel.SetText(title);
        }

        public void SetResponding(bool responding)
        {
            if (IsResponding == responding)
            {
                return;
            }

            IsResponding = responding;
            if (!responding)
            {
                SetDragging(false);
                respondingTitle = Title;
                ShowNotRespondingTitle();
                notRespondingWash ??= PixelNode.CreateStretchedImage("NotResponding", rect, kit.Sprites.White, NotRespondingWash);
                notRespondingWash.transform.SetAsLastSibling();
                notRespondingWash.gameObject.SetActive(true);
                return;
            }

            titleLabel.SetText(respondingTitle);
            notRespondingWash.gameObject.SetActive(false);
        }

        private void ShowNotRespondingTitle()
        {
            int room = Mathf.RoundToInt(titleLabel.Box.rect.width);
            titleLabel.SetText(respondingTitle + NotRespondingSuffix);
            for (int length = respondingTitle.Length - 1; length >= 0 && titleLabel.TextWidth > room; length--)
            {
                titleLabel.SetText(respondingTitle.Substring(0, length).TrimEnd() + TitleEllipsis + NotRespondingSuffix);
            }
        }

        public void Activate()
        {
            manager.Activate(this);
        }

        public void MoveTo(Vector2Int topLeft)
        {
            manager.Move(this, topLeft);
        }

        public void RequestClose()
        {
            CloseRequested?.Invoke(this);
            if (spec.CloseOnRequest)
            {
                Close();
            }
        }

        public void Close()
        {
            manager.Close(this);
        }

        public void Minimize()
        {
            manager.Minimize(this);
        }

        public void Restore()
        {
            manager.Restore(this);
        }

        public void ToggleMaximize()
        {
            if (IsMaximized)
            {
                IsMaximized = false;
                manager.Place(this, restoreBounds);
                return;
            }

            restoreBounds = bounds;
            IsMaximized = true;
            manager.Place(this, manager.WorkArea);
        }

        public PixelTweenHandle Shake()
        {
            shake.Cancel();
            RectInt origin = bounds;
            shake = kit.Tweens.Play(new PixelTweenSettings(ShakeDuration), t =>
            {
                int offset = Mathf.RoundToInt(Mathf.Sin(t * Mathf.PI * 2f * ShakeCycles) * ShakeAmplitude * (1f - t));
                PixelNode.Move(rect, new Vector2Int(origin.x + offset, origin.y));
            }, () => PixelNode.Move(rect, bounds.position), this);
            return shake;
        }

        public PixelTweenHandle FlashTitle()
        {
            flash.Cancel();
            int toggles = FlashCount * 2;
            flash = kit.Tweens.Play(new PixelTweenSettings(toggles * FlashInterval).WithSteps(toggles), t =>
            {
                int index = Mathf.Min(toggles - 1, Mathf.FloorToInt(t * toggles + 0.0001f));
                ApplyTitleVisual(index % 2 == 0 ? !active : active);
            }, () => ApplyTitleVisual(active), this);
            return flash;
        }

        internal void ApplyBounds(RectInt value)
        {
            shake.Cancel();
            bounds = value;
            PixelNode.Place(rect, value);
        }

        internal void SetActiveVisual(bool value)
        {
            active = value;
            flash.Cancel();
            ApplyTitleVisual(value);
        }

        internal void MarkMinimized(bool value)
        {
            IsMinimized = value;
        }

        internal void MarkClosing()
        {
            IsClosing = true;
            SetDragging(false);
            shake.Cancel();
            flash.Cancel();
        }

        internal void MarkShown()
        {
            IsShown = true;
        }

        internal void RaiseOpened()
        {
            Opened?.Invoke(this);
        }

        internal void RaiseActivated()
        {
            Activated?.Invoke(this);
        }

        internal void RaiseDeactivated()
        {
            Deactivated?.Invoke(this);
        }

        internal void RaiseMinimized()
        {
            Minimized?.Invoke(this);
        }

        internal void RaiseRestored()
        {
            Restored?.Invoke(this);
        }

        internal void RaiseClosed()
        {
            Closed?.Invoke(this);
        }

        private void BuildTitle(RectTransform bar, int frameWidth)
        {
            int textX = OsWindowMetrics.TitleTextGap;
            if (spec.Icon != null)
            {
                titleIcon = PixelNode.CreateImage("Icon", bar, new RectInt(2, (OsWindowMetrics.TitleHeight - OsWindowMetrics.TitleIconSize) / 2, OsWindowMetrics.TitleIconSize, OsWindowMetrics.TitleIconSize), spec.Icon, Color.white);
                textX = 2 + OsWindowMetrics.TitleIconSize + OsWindowMetrics.TitleTextGap;
            }

            int buttonsWidth = BuildTitleButtons(bar);
            if (!spec.Movable && kit.Theme.TryGetIcon(PixelIcons.Lock, PixelIconSize.Small, out Sprite lockSprite))
            {
                Image lockImage = PixelNode.CreateImage("Lock", bar, new RectInt(0, 0, OsWindowMetrics.TitleIconSize, OsWindowMetrics.TitleIconSize), lockSprite, Color.white);
                PixelNode.PlaceTopRight(lockImage.rectTransform, buttonsWidth, (OsWindowMetrics.TitleHeight - OsWindowMetrics.TitleIconSize) / 2, OsWindowMetrics.TitleIconSize, OsWindowMetrics.TitleIconSize);
                buttonsWidth += OsWindowMetrics.TitleIconSize + OsWindowMetrics.TitleButtonGap;
            }

            int barWidth = frameWidth - OsWindowMetrics.TitleInset * 2;
            PixelLabelStyle style = kit.Text(kit.Palette.Highlight, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            titleLabel = PixelLabel.Create(bar, new RectInt(textX, 0, Mathf.Max(0, barWidth - textX - buttonsWidth), OsWindowMetrics.TitleHeight), style, spec.Title, false);
        }

        private int BuildTitleButtons(RectTransform bar)
        {
            PixelUiSprites sprites = kit.Sprites;
            int right = OsWindowMetrics.TitleButtonRight;
            TitleBarButtons buttons = spec.Buttons;
            if ((buttons & TitleBarButtons.Close) != 0)
            {
                AddTitleButton(bar, "Close", sprites.TitleClose, sprites.TitleClosePressed, right, RequestClose);
                right += OsWindowMetrics.TitleButtonWidth + OsWindowMetrics.TitleButtonGap;
            }

            if ((buttons & TitleBarButtons.Maximize) != 0)
            {
                AddTitleButton(bar, "Maximize", sprites.TitleMax, sprites.TitleMaxPressed, right, ToggleMaximize);
                right += OsWindowMetrics.TitleButtonWidth;
            }

            if ((buttons & TitleBarButtons.Minimize) != 0)
            {
                AddTitleButton(bar, "Minimize", sprites.TitleMin, sprites.TitleMinPressed, right, Minimize);
                right += OsWindowMetrics.TitleButtonWidth;
            }

            if ((buttons & (TitleBarButtons.Minimize | TitleBarButtons.Maximize)) != 0)
            {
                right += OsWindowMetrics.TitleButtonGap;
            }

            if ((buttons & TitleBarButtons.Help) != 0)
            {
                AddTitleButton(bar, "Help", sprites.TitleHelp, sprites.TitleHelpPressed, right, () => HelpRequested?.Invoke(this));
                right += OsWindowMetrics.TitleButtonWidth + OsWindowMetrics.TitleButtonGap;
            }

            return right;
        }

        private static void AddTitleButton(RectTransform bar, string name, Sprite normal, Sprite pressed, int right, Action onClick)
        {
            PixelSpriteButton button = PixelSpriteButton.Create(name, bar, normal, pressed);
            PixelNode.PlaceTopRight((RectTransform)button.transform, right, OsWindowMetrics.TitleButtonTop, OsWindowMetrics.TitleButtonWidth, OsWindowMetrics.TitleButtonHeight);
            button.Clicked += onClick;
        }

        private void ApplyTitleVisual(bool look)
        {
            titleBar.sprite = look ? kit.Sprites.TitlebarActive : kit.Sprites.TitlebarInactive;
            titleLabel.SetColor(look ? (Color)kit.Palette.Highlight : kit.Palette.InactiveTitleText);
        }

        private void HandleEscape()
        {
            if (cancelButton != null)
            {
                cancelButton.Activate();
                return;
            }

            if ((spec.Buttons & TitleBarButtons.Close) != 0)
            {
                RequestClose();
            }
        }

        private void HandleTitleClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && eventData.clickCount == 2 && (spec.Buttons & TitleBarButtons.Maximize) != 0)
            {
                ToggleMaximize();
            }
        }

        private void BeginDrag(PointerEventData eventData)
        {
            if (IsMaximized || IsClosing || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            if (!spec.Movable)
            {
                kit.Sound.Play(UiSound.Deny);
                Shake();
                return;
            }

            if (!IsResponding)
            {
                kit.Sound.Play(UiSound.Deny);
                return;
            }

            SetDragging(true);
            dragGrab = PointerInLayer(eventData) - bounds.position;
        }

        private void Drag(PointerEventData eventData)
        {
            if (dragging)
            {
                manager.Move(this, PointerInLayer(eventData) - dragGrab);
            }
        }

        private void EndDrag(PointerEventData eventData)
        {
            SetDragging(false);
        }

        private void SetDragging(bool value)
        {
            if (dragging == value)
            {
                return;
            }

            dragging = value;
            if (value && dragOutline == null)
            {
                dragOutline = BuildDragOutline();
            }

            if (dragOutline != null)
            {
                dragOutline.gameObject.SetActive(value);
            }
        }

        private RectTransform BuildDragOutline()
        {
            RectTransform outline = PixelNode.Create("DragOutline", rect);
            PixelNode.Stretch(outline, -DragOutlineThickness, -DragOutlineThickness, -DragOutlineThickness, -DragOutlineThickness);
            Sprite pattern = kit.Sprites.ScrollTrack;
            Color color = kit.Palette.Light;
            RectTransform top = PixelNode.Create("Top", outline);
            PixelNode.StretchTop(top, 0, 0, 0, DragOutlineThickness);
            PixelNode.AddTiledImage(top, pattern, color);
            RectTransform bottom = PixelNode.Create("Bottom", outline);
            PixelNode.StretchBottom(bottom, 0, 0, 0, DragOutlineThickness);
            PixelNode.AddTiledImage(bottom, pattern, color);
            RectTransform left = PixelNode.Create("Left", outline);
            left.anchorMin = new Vector2(0f, 0f);
            left.anchorMax = new Vector2(0f, 1f);
            left.pivot = new Vector2(0f, 0.5f);
            left.sizeDelta = new Vector2(DragOutlineThickness, 0f);
            left.anchoredPosition = Vector2.zero;
            PixelNode.AddTiledImage(left, pattern, color);
            RectTransform right = PixelNode.Create("Right", outline);
            right.anchorMin = new Vector2(1f, 0f);
            right.anchorMax = new Vector2(1f, 1f);
            right.pivot = new Vector2(1f, 0.5f);
            right.sizeDelta = new Vector2(DragOutlineThickness, 0f);
            right.anchoredPosition = Vector2.zero;
            PixelNode.AddTiledImage(right, pattern, color);
            return outline;
        }

        private Vector2Int PointerInLayer(PointerEventData eventData)
        {
            return PixelNode.LocalTopLeft((RectTransform)rect.parent, eventData.position, eventData.pressEventCamera);
        }

        private void OnDisable()
        {
            SetDragging(false);
        }
    }
}
