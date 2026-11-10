using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
[DefaultExecutionOrder(100)]
public sealed class DesktopWindowStream : MonoBehaviour
{
    [SerializeField] private VisualTreeAsset windowTemplate;
    [SerializeField, Min(0f)] private float speed = 120f;
    [SerializeField] private Vector2 windowWidth = new Vector2(360f, 480f);
    [SerializeField] private Vector2 windowHeight = new Vector2(230f, 340f);
    [SerializeField, Range(0.1f, 0.45f)] private float overlap = 0.28f;

    private readonly List<VisualElement> views = new List<VisualElement>();
    private readonly DesktopWindowLayout[] computers = new DesktopWindowLayout[5];
    private int computer;
    private UIDocument document;
    private VisualElement layer;
    private DesktopWindowLayout layout;

    internal IReadOnlyList<Rect> Windows => layout.Windows;
    internal Vector2 Viewport => layer.contentRect.size;
    internal float ScrollDistance { get; private set; }

    private void Awake()
    {
        document = GetComponent<UIDocument>();
    }

    private void OnEnable()
    {
        layer = document.rootVisualElement.Q("windowLayer");
        System.Array.Clear(computers, 0, computers.Length);
        computer = 0;
        layout = new DesktopWindowLayout(windowWidth, windowHeight, overlap);
        layer.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        Resize(layer.contentRect.size);
    }

    private void OnDisable()
    {
        layer.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);

        foreach (VisualElement view in views)
            view.RemoveFromHierarchy();

        views.Clear();
    }

    internal void SwitchComputer(int destination)
    {
        computers[computer] = layout;
        computer = destination;
        layout = computers[destination] ?? new DesktopWindowLayout(windowWidth, windowHeight, overlap);
        ScrollDistance = 0f;
        Resize(layer.contentRect.size);
    }

    private void OnValidate()
    {
        windowWidth.x = Mathf.Max(160f, windowWidth.x);
        windowWidth.y = Mathf.Max(windowWidth.x, windowWidth.y);
        windowHeight.x = Mathf.Max(100f, windowHeight.x);
        windowHeight.y = Mathf.Max(windowHeight.x, windowHeight.y);
    }

    private void Update()
    {
        ScrollDistance = 0f;
        float distance = speed * Time.deltaTime;

        if (views.Count == 0 || distance <= 0f)
            return;

        int recycled = layout.Advance(distance);
        ScrollDistance = distance;

        for (int i = 0; i < recycled % views.Count; i++)
        {
            VisualElement view = views[0];
            views.RemoveAt(0);
            views.Add(view);
            view.BringToFront();
        }

        ApplyLayout(recycled > 0);
    }

    private void OnGeometryChanged(GeometryChangedEvent evt)
    {
        if (evt.newRect.size != evt.oldRect.size)
            Resize(evt.newRect.size);
    }

    private void Resize(Vector2 size)
    {
        if (!(size.x > 0f && size.y > 0f))
            return;

        layout.Resize(size);

        while (views.Count > layout.Windows.Count)
        {
            int last = views.Count - 1;
            views[last].RemoveFromHierarchy();
            views.RemoveAt(last);
        }

        while (views.Count < layout.Windows.Count)
        {
            TemplateContainer view = windowTemplate.CloneTree();
            view.AddToClassList("stream-window");
            view.pickingMode = PickingMode.Ignore;
            view.usageHints = UsageHints.DynamicTransform;
            layer.Add(view);
            views.Add(view);
        }

        ApplyLayout(true);
    }

    private void ApplyLayout(bool resize)
    {
        for (int i = 0; i < views.Count; i++)
        {
            Rect bounds = layout.Windows[i];
            VisualElement view = views[i];

            if (resize)
            {
                view.style.width = bounds.width;
                view.style.height = bounds.height;
            }

            view.style.translate = new Translate(bounds.x, bounds.y);
        }
    }
}
