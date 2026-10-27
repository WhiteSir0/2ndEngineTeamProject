using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
[DefaultExecutionOrder(50)]
public sealed class DesktopMenu : MonoBehaviour
{
    private enum WindowState { Closed, Opening, Open, Closing }

    private const string HiddenClass = "desktop-menu-hidden";
    private UIDocument document;
    private InputAction escape;
    private VisualElement root;
    private VisualElement workspace;
    private VisualElement menu;
    private VisualElement settingsLayer;
    private VisualElement window;
    private VisualElement titlebar;
    private VisualElement volumePopup;
    private Button startButton;
    private Button settingsButton;
    private Button quitButton;
    private Button closeButton;
    private DesktopWindowDrag drag;
    private GenieWindowEffect effect;
    private WindowState state;
    private float progress;
    private float previousTimeScale;

    private void Awake()
    {
        document = GetComponent<UIDocument>();
        escape = new InputAction("CloseMenu", InputActionType.Button, "<Keyboard>/escape");
    }

    private void OnEnable()
    {
        root = document.rootVisualElement;
        workspace = root.Q("workspace");
        menu = root.Q("startMenu");
        settingsLayer = root.Q("settingsLayer");
        window = root.Q("settingsWindow");
        titlebar = root.Q("settingsTitlebar");
        volumePopup = root.Q("volumePopup");
        startButton = root.Q<Button>("startButton");
        settingsButton = root.Q<Button>("settingsButton");
        quitButton = root.Q<Button>("quitButton");
        closeButton = root.Q<Button>("settingsCloseButton");
        root.Q("menuMount").pickingMode = PickingMode.Ignore;
        effect = new GenieWindowEffect();
        effect.AddToClassList("settings-genie");
        settingsLayer.Add(effect);
        drag = new DesktopWindowDrag(window, workspace);
        titlebar.AddManipulator(drag);
        startButton.clicked += ToggleMenu;
        settingsButton.clicked += OpenSettings;
        quitButton.clicked += QuitGame;
        closeButton.clicked += CloseSettings;
        root.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
        workspace.RegisterCallback<GeometryChangedEvent>(OnResize);
        menu.AddToClassList(HiddenClass);
        settingsLayer.AddToClassList(HiddenClass);
        state = WindowState.Closed;
        escape.Enable();
    }

    private void OnDisable()
    {
        escape.Disable();
        startButton.clicked -= ToggleMenu;
        settingsButton.clicked -= OpenSettings;
        quitButton.clicked -= QuitGame;
        closeButton.clicked -= CloseSettings;
        root.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
        workspace.UnregisterCallback<GeometryChangedEvent>(OnResize);
        titlebar.RemoveManipulator(drag);
        effect.RemoveFromHierarchy();
        menu.AddToClassList(HiddenClass);
        settingsLayer.AddToClassList(HiddenClass);

        if (state != WindowState.Closed)
            Time.timeScale = previousTimeScale;

        state = WindowState.Closed;
    }

    private void OnDestroy()
    {
        escape.Dispose();
    }

    private void Update()
    {
        if (escape.WasPressedThisFrame())
        {
            if (state == WindowState.Open || state == WindowState.Opening)
                CloseSettings();
            else if (state == WindowState.Closed)
                menu.AddToClassList(HiddenClass);
        }

        if (state != WindowState.Opening && state != WindowState.Closing)
            return;

        progress = Mathf.MoveTowards(progress, state == WindowState.Opening ? 1f : 0f, Time.unscaledDeltaTime / 0.65f);
        effect.SetProgress(progress);

        if (state == WindowState.Opening && progress == 1f)
        {
            state = WindowState.Open;
            effect.style.display = DisplayStyle.None;
            window.style.visibility = Visibility.Visible;
            drag.Enabled = true;
            closeButton.Focus();
        }
        else if (state == WindowState.Closing && progress == 0f)
        {
            state = WindowState.Closed;
            settingsLayer.AddToClassList(HiddenClass);
            Time.timeScale = previousTimeScale;
            settingsButton.Focus();
        }
    }

    private void ToggleMenu()
    {
        if (state != WindowState.Closed)
            return;

        bool opening = menu.ClassListContains(HiddenClass);
        menu.EnableInClassList(HiddenClass, !opening);

        if (opening)
        {
            volumePopup.AddToClassList("volume-popup-hidden");
            settingsButton.Focus();
        }
    }

    private void OpenSettings()
    {
        if (state != WindowState.Closed)
            return;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        settingsLayer.RemoveFromClassList(HiddenClass);
        FitWindow(true);
        window.style.visibility = Visibility.Hidden;
        progress = 0f;
        state = WindowState.Opening;
        ConfigureEffect();
    }

    private void CloseSettings()
    {
        if (state != WindowState.Open && state != WindowState.Opening)
            return;

        drag.Cancel();
        drag.Enabled = false;
        window.style.visibility = Visibility.Hidden;
        state = WindowState.Closing;
        ConfigureEffect();
    }

    private void ConfigureEffect()
    {
        Rect bounds = new Rect(drag.Position, new Vector2(window.style.width.value.value, window.style.height.value.value));
        Rect button = settingsButton.worldBound;
        Vector2 origin = settingsLayer.WorldToLocal(button.center);
        effect.Configure(bounds, new Rect(origin.x - 18f, origin.y - 8f, 36f, 16f));
        effect.SetProgress(progress);
        effect.style.display = DisplayStyle.Flex;
    }

    private void FitWindow(bool center)
    {
        Vector2 size = workspace.contentRect.size;
        Vector2 windowSize = new Vector2(Mathf.Min(520f, size.x - 24f), Mathf.Min(340f, size.y - 24f));
        window.style.width = windowSize.x;
        window.style.height = windowSize.y;
        drag.MoveTo(center ? (size - windowSize) * 0.5f : drag.Position, windowSize);
    }

    private void OnResize(GeometryChangedEvent evt)
    {
        if (state == WindowState.Closed || evt.newRect.size == evt.oldRect.size || evt.newRect.width <= 24f || evt.newRect.height <= 24f)
            return;

        FitWindow(false);

        if (state != WindowState.Open)
            ConfigureEffect();
    }

    private void OnPointerDown(PointerDownEvent evt)
    {
        if (state == WindowState.Closed && !menu.worldBound.Contains(evt.position) && !startButton.worldBound.Contains(evt.position))
            menu.AddToClassList(HiddenClass);
    }

    private static void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
