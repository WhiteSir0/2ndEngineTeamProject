using System.Collections.Generic;
using UnityEngine;

internal sealed class DesktopPlayerMotor
{
    private const float FloorInset = 8f;
    private readonly float size;
    private readonly float moveSpeed;
    private readonly float jumpSpeed;
    private readonly float gravity;
    private Vector2 position;
    private float verticalSpeed;
    private float surfaceInset;

    internal Rect Bounds => new Rect(position, Vector2.one * size);
    internal bool Grounded { get; private set; }

    internal DesktopPlayerMotor(float size, float moveSpeed, float jumpSpeed, float gravity)
    {
        this.size = size;
        this.moveSpeed = moveSpeed;
        this.jumpSpeed = jumpSpeed;
        this.gravity = gravity;
    }

    internal void Spawn(Rect window, float centerX)
    {
        position = new Vector2(centerX - size * 0.5f, window.yMax - FloorInset - size);
        verticalSpeed = 0f;
        surfaceInset = FloorInset;
        Grounded = true;
    }

    internal void Resize(float heightScale)
    {
        float inset = Grounded ? surfaceInset : 0f;
        position.y = (position.y + size + inset) * heightScale - inset - size;
    }

    internal void Step(float deltaTime, float movement, bool jump, float scrollDistance, IReadOnlyList<Rect> windows)
    {
        if (jump && Grounded)
            verticalSpeed = -jumpSpeed;

        Vector2 previous = position;
        position.x += movement * moveSpeed * deltaTime - scrollDistance;
        position.y += verticalSpeed * deltaTime + gravity * deltaTime * deltaTime * 0.5f;
        verticalSpeed += gravity * deltaTime;
        Grounded = false;

        if (verticalSpeed < 0f)
            return;

        float landingY = float.PositiveInfinity;

        for (int i = 0; i < windows.Count; i++)
        {
            Rect window = windows[i];
            CheckLanding(windows, i, window.yMin, previous, scrollDistance, ref landingY);
            CheckLanding(windows, i, window.yMax - FloorInset, previous, scrollDistance, ref landingY);
        }

        if (float.IsPositiveInfinity(landingY))
            return;

        position.y = landingY - size;
        verticalSpeed = 0f;
        Grounded = true;
    }

    internal bool IsOutside(Vector2 viewport)
    {
        return position.y > viewport.y || position.x + size < 0f || position.x > viewport.x;
    }

    internal void Respawn(IReadOnlyList<Rect> windows, Vector2 viewport)
    {
        float targetX = viewport.x * 0.35f;
        float closestDistance = float.PositiveInfinity;
        int selected = -1;
        float spawnX = 0f;

        for (int i = 0; i < windows.Count; i++)
        {
            Rect window = windows[i];
            float left = Mathf.Max(window.xMin + size, size * 1.5f);
            float right = Mathf.Min(window.xMax - size, viewport.x - size * 1.5f);
            float centerY = window.yMax - FloorInset - size * 0.5f;

            for (int j = i + 1; j < windows.Count; j++)
            {
                Rect foreground = windows[j];

                if (centerY >= foreground.yMin && centerY <= foreground.yMax)
                    right = Mathf.Min(right, foreground.xMin - size);
            }

            if (left > right)
                continue;

            float centerX = Mathf.Clamp(targetX, left, right);
            float distance = Mathf.Abs(targetX - centerX);

            if (distance >= closestDistance)
                continue;

            closestDistance = distance;
            selected = i;
            spawnX = centerX;
        }

        if (selected >= 0)
            Spawn(windows[selected], spawnX);
    }

    private void CheckLanding(IReadOnlyList<Rect> windows, int index, float surfaceY, Vector2 previous, float scrollDistance, ref float landingY)
    {
        Rect window = windows[index];
        float previousFeet = previous.y + size;
        float feet = position.y + size;

        if (previousFeet > surfaceY + 0.01f || feet < surfaceY || surfaceY >= landingY)
            return;

        float time = Mathf.InverseLerp(previousFeet, feet, surfaceY);
        float left = Mathf.Lerp(previous.x, position.x, time);
        float windowLeft = window.x + scrollDistance * (1f - time);

        if (left + size <= windowLeft + FloorInset || left >= windowLeft + window.width - FloorInset)
            return;

        if (position.x + size <= window.x + FloorInset || position.x >= window.xMax - FloorInset)
            return;

        Vector2 center = new Vector2(position.x + size * 0.5f, surfaceY - size * 0.5f);
        int containingWindow = FindWindow(center, windows);

        if (containingWindow > index)
            return;

        landingY = surfaceY;
        surfaceInset = surfaceY == window.yMin ? 0f : FloorInset;
    }

    private static int FindWindow(Vector2 point, IReadOnlyList<Rect> windows)
    {
        for (int i = windows.Count - 1; i >= 0; i--)
        {
            if (windows[i].Contains(point))
                return i;
        }

        return -1;
    }
}
