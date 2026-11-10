using System.Collections.Generic;
using UnityEngine;

internal sealed class DesktopIconPlayerMotor
{
    private readonly float size;
    private readonly float moveSpeed;
    private readonly float jumpSpeed;
    private readonly float gravity;
    private Vector2 position;
    private Vector2 supportPosition;
    private float verticalSpeed;

    internal Rect Bounds => new Rect(position, Vector2.one * size);
    internal DesktopIcon Support { get; private set; }
    internal bool Grounded { get; private set; }

    internal DesktopIconPlayerMotor(float size, float moveSpeed, float jumpSpeed, float gravity, float height)
    {
        this.size = size;
        this.moveSpeed = moveSpeed;
        this.jumpSpeed = jumpSpeed;
        this.gravity = gravity;
        position = new Vector2(140f, height - size);
        Grounded = true;
    }

    internal void Resize(float previousHeight, float height)
    {
        position.y = Grounded && Support == null ? height - size : (position.y + size) * height / previousHeight - size;

        if (Support != null)
            supportPosition = Support.Position;
    }

    internal void Step(float deltaTime, float movement, bool jump, float height, IReadOnlyList<DesktopIcon> icons)
    {
        Vector2 previous = position;
        DesktopIcon previousSupport = Support;

        if (Support != null)
            position += Support.Position - supportPosition;

        if (jump && Grounded)
        {
            verticalSpeed = -jumpSpeed;

            if (Support != null)
                Support.Push(new Vector2(movement * 25f, 130f));
        }

        position.x = Mathf.Max(0f, position.x + movement * moveSpeed * deltaTime);
        position.y += verticalSpeed * deltaTime + gravity * deltaTime * deltaTime * 0.5f;
        verticalSpeed += gravity * deltaTime;
        Support = null;
        Grounded = false;

        if (verticalSpeed < 0f)
            return;

        float earliest = float.PositiveInfinity;

        for (int i = 0; i < icons.Count; i++)
        {
            DesktopIcon icon = icons[i];
            Rect bounds = icon.Bounds;
            float previousSurface = icon == previousSupport ? supportPosition.y : icon.PreviousPosition.y;
            float previousFeet = previous.y + size - previousSurface;
            float feet = position.y + size - bounds.y;

            if (previousFeet > 0.1f || feet < 0f)
                continue;

            float time = Mathf.InverseLerp(previousFeet, feet, 0f);
            float x = Mathf.Lerp(previous.x, position.x, time);
            float iconX = Mathf.Lerp(icon.PreviousPosition.x, bounds.x, time);

            if (time >= earliest || x + size <= iconX || x >= iconX + bounds.width || position.x + size <= bounds.x || position.x >= bounds.xMax)
                continue;

            earliest = time;
            Support = icon;
        }

        if (Support != null)
        {
            position.y = Support.Position.y - size;
            supportPosition = Support.Position;
            Grounded = true;

            if (Support != previousSupport)
                Support.Push(new Vector2(0f, Mathf.Clamp(verticalSpeed * 0.15f, 50f, 180f)));
        }
        else if (position.y + size >= height)
        {
            position.y = height - size;
            Grounded = true;
        }

        if (Grounded)
            verticalSpeed = 0f;
    }
}
