using System;
using System.Collections;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Shell
{
    public sealed class ShellDesktop : IDisposable
    {
        private const float IconRevealInterval = 0.09f;
        private const float BalloonDelay = 0.8f;
        private const int BalloonTipX = 20;
        private const int BalloonTipLift = 2;
        private static readonly Vector2Int VirusHome = new Vector2Int(1, 0);

        private readonly PixelUi ui;
        private readonly ShellOptions options;
        private readonly RectTransform desktopRoot;
        private readonly ShellSprites sprites;
        private readonly ShellApps apps;
        private readonly DesktopIcons icons;
        private readonly Taskbar taskbar;
        private readonly ShellKeys keys;
        private PixelBalloon balloon;
        private RunDialog runDialog;

        public ShellDesktop(PixelUi ui, ShellOptions options, MonoBehaviour host)
        {
            this.ui = ui;
            this.options = options;
            sprites = new ShellSprites();
            apps = new ShellApps(ui, sprites, options);

            desktopRoot = PixelNode.Create("Desktop", ui.Layer(PixelLayer.Desktop));
            PixelNode.Stretch(desktopRoot, 0, 0, 0, 0);
            RectTransform wallpaper = PixelNode.Create("Wallpaper", desktopRoot);
            PixelNode.Stretch(wallpaper, 0, 0, 0, 0);
            Image wallpaperImage = PixelNode.AddTiledImage(wallpaper, ui.Theme.Brand.WallpaperTile, Color.white);
            wallpaperImage.raycastTarget = true;
            PixelPointerRelay wallpaperRelay = PixelPointerRelay.Attach(wallpaper.gameObject);
            wallpaperRelay.Down += _ => icons.ClearSelection();
            wallpaperRelay.Clicked += OnWallpaperClicked;

            RectTransform iconLayer = PixelNode.Create("Icons", desktopRoot);
            PixelNode.Stretch(iconLayer, 0, 0, 0, 0);
            taskbar = new Taskbar(ui, options.Settings, OpenStartMenu, options.Shortcut, host);
            icons = new DesktopIcons(ui, sprites, iconLayer, ui.Windows.WorkArea);
            icons.Add(new DesktopItem(PixelIcons.Computer, ShellTexts.MyComputer, apps.OpenMyComputer, ShellTexts.DeleteSystem));
            icons.Add(new DesktopItem(PixelIcons.Folder, ShellTexts.MyDocuments, apps.OpenDocuments, ShellTexts.DeleteSystem));
            icons.Add(new DesktopItem(PixelIcons.RecycleEmpty, ShellTexts.RecycleBin, apps.OpenRecycleBin, ShellTexts.DeleteRecycleBin, true));
            icons.Add(new DesktopItem(PixelIcons.Network, ShellTexts.Network, apps.OpenNetwork, ShellTexts.DeleteSystem));
            icons.Add(new DesktopItem(PixelIcons.Notepad, ShellTexts.Readme, apps.OpenReadme, ShellTexts.DeleteSystem));
            icons.Add(new DesktopItem(PixelIcons.Virus, ShellTexts.Virus, _ => options.VirusLaunched(), ShellTexts.DeleteVirus, false, VirusHome));

            keys = new ShellKeys(ui, icons, OpenStartMenu, options.ShutdownRequested);
            ui.Windows.ActiveWindowChanged += OnActiveWindowChanged;
            ui.Screen.MetricsChanged += OnMetricsChanged;
        }

        public RectInt StartButtonRect => taskbar.StartButtonRect;

        public IEnumerator PlayIntro()
        {
            yield return ui.Transition.FadeInRoutine(0.7f);
            yield return icons.Reveal(IconRevealInterval);
            yield return taskbar.SlideIn().Wait();
            taskbar.StartClock();
            ui.Keys.Push(keys);
            yield return new WaitForSecondsRealtime(BalloonDelay);
            string title = string.IsNullOrEmpty(options.UserName) ? ShellTexts.WelcomeTitle : string.Format(ShellTexts.WelcomeTitleForUserFormat, options.UserName);
            balloon = ui.Balloons.Show(BalloonTip(), title, ShellTexts.WelcomeBody);
            balloon.Clicked += OpenStartMenu;
            balloon.Closed += () => balloon = null;
            ui.Sound.Play(UiSound.Notify);
        }

        public void OpenStartMenu()
        {
            if (ui.Menus.IsOpen)
            {
                ui.Menus.CloseAll();
                return;
            }

            if (ui.Windows.HasModal)
            {
                ui.Sound.Play(UiSound.Deny);
                return;
            }

            if (balloon != null)
            {
                balloon.Close();
            }

            PixelButton startButton = taskbar.StartButton;
            startButton.IsLatched = true;
            PopupMenuOptions menuOptions = new PopupMenuOptions { IconSize = PixelIconSize.Large, BannerWidth = 21, MinWidth = 168 };
            PixelPopupMenu menu = ui.Menus.OpenAbove(options.StartMenuItems(), StartButtonRect, menuOptions, () => startButton.IsLatched = false);
            PixelNode.CreateStretchedImage("BannerBackground", menu.Banner, ui.Theme.Brand.StartMenuBannerBackground, Color.white);
            RectTransform bannerText = PixelNode.Create("BannerText", menu.Banner);
            Vector2Int textSize = PixelNode.NativeSize(ui.Theme.Brand.StartMenuBannerText);
            PixelNode.PlaceBottomLeft(bannerText, 0, 0, textSize.x, textSize.y);
            PixelNode.AddImage(bannerText, ui.Theme.Brand.StartMenuBannerText, Color.white);
        }

        public void OpenRunDialog()
        {
            if (ui.Windows.HasModal)
            {
                ui.Sound.Play(UiSound.Deny);
                return;
            }

            if (runDialog != null)
            {
                runDialog.Attract();
                return;
            }

            runDialog = new RunDialog(ui, options.RunCommand, StartButtonRect, () => runDialog = null);
        }

        public void Dispose()
        {
            runDialog?.Close();
            ui.Keys.Remove(keys);
            ui.Windows.ActiveWindowChanged -= OnActiveWindowChanged;
            ui.Screen.MetricsChanged -= OnMetricsChanged;
            if (balloon != null)
            {
                balloon.Close();
            }

            apps.Dispose();
            icons.Dispose();
            taskbar.Dispose();
            Object.Destroy(desktopRoot.gameObject);
            sprites.Dispose();
        }

        private Vector2Int BalloonTip()
        {
            RectInt start = StartButtonRect;
            return new Vector2Int(start.x + BalloonTipX, start.y + BalloonTipLift);
        }

        private void OnActiveWindowChanged(OsWindow window)
        {
            icons.SetFocused(window == null);
        }

        private void OnMetricsChanged(PixelScreenMetrics metrics)
        {
            taskbar.Relayout();
            icons.Relayout(ui.Windows.WorkArea);
            if (balloon != null)
            {
                balloon.PointAt(BalloonTip());
            }
        }

        private void OnWallpaperClicked(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Right)
            {
                return;
            }

            Vector2Int point = ui.Screen.ScreenToVirtual(eventData.position);
            PopupMenuItem[] newItems =
            {
                PopupMenuItem.Command(ShellTexts.MenuNewFolder, RefuseNewItem, ui.Theme.Icon(PixelIcons.Folder, PixelIconSize.Small)),
                PopupMenuItem.Command(ShellTexts.MenuNewText, RefuseNewItem, ui.Theme.Icon(PixelIcons.Notepad, PixelIconSize.Small))
            };
            PopupMenuItem[] items =
            {
                PopupMenuItem.Command(ShellTexts.MenuArrange, icons.Arrange),
                PopupMenuItem.Command(ShellTexts.MenuRefresh, icons.Refresh),
                PopupMenuItem.Separator(),
                PopupMenuItem.Command(ShellTexts.MenuPaste, null, null, false),
                PopupMenuItem.Separator(),
                PopupMenuItem.Submenu(ShellTexts.MenuNewItem, newItems),
                PopupMenuItem.Separator(),
                PopupMenuItem.Command(ShellTexts.MenuProperties, () => options.SettingsRequested(new RectInt(point.x, point.y, 1, 1)))
            };
            ui.Menus.OpenAt(items, point);
        }

        private void RefuseNewItem()
        {
            ui.MessageBoxes.Show(ShellTexts.NewItemTitle, ShellTexts.NewItemFailed, MessageBoxIcon.Error, MessageBoxButtons.Ok);
        }
    }
}
