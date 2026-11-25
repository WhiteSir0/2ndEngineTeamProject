using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Shell
{
    internal static class NetworkConnectWindow
    {
        private const float StalledProgress = 0.72f;
        private static readonly Vector2Int ClientSize = new Vector2Int(264, 100);

        public static OsWindow Open(PixelUi ui, WindowCascade cascade, RectInt zoomFrom)
        {
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = ShellTexts.NetworkConnectTitle,
                Icon = ui.Theme.Icon(PixelIcons.Network, PixelIconSize.Small),
                ClientSize = ClientSize,
                Position = cascade.Next(ClientSize),
                Buttons = TitleBarButtons.Close
            };
            return ui.Windows.Open(spec, window => Build(ui, window), zoomFrom);
        }

        private static void Build(PixelUi ui, OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            builder.Icon(8, 8, PixelIcons.Network);
            builder.Label(new RectInt(48, 8, ClientSize.x - 56, 16), ShellTexts.NetworkConnecting, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelProgressBar progress = builder.ProgressBar(new RectInt(48, 30, ClientSize.x - 56, PixelProgressBar.PreferredHeight));
            PixelLabel status = builder.Label(new RectInt(48, 50, ClientSize.x - 56, 14), ShellTexts.NetworkChecking, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelButton cancel = builder.Button(new RectInt(ClientSize.x - 80, ClientSize.y - 28, 72, 22), ShellTexts.Cancel, window.Close);
            window.CancelButton = cancel;
            builder.Focus(cancel);

            PixelCursorRequest working = ui.Cursor.Push(PixelCursorShape.Working);
            window.Closed += _ => working.Release();
            window.Opened += _ => Connect(ui, window, progress, status);
        }

        private static void Connect(PixelUi ui, OsWindow window, PixelProgressBar progress, PixelLabel status)
        {
            ui.Sound.Play(UiSound.DiskSeek);
            PixelTweenSettings filling = new PixelTweenSettings(2.4f, PixelEase.OutCubic).WithSteps(9);
            ui.Tweens.Value(0f, StalledProgress, filling, progress.SetValue, () =>
            {
                status.SetText(ShellTexts.NetworkStalled);
                ui.Tweens.Delay(1.1f, () => Fail(ui, window), window);
            }, window);
        }

        private static void Fail(PixelUi ui, OsWindow window)
        {
            ui.MessageBoxes.Show(ShellTexts.Network, ShellTexts.NetworkFailed, MessageBoxIcon.Error, MessageBoxButtons.Ok, _ =>
            {
                if (window != null && !window.IsClosing)
                {
                    window.Close();
                }
            });
        }
    }
}
