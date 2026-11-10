using UnityEngine;
using UnityEngine.UIElements;

internal sealed class DesktopIconDrag : PointerManipulator
{
    private readonly VisualElement world;
    private readonly VisualElement viewport;
    private int pointerId = -1;
    private Vector2 offset;
    private Vector2 lastPosition;
    private Vector2 velocity;
    private double lastMove;

    internal DesktopIcon Icon { get; set; }

    internal DesktopIconDrag(VisualElement world, VisualElement viewport)
    {
        this.world = world;
        this.viewport = viewport;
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

    internal void Cancel()
    {
        if (pointerId < 0)
            return;

        Icon.EndDrag(Vector2.zero);
        int releasedPointer = pointerId;
        pointerId = -1;
        target.RemoveFromClassList("desktop-world-icon-dragging");
        target.ReleasePointer(releasedPointer);
    }

    private void OnDown(PointerDownEvent evt)
    {
        if (Time.timeScale <= 0f || evt.button != 0 || pointerId >= 0)
            return;

        pointerId = evt.pointerId;
        offset = (Vector2)world.WorldToLocal(evt.position) - Icon.Position;
        lastPosition = Icon.Position;
        lastMove = Time.realtimeSinceStartupAsDouble;
        velocity = Vector2.zero;
        Icon.BeginDrag();
        target.AddToClassList("desktop-world-icon-dragging");
        target.BringToFront();
        target.CapturePointer(pointerId);
        evt.StopPropagation();
    }

    private void OnMove(PointerMoveEvent evt)
    {
        if (evt.pointerId != pointerId)
            return;

        if (Time.timeScale <= 0f)
        {
            Cancel();
            return;
        }

        Vector2 position = (Vector2)world.WorldToLocal(evt.position) - offset;
        Vector2 left = world.WorldToLocal(viewport.worldBound.min);
        position.x = Mathf.Clamp(position.x, Mathf.Max(0f, left.x), Mathf.Max(0f, left.x + viewport.contentRect.width - DesktopIcon.Size));
        Icon.DragTo(position, viewport.contentRect.height);
        double now = Time.realtimeSinceStartupAsDouble;
        float elapsed = (float)(now - lastMove);

        if (elapsed > 0f)
            velocity = Vector2.Lerp(velocity, (Icon.Position - lastPosition) / elapsed, 0.65f);

        lastPosition = Icon.Position;
        lastMove = now;
        evt.StopPropagation();
    }

    private void OnUp(PointerUpEvent evt)
    {
        if (evt.pointerId != pointerId || evt.button != 0)
            return;

        Vector2 release = Time.realtimeSinceStartupAsDouble - lastMove < 0.1 && velocity.magnitude > 220f ? velocity : Vector2.zero;
        Icon.EndDrag(release);
        int releasedPointer = pointerId;
        pointerId = -1;
        target.RemoveFromClassList("desktop-world-icon-dragging");
        target.ReleasePointer(releasedPointer);
        evt.StopPropagation();
    }

    private void OnCaptureOut(PointerCaptureOutEvent evt)
    {
        Cancel();
    }
}
