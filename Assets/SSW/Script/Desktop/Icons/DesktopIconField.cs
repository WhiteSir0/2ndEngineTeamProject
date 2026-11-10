using System.Collections.Generic;
using UnityEngine;

internal sealed class DesktopIcon
{
    internal const float Size = 64f;
    internal readonly int Id;
    internal readonly int Kind;
    internal int Chunk;
    internal Vector2 Position { get; private set; }
    internal Vector2 PreviousPosition { get; private set; }
    internal Vector2 Velocity { get; private set; }
    internal bool Dragging { get; private set; }
    internal Rect Bounds => new Rect(Position, Vector2.one * Size);

    internal DesktopIcon(int id, int kind, Vector2 position)
    {
        Id = id;
        Kind = kind;
        Chunk = Mathf.FloorToInt(position.x / DesktopIconField.ChunkWidth);
        Position = position;
        PreviousPosition = position;
    }

    internal void Push(Vector2 impulse)
    {
        if (!Dragging)
            Velocity = Vector2.ClampMagnitude(Velocity + impulse, 1600f);
    }

    internal void BeginDrag()
    {
        Dragging = true;
        Velocity = Vector2.zero;
    }

    internal void DragTo(Vector2 position, float height)
    {
        Position = Clamp(position, height);
    }

    internal void EndDrag(Vector2 velocity)
    {
        Dragging = false;
        Velocity = Vector2.ClampMagnitude(velocity, 1600f);
    }

    internal void Resize(float ratio, float height)
    {
        Position = Clamp(new Vector2(Position.x, Position.y * ratio), height);
        PreviousPosition = Position;
    }

    internal void Step(float deltaTime, float height)
    {
        PreviousPosition = Position;

        if (Dragging || Velocity == Vector2.zero)
            return;

        float decay = Mathf.Exp(-5f * deltaTime);
        Vector2 next = Position + Velocity * ((1f - decay) / 5f);
        Position = Clamp(next, height);
        Vector2 velocity = Velocity * decay;

        if (Position.x != next.x)
            velocity.x *= -0.15f;

        if (Position.y != next.y)
            velocity.y *= -0.15f;

        Velocity = velocity.sqrMagnitude < 1f ? Vector2.zero : velocity;
    }

    private static Vector2 Clamp(Vector2 position, float height)
    {
        return new Vector2(Mathf.Max(0f, position.x), Mathf.Clamp(position.y, 8f, Mathf.Max(8f, height - Size - 24f)));
    }
}

internal sealed class DesktopIconField
{
    internal const float ChunkWidth = 960f;
    private const int IconsPerChunk = 4;
    private readonly int seed;
    private readonly Dictionary<int, List<DesktopIcon>> chunks = new Dictionary<int, List<DesktopIcon>>();
    private readonly HashSet<int> generated = new HashSet<int>();
    private readonly List<DesktopIcon> icons = new List<DesktopIcon>();
    private int firstChunk = -1;
    private int lastChunk = -1;
    private bool changed;

    internal IReadOnlyList<DesktopIcon> Icons => icons;

    internal DesktopIconField(int seed)
    {
        this.seed = seed;
    }

    internal bool ShowRange(float left, float right, float height)
    {
        int first = Mathf.Max(0, Mathf.FloorToInt(left / ChunkWidth) - 1);
        int last = Mathf.FloorToInt(right / ChunkWidth) + 1;

        if (first == firstChunk && last == lastChunk && !changed)
            return false;

        icons.Clear();

        for (int chunk = first; chunk <= last; chunk++)
        {
            if (generated.Add(chunk))
                AddChunk(chunk, height);

            icons.AddRange(GetChunk(chunk));
        }

        firstChunk = first;
        lastChunk = last;
        changed = false;
        return true;
    }

    internal void Step(float deltaTime, float height)
    {
        for (int i = 0; i < icons.Count; i++)
        {
            DesktopIcon icon = icons[i];
            int previousChunk = icon.Chunk;
            icon.Step(deltaTime, height);
            int nextChunk = ChunkAt(icon.Position.x);

            if (previousChunk == nextChunk)
                continue;

            GetChunk(previousChunk).Remove(icon);
            GetChunk(nextChunk).Add(icon);
            icon.Chunk = nextChunk;
            changed = true;
        }
    }

    internal void Resize(float previousHeight, float height)
    {
        foreach (List<DesktopIcon> chunk in chunks.Values)
        {
            for (int i = 0; i < chunk.Count; i++)
                chunk[i].Resize(height / previousHeight, height);
        }
    }

    private List<DesktopIcon> GetChunk(int index)
    {
        if (!chunks.TryGetValue(index, out List<DesktopIcon> chunk))
        {
            chunk = new List<DesktopIcon>();
            chunks.Add(index, chunk);
        }

        return chunk;
    }

    private static int ChunkAt(float x)
    {
        return Mathf.FloorToInt(x / ChunkWidth);
    }

    private void AddChunk(int chunk, float height)
    {
        System.Random random = new System.Random(unchecked(seed * 397 ^ chunk * 73856093));
        List<DesktopIcon> target = GetChunk(chunk);

        for (int column = 0; column < IconsPerChunk; column++)
        {
            int id = chunk * IconsPerChunk + column;
            float x = chunk * ChunkWidth + 144f + column * 240f + (float)random.NextDouble() * 56f;
            float y = Mathf.Lerp(0.34f, 0.73f, (float)random.NextDouble()) * height;
            int kind = random.Next(8);

            if (id == 0)
            {
                x = 240f;
                y = height * 0.70f;
                kind = 0;
            }

            target.Add(new DesktopIcon(id, kind, new Vector2(x, y)));
        }
    }
}
