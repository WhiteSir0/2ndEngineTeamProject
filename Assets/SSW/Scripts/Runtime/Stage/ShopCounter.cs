using System;
using SSW.PixelUI;
using SSW.UserSelect;
using UnityEngine;

namespace SSW.Stage
{
    internal sealed class ShopCounter
    {
        private const int Pad = 4;
        private const int ButtonWidth = 94;
        private const int ButtonHeight = 22;

        private readonly OsWindow window;
        private PixelLabel headline;
        private PixelLabel detail;
        private PixelLabel wallet;

        public ShopCounter(PixelUi ui, string title, Vector2Int position, Action mapChosen, Action nextChosen)
        {
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = title,
                Icon = ui.Theme.Icon(PixelIcons.Shop, PixelIconSize.Small),
                ClientSize = ShopLayout.CounterClient,
                Position = position,
                Buttons = TitleBarButtons.None,
                Movable = false,
                OpenSound = null
            };
            window = ui.Windows.Open(spec, opened => Build(ui, opened, mapChosen, nextChosen));
            ShowHint();
        }

        public void ShowHint()
        {
            headline.SetText(ShopTexts.CounterHint);
            detail.SetText(ShopTexts.CounterHotkeys);
        }

        public void ShowOffer(ShopOffer offer)
        {
            string[] lines = offer.Summary.Split('\n');
            headline.SetText(lines[0]);
            detail.SetText(lines.Length > 1 ? lines[1] : string.Empty);
        }

        public void ShowWallet(int levels, int health, int maxHealth)
        {
            wallet.SetText(string.Format(NetworkTexts.WalletFormat, levels, health, maxHealth));
        }

        public void Close()
        {
            if (!window.IsClosing)
            {
                window.Close();
            }
        }

        private void Build(PixelUi ui, OsWindow opened, Action mapChosen, Action nextChosen)
        {
            PixelBuilder builder = ui.Build(opened);
            Vector2Int client = ShopLayout.CounterClient;
            int width = client.x - Pad * 2;
            headline = builder.Label(new RectInt(Pad, 2, width, 12), string.Empty, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            detail = builder.Label(new RectInt(Pad, 13, width, 12), string.Empty, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            wallet = builder.Label(new RectInt(Pad, 27, width, 14), string.Empty, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            int top = client.y - ButtonHeight - Pad;
            builder.Button(new RectInt(Pad, top, ButtonWidth, ButtonHeight), StageTexts.MapButton, mapChosen);
            builder.Button(new RectInt(client.x - Pad - ButtonWidth, top, ButtonWidth, ButtonHeight), StageTexts.NextButton, nextChosen);
        }
    }
}
