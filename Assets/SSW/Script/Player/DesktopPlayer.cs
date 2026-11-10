using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[DefaultExecutionOrder(200)]
public sealed class DesktopPlayer : MonoBehaviour
{
    [SerializeField] private UIDocument document;
    [SerializeField] private DesktopWindowStream windows;
    [SerializeField] private Sprite square;
    [SerializeField] private Color color = new Color(0.25f, 0.48f, 1f);
    [SerializeField, Min(1f)] private float moveSpeed = 360f;
    [SerializeField, Min(1f)] private float jumpSpeed = 1080f;
    [SerializeField, Min(1f)] private float gravity = 1000f;

    private readonly DesktopPlayerMotor[] computers = new DesktopPlayerMotor[5];
    private readonly Vector2[] computerViewports = new Vector2[5];
    private int computer;
    private InputAction move;
    private InputAction jump;
    private Image view;
    private DesktopPlayerMotor motor;
    private Vector2 viewport;

    private void Awake()
    {
        move = new InputAction("Move", InputActionType.Value);
        move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
        move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/leftArrow").With("Positive", "<Keyboard>/rightArrow");
        jump = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
    }

    private void OnEnable()
    {
        System.Array.Clear(computers, 0, computers.Length);
        computer = 0;
        view = document.rootVisualElement.Q<Image>("player");
        view.sprite = square;
        view.tintColor = color;
        move.Enable();
        jump.Enable();
    }

    private void OnDisable()
    {
        move.Disable();
        jump.Disable();
        view.style.visibility = Visibility.Hidden;
        motor = null;
    }

    internal void SwitchComputer(int destination)
    {
        computers[computer] = motor;
        computerViewports[computer] = viewport;
        computer = destination;
        motor = computers[destination];
        Vector2 size = windows.Viewport;
        if (motor == null)
        {
            motor = new DesktopPlayerMotor(view.resolvedStyle.width, moveSpeed, jumpSpeed, gravity);
            motor.Spawn(windows.Windows[0], windows.Windows[0].center.x);
        }
        else if (computerViewports[destination].y > 0f && computerViewports[destination].y != size.y)
            motor.Resize(size.y / computerViewports[destination].y);
        viewport = size;
        view.style.translate = new Translate(motor.Bounds.x, motor.Bounds.y);
        view.style.visibility = Visibility.Visible;
    }

    private void OnDestroy()
    {
        move.Dispose();
        jump.Dispose();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
            return;

        if (!windows.isActiveAndEnabled || windows.Windows.Count == 0)
            return;

        Vector2 currentViewport = windows.Viewport;

        if (motor == null)
        {
            motor = new DesktopPlayerMotor(view.resolvedStyle.width, moveSpeed, jumpSpeed, gravity);
            motor.Spawn(windows.Windows[0], windows.Windows[0].center.x);
            viewport = currentViewport;
            view.style.visibility = Visibility.Visible;
        }

        if (viewport.y != currentViewport.y)
            motor.Resize(currentViewport.y / viewport.y);

        viewport = currentViewport;
        motor.Step(Time.deltaTime, move.ReadValue<float>(), jump.WasPressedThisFrame(), windows.ScrollDistance, windows.Windows);

        if (motor.IsOutside(viewport))
            motor.Respawn(windows.Windows, viewport);

        Rect bounds = motor.Bounds;
        view.style.translate = new Translate(bounds.x, bounds.y);
    }
}
