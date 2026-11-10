using UnityEngine;
using UnityEngine.UIElements;

internal sealed class DesktopWindowDrag : PointerManipulator
{
    private readonly VisualElement window;
    private readonly VisualElement workspace;
    private int pointerId = -1;
    private Vector2 offset;

    internal bool Enabled { get; set; }
    internal Vector2 Position { get; private set; }

    internal DesktopWindowDrag(VisualElement window, VisualElement workspace)
    {
        this.window = window;
        this.workspace = workspace;
    }

    protected override void RegisterCallbacksOnTarget()
    {
        target.RegisterCallback<PointerDownEvent>(OnDown);
        target.RegisterCallback<PointerMoveEvent>(OnMove);
        target.RegisterCallback<PointerUpEvent>(OnUp);
        target.RegisterCallback<PointerCaptureOutEvent>(OnCaptureOut);
    }

    protected override void UnregisterCallbacksFromTarget()
    {
        Cancel();
        target.UnregisterCallback<PointerDownEvent>(OnDown);
        target.UnregisterCallback<PointerMoveEvent>(OnMove);
        target.UnregisterCallback<PointerUpEvent>(OnUp);
        target.UnregisterCallback<PointerCaptureOutEvent>(OnCaptureOut);
    }

    internal void MoveTo(Vector2 position, Vector2 size)
    {
        Position = new Vector2(Mathf.Clamp(position.x, 0f, Mathf.Max(0f, workspace.contentRect.width - size.x)), Mathf.Clamp(position.y, 0f, Mathf.Max(0f, workspace.contentRect.height - size.y)));
        window.style.translate = new Translate(Position.x, Position.y);
    }

    internal void Cancel()
    {
        if (pointerId < 0)
            return;

        int releasedPointer = pointerId;
        pointerId = -1;
        target.ReleasePointer(releasedPointer);
    }

    private void OnDown(PointerDownEvent evt)
    {
        if (!Enabled || evt.button != 0 || pointerId >= 0)
            return;

        for (VisualElement element = evt.target as VisualElement; element != target; element = element.parent)
        {
            if (element is Button)
                return;
        }

        pointerId = evt.pointerId;
        offset = (Vector2)workspace.WorldToLocal(evt.position) - Position;
        target.CapturePointer(pointerId);
        evt.StopPropagation();
    }

    private void OnMove(PointerMoveEvent evt)
    {
        if (evt.pointerId != pointerId)
            return;

        MoveTo((Vector2)workspace.WorldToLocal(evt.position) - offset, window.layout.size);
        evt.StopPropagation();
    }

    private void OnUp(PointerUpEvent evt)
    {
        if (evt.pointerId != pointerId || evt.button != 0)
            return;

        Cancel();
        evt.StopPropagation();
    }

    private void OnCaptureOut(PointerCaptureOutEvent evt)
    {
        Cancel();
    }
}
