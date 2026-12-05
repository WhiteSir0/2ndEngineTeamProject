using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public enum BossMood
    {
        Calm,
        Danger,
        Exposed
    }

    internal sealed class BossBanner
    {
        private const int Width = 236;
        private const int Height = 62;
        private const int Top = 4;
        private const int OverloadLeft = 6;
        private const int OverloadTop = 36;
        private const int OverloadWidth = 224;
        private const int OverloadHeight = 6;
        private static readonly Color DangerText = new Color32(0x80, 0x00, 0x00, 0xFF);
        private static readonly Color ExposedText = new Color32(0x00, 0x60, 0x00, 0xFF);
        private static readonly Color OverloadBack = new Color32(0x20, 0x20, 0x28, 0xFF);
        private static readonly Color OverloadFill = new Color32(0xFF, 0xA8, 0x20, 0xFF);
        private static readonly Color OverloadFull = new Color32(0x50, 0xF0, 0xFF, 0xFF);

        private readonly RectTransform home;
        private readonly RectTransform root;
        private readonly PixelProgressBar bar;
        private readonly RectTransform overloadFill;
        private readonly Image overloadImage;
        private readonly Image statusFrame;
        private readonly Sprite sunkenSprite;
        private readonly Sprite tooltipSprite;
        private readonly PixelLabel message;
        private readonly Color calmText;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);
        private string shownText;
        private BossMood shownMood = (BossMood)(-1);
        private int shownOverload = -1;

        public BossBanner(Playfield field, string title)
        {
            PixelTheme theme = field.Ui.Theme;
            sunkenSprite = theme.Ui.PanelThinSunken;
            tooltipSprite = theme.Ui.TooltipFrame;
            home = field.ActorRoot;
            root = PixelNode.Create("BossBanner", home);
            PixelNode.Place(root, 0, 0, Width, Height);
            Image frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, Width, Height), theme.Ui.WindowFrame, Color.white);
            frame.type = Image.Type.Sliced;

            int titleInset = OsWindowMetrics.TitleInset;
            int titleHeight = OsWindowMetrics.TitleHeight;
            Image titleBar = PixelNode.CreateImage("Title", root, new RectInt(titleInset, titleInset, Width - titleInset * 2, titleHeight), field.Sprites.TitlebarError, Color.white);
            titleBar.type = Image.Type.Simple;

            int iconX = titleInset + 2;
            int iconY = titleInset + (titleHeight - OsWindowMetrics.TitleIconSize) / 2;
            PixelNode.CreateImage("Icon", root, new RectInt(iconX, iconY, OsWindowMetrics.TitleIconSize, OsWindowMetrics.TitleIconSize), theme.Icon(PixelIcons.Boss, PixelIconSize.Small), Color.white);

            int closeX = Width - titleInset - OsWindowMetrics.TitleButtonRight - OsWindowMetrics.TitleButtonWidth;
            int closeY = titleInset + OsWindowMetrics.TitleButtonTop;
            PixelNode.CreateImage("Close", root, new RectInt(closeX, closeY, OsWindowMetrics.TitleButtonWidth, OsWindowMetrics.TitleButtonHeight), theme.Ui.TitleClose, Color.white);

            int textX = iconX + OsWindowMetrics.TitleIconSize + OsWindowMetrics.TitleTextGap;
            PixelLabel.Create(root, new RectInt(textX, titleInset, closeX - textX - 2, titleHeight), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Highlight, PixelTextAlign.Left, PixelTextVertical.Middle), title, false);

            bar = field.Ui.Build(root).ProgressBar(new RectInt(5, 21, Width - 10, 12));
            bar.SetValue(1f);

            PixelNode.CreateImage("OverloadBg", root, new RectInt(OverloadLeft - 1, OverloadTop - 1, OverloadWidth + 2, OverloadHeight + 2), null, OverloadBack);
            overloadFill = PixelNode.Create("OverloadFill", root);
            overloadImage = PixelNode.AddImage(overloadFill, null, OverloadFill);
            overloadImage.raycastTarget = false;
            SetOverload(0f, false);

            statusFrame = PixelNode.CreateImage("StatusPane", root, new RectInt(5, 44, Width - 10, 14), sunkenSprite, Color.white);
            statusFrame.type = Image.Type.Sliced;
            calmText = theme.Palette.Text;
            message = PixelLabel.Create(root, new RectInt(8, 44, Width - 16, 14), PixelLabelStyle.Of(theme, PixelFontStyle.Small, calmText, PixelTextAlign.Center, PixelTextVertical.Middle), string.Empty, false);
            Follow(field.World.Area);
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

        public void SetHealth(float ratio)
        {
            bar.SetValue(ratio);
        }

        public void SetOverload(float ratio, bool broken)
        {
            int width = Mathf.RoundToInt(OverloadWidth * Mathf.Clamp01(ratio));
            overloadImage.color = broken ? OverloadFull : OverloadFill;
            if (width == shownOverload)
            {
                return;
            }

            shownOverload = width;
            PixelNode.Place(overloadFill, OverloadLeft, OverloadTop, width, OverloadHeight);
        }

        public void Say(string text, BossMood mood)
        {
            if (text != shownText)
            {
                shownText = text;
                message.SetText(text);
            }

            if (mood != shownMood)
            {
                shownMood = mood;
                statusFrame.sprite = mood == BossMood.Exposed ? tooltipSprite : sunkenSprite;
                message.SetColor(mood == BossMood.Danger ? DangerText : mood == BossMood.Exposed ? ExposedText : calmText);
            }
        }

        public void RaiseAbove(RectTransform cover)
        {
            root.SetParent(cover.parent, false);
            root.SetSiblingIndex(cover.GetSiblingIndex() + 1);
        }

        public void Lower()
        {
            if (root == null)
            {
                return;
            }

            root.SetParent(home, false);
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }
    }
}
