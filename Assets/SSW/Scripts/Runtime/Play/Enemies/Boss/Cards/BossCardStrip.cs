using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class BossCardStrip
    {
        private const int Width = 270;
        private const int Height = 31;
        private const int BadgeLeft = 6;
        private const int BadgeTop = 5;
        private const int BadgeWidth = 26;
        private const int BadgeHeight = 12;
        private const int TitleLeft = 36;
        private const int TitleTop = 4;
        private const int TitleWidth = 190;
        private const int TitleHeight = 14;
        private const int TimerLeft = 228;
        private const int TimerTop = 5;
        private const int TimerWidth = 36;
        private const int TimerHeight = 12;
        private const int TrackLeft = 6;
        private const int TrackTop = 19;
        private const int TrackWidth = 258;
        private const int TrackHeight = 6;
        private const int BlockInset = 2;
        private const int BlockWidth = 6;
        private const int BlockGap = 2;
        private const int BlockHeight = 4;
        private const int ChunkLeft = 6;
        private const int ChunkTop = 26;
        private const int ChunkWidth = 258;
        private const int ChunkHeight = 2;
        private const float UrgentSeconds = 5f;
        private const float CriticalSeconds = 2.5f;
        private static readonly Color BsodBlue = new Color32(0x00, 0x00, 0xAA, 0xFF);
        private static readonly Color BsodDeep = new Color32(0x00, 0x00, 0x66, 0xFF);
        private static readonly Color BsodEdge = new Color32(0x48, 0x58, 0xB8, 0xFF);
        private static readonly Color ResolvedTeal = new Color32(0x00, 0x68, 0x68, 0xFF);
        private static readonly Color ResolvedDeep = new Color32(0x00, 0x40, 0x40, 0xFF);
        private static readonly Color SurviveBlue = new Color32(0x00, 0x00, 0x88, 0xFF);
        private static readonly Color UrgentYellow = new Color32(0xFF, 0xFF, 0x55, 0xFF);
        private static readonly Color CriticalRed = new Color32(0xFF, 0x55, 0x55, 0xFF);
        private static readonly Color ChunkFillColor = new Color32(0x55, 0xFF, 0xFF, 0xFF);
        private static readonly Color SurviveFillColor = new Color32(0xFF, 0xFF, 0x55, 0xFF);

        private readonly RectTransform root;
        private readonly Image bodyFill;
        private readonly Image badgeFill;
        private readonly PixelLabel badgeLabel;
        private readonly PixelLabel titleLabel;
        private readonly Image timerFill;
        private readonly PixelLabel timerLabel;
        private readonly Image trackFill;
        private readonly Image[] blocks;
        private readonly Image chunkBack;
        private readonly RectTransform chunkFill;
        private readonly Image chunkFillImage;
        private readonly Color silverFace;
        private readonly Color whiteColor;
        private readonly int topOffset;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);
        private StripMode shownMode = StripMode.Hidden;
        private string shownHeader = string.Empty;
        private string shownBadge = string.Empty;
        private int shownTenth = -1;
        private int shownBlocks = -1;
        private int shownUrgency = -1;
        private int shownChunkWidth = -1;
        private bool shownSurvive;
        private bool shownChunkSurvive;
        private bool shownBlink;

        public BossCardStrip(Playfield field, int topOffset)
        {
            this.topOffset = topOffset;
            PixelTheme theme = field.Ui.Theme;
            Sprite solid = theme.Ui.White;
            silverFace = theme.Palette.Face;
            whiteColor = theme.Palette.Highlight;

            root = PixelNode.Create("BossCardStrip", field.Ui.Layer(PixelLayer.Taskbar));
            PixelNode.Place(root, 0, 0, Width, Height);

            PixelNode.CreateImage("BevelTop", root, new RectInt(0, 0, Width, 1), solid, theme.Palette.Highlight);
            PixelNode.CreateImage("BevelLeft", root, new RectInt(0, 0, 1, Height), solid, theme.Palette.Highlight);
            PixelNode.CreateImage("BevelBottom", root, new RectInt(0, Height - 1, Width, 1), solid, theme.Palette.Black);
            PixelNode.CreateImage("BevelRight", root, new RectInt(Width - 1, 0, 1, Height), solid, theme.Palette.Black);

            PixelNode.CreateImage("RimTop", root, new RectInt(1, 1, Width - 2, 1), solid, silverFace);
            PixelNode.CreateImage("RimLeft", root, new RectInt(1, 1, 1, Height - 2), solid, silverFace);
            PixelNode.CreateImage("RimBottom", root, new RectInt(1, Height - 2, Width - 2, 1), solid, theme.Palette.Shadow);
            PixelNode.CreateImage("RimRight", root, new RectInt(Width - 2, 1, 1, Height - 2), solid, theme.Palette.Shadow);

            bodyFill = PixelNode.CreateImage("Body", root, new RectInt(2, 2, Width - 4, Height - 4), solid, BsodBlue);

            badgeFill = PixelNode.CreateImage("BadgeBg", root, new RectInt(BadgeLeft, BadgeTop, BadgeWidth, BadgeHeight), solid, silverFace);
            badgeLabel = PixelLabel.Create(root, new RectInt(BadgeLeft, BadgeTop, BadgeWidth, BadgeHeight), PixelLabelStyle.Of(theme, PixelFontStyle.Tiny, BsodBlue, PixelTextAlign.Center, PixelTextVertical.Middle), string.Empty, false);

            titleLabel = PixelLabel.Create(root, new RectInt(TitleLeft, TitleTop, TitleWidth, TitleHeight), PixelLabelStyle.Of(theme, PixelFontStyle.Small, whiteColor, PixelTextAlign.Left, PixelTextVertical.Middle), string.Empty, false);

            PixelNode.CreateImage("TimerTop", root, new RectInt(TimerLeft - 1, TimerTop - 1, TimerWidth + 2, 1), solid, theme.Palette.Black);
            PixelNode.CreateImage("TimerLeft", root, new RectInt(TimerLeft - 1, TimerTop - 1, 1, TimerHeight + 2), solid, theme.Palette.Black);
            PixelNode.CreateImage("TimerBottom", root, new RectInt(TimerLeft - 1, TimerTop + TimerHeight, TimerWidth + 2, 1), solid, BsodEdge);
            PixelNode.CreateImage("TimerRight", root, new RectInt(TimerLeft + TimerWidth, TimerTop - 1, 1, TimerHeight + 2), solid, BsodEdge);
            timerFill = PixelNode.CreateImage("TimerBg", root, new RectInt(TimerLeft, TimerTop, TimerWidth, TimerHeight), solid, BsodDeep);
            timerLabel = PixelLabel.Create(root, new RectInt(TimerLeft + 1, TimerTop, TimerWidth - 2, TimerHeight), PixelLabelStyle.Of(theme, PixelFontStyle.Small, whiteColor, PixelTextAlign.Center, PixelTextVertical.Middle), string.Empty, false);

            PixelNode.CreateImage("TrackTop", root, new RectInt(TrackLeft, TrackTop, TrackWidth, 1), solid, theme.Palette.Black);
            PixelNode.CreateImage("TrackLeft", root, new RectInt(TrackLeft, TrackTop, 1, TrackHeight), solid, theme.Palette.Black);
            PixelNode.CreateImage("TrackBottom", root, new RectInt(TrackLeft, TrackTop + TrackHeight - 1, TrackWidth, 1), solid, BsodEdge);
            PixelNode.CreateImage("TrackRight", root, new RectInt(TrackLeft + TrackWidth - 1, TrackTop, 1, TrackHeight), solid, BsodEdge);
            trackFill = PixelNode.CreateImage("TrackBg", root, new RectInt(TrackLeft + 1, TrackTop + 1, TrackWidth - 2, TrackHeight - 2), solid, BsodDeep);

            int innerWidth = TrackWidth - BlockInset * 2;
            int capacity = ProgressMath.Capacity(innerWidth, BlockWidth, BlockGap);
            blocks = new Image[capacity];
            for (int i = 0; i < capacity; i++)
            {
                int x = TrackLeft + BlockInset + i * (BlockWidth + BlockGap);
                Image block = PixelNode.CreateImage("Block", root, new RectInt(x, TrackTop + 1, BlockWidth, BlockHeight), solid, silverFace);
                block.type = Image.Type.Simple;
                blocks[i] = block;
            }

            chunkBack = PixelNode.CreateImage("ChunkBg", root, new RectInt(ChunkLeft, ChunkTop, ChunkWidth, ChunkHeight), solid, BsodDeep);
            chunkFill = PixelNode.Create("ChunkFill", root);
            chunkFillImage = PixelNode.AddImage(chunkFill, solid, ChunkFillColor);
            PixelNode.Place(chunkFill, ChunkLeft, ChunkTop, ChunkWidth, ChunkHeight);

            root.gameObject.SetActive(false);
            Follow(field.World.Area);
        }

        private enum StripMode
        {
            Hidden,
            Windup,
            Active,
            Resolved
        }

        public void Follow(Rect area)
        {
            Vector2Int position = new Vector2Int(Mathf.RoundToInt(area.center.x - Width * 0.5f), Mathf.RoundToInt(area.yMin) + topOffset);
            if (position == placed)
            {
                return;
            }

            placed = position;
            PixelNode.Move(root, position);
        }

        public void ShowWindup(string header, float duration, bool survive, float elapsed)
        {
            EnsureVisible();
            ApplyMode(StripMode.Windup, survive);
            SetHeader(header);
            SetBadge(survive ? BossCardTexts.BadgeSurvive : BossCardTexts.BadgeException);
            SetTimer(duration, 0);
            SetBlocks(1f, 0);
            SetChunk(1f, survive);

            bool blink = Mathf.FloorToInt(elapsed * 10f) % 2 == 0;
            if (blink != shownBlink)
            {
                shownBlink = blink;
                badgeFill.color = blink ? UrgentYellow : silverFace;
            }
        }

        public void ShowActive(string header, float remaining, float duration, float chunkRatio, bool survive)
        {
            EnsureVisible();
            ApplyMode(StripMode.Active, survive);
            SetHeader(header);
            SetBadge(survive ? BossCardTexts.BadgeSurvive : BossCardTexts.BadgeException);

            int urgency = remaining <= CriticalSeconds ? 2 : remaining <= UrgentSeconds ? 1 : 0;
            SetTimer(remaining, urgency);
            SetBlocks(duration > 0f ? remaining / duration : 0f, urgency);
            SetChunk(survive ? (duration > 0f ? remaining / duration : 0f) : chunkRatio, survive);
        }

        public void ShowResolved(string clearedHeader)
        {
            EnsureVisible();
            ApplyMode(StripMode.Resolved, false);
            SetHeader(clearedHeader);
            SetBadge(BossCardTexts.BadgeCleared);
            SetTimer(0f, 0);
            SetBlocks(1f, 3);
            SetChunk(0f, false);
        }

        public void Hide()
        {
            if (shownMode == StripMode.Hidden)
            {
                return;
            }

            shownMode = StripMode.Hidden;
            root.gameObject.SetActive(false);
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }

        private void EnsureVisible()
        {
            if (!root.gameObject.activeSelf)
            {
                root.gameObject.SetActive(true);
            }
        }

        private void ApplyMode(StripMode mode, bool survive)
        {
            if (mode == shownMode && survive == shownSurvive)
            {
                return;
            }

            if (mode == StripMode.Resolved)
            {
                bodyFill.color = ResolvedTeal;
                timerFill.color = ResolvedDeep;
                trackFill.color = ResolvedDeep;
                badgeFill.color = silverFace;
                badgeLabel.SetColor(ResolvedTeal);
                chunkBack.color = ResolvedDeep;
                shownBlink = false;
            }
            else
            {
                Color bg = survive ? SurviveBlue : BsodBlue;
                bodyFill.color = bg;
                timerFill.color = BsodDeep;
                trackFill.color = BsodDeep;
                badgeLabel.SetColor(bg);
                chunkBack.color = BsodDeep;
                if (mode == StripMode.Active)
                {
                    badgeFill.color = survive ? UrgentYellow : silverFace;
                    shownBlink = false;
                }
            }

            shownMode = mode;
            shownSurvive = survive;
        }

        private void SetHeader(string header)
        {
            if (header == shownHeader)
            {
                return;
            }

            shownHeader = header;
            titleLabel.SetText(header);
        }

        private void SetBadge(string badge)
        {
            if (badge == shownBadge)
            {
                return;
            }

            shownBadge = badge;
            badgeLabel.SetText(badge);
        }

        private void SetTimer(float seconds, int urgency)
        {
            int tenth = BossCardTexts.TimerTenthIndex(seconds);
            if (tenth != shownTenth)
            {
                shownTenth = tenth;
                timerLabel.SetText(BossCardTexts.TimerText(tenth));
            }

            if (urgency != shownUrgency)
            {
                timerLabel.SetColor(urgency == 2 ? CriticalRed : urgency == 1 ? UrgentYellow : whiteColor);
            }
        }

        private void SetBlocks(float ratio, int urgency)
        {
            int visible = ProgressMath.VisibleBlocks(ratio, blocks.Length);
            bool recolor = shownBlocks < 0 || urgency != shownUrgency;
            if (visible == shownBlocks && !recolor)
            {
                return;
            }

            Color color = urgency == 3 ? ChunkFillColor : urgency == 2 ? CriticalRed : urgency == 1 ? UrgentYellow : silverFace;
            for (int i = 0; i < blocks.Length; i++)
            {
                blocks[i].enabled = i < visible;
                if (recolor)
                {
                    blocks[i].color = color;
                }
            }

            shownBlocks = visible;
            shownUrgency = urgency;
        }

        private void SetChunk(float ratio, bool survive)
        {
            int width = Mathf.RoundToInt(ChunkWidth * Mathf.Clamp01(ratio));
            if (width == shownChunkWidth && survive == shownChunkSurvive)
            {
                return;
            }

            if (shownChunkWidth < 0 || survive != shownChunkSurvive)
            {
                shownChunkSurvive = survive;
                chunkFillImage.color = survive ? SurviveFillColor : ChunkFillColor;
            }

            if (width != shownChunkWidth)
            {
                shownChunkWidth = width;
                PixelNode.Place(chunkFill, ChunkLeft, ChunkTop, width, ChunkHeight);
            }
        }
    }
}
