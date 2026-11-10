using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public sealed class DesktopWalker : MonoBehaviour
{
    [SerializeField] private UIDocument document;
    [SerializeField] private Sprite square;
    [SerializeField, Min(1f)] private float moveSpeed = 360f;
    private InputAction move;
    private VisualElement workspace;
    private Image player;
    private float x;

    private void Awake()
    {
        move = new InputAction("Move", InputActionType.Value);
        move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
    }

    private void OnEnable()
    {
        workspace = document.rootVisualElement.Q("workspace");
        player = document.rootVisualElement.Q<Image>("player");
        player.sprite = square;
        player.tintColor = new Color(0.25f, 0.48f, 1f);
        player.style.visibility = Visibility.Visible;
        x = 80f;
        workspace.RegisterCallback<GeometryChangedEvent>(OnResize);
        move.Enable();
        Place();
    }

    private void Update()
    {
        float movement = move.ReadValue<float>();
        if (movement == 0f || Time.timeScale == 0f)
            return;
        x += movement * moveSpeed * Time.deltaTime;
        Place();
    }

    private void OnResize(GeometryChangedEvent evt)
    {
        Place();
    }

    private void Place()
    {
        float width = workspace.contentRect.width - player.resolvedStyle.width;
        float floor = workspace.contentRect.height - player.resolvedStyle.height;
        if (!(width >= 0f && floor >= 0f))
            return;
        x = Mathf.Clamp(x, 0f, width);
        player.style.translate = new Translate(x, floor);
    }

    private void OnDisable()
    {
        move.Disable();
        workspace.UnregisterCallback<GeometryChangedEvent>(OnResize);
    }

    private void OnDestroy()
    {
        move.Dispose();
    }
}
