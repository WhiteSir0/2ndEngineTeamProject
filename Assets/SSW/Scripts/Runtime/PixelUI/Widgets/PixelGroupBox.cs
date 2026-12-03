using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelGroupBox : MonoBehaviour
    {
        public const int ContentInset = 8;

        private const int TitleX = 8;
        private const int TitlePadding = 2;

        private PixelLabel title;
        private Image titleBackground;
        private RectTransform content;

        public RectTransform Content => content;
        public PixelLabel Title => title;

        public static PixelGroupBox Create(PixelKit kit, Transform parent, RectInt box, string titleText)
        {
            RectTransform rect = PixelNode.Create("GroupBox", parent);
            PixelNode.Place(rect, box);
            PixelLabelStyle style = kit.Text();
            int lineHeight = PixelText.Metrics(style.Font, style.PixelSize).LineHeight;
            int frameTop = lineHeight / 2;
            PixelNode.CreateImage("Frame", rect, new RectInt(0, frameTop, box.width, box.height - frameTop), kit.Sprites.GroupBox, Color.white);

            PixelGroupBox group = rect.gameObject.AddComponent<PixelGroupBox>();
            group.titleBackground = PixelNode.CreateImage("TitleBackground", rect, new RectInt(TitleX - TitlePadding, 0, 0, lineHeight), null, kit.Palette.Face);
            group.title = PixelLabel.Create(rect, new RectInt(TitleX, 0, box.width - TitleX * 2, lineHeight), style, titleText);
            group.content = PixelNode.Create("Content", rect);
            PixelNode.Stretch(group.content, ContentInset, lineHeight + 4, ContentInset, ContentInset);
            group.FitTitleBackground();
            return group;
        }

        public void SetTitle(string text)
        {
            title.SetText(text);
            FitTitleBackground();
        }

        private void FitTitleBackground()
        {
            RectTransform background = titleBackground.rectTransform;
            background.sizeDelta = new Vector2(title.TextWidth > 0 ? title.TextWidth + TitlePadding * 2 : 0, background.sizeDelta.y);
        }
    }
}
