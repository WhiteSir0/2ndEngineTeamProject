using System;
using SSW.PixelUI;
using SSW.UserSelect;
using UnityEngine;

namespace SSW.Stage
{
    internal sealed class ShopStall
    {
        private const int TextLeft = 40;

        private readonly WindowManager windows;
        private readonly OsWindow window;
        private PixelButton button;
        private string shownText;
        private bool near;

        public ShopStall(PixelUi ui, ShopOffer offer, Vector2Int position, Action<ShopStall> chosen)
        {
            Offer = offer;
            windows = ui.Windows;
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = offer.Title,
                Icon = ui.Theme.Icon(offer.IconName, PixelIconSize.Small),
                ClientSize = ShopLayout.StallClient,
                Position = position,
                Buttons = TitleBarButtons.None,
                Movable = false,
                OpenSound = null
            };
            window = windows.Open(spec, opened => Build(ui, opened, () => chosen(this)));
            Refresh();
        }

        public ShopOffer Offer { get; }

        public bool Contains(Vector2Int point)
        {
            return window.Bounds.Contains(point);
        }

        public void SetNear(bool value)
        {
            near = value;
            if (near)
            {
                windows.Activate(window);
            }
            else
            {
                windows.DeactivateAll();
            }

            Refresh();
        }

        public void Refresh()
        {
            string reason = Offer.BlockedReason;
            bool ready = near && reason.Length == 0;
            string text = reason.Length > 0 ? reason : near ? Offer.ActionLabel : ShopTexts.ComeCloser;
            if (text != shownText)
            {
                shownText = text;
                button.SetText(text);
            }

            button.interactable = ready;
        }

        public void Close()
        {
            if (!window.IsClosing)
            {
                window.Close();
            }
        }

        private void Build(PixelUi ui, OsWindow opened, Action pressed)
        {
            PixelBuilder builder = ui.Build(opened);
            Vector2Int client = ShopLayout.StallClient;
            builder.Icon(4, 4, Offer.IconName, PixelIconSize.Large);
            builder.Label(new RectInt(TextLeft, 4, client.x - TextLeft - 4, 14), Offer.Name, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(TextLeft, 19, client.x - TextLeft - 4, 13), string.Format(NetworkTexts.CostFormat, Offer.Cost), PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            button = builder.Button(new RectInt(4, client.y - 22, client.x - 8, 18), string.Empty, pressed);
        }
    }
}
