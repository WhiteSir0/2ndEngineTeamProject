using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
[DefaultExecutionOrder(60)]
public sealed class DesktopNetwork : MonoBehaviour
{
    private enum ConnectionState { Closed, Selecting, Travelling, Arrived }

    [SerializeField] private DesktopIconExplorer icons;
    [SerializeField] private DesktopWindowStream windows;
    [SerializeField] private DesktopPlayer player;
    private readonly List<Button> nodes = new List<Button>();
    private VisualElement root;
    private VisualElement workspace;
    private VisualElement layer;
    private VisualElement window;
    private VisualElement titlebar;
    private Button terminal;
    private Button close;
    private Label title;
    private Label address;
    private Label status;
    private DesktopWindowDrag drag;
    private DesktopNetworkView map;
    private InputAction escape;
    private List<int> route;
    private ConnectionState state;
    private int computer;
    private int segment;
    private float progress;
    private float previousTimeScale;

    public int CurrentComputer => computer + 1;

    private void Awake()
    {
        escape = new InputAction("CloseNetwork", InputActionType.Button, "<Keyboard>/escape");
    }

    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        workspace = root.Q("workspace");
        layer = root.Q("networkLayer");
        window = root.Q("networkWindow");
        titlebar = root.Q("networkTitlebar");
        terminal = root.Q<Button>("terminalButton");
        close = root.Q<Button>("networkClose");
        title = root.Q<Label>("networkTitle");
        address = root.Q<Label>("networkAddress");
        status = root.Q<Label>("networkStatus");
        root.Q("networkMount").pickingMode = PickingMode.Ignore;
        map = new DesktopNetworkView();
        map.AddToClassList("network-lines");
        VisualElement graph = root.Q("networkGraph");
        graph.Add(map);
        for (int i = 0; i < DesktopNetworkMap.Positions.Length; i++)
        {
            int index = i;
            Button node = new Button(() => Connect(index)) { name = "computer" + (i + 1) };
            node.AddToClassList("network-node");
            node.style.left = Length.Percent(DesktopNetworkMap.Positions[i].x * 100f);
            node.style.top = Length.Percent(DesktopNetworkMap.Positions[i].y * 100f);
            VisualElement image = new VisualElement { pickingMode = PickingMode.Ignore };
            image.AddToClassList("network-computer");
            node.Add(image);
            node.Add(new Label("Computer " + (i + 1)) { pickingMode = PickingMode.Ignore });
            graph.Add(node);
            nodes.Add(node);
        }
        drag = new DesktopWindowDrag(window, workspace) { Enabled = true };
        titlebar.AddManipulator(drag);
        terminal.clicked += Open;
        close.clicked += Close;
        workspace.RegisterCallback<GeometryChangedEvent>(OnResize);
        escape.Enable();
        state = ConnectionState.Closed;
        computer = 0;
        RefreshComputer();
    }

    private void OnDisable()
    {
        Close();
        escape.Disable();
        terminal.clicked -= Open;
        close.clicked -= Close;
        workspace.UnregisterCallback<GeometryChangedEvent>(OnResize);
        titlebar.RemoveManipulator(drag);
        map.RemoveFromHierarchy();
        foreach (Button node in nodes)
            node.RemoveFromHierarchy();
        nodes.Clear();
    }

    private void OnDestroy()
    {
        escape.Dispose();
    }

    private void Open()
    {
        if (state != ConnectionState.Closed || Time.timeScale <= 0f)
            return;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        state = ConnectionState.Selecting;
        root.Q("startMenu").AddToClassList("desktop-menu-hidden");
        root.Q("volumePopup").AddToClassList("volume-popup-hidden");
        layer.RemoveFromClassList("network-hidden");
        FitWindow(true);
        status.text = "Select a computer to connect.";
        close.Focus();
    }

    private void Close()
    {
        if (state == ConnectionState.Closed)
            return;
        drag.Cancel();
        layer.AddToClassList("network-hidden");
        state = ConnectionState.Closed;
        route = null;
        foreach (Button node in nodes)
            node.SetEnabled(true);
        map.SetState(computer, null, 0, 0f, false);
        Time.timeScale = previousTimeScale;
    }

    private void Connect(int destination)
    {
        if (state != ConnectionState.Selecting || destination == computer)
            return;
        route = DesktopNetworkMap.FindRoute(computer, destination);
        segment = 0;
        progress = 0f;
        state = ConnectionState.Travelling;
        foreach (Button node in nodes)
            node.SetEnabled(false);
        status.text = "Connecting: Computer " + (computer + 1) + " > Computer " + (destination + 1);
        map.SetState(computer, route, segment, progress, true);
    }

    private void Update()
    {
        if (state == ConnectionState.Closed)
            return;
        if (escape.WasPressedThisFrame())
        {
            Close();
            return;
        }
        if (state == ConnectionState.Arrived)
        {
            progress += Time.unscaledDeltaTime;
            if (progress >= 0.35f)
                Close();
            return;
        }
        if (state != ConnectionState.Travelling)
            return;
        float distance = Vector2.Distance(map.Point(route[segment]), map.Point(route[segment + 1]));
        progress += Time.unscaledDeltaTime / Mathf.Max(0.45f, distance / 240f);
        if (progress >= 1f)
        {
            segment++;
            progress = 0f;
            if (segment == route.Count - 1)
            {
                computer = route[segment];
                if (icons != null)
                    icons.SwitchComputer(computer);
                if (windows != null)
                    windows.SwitchComputer(computer);
                if (player != null)
                    player.SwitchComputer(computer);
                state = ConnectionState.Arrived;
                RefreshComputer();
                status.text = "Connected to Computer " + (computer + 1);
                return;
            }
        }
        map.SetState(computer, route, segment, progress, true);
    }

    private void RefreshComputer()
    {
        title.text = "Computer " + (computer + 1);
        address.text = "C:\\Computer " + (computer + 1) + "> network";
        terminal.tooltip = "Computer " + (computer + 1) + " - network";
        for (int i = 0; i < nodes.Count; i++)
            nodes[i].EnableInClassList("network-current", i == computer);
        map.SetState(computer, null, 0, 0f, false);
    }

    private void FitWindow(bool center)
    {
        Vector2 available = workspace.contentRect.size;
        Vector2 size = new Vector2(Mathf.Min(720f, available.x - 16f), Mathf.Min(430f, available.y - 16f));
        window.style.width = size.x;
        window.style.height = size.y;
        drag.MoveTo(center ? (available - size) * 0.5f : drag.Position, size);
    }

    private void OnResize(GeometryChangedEvent evt)
    {
        if (state != ConnectionState.Closed && evt.newRect.size != evt.oldRect.size)
            FitWindow(false);
    }
}
