using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class RuleBoard
    {
        private const int Width = 256;
        private const int Height = 28;
        private const int Top = 4;
        private const int IconLeft = 7;
        private const int IconTop = 3;
        private const int IconSize = 16;
        private const int CloseSize = 9;
        private const int CloseInset = 5;
        private const int TrackLeft = 7;
        private const int TrackTop = 20;
        private const int TrackHeight = 6;
        private const int TrackInset = 2;
        private const int BlockWidth = 6;
        private const int BlockGap = 2;
        private const int BlockHeight = 4;
        private const int ShadowSize = 2;
        private const int ShadowCorner = 5;
        private const float UrgentRatio = 0.35f;
        private const string Format = "교칙 제{0}조 · {1}!";
        private static readonly Color NoticeText = new Color32(0x88, 0x0C, 0x0C, 0xFF);
        private static readonly Color UrgentColor = new Color32(0xC0, 0x10, 0x10, 0xFF);

        private readonly RectTransform root;
        private readonly PixelLabel label;
        private readonly Image[] blocks;
        private readonly Color normalColor;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);
        private int shownBlocks = -1;
        private bool shownUrgent;

        public RuleBoard(Playfield field)
        {
            PixelTheme theme = field.Ui.Theme;
            normalColor = theme.Palette.Navy;
            root = PixelNode.Create("RuleBoard", field.ActorRoot);
            PixelNode.Place(root, 0, 0, Width, Height);

            RectTransform shadowBottom = PixelNode.Create("ShadowBottom", root);
            PixelNode.Place(shadowBottom, ShadowCorner, Height, Width - ShadowCorner - 3, ShadowSize);
            PixelNode.AddTiledImage(shadowBottom, theme.Ui.Dither50, Color.white);
            RectTransform shadowRight = PixelNode.Create("ShadowRight", root);
            PixelNode.Place(shadowRight, Width, ShadowCorner, ShadowSize, Height - ShadowCorner - 3);
            PixelNode.AddTiledImage(shadowRight, theme.Ui.Dither50, Color.white);

            Image frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, Width, Height), theme.Ui.BalloonFrame, Color.white);
            frame.type = Image.Type.Sliced;

            Image icon = PixelNode.CreateImage("Icon", root, new RectInt(IconLeft, IconTop, IconSize, IconSize), field.Sprites.PrincipalWarn, Color.white);
            icon.type = Image.Type.Simple;

            PixelLabelStyle style = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, NoticeText, PixelTextAlign.Left, PixelTextVertical.Middle);
            label = PixelLabel.Create(root, new RectInt(IconLeft + IconSize + 4, IconTop, Width - IconLeft - IconSize - CloseSize - CloseInset - 10, IconSize), style, string.Empty, false);

            Image close = PixelNode.CreateImage("Close", root, new RectInt(Width - CloseInset - CloseSize, CloseInset, CloseSize, CloseSize), theme.Ui.BalloonClose, Color.white);
            close.type = Image.Type.Simple;

            int trackWidth = Width - TrackLeft * 2;
            Image track = PixelNode.CreateImage("Track", root, new RectInt(TrackLeft, TrackTop, trackWidth, TrackHeight), theme.Ui.PanelThinSunken, Color.white);
            track.type = Image.Type.Sliced;

            int innerWidth = trackWidth - TrackInset * 2;
            int capacity = ProgressMath.Capacity(innerWidth, BlockWidth, BlockGap);
            blocks = new Image[capacity];
            for (int i = 0; i < capacity; i++)
            {
                int x = TrackLeft + TrackInset + i * (BlockWidth + BlockGap);
                Image block = PixelNode.CreateImage("Block", root, new RectInt(x, TrackTop + 1, BlockWidth, BlockHeight), theme.Ui.White, normalColor);
                block.type = Image.Type.Simple;
                blocks[i] = block;
            }

            root.gameObject.SetActive(false);
        }

        public void Show(int number, SchoolRule rule)
        {
            label.SetText(string.Format(Format, number, RuleWatch.Describe(rule)));
            root.gameObject.SetActive(true);
            shownBlocks = -1;
            shownUrgent = false;
            SetRemaining(1f);
        }

        public void Follow(Rect area)
        {
            Vector2Int position = new Vector2Int(Mathf.RoundToInt(area.center.x - Width * 0.5f), Mathf.RoundToInt(area.yMin) + Top);
            if (position == placed)
            {
                return;
            }

            placed = position;
            PixelNode.Move(root, position);
        }

        public void SetRemaining(float ratio)
        {
            float clamped = Mathf.Clamp01(ratio);
            int visible = ProgressMath.VisibleBlocks(clamped, blocks.Length);
            bool urgent = clamped <= UrgentRatio;
            if (visible == shownBlocks && urgent == shownUrgent)
            {
                return;
            }

            bool recolor = shownBlocks < 0 || urgent != shownUrgent;
            Color color = urgent ? UrgentColor : normalColor;
            for (int i = 0; i < blocks.Length; i++)
            {
                blocks[i].enabled = i < visible;
                if (recolor)
                {
                    blocks[i].color = color;
                }
            }

            shownBlocks = visible;
            shownUrgent = urgent;
        }

        public void Hide()
        {
            root.gameObject.SetActive(false);
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }
    }
}
