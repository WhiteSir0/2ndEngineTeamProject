using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class DeclarationChip
    {
        public const int Height = OsWindowMetrics.TitleHeight + OsWindowMetrics.TitleInset * 2;
        private const int Inset = OsWindowMetrics.TitleInset;
        private const int TitleHeight = OsWindowMetrics.TitleHeight;
        private const int IconSize = OsWindowMetrics.TitleIconSize;
        private const int IconLeft = Inset + 2;
        private const int TextLeft = IconLeft + IconSize + OsWindowMetrics.TitleTextGap;
        private const int TextRight = Inset + 7;

        private readonly RectTransform root;
        private readonly CanvasGroup group;
        private readonly Image title;
        private readonly PixelLabel label;
        private readonly Sprite activeTitle;
        private readonly Sprite inactiveTitle;
        private readonly Color activeText;
        private readonly Color inactiveText;
        private bool shownLit = true;

        public DeclarationChip(PixelTheme theme, RectTransform parent, string name, string icon)
        {
            activeTitle = theme.Ui.TitlebarActive;
            inactiveTitle = theme.Ui.TitlebarInactive;
            activeText = theme.Palette.Highlight;
            inactiveText = theme.Palette.InactiveTitleText;
            root = PixelNode.Create(name, parent);
            group = root.gameObject.AddComponent<CanvasGroup>();
            Image frame = PixelNode.CreateStretchedImage("Frame", root, theme.Ui.WindowFrame, Color.white);
            frame.type = Image.Type.Sliced;
            RectTransform bar = PixelNode.Create("Title", root);
            PixelNode.StretchTop(bar, Inset, Inset, Inset, TitleHeight);
            title = PixelNode.AddImage(bar, activeTitle, Color.white);
            title.type = Image.Type.Simple;
            int iconTop = Inset + (TitleHeight - IconSize) / 2;
            PixelNode.CreateImage("Icon", root, new RectInt(IconLeft, iconTop, IconSize, IconSize), theme.Icon(icon, PixelIconSize.Small), Color.white);
            PixelLabelStyle style = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, activeText, PixelTextAlign.Left, PixelTextVertical.Middle);
            label = PixelLabel.Create(root, new RectInt(TextLeft, Inset, 0, TitleHeight), style, string.Empty, false);
            PixelNode.StretchTop(label.Box, TextLeft, Inset, TextRight, TitleHeight);
            root.gameObject.SetActive(false);
        }

        public int Width { get; private set; }
        public bool IsVisible => root.gameObject.activeSelf;

        public void Show(string text)
        {
            label.SetText(text);
            Width = TextLeft + label.TextWidth + TextRight;
            root.gameObject.SetActive(true);
        }

        public void Hide()
        {
            root.gameObject.SetActive(false);
        }

        public void Relayout()
        {
            label.Relayout();
        }

        public void PlaceTopRight(int right, int top)
        {
            PixelNode.PlaceTopRight(root, right, top, Width, Height);
        }

        public void Place(Vector2Int topLeft)
        {
            PixelNode.Place(root, topLeft.x, topLeft.y, Width, Height);
        }

        public void SetAlpha(float alpha)
        {
            group.alpha = alpha;
        }

        public void SetLit(bool lit)
        {
            if (lit == shownLit)
            {
                return;
            }

            shownLit = lit;
            title.sprite = lit ? activeTitle : inactiveTitle;
            label.SetColor(lit ? activeText : inactiveText);
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }
    }
}
