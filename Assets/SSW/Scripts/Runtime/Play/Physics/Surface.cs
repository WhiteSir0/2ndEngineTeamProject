namespace SSW.Play
{
    public readonly struct Surface
    {
        public Surface(float left, float right, float top, object owner)
        {
            Left = left;
            Right = right;
            Top = top;
            Owner = owner;
        }

        public float Left { get; }
        public float Right { get; }
        public float Top { get; }
        public object Owner { get; }

        public bool Spans(float left, float right)
        {
            return left < Right && right > Left;
        }
    }
}
