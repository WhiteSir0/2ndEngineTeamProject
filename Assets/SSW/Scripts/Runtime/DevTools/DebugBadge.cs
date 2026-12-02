using System.Text;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.DevTools
{
    internal sealed class DebugBadge
    {
        private const float FpsSeconds = 0.5f;
        private const int Left = 4;
        private const int Top = 4;
        private const int Padding = 4;
        private const int Height = 15;
        private const string Separator = " · ";

        private readonly RectTransform root;
        private readonly Image panel;
        private readonly PixelLabel label;
        private readonly StringBuilder text = new StringBuilder(64);
        private int frames;
        private float elapsed;
        private int fps;

        public DebugBadge(PixelUi ui)
        {
            root = PixelNode.Create("DebugBadge", ui.Layer(PixelLayer.Popups));
            PixelNode.Place(root, Left, Top, Padding * 2, Height);
            PixelBuilder builder = ui.Build(root);
            panel = builder.Panel(new RectInt(0, 0, Padding * 2, Height), PixelPanel.Tooltip);
            label = builder.Label(new RectInt(Padding, 0, 0, Height), string.Empty, PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Small, ui.Theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle), false);
            root.gameObject.SetActive(false);
        }

        public void Tick(float unscaledDeltaTime)
        {
            frames++;
            elapsed += unscaledDeltaTime;
            if (elapsed < FpsSeconds)
            {
                return;
            }

            fps = Mathf.RoundToInt(frames / elapsed);
            frames = 0;
            elapsed = 0f;
            Refresh();
        }

        public void Refresh()
        {
            bool visible = DebugSession.Unlocked && (DebugSession.ShowFps || DebugSession.Cheats.AnyActive || !Mathf.Approximately(DebugSession.GameSpeed, DebugSession.NormalSpeed));
            if (root.gameObject.activeSelf != visible)
            {
                root.gameObject.SetActive(visible);
            }

            if (!visible)
            {
                return;
            }

            label.SetText(Compose());
            int width = label.TextWidth + Padding * 2;
            PixelNode.Place(root, Left, Top, width, Height);
            PixelNode.Place(panel.rectTransform, 0, 0, width, Height);
            PixelNode.Place(label.Box, Padding, 0, label.TextWidth, Height);
            label.Relayout();
        }

        public void Destroy()
        {
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
        }

        private string Compose()
        {
            Play.PlayCheats cheats = DebugSession.Cheats;
            text.Clear();
            text.Append(DebugTexts.BadgeTitle);
            Append(cheats.Invincible, DebugTexts.BadgeInvincible);
            Append(cheats.OneHitKill, DebugTexts.BadgeOneHit);
            Append(cheats.NoCooldowns, DebugTexts.BadgeNoCooldowns);
            Append(cheats.FreezeEnemies, DebugTexts.BadgeFrozen);
            Append(!Mathf.Approximately(cheats.MoveScale, Play.PlayCheats.NormalScale), string.Format(DebugTexts.BadgeMoveFormat, cheats.MoveScale));
            Append(!Mathf.Approximately(cheats.JumpScale, Play.PlayCheats.NormalScale), string.Format(DebugTexts.BadgeJumpFormat, cheats.JumpScale));
            Append(!Mathf.Approximately(DebugSession.GameSpeed, DebugSession.NormalSpeed), string.Format(DebugTexts.BadgeSpeedFormat, DebugSession.GameSpeed));
            Append(DebugSession.ShowFps, string.Format(DebugTexts.BadgeFpsFormat, fps));
            return text.ToString();
        }

        private void Append(bool active, string part)
        {
            if (active)
            {
                text.Append(Separator).Append(part);
            }
        }
    }
}
