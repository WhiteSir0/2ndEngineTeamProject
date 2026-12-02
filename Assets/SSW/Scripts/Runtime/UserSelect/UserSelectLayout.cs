using UnityEngine;

namespace SSW.UserSelect
{
    internal readonly struct UserSelectLayout
    {
        public const int BandHeight = 36;
        public const int SeparatorHeight = 2;
        public const int TileWidth = 112;
        public const int TileHeight = 120;
        public const int TileGap = 16;
        public const int TitleHeight = 16;
        public const int SubtitleHeight = 13;
        public const int StartWidth = 132;
        public const int StartHeight = 30;
        public const int PowerWidth = 28;
        public const int PowerHeight = 26;
        public const int PowerMargin = 8;
        public const int HintLeft = 12;

        private const int ContentTop = BandHeight + SeparatorHeight;
        private const int FooterHeight = 40;
        private const int SideMargin = 24;
        private const int TitleToSubtitle = 3;
        private const int SubtitleToGrid = 16;
        private const int GridToStart = 24;
        private const int NarrowColumns = 2;

        private readonly int gridLeft;
        private readonly int gridTop;

        private UserSelectLayout(Vector2Int screen, int columns, int rows, int gridLeft, int gridTop, int titleTop)
        {
            Screen = screen;
            Columns = columns;
            Rows = rows;
            this.gridLeft = gridLeft;
            this.gridTop = gridTop;
            TitleTop = titleTop;
        }

        public Vector2Int Screen { get; }
        public int Columns { get; }
        public int Rows { get; }
        public int TitleTop { get; }
        public int SubtitleTop => TitleTop + TitleHeight + TitleToSubtitle;
        public RectInt TitleBox => new RectInt(0, TitleTop, Screen.x, TitleHeight);
        public RectInt SubtitleBox => new RectInt(0, SubtitleTop, Screen.x, SubtitleHeight);
        public RectInt StartRect => new RectInt((Screen.x - StartWidth) / 2, gridTop + GridHeight(Rows) + GridToStart, StartWidth, StartHeight);
        public RectInt PowerRect => new RectInt(Screen.x - PowerMargin - PowerWidth, Screen.y - PowerMargin - PowerHeight, PowerWidth, PowerHeight);
        public RectInt HintBox => new RectInt(HintLeft, Screen.y - PowerMargin - PowerHeight, Mathf.Max(0, Screen.x - HintLeft * 2 - PowerWidth - PowerMargin), PowerHeight);

        public static UserSelectLayout Compute(Vector2Int screen, int tileCount)
        {
            int columns = screen.x >= GridWidth(tileCount) + SideMargin * 2 ? tileCount : Mathf.Min(NarrowColumns, tileCount);
            int rows = (tileCount + columns - 1) / columns;
            int blockHeight = TitleHeight + TitleToSubtitle + SubtitleHeight + SubtitleToGrid + GridHeight(rows) + GridToStart + StartHeight;
            int available = screen.y - ContentTop - FooterHeight;
            int titleTop = ContentTop + Mathf.Max(0, (available - blockHeight) / 2);
            int gridTop = titleTop + TitleHeight + TitleToSubtitle + SubtitleHeight + SubtitleToGrid;
            int gridLeft = (screen.x - GridWidth(columns)) / 2;
            return new UserSelectLayout(screen, columns, rows, gridLeft, gridTop, titleTop);
        }

        public Vector2Int TileHome(int index)
        {
            int column = index % Columns;
            int row = index / Columns;
            return new Vector2Int(gridLeft + column * (TileWidth + TileGap), gridTop + row * (TileHeight + TileGap));
        }

        private static int GridWidth(int columns)
        {
            return columns * TileWidth + (columns - 1) * TileGap;
        }

        private static int GridHeight(int rows)
        {
            return rows * TileHeight + (rows - 1) * TileGap;
        }
    }
}
