using System;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Shell
{
    internal sealed class RunDialog
    {
        private static readonly Vector2Int Client = new Vector2Int(300, 112);
        private const int Margin = 6;
        private const int TextX = 48;
        private const int FieldTop = 50;
        private const int ButtonTop = 82;
        private const int ButtonWidth = 72;
        private const int BrowseWidth = 88;
        private const int ButtonHeight = 22;
        private const int ButtonGap = 4;
        private const int CharacterLimit = 64;

        private readonly PixelUi ui;
        private readonly Func<string, bool> run;
        private readonly OsWindow window;
        private readonly PixelTextField command;

        public RunDialog(PixelUi ui, Func<string, bool> run, RectInt zoomFrom, Action closed)
        {
            this.ui = ui;
            this.run = run;
            window = ui.Windows.Create(new OsWindowSpec
            {
                Title = RunTexts.Title,
                Icon = ui.Theme.Icon(PixelIcons.Computer, PixelIconSize.Small),
                ClientSize = Client,
                Buttons = TitleBarButtons.Close
            });

            PixelBuilder builder = ui.Build(window);
            builder.Icon(Margin + 2, Margin + 2, PixelIcons.Computer);
            builder.Label(new RectInt(TextX, Margin + 2, Client.x - TextX - Margin, 32), RunTexts.Prompt);
            builder.Label(new RectInt(Margin + 2, FieldTop, TextX - Margin - 2, PixelTextField.PreferredHeight), RunTexts.OpenLabel, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            command = builder.TextField(new RectInt(TextX, FieldTop, Client.x - TextX - Margin, PixelTextField.PreferredHeight), string.Empty, new PixelTextFieldOptions { CharacterLimit = CharacterLimit }, _ => Confirm());
            int browseX = Client.x - Margin - BrowseWidth;
            int cancelX = browseX - ButtonGap - ButtonWidth;
            int okX = cancelX - ButtonGap - ButtonWidth;
            PixelButton ok = builder.Button(new RectInt(okX, ButtonTop, ButtonWidth, ButtonHeight), RunTexts.Ok, Confirm);
            PixelButton cancel = builder.Button(new RectInt(cancelX, ButtonTop, ButtonWidth, ButtonHeight), RunTexts.Cancel, window.Close);
            PixelButton browse = builder.Button(new RectInt(browseX, ButtonTop, BrowseWidth, ButtonHeight), RunTexts.Browse, null);
            browse.interactable = false;
            window.DefaultButton = ok;
            window.CancelButton = cancel;
            builder.Focus(command);
            window.Closed += _ => closed();
            ui.Windows.Show(window, zoomFrom);
        }

        public void Attract()
        {
            window.Activate();
            window.FlashTitle();
        }

        public void Close()
        {
            if (window != null && !window.IsClosing)
            {
                window.Close();
            }
        }

        private void Confirm()
        {
            if (window.IsClosing)
            {
                return;
            }

            string text = command.Text.Trim();
            if (text.Length == 0)
            {
                ui.Sound.Play(UiSound.Deny);
                return;
            }

            window.Close();
            if (!run(text))
            {
                ui.MessageBoxes.Show(text, string.Format(RunTexts.NotFoundFormat, text), MessageBoxIcon.Error, MessageBoxButtons.Ok);
            }
        }
    }
}
