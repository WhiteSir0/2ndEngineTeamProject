using System;
using System.Collections;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.Title.Boot
{
    internal enum LogonChoice
    {
        Pending,
        Confirmed,
        Cancelled
    }

    internal sealed class LogonScreen : IDisposable
    {
        public const string DefaultUserName = "VIRUS";

        private const string Message = "UIOS에 로그온하려면 암호를 입력하십시오.";
        private const string TakeoverMessage = "바이러스가 대신 로그온합니다.";
        private const string UserLabel = "사용자 이름(&U):";
        private const string PasswordLabel = "암호(&P):";
        private const string DefaultPassword = "98";
        private const int TextX = 52;
        private const int UserRow = 40;
        private const int PasswordRow = 66;
        private const int FieldWidth = 160;
        private const int ButtonWidth = 75;
        private const int ButtonHeight = 23;
        private const int Margin = 10;
        private const int UserLimit = 20;

        private readonly PixelUi ui;
        private readonly SynthUiSoundPlayer sound;
        private readonly BootTiming timing;
        private readonly RectTransform backdrop;
        private OsWindow window;
        private PixelLabel message;
        private PixelTextField user;
        private PixelTextField password;
        private PixelButton ok;
        private PixelBalloon hint;
        private PixelCursorRequest busy;

        public LogonScreen(PixelUi ui, SynthUiSoundPlayer sound, BootTiming timing)
        {
            this.ui = ui;
            this.sound = sound;
            this.timing = timing;
            backdrop = PixelNode.Create("LogonDesktop", ui.Layer(PixelLayer.Background));
            PixelNode.Stretch(backdrop, 0, 0, 0, 0);
            PixelNode.AddTiledImage(backdrop, ui.Theme.Brand.WallpaperTile, Color.white);
        }

        public LogonChoice Choice { get; private set; }

        public IEnumerator Play()
        {
            busy = ui.Cursor.Push(PixelCursorShape.Busy);
            yield return ui.Transition.FadeInRoutine(timing.Of(0.35f));
            yield return timing.Wait(0.55f);
            busy.Release();
            OpenWindow();
            while (Choice == LogonChoice.Pending)
            {
                yield return null;
            }

            if (Choice == LogonChoice.Cancelled)
            {
                yield return TypeDefaultCredentials();
            }
        }

        public string ResolveUserName()
        {
            string typed = user.Text.Trim();
            return typed.Length > 0 ? typed : DefaultUserName;
        }

        public IEnumerator LogOn()
        {
            CloseHint();
            CloseWindow();
            busy = ui.Cursor.Push(PixelCursorShape.Busy);
            yield return BootWait.Seconds(Mathf.Max(0.3f, timing.Of(0.8f)));
            sound.Play(UiSound.Logon);
            yield return ui.Transition.FadeOutRoutine(Mathf.Max(0.4f, timing.Of(1.2f)), Color.black);
            busy.Release();
        }

        public void Dispose()
        {
            busy.Release();
            CloseHint();
            CloseWindow();
            if (backdrop != null)
            {
                Object.Destroy(backdrop.gameObject);
            }
        }

        private void OpenWindow()
        {
            PixelFonts fonts = ui.Theme.Fonts;
            int messageWidth = PixelText.MeasureWidth(fonts.Regular, PixelFonts.RegularSize, Message);
            int labelWidth = Mathf.Max(Measure(UserLabel), Measure(PasswordLabel));
            int fieldX = TextX + labelWidth + 6;
            int buttonX = Mathf.Max(TextX + messageWidth, fieldX + FieldWidth) + 14;
            Vector2Int clientSize = new Vector2Int(buttonX + ButtonWidth + Margin, PasswordRow + PixelTextField.PreferredHeight + 12);

            window = ui.Windows.Create(new OsWindowSpec
            {
                Title = "UIOS에 로그온",
                Icon = ui.Theme.Icon(PixelIcons.Keys, PixelIconSize.Small),
                ClientSize = clientSize,
                Buttons = TitleBarButtons.HelpClose,
                CloseOnRequest = false
            });

            PixelBuilder b = ui.Build(window);
            b.Icon(Margin, Margin, PixelIcons.Keys);
            message = b.Label(new RectInt(TextX, 12, messageWidth + 40, 16), Message);
            b.Label(new RectInt(TextX, UserRow, labelWidth, PixelTextField.PreferredHeight), UserLabel, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            user = b.TextField(new RectInt(fieldX, UserRow, FieldWidth, PixelTextField.PreferredHeight), InitialUserName(), new PixelTextFieldOptions { CharacterLimit = UserLimit });
            b.Label(new RectInt(TextX, PasswordRow, labelWidth, PixelTextField.PreferredHeight), PasswordLabel, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            password = b.TextField(new RectInt(fieldX, PasswordRow, FieldWidth, PixelTextField.PreferredHeight), string.Empty, new PixelTextFieldOptions { Password = true, CharacterLimit = 16 });
            ok = b.Button(new RectInt(buttonX, Margin, ButtonWidth, ButtonHeight), "확인", Confirm);
            PixelButton cancel = b.Button(new RectInt(buttonX, Margin + ButtonHeight + 6, ButtonWidth, ButtonHeight), "취소", Cancel);
            window.DefaultButton = ok;
            window.CancelButton = cancel;
            window.CloseRequested += HandleCloseRequested;
            window.HelpRequested += ShowHint;
            b.Focus(password);
            ui.Windows.Show(window, PixelRectMath.CenterPoint(window.Bounds));
        }

        private IEnumerator TypeDefaultCredentials()
        {
            CloseHint();
            user.Input.readOnly = true;
            password.Input.readOnly = true;
            message.SetText(TakeoverMessage);
            ui.Sound.Play(UiSound.Deny);
            window.Shake();
            yield return BootWait.Seconds(0.45f);
            user.Text = string.Empty;
            password.Text = string.Empty;
            yield return BootWait.Seconds(0.15f);
            for (int i = 1; i <= DefaultUserName.Length; i++)
            {
                user.Text = DefaultUserName.Substring(0, i);
                ui.Sound.Play(UiSound.KeyPress);
                yield return BootWait.Seconds(0.09f);
            }

            for (int i = 1; i <= DefaultPassword.Length; i++)
            {
                password.Text = DefaultPassword.Substring(0, i);
                ui.Sound.Play(UiSound.KeyPress);
                yield return BootWait.Seconds(0.09f);
            }

            yield return BootWait.Seconds(0.2f);
            ok.IsLatched = true;
            ui.Sound.Play(UiSound.Click);
            yield return BootWait.Seconds(0.12f);
            ok.IsLatched = false;
            yield return BootWait.Seconds(0.05f);
        }

        private void Confirm()
        {
            if (Choice == LogonChoice.Pending)
            {
                Choice = LogonChoice.Confirmed;
            }
        }

        private void Cancel()
        {
            if (Choice == LogonChoice.Pending)
            {
                Choice = LogonChoice.Cancelled;
            }
        }

        private void HandleCloseRequested(OsWindow source)
        {
            Cancel();
        }

        private void ShowHint(OsWindow source)
        {
            CloseHint();
            Vector2Int tip = window.Bounds.position + new Vector2Int(OsWindowMetrics.ClientInset + TextX + 60, OsWindowMetrics.ClientTop + PasswordRow + 4);
            hint = ui.Balloons.Show(tip, "암호", "암호를 몰라도 괜찮습니다.\n비워 둔 채로 [확인]을 누르십시오.");
            hint.Closed += ForgetHint;
        }

        private void ForgetHint()
        {
            hint = null;
        }

        private void CloseHint()
        {
            if (hint != null)
            {
                hint.Closed -= ForgetHint;
                hint.Close();
                hint = null;
            }
        }

        private void CloseWindow()
        {
            if (window == null || window.IsClosing)
            {
                return;
            }

            window.CloseRequested -= HandleCloseRequested;
            window.HelpRequested -= ShowHint;
            window.Close();
            window = null;
        }

        private int Measure(string label)
        {
            return PixelText.MeasureWidth(ui.Theme.Fonts.Regular, PixelFonts.RegularSize, Mnemonic.Parse(label).Plain);
        }

        private static string InitialUserName()
        {
            string name = Environment.UserName;
            if (string.IsNullOrWhiteSpace(name))
            {
                return DefaultUserName;
            }

            return name.Length > UserLimit ? name.Substring(0, UserLimit) : name;
        }
    }
}
