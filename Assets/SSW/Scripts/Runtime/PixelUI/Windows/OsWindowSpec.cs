using System;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.PixelUI
{
    [Flags]
    public enum TitleBarButtons
    {
        None = 0,
        Help = 1,
        Minimize = 2,
        Maximize = 4,
        Close = 8,
        MinimizeMaximizeClose = Minimize | Maximize | Close,
        HelpClose = Help | Close
    }

    [Flags]
    public enum DenyFeedback
    {
        None = 0,
        Flash = 1,
        Shake = 2
    }

    public sealed class OsWindowSpec
    {
        public string Title { get; set; } = string.Empty;
        public Sprite Icon { get; set; }
        public Vector2Int ClientSize { get; set; } = new Vector2Int(240, 120);
        public Vector2Int? Position { get; set; }
        public TitleBarButtons Buttons { get; set; } = TitleBarButtons.Close;
        public bool Modal { get; set; }
        public bool CloseOnRequest { get; set; } = true;
        public bool Movable { get; set; } = true;
        public DenyFeedback DenyFeedback { get; set; } = DenyFeedback.Flash | DenyFeedback.Shake;
        public UiSound? OpenSound { get; set; } = UiSound.WindowOpen;
    }

    public static class OsWindowMetrics
    {
        public const int TitleInset = 3;
        public const int TitleHeight = 18;
        public const int ClientInset = 4;
        public const int ClientTop = TitleInset + TitleHeight + 1;
        public const int TitleButtonWidth = 16;
        public const int TitleButtonHeight = 14;
        public const int TitleButtonTop = 2;
        public const int TitleButtonRight = 2;
        public const int TitleButtonGap = 2;
        public const int TitleIconSize = 16;
        public const int TitleTextGap = 3;

        public static Vector2Int FrameSize(Vector2Int clientSize)
        {
            return new Vector2Int(clientSize.x + ClientInset * 2, clientSize.y + ClientTop + ClientInset);
        }

        public static Vector2Int ClientSize(Vector2Int frameSize)
        {
            return new Vector2Int(frameSize.x - ClientInset * 2, frameSize.y - ClientTop - ClientInset);
        }
    }
}
