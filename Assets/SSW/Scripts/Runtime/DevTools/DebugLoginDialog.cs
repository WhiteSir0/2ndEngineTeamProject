using System;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.DevTools
{
    internal sealed class DebugLoginDialog
    {
        private static readonly Vector2Int Client = new Vector2Int(286, 104);
        private const int TextX = 48;
        private const int FieldX = 106;
        private const int FieldTop = 46;
        private const int ButtonWidth = 72;
        private const int ButtonHeight = 22;
        private const int ButtonTop = 76;
        private const int Margin = 6;
        private const int CharacterLimit = 24;

        private readonly PixelUi ui;
        private readonly Action unlocked;
        private readonly OsWindow window;
        private readonly PixelLabel prompt;
        private readonly PixelTextField password;

        public DebugLoginDialog(PixelUi ui, Action unlocked, Action closed)
        {
            this.ui = ui;
            this.unlocked = unlocked;
            window = ui.Windows.Create(new OsWindowSpec
            {
                Title = DebugTexts.LoginTitle,
                Icon = ui.Theme.Icon(PixelIcons.Keys, PixelIconSize.Small),
                ClientSize = Client,
                Buttons = TitleBarButtons.Close,
                Modal = true
            });

            PixelBuilder builder = ui.Build(window);
            builder.Icon(Margin + 2, Margin + 2, PixelIcons.Keys);
            prompt = builder.Label(new RectInt(TextX, Margin, Client.x - TextX - Margin, 32), DebugTexts.LoginPrompt);
            builder.Label(new RectInt(TextX, FieldTop, FieldX - TextX, PixelTextField.PreferredHeight), DebugTexts.PasswordLabel, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            password = builder.TextField(new RectInt(FieldX, FieldTop, Client.x - FieldX - Margin, PixelTextField.PreferredHeight), string.Empty, new PixelTextFieldOptions { Password = true, CharacterLimit = CharacterLimit }, _ => Confirm());
            PixelButton ok = builder.Button(new RectInt(Client.x - Margin - ButtonWidth * 2 - 4, ButtonTop, ButtonWidth, ButtonHeight), DebugTexts.Ok, Confirm);
            PixelButton cancel = builder.Button(new RectInt(Client.x - Margin - ButtonWidth, ButtonTop, ButtonWidth, ButtonHeight), DebugTexts.Cancel, window.Close);
            window.DefaultButton = ok;
            window.CancelButton = cancel;
            builder.Focus(password);
            window.Closed += _ => closed();
            ui.Windows.Show(window);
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

            if (DebugSession.TryUnlock(password.Text))
            {
                window.Close();
                unlocked();
                return;
            }

            password.Text = string.Empty;
            prompt.SetText(DebugTexts.LoginWrong);
            ui.Sound.Play(UiSound.Error);
            window.Shake();
        }
    }
}
