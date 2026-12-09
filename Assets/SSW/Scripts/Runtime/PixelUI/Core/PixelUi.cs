using SSW.Core.Audio;
using UnityEngine;

namespace SSW.PixelUI
{
    public sealed class PixelUi
    {
        private PixelUi(PixelScreen screen, PixelKit kit, PixelKeyboard keys, WindowManager windows, PixelMenus menus,
            MessageBoxes messageBoxes, PixelBalloons balloons, ScreenTransition transition, CrtOverlay crt, PixelPost post)
        {
            Screen = screen;
            Kit = kit;
            Keys = keys;
            Windows = windows;
            Menus = menus;
            MessageBoxes = messageBoxes;
            Balloons = balloons;
            Transition = transition;
            Crt = crt;
            Post = post;
        }

        public PixelScreen Screen { get; }
        public PixelKit Kit { get; }
        public PixelKeyboard Keys { get; }
        public WindowManager Windows { get; }
        public PixelMenus Menus { get; }
        public MessageBoxes MessageBoxes { get; }
        public PixelBalloons Balloons { get; }
        public ScreenTransition Transition { get; }
        public CrtOverlay Crt { get; }
        public PixelPost Post { get; }
        public PixelTheme Theme => Kit.Theme;
        public IUiSoundPlayer Sound => Kit.Sound;
        public PixelTweenRunner Tweens => Kit.Tweens;
        public PixelCursor Cursor => Kit.Cursor;
        public PixelTooltips Tooltips => Kit.Tooltips;

        public static PixelUi Create(PixelScreen screen, PixelTheme theme, IUiSoundPlayer sound)
        {
            GameObject host = screen.gameObject;
            PixelTweenRunner tweens = host.AddComponent<PixelTweenRunner>();
            PixelKeyboard keys = host.AddComponent<PixelKeyboard>();
            PixelCursor cursor = PixelCursor.Create(screen, theme);
            PixelTooltips tooltips = new PixelTooltips(theme, tweens, cursor, screen);
            PixelKit kit = new PixelKit(theme, sound, tweens, cursor, tooltips);
            WindowManager windows = WindowManager.Install(screen, kit, keys);
            PixelMenus menus = new PixelMenus(screen, kit, keys);
            MessageBoxes messageBoxes = new MessageBoxes(windows, kit);
            PixelBalloons balloons = new PixelBalloons(screen, kit);
            ScreenTransition transition = ScreenTransition.Create(screen, theme, tweens);
            CrtOverlay crt = CrtOverlay.Create(screen, theme);
            PixelPost post = PixelPost.Create(screen, theme);
            return new PixelUi(screen, kit, keys, windows, menus, messageBoxes, balloons, transition, crt, post);
        }

        public RectTransform Layer(PixelLayer layer)
        {
            return Screen.GetLayer(layer);
        }

        public PixelBuilder Build(RectTransform parent)
        {
            return new PixelBuilder(Kit, parent);
        }

        public PixelBuilder Build(PixelLayer layer)
        {
            return new PixelBuilder(Kit, Screen.GetLayer(layer));
        }

        public PixelBuilder Build(OsWindow window)
        {
            return new PixelBuilder(Kit, window.Client, window.Focus);
        }
    }
}
