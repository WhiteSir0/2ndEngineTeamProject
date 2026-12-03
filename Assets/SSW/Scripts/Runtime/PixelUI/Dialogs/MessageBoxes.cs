using System;
using SSW.Core.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public enum MessageBoxIcon
    {
        None,
        Error,
        Warning,
        Info,
        Question
    }

    public enum MessageBoxButtons
    {
        Ok,
        OkCancel,
        YesNo,
        YesNoCancel
    }

    public enum MessageBoxResult
    {
        Ok,
        Cancel,
        Yes,
        No
    }

    public sealed class MessageBoxes
    {
        public const string OkText = "확인";
        public const string CancelText = "취소";
        public const string YesText = "예(&Y)";
        public const string NoText = "아니요(&N)";

        private const int Margin = 12;
        private const int IconSize = 32;
        private const int IconGap = 12;
        private const int ButtonWidth = 72;
        private const int ButtonHeight = 22;
        private const int ButtonGap = 6;
        private const int ButtonTopGap = 14;
        private const int BottomMargin = 10;
        private const int MinClientWidth = 180;
        private const int BounceHeight = 6;
        private const float BounceRise = 0.1f;
        private const float BounceFall = 0.45f;

        private readonly WindowManager windows;
        private readonly PixelKit kit;

        internal MessageBoxes(WindowManager windows, PixelKit kit)
        {
            this.windows = windows;
            this.kit = kit;
        }

        public OsWindow Show(string title, string text, MessageBoxIcon icon, MessageBoxButtons buttons, Action<MessageBoxResult> onResult = null, int defaultButton = 0, RectInt? zoomFrom = null)
        {
            MessageBoxResult[] results = ResultsFor(buttons);
            Sprite iconSprite = IconSprite(icon);
            PixelLabelStyle style = kit.Text();
            int textWidth = PixelText.MeasureWidth(style.Font, style.PixelSize, text);
            int textHeight = PixelText.CountLines(text) * PixelText.Metrics(style.Font, style.PixelSize).LineHeight;
            int iconSpace = iconSprite != null ? IconSize + IconGap : 0;
            int bodyHeight = Mathf.Max(iconSprite != null ? IconSize : 0, textHeight);
            int rowWidth = results.Length * ButtonWidth + (results.Length - 1) * ButtonGap;
            int clientWidth = Mathf.Max(MinClientWidth, Mathf.Max(iconSpace + textWidth, rowWidth) + Margin * 2);
            int buttonTop = Margin + bodyHeight + ButtonTopGap;
            int clientHeight = buttonTop + ButtonHeight + BottomMargin;
            bool hasCancel = Array.IndexOf(results, MessageBoxResult.Cancel) >= 0;
            bool closable = hasCancel || buttons == MessageBoxButtons.Ok;

            OsWindowSpec spec = new OsWindowSpec
            {
                Title = title,
                ClientSize = new Vector2Int(clientWidth, clientHeight),
                Buttons = closable ? TitleBarButtons.Close : TitleBarButtons.None,
                Modal = true,
                CloseOnRequest = false,
                OpenSound = SoundFor(icon)
            };

            OsWindow window = windows.Create(spec);
            PixelBuilder builder = new PixelBuilder(kit, window.Client, window.Focus);
            Image iconImage = null;
            if (iconSprite != null)
            {
                iconImage = builder.Image(new RectInt(Margin, Margin, IconSize, IconSize), iconSprite);
            }

            int textTop = Margin + (iconSprite != null ? Mathf.Max(0, (IconSize - textHeight) / 2) : 0);
            PixelLabel.Create(window.Client, new RectInt(Margin + iconSpace, textTop, textWidth, textHeight), style, text, false);

            bool completed = false;
            void Complete(MessageBoxResult result)
            {
                if (completed)
                {
                    return;
                }

                completed = true;
                window.Close();
                onResult?.Invoke(result);
            }

            int x = (clientWidth - rowWidth) / 2;
            PixelButton[] created = new PixelButton[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                MessageBoxResult result = results[i];
                created[i] = builder.Button(new RectInt(x, buttonTop, ButtonWidth, ButtonHeight), LabelFor(result), () => Complete(result));
                x += ButtonWidth + ButtonGap;
            }

            PixelButton preferred = created[Mathf.Clamp(defaultButton, 0, created.Length - 1)];
            window.DefaultButton = preferred;
            window.Focus.InitialFocus = preferred;
            if (hasCancel)
            {
                window.CancelButton = created[Array.IndexOf(results, MessageBoxResult.Cancel)];
            }

            window.CloseRequested += _ => Complete(hasCancel ? MessageBoxResult.Cancel : MessageBoxResult.Ok);
            if (iconImage != null)
            {
                window.Opened += _ => Bounce(iconImage.rectTransform);
            }

            windows.Show(window, zoomFrom ?? PixelRectMath.CenterPoint(window.Bounds));
            return window;
        }

        private void Bounce(RectTransform icon)
        {
            Vector2Int origin = new Vector2Int(Margin, Margin);
            kit.Tweens.Pixels(0, BounceHeight, new PixelTweenSettings(BounceRise, PixelEase.OutQuad), lift => PixelNode.Move(icon, origin - new Vector2Int(0, lift)), () =>
                kit.Tweens.Pixels(BounceHeight, 0, new PixelTweenSettings(BounceFall, PixelEase.OutBounce), lift => PixelNode.Move(icon, origin - new Vector2Int(0, lift)), null, icon), icon);
        }

        private Sprite IconSprite(MessageBoxIcon icon)
        {
            PixelUiSprites sprites = kit.Sprites;
            switch (icon)
            {
                case MessageBoxIcon.Error:
                    return sprites.MessageError;
                case MessageBoxIcon.Warning:
                    return sprites.MessageWarning;
                case MessageBoxIcon.Info:
                    return sprites.MessageInfo;
                case MessageBoxIcon.Question:
                    return sprites.MessageQuestion;
                default:
                    return null;
            }
        }

        private static UiSound SoundFor(MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Error:
                    return UiSound.Error;
                case MessageBoxIcon.Warning:
                    return UiSound.Warning;
                default:
                    return UiSound.Notify;
            }
        }

        private static MessageBoxResult[] ResultsFor(MessageBoxButtons buttons)
        {
            switch (buttons)
            {
                case MessageBoxButtons.OkCancel:
                    return new[] { MessageBoxResult.Ok, MessageBoxResult.Cancel };
                case MessageBoxButtons.YesNo:
                    return new[] { MessageBoxResult.Yes, MessageBoxResult.No };
                case MessageBoxButtons.YesNoCancel:
                    return new[] { MessageBoxResult.Yes, MessageBoxResult.No, MessageBoxResult.Cancel };
                default:
                    return new[] { MessageBoxResult.Ok };
            }
        }

        private static string LabelFor(MessageBoxResult result)
        {
            switch (result)
            {
                case MessageBoxResult.Cancel:
                    return CancelText;
                case MessageBoxResult.Yes:
                    return YesText;
                case MessageBoxResult.No:
                    return NoText;
                default:
                    return OkText;
            }
        }
    }
}
