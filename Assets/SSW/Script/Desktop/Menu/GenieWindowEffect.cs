using UnityEngine;
using UnityEngine.UIElements;

internal sealed class GenieWindowEffect : VisualElement
{
    private Rect window;
    private Rect button;
    private float progress;

    internal GenieWindowEffect()
    {
        pickingMode = PickingMode.Ignore;
        generateVisualContent += Draw;
    }

    internal void Configure(Rect window, Rect button)
    {
        this.window = window;
        this.button = button;
    }

    internal void SetProgress(float value)
    {
        progress = value;
        MarkDirtyRepaint();
    }

    private Vector2 Warp(float x, float y)
    {
        float row = y / window.height;
        float delay = row * 0.38f;
        float amount = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((progress - delay) / (1f - delay)));
        float width = Mathf.Lerp(button.width, window.width, amount);
        float center = Mathf.Lerp(button.center.x, window.center.x, amount);
        float height = Mathf.Lerp(button.y + row * button.height, window.y + y, amount);
        return new Vector2(center + (x / window.width - 0.5f) * width, height);
    }

    private void Draw(MeshGenerationContext context)
    {
        if (window.width <= 0f || window.height <= 0f || progress <= 0f)
            return;

        Color32 outline = new Color32(25, 25, 25, 255);
        DrawRect(context, new Rect(0f, 0f, window.width, window.height), outline);
        DrawRect(context, new Rect(2f, 2f, window.width - 4f, window.height - 4f), new Color32(218, 218, 218, 255));
        DrawRect(context, new Rect(2f, 2f, window.width - 4f, 28f), Color.white);
        DrawRect(context, new Rect(2f, 30f, window.width - 4f, 2f), outline);
        DrawRect(context, new Rect(7f, 37f, window.width - 14f, window.height - 44f), Color.white);
        DrawRect(context, new Rect(7f, 37f, window.width - 15f, window.height - 45f), new Color32(135, 135, 135, 255));
        DrawRect(context, new Rect(8f, 38f, window.width - 16f, window.height - 46f), new Color32(250, 250, 250, 255));
        DrawRect(context, new Rect(window.width - 26f, 6f, 20f, 20f), outline);
        DrawRect(context, new Rect(window.width - 25f, 7f, 18f, 18f), new Color32(255, 106, 106, 255));
        float scale = Mathf.SmoothStep(0f, 1f, progress);

        if (scale < 0.2f)
            return;

        context.DrawText("settings", Warp(10f, 5f), 16f * scale, outline, resolvedStyle.unityFontDefinition.fontAsset);
        context.DrawText("x", Warp(window.width - 22f, 5f), 18f * scale, outline, resolvedStyle.unityFontDefinition.fontAsset);
    }

    private void DrawRect(MeshGenerationContext context, Rect rect, Color32 color)
    {
        int rows = Mathf.Max(1, Mathf.CeilToInt(rect.height / 8f));
        MeshWriteData mesh = context.Allocate((rows + 1) * 2, rows * 6);

        for (int i = 0; i <= rows; i++)
        {
            float y = Mathf.Lerp(rect.yMin, rect.yMax, (float)i / rows);
            Vector2 left = Warp(rect.xMin, y);
            Vector2 right = Warp(rect.xMax, y);
            mesh.SetNextVertex(new Vertex { position = new Vector3(left.x, left.y, Vertex.nearZ), tint = color });
            mesh.SetNextVertex(new Vertex { position = new Vector3(right.x, right.y, Vertex.nearZ), tint = color });
        }

        for (int i = 0; i < rows; i++)
        {
            ushort index = (ushort)(i * 2);
            mesh.SetNextIndex(index);
            mesh.SetNextIndex((ushort)(index + 1));
            mesh.SetNextIndex((ushort)(index + 2));
            mesh.SetNextIndex((ushort)(index + 1));
            mesh.SetNextIndex((ushort)(index + 3));
            mesh.SetNextIndex((ushort)(index + 2));
        }
    }
}
