using System;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Shell
{
    internal sealed class DesktopIcon
    {
        private static readonly Color SelectedTint = new Color(0.55f, 0.55f, 1f, 1f);

        private readonly RectTransform cell;
        private readonly Image picture;
        private readonly PixelLabel caption;
        private readonly Action launch;

        public DesktopIcon(RectTransform cell, Image picture, PixelLabel caption, Action launch)
        {
            this.cell = cell;
            this.picture = picture;
            this.caption = caption;
            this.launch = launch;
        }

        public void Reveal(PixelUi ui)
        {
            cell.gameObject.SetActive(true);
            Vector2Int home = new Vector2Int(Mathf.RoundToInt(cell.anchoredPosition.x), Mathf.RoundToInt(-cell.anchoredPosition.y));
            ui.Tweens.Move(cell, home + new Vector2Int(0, -6), home, new PixelTweenSettings(0.25f, PixelEase.OutBounce).WithSteps(6));
            ui.Sound.Play(UiSound.Hover);
        }

        public void SetSelected(bool value, PixelUi ui)
        {
            picture.color = value ? SelectedTint : Color.white;
            caption.SetColor(value ? ui.Theme.Palette.SelectionText : Color.white);
        }

        public void Launch()
        {
            launch();
        }
    }
}
