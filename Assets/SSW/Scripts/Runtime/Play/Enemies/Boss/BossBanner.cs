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
        private const int Width = 220;
        private const int Height = 50;
        private const int Top = 4;
        private static readonly Color DangerText = new Color32(0xC0, 0x10, 0x10, 0xFF);
        private static readonly Color ExposedText = new Color32(0x00, 0x78, 0x00, 0xFF);

        private readonly RectTransform root;
        private readonly PixelProgressBar bar;
        private readonly PixelLabel message;
        private readonly Color calmText;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);

        public BossBanner(Playfield field, string title)
        {
            PixelTheme theme = field.Ui.Theme;
            root = PixelNode.Create("BossBanner", field.ActorRoot);
            PixelNode.Place(root, 0, 0, Width, Height);
            Image frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, Width, Height), theme.Ui.WindowFrame, Color.white);
            frame.type = Image.Type.Sliced;
            PixelNode.CreateImage("Title", root, new RectInt(3, 3, Width - 6, 14), field.Sprites.TitlebarError, Color.white);
            PixelNode.CreateImage("Icon", root, new RectInt(4, 2, 16, 16), theme.Icon(PixelIcons.Boss, PixelIconSize.Small), Color.white);
            PixelLabel.Create(root, new RectInt(22, 3, Width - 26, 14), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, Color.white, PixelTextAlign.Left, PixelTextVertical.Middle), title, false);
            bar = field.Ui.Build(root).ProgressBar(new RectInt(5, 19, Width - 10, 14));
            bar.SetValue(1f);
            calmText = theme.Palette.Text;
            message = PixelLabel.Create(root, new RectInt(5, 34, Width - 10, 14), PixelLabelStyle.Of(theme, PixelFontStyle.Small, calmText, PixelTextAlign.Center, PixelTextVertical.Middle), string.Empty, false);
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

        public void Say(string text, BossMood mood)
        {
            message.SetText(text);
            message.SetColor(mood == BossMood.Danger ? DangerText : mood == BossMood.Exposed ? ExposedText : calmText);
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }
    }
}
