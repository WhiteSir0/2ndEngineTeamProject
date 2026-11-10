using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[DefaultExecutionOrder(200)]
public sealed class DesktopIconExplorer : MonoBehaviour
{
    [SerializeField] private UIDocument document;
    [SerializeField] private Sprite square;
    [SerializeField] private int seed = 2710;
    [SerializeField, Min(1f)] private float moveSpeed = 360f;
    [SerializeField, Min(1f)] private float jumpSpeed = 1080f;
    [SerializeField, Min(1f)] private float gravity = 2000f;

    private static readonly string[] Names = { "My Computer", "New Folder", "Recycle Bin", "Notes.txt", "Pictures", "Music", "Network", "Setup.exe" };
    private readonly Dictionary<DesktopIcon, IconView> views = new Dictionary<DesktopIcon, IconView>();
    private readonly Stack<IconView> pool = new Stack<IconView>();
    private readonly List<DesktopIcon> retired = new List<DesktopIcon>();
    private InputAction move;
    private InputAction jump;
    private VisualElement viewport;
    private VisualElement world;
    private Image player;
    private DesktopIconField field;
    private DesktopIconPlayerMotor motor;
    private Vector2 viewportSize;
    private float cameraX;
    private Vector2 lastPlayerPosition;

    private void Awake()
    {
        move = new InputAction("Move", InputActionType.Value);
        move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
        move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/leftArrow").With("Positive", "<Keyboard>/rightArrow");
        jump = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
    }

    private void OnEnable()
    {
        viewport = document.rootVisualElement.Q("windowLayer");
        world = new VisualElement { pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicTransform };
        world.AddToClassList("icon-world");
        viewport.Add(world);
        player = document.rootVisualElement.Q<Image>("player");
        player.sprite = square;
        player.tintColor = new Color(0.25f, 0.48f, 1f);
        System.Array.Clear(computers, 0, computers.Length);
        computer = 0;
        field = new DesktopIconField(seed);
        cameraX = 0f;
        move.Enable();
        jump.Enable();
    }

    private void OnDisable()
    {
        move.Disable();
        jump.Disable();
        foreach (IconView view in views.Values)
            view.CancelDrag();
        player.style.visibility = Visibility.Hidden;
        world.RemoveFromHierarchy();
        views.Clear();
        pool.Clear();
        motor = null;
    }

    private void OnDestroy()
    {
        move.Dispose();
        jump.Dispose();
    }

    private void OnApplicationFocus(bool focused)
    {
        if (focused)
            return;

        foreach (IconView view in views.Values)
            view.CancelDrag();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
            return;

        Vector2 size = viewport.contentRect.size;

        if (!(size.x > 0f && size.y > 0f))
            return;

        if (motor != null && size.y != viewportSize.y)
        {
            field.Resize(viewportSize.y, size.y);
            motor.Resize(viewportSize.y, size.y);
        }

        if (field.ShowRange(cameraX, cameraX + size.x, size.y))
            RefreshViews();

        if (motor == null)
        {
            motor = new DesktopIconPlayerMotor(player.resolvedStyle.width, moveSpeed, jumpSpeed, gravity, size.y);
            player.style.visibility = Visibility.Visible;
            lastPlayerPosition = new Vector2(float.NaN, float.NaN);
        }
        viewportSize = size;
        float movement = move.ReadValue<float>();
        bool pressed = jump.WasPressedThisFrame();
        float remaining = Mathf.Min(Time.deltaTime, 0.05f);

        while (remaining > 0f)
        {
            float step = Mathf.Min(remaining, 1f / 120f);
            field.Step(step, size.y);
            motor.Step(step, movement, pressed, size.y, field.Icons);
            remaining -= step;
            pressed = false;
        }

        float center = motor.Bounds.center.x;
        float nextCamera = Mathf.Max(0f, Mathf.Clamp(cameraX, center - size.x * 0.55f, center - size.x * 0.35f));

        if (cameraX != nextCamera)
        {
            cameraX = nextCamera;
            world.style.translate = new Translate(-cameraX, 0f);
        }

        foreach (KeyValuePair<DesktopIcon, IconView> entry in views)
            entry.Value.Place(entry.Key.Position);

        Vector2 position = motor.Bounds.position - new Vector2(cameraX, 0f);

        if (position != lastPlayerPosition)
        {
            player.style.translate = new Translate(position.x, position.y);
            lastPlayerPosition = position;
        }
    }

    private sealed class ComputerState
    {
        internal DesktopIconField Field;
        internal DesktopIconPlayerMotor Motor;
        internal float CameraX;
        internal Vector2 Size;
    }

    private readonly ComputerState[] computers = new ComputerState[5];
    private int computer;

    internal void SwitchComputer(int destination)
    {
        computers[computer] = new ComputerState { Field = field, Motor = motor, CameraX = cameraX, Size = viewportSize };
        foreach (IconView view in views.Values)
        {
            view.CancelDrag();
            view.Root.RemoveFromHierarchy();
            pool.Push(view);
        }
        views.Clear();
        computer = destination;
        ComputerState saved = computers[destination];
        field = saved != null ? saved.Field : new DesktopIconField(seed + destination * 7919);
        motor = saved != null ? saved.Motor : null;
        cameraX = saved != null ? saved.CameraX : 0f;
        Vector2 size = viewport.contentRect.size;
        if (saved != null && saved.Size.y > 0f && saved.Size.y != size.y)
        {
            field.Resize(saved.Size.y, size.y);
            motor?.Resize(saved.Size.y, size.y);
        }
        if (motor == null)
            motor = new DesktopIconPlayerMotor(player.resolvedStyle.width, moveSpeed, jumpSpeed, gravity, size.y);
        viewportSize = size;
        field.ShowRange(cameraX, cameraX + size.x, size.y);
        RefreshViews();
        world.style.translate = new Translate(-cameraX, 0f);
        foreach (KeyValuePair<DesktopIcon, IconView> entry in views)
            entry.Value.Place(entry.Key.Position);
        lastPlayerPosition = motor.Bounds.position - new Vector2(cameraX, 0f);
        player.style.translate = new Translate(lastPlayerPosition.x, lastPlayerPosition.y);
        player.style.visibility = Visibility.Visible;
    }

    private void RefreshViews()
    {
        retired.Clear();

        foreach (KeyValuePair<DesktopIcon, IconView> entry in views)
        {
            if (!Contains(entry.Key))
                retired.Add(entry.Key);
        }

        for (int i = 0; i < retired.Count; i++)
        {
            IconView view = views[retired[i]];
            view.CancelDrag();
            view.Root.RemoveFromHierarchy();
            pool.Push(view);
            views.Remove(retired[i]);
        }

        for (int i = 0; i < field.Icons.Count; i++)
        {
            DesktopIcon icon = field.Icons[i];

            if (views.ContainsKey(icon))
                continue;

            IconView view = pool.Count > 0 ? pool.Pop() : new IconView(world, viewport);
            view.Bind(icon, Names[icon.Kind]);
            world.Add(view.Root);
            views.Add(icon, view);
        }
    }

    private bool Contains(DesktopIcon icon)
    {
        for (int i = 0; i < field.Icons.Count; i++)
        {
            if (field.Icons[i] == icon)
                return true;
        }

        return false;
    }

    private sealed class IconView
    {
        internal readonly VisualElement Root = new VisualElement { usageHints = UsageHints.DynamicTransform };
        private readonly VisualElement image = new VisualElement { pickingMode = PickingMode.Ignore };
        private readonly Label label = new Label { pickingMode = PickingMode.Ignore };
        private readonly DesktopIconDrag drag;
        private Vector2 position;

        internal IconView(VisualElement world, VisualElement viewport)
        {
            Root.AddToClassList("desktop-world-icon");
            image.AddToClassList("desktop-world-icon-image");
            label.AddToClassList("desktop-world-icon-label");
            Root.Add(image);
            Root.Add(label);
            drag = new DesktopIconDrag(world, viewport);
            Root.AddManipulator(drag);
        }

        internal void Bind(DesktopIcon icon, string title)
        {
            image.ClearClassList();
            image.AddToClassList("desktop-world-icon-image");
            image.AddToClassList("desktop-icon-" + icon.Kind);
            label.text = title;
            drag.Icon = icon;
            position = new Vector2(float.NaN, float.NaN);
        }

        internal void CancelDrag()
        {
            drag.Cancel();
        }

        internal void Place(Vector2 next)
        {
            if (position == next)
                return;

            Root.style.translate = new Translate(next.x, next.y);
            position = next;
        }
    }
}
