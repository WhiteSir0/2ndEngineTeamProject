using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.UserSelect
{
    internal sealed class TitleCaption
    {
        private static readonly Color32 ShadowColor = new Color32(0x00, 0x1C, 0x1C, 0xFF);

        private readonly IUiSoundPlayer sound;
        private readonly PixelLabel title;
        private readonly PixelLabel shadow;
        private readonly PixelLabel subtitle;
        private readonly PixelLabel subtitleShadow;
        private int visible = -1;

        public TitleCaption(PixelUi ui, Transform parent)
        {
            sound = ui.Sound;
            PixelPalette palette = ui.Theme.Palette;
            shadow = CreateLabel(ui, parent, ShadowColor, PixelFontStyle.Bold, UserSelectTexts.Title);
            title = CreateLabel(ui, parent, palette.Highlight, PixelFontStyle.Bold, UserSelectTexts.Title);
            subtitleShadow = CreateLabel(ui, parent, ShadowColor, PixelFontStyle.Small, UserSelectTexts.Subtitle);
            subtitle = CreateLabel(ui, parent, palette.Light, PixelFontStyle.Small, UserSelectTexts.Subtitle);
        }

        public int Length => UserSelectTexts.Title.Length;

        public void Layout(UserSelectLayout layout)
        {
            PlaceWithShadow(title, shadow, layout.TitleBox);
            PlaceWithShadow(subtitle, subtitleShadow, layout.SubtitleBox);
        }

        public void Hide()
        {
            ShowCharacters(0);
        }

        public void Reveal(float progress)
        {
            int count = Mathf.Clamp(Mathf.CeilToInt(progress * Length), 0, Length);
            if (count == visible)
            {
                return;
            }

            bool typed = count > visible && count > 0 && !char.IsWhiteSpace(UserSelectTexts.Title[count - 1]);
            ShowCharacters(count);
            if (typed)
            {
                sound.Play(UiSound.KeyPress);
            }
        }

        private void ShowCharacters(int count)
        {
            visible = count;
            title.Text.maxVisibleCharacters = count;
            shadow.Text.maxVisibleCharacters = count;
            bool complete = count >= Length;
            subtitle.gameObject.SetActive(complete);
            subtitleShadow.gameObject.SetActive(complete);
        }

        private static void PlaceWithShadow(PixelLabel label, PixelLabel labelShadow, RectInt box)
        {
            PixelNode.Place(label.Box, box);
            PixelNode.Place(labelShadow.Box, box.x + 1, box.y + 1, box.width, box.height);
            label.Relayout();
            labelShadow.Relayout();
        }

        private static PixelLabel CreateLabel(PixelUi ui, Transform parent, Color color, PixelFontStyle font, string text)
        {
            PixelLabelStyle style = ui.Kit.Text(color, font, PixelTextAlign.Center);
            return PixelLabel.Create(parent, new RectInt(0, 0, 0, 0), style, text, false);
        }
    }
}
