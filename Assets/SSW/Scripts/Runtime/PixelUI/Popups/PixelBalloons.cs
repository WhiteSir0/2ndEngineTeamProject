using SSW.Core.Audio;
using UnityEngine;

namespace SSW.PixelUI
{
    public sealed class PixelBalloons
    {
        private readonly PixelScreen screen;
        private readonly PixelKit kit;

        internal PixelBalloons(PixelScreen screen, PixelKit kit)
        {
            this.screen = screen;
            this.kit = kit;
        }

        public PixelBalloon Show(Vector2Int tip, string title, string text, Sprite icon = null)
        {
            kit.Sound.Play(UiSound.Notify);
            return PixelBalloon.Create(screen, kit, tip, title, text, icon);
        }
    }
}
