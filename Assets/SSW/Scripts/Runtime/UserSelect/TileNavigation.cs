namespace SSW.UserSelect
{
    internal static class TileNavigation
    {
        public static int Step(int index, int count, int delta)
        {
            int next = index + delta;
            return next < 0 || next >= count ? index : next;
        }

        public static int Horizontal(int index, int count, int direction)
        {
            return Step(index, count, direction);
        }

        public static int Vertical(int index, int count, int columns, int direction)
        {
            return columns >= count ? index : Step(index, count, direction * columns);
        }
    }
}
