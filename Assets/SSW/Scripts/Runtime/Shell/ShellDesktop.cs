using System;
using System.Collections;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.Shell
{
    public sealed class ShellOptions
    {
        public string UserName;
        public Func<IReadOnlyList<PopupMenuItem>> StartMenuItems;
        public Action VirusLaunched;
    }

    public sealed class ShellDesktop : IDisposable
    {
        private const int TaskbarHeight = 28;
        private const int IconCellWidth = 64;
        private const int IconCellHeight = 52;
        private const int TrayWidth = 112;

        private readonly PixelUi ui;
        private readonly ShellOptions options;
        private readonly MonoBehaviour host;
        private readonly List<DesktopIcon> icons = new List<DesktopIcon>();
        private readonly RectTransform desktopRoot;
        private readonly RectTransform taskbar;
        private readonly PixelButton startButton;
        private readonly PixelLabel clock;
        private readonly Vector2Int screenSize;
        private Coroutine clockRoutine;
        private PixelBalloon balloon;
        private OsWindow notepad;
        private DesktopIcon selected;

        public ShellDesktop(PixelUi ui, ShellOptions options, MonoBehaviour host)
        {
            this.ui = ui;
            this.options = options;
            this.host = host;
            screenSize = ui.Screen.VirtualSize;

            desktopRoot = PixelNode.Create("Desktop", ui.Layer(PixelLayer.Desktop));
            PixelNode.Stretch(desktopRoot, 0, 0, 0, 0);
            RectTransform wallpaper = PixelNode.Create("Wallpaper", desktopRoot);
            PixelNode.Stretch(wallpaper, 0, 0, 0, 0);
            Image wallpaperImage = PixelNode.AddTiledImage(wallpaper, ui.Theme.Brand.WallpaperTile, Color.white);
            wallpaperImage.raycastTarget = true;
            PixelPointerRelay.Attach(wallpaper.gameObject).Clicked += _ => Select(null);

            CreateIcons();

            taskbar = PixelNode.Create("Taskbar", ui.Layer(PixelLayer.Taskbar));
            PixelNode.Place(taskbar, 0, screenSize.y, screenSize.x, TaskbarHeight);
            PixelBuilder bar = ui.Build(taskbar);
            bar.Panel(new RectInt(0, 0, screenSize.x, TaskbarHeight), PixelPanel.Taskbar, true);
            startButton = bar.Button(new RectInt(2, 4, 54, 22), "시작", OpenStartMenu, PixelButtonOptions.Push(ui.Theme, ui.Theme.Brand.StartLogo, PixelFontStyle.Bold));
            bar.Separator(60, 4, 22, true);
            bar.Panel(new RectInt(screenSize.x - TrayWidth - 2, 4, TrayWidth, 22), PixelPanel.ThinSunken);
            bar.Image(new RectInt(screenSize.x - TrayWidth + 3, 7, 16, 16), ui.Theme.Icon(PixelIcons.TrayNetwork, PixelIconSize.Small));
            bar.Image(new RectInt(screenSize.x - TrayWidth + 21, 7, 16, 16), ui.Theme.Icon(PixelIcons.TraySpeaker, PixelIconSize.Small));
            clock = bar.Label(new RectInt(screenSize.x - TrayWidth + 40, 4, TrayWidth - 46, 22), ClockText(DateTime.Now), PixelFontStyle.Regular, PixelTextAlign.Right, PixelTextVertical.Middle);
            ui.Tooltips.Attach(clock.gameObject, DateText(DateTime.Now));
            ui.Windows.SetWorkAreaInsets(0, 0, 0, TaskbarHeight);
        }

        public RectInt StartButtonRect => new RectInt(2, screenSize.y - TaskbarHeight + 4, 54, 22);

        public IEnumerator PlayIntro()
        {
            yield return ui.Transition.FadeInRoutine(0.7f);
            for (int i = 0; i < icons.Count; i++)
            {
                icons[i].Reveal(ui);
                yield return new WaitForSecondsRealtime(0.09f);
            }

            PixelTweenHandle slide = ui.Tweens.Move(taskbar, new Vector2Int(0, screenSize.y), new Vector2Int(0, screenSize.y - TaskbarHeight), new PixelTweenSettings(0.3f, PixelEase.OutCubic).WithSteps(7));
            ui.Sound.Play(UiSound.WindowOpen);
            yield return slide.Wait();
            clockRoutine = host.StartCoroutine(RunClock());
            yield return new WaitForSecondsRealtime(0.8f);
            balloon = ui.Balloons.Show(new Vector2Int(22, screenSize.y - TaskbarHeight + 6), "UIOS 98에 오신 것을 환영합니다", "여기를 눌러 시작하십시오.");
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

            if (balloon != null)
            {
                balloon.Close();
            }

            startButton.IsLatched = true;
            PopupMenuOptions menuOptions = new PopupMenuOptions { IconSize = PixelIconSize.Large, BannerWidth = 21, MinWidth = 168 };
            PixelPopupMenu menu = ui.Menus.OpenAbove(options.StartMenuItems(), StartButtonRect, menuOptions, () => startButton.IsLatched = false);
            PixelNode.CreateStretchedImage("BannerBackground", menu.Banner, ui.Theme.Brand.StartMenuBannerBackground, Color.white);
            RectTransform bannerText = PixelNode.Create("BannerText", menu.Banner);
            Vector2Int textSize = PixelNode.NativeSize(ui.Theme.Brand.StartMenuBannerText);
            PixelNode.PlaceBottomLeft(bannerText, 0, 0, textSize.x, textSize.y);
            PixelNode.AddImage(bannerText, ui.Theme.Brand.StartMenuBannerText, Color.white);
        }

        public void Dispose()
        {
            if (clockRoutine != null)
            {
                host.StopCoroutine(clockRoutine);
            }

            if (balloon != null)
            {
                balloon.Close();
            }

            UnityEngine.Object.Destroy(desktopRoot.gameObject);
            UnityEngine.Object.Destroy(taskbar.gameObject);
        }

        private void CreateIcons()
        {
            AddIcon(PixelIcons.Computer, "내 컴퓨터", () => ShowInfo("내 컴퓨터", "바이러스 (C:)에 접근하려면\n관리자 권한이 필요합니다… 아직은.", MessageBoxIcon.Warning));
            AddIcon(PixelIcons.Folder, "내 문서", () => ShowInfo("내 문서", "과제_최종_진짜최종.txt 파일이\n이미 감염되어 열 수 없습니다.", MessageBoxIcon.Info));
            AddIcon(PixelIcons.RecycleEmpty, "휴지통", () => ShowInfo("휴지통", "휴지통이 비어 있습니다.", MessageBoxIcon.Info));
            AddIcon(PixelIcons.Network, "네트워크 환경", () => ShowInfo("네트워크 환경", "학교 네트워크에 연결하는 중...\n아직 침입할 수 없습니다.", MessageBoxIcon.Error));
            AddIcon(PixelIcons.Notepad, "읽어보세요.txt", OpenReadme);
            AddIcon(PixelIcons.Virus, "바이러스.exe", () => options.VirusLaunched?.Invoke());
        }

        private void AddIcon(string iconName, string label, Action launch)
        {
            int index = icons.Count;
            RectTransform cell = PixelNode.Create(label, desktopRoot);
            PixelNode.Place(cell, 6, 6 + index * IconCellHeight, IconCellWidth, IconCellHeight);
            Image hit = PixelNode.AddImage(cell, null, new Color(0f, 0f, 0f, 0f), true);
            PixelBuilder builder = ui.Build(cell);
            Image picture = builder.Image(new RectInt(16, 2, 32, 32), ui.Theme.Icon(iconName, PixelIconSize.Large));
            PixelLabel caption = builder.Label(new RectInt(0, 35, IconCellWidth, 14), label, PixelFontStyle.Small, PixelTextAlign.Center, PixelTextVertical.Middle);
            caption.SetColor(Color.white);
            DesktopIcon icon = new DesktopIcon(cell, picture, caption, launch);
            PixelPointerRelay relay = PixelPointerRelay.Attach(hit.gameObject);
            relay.Clicked += eventData => OnIconClicked(icon, eventData);
            cell.gameObject.SetActive(false);
            icons.Add(icon);
        }

        private void OnIconClicked(DesktopIcon icon, PointerEventData eventData)
        {
            Select(icon);
            if (eventData.clickCount >= 2)
            {
                ui.Sound.Play(UiSound.Click);
                icon.Launch();
            }
        }

        private void Select(DesktopIcon icon)
        {
            selected?.SetSelected(false, ui);
            selected = icon;
            selected?.SetSelected(true, ui);
        }

        private void OpenReadme()
        {
            if (notepad != null)
            {
                notepad.Activate();
                return;
            }

            OsWindowSpec spec = new OsWindowSpec
            {
                Title = "읽어보세요.txt - 메모장",
                Icon = ui.Theme.Icon(PixelIcons.Notepad, PixelIconSize.Small),
                ClientSize = new Vector2Int(300, 180)
            };
            notepad = ui.Windows.Open(spec, window => ui.Build(window).ScrollText(new RectInt(0, 0, 300, 180), ReadmeText.Body), new RectInt(6, 4 * IconCellHeight + 6, 32, 32));
        }

        private void ShowInfo(string title, string text, MessageBoxIcon icon)
        {
            ui.MessageBoxes.Show(title, text, icon, MessageBoxButtons.Ok, null);
        }

        private IEnumerator RunClock()
        {
            int shownMinute = DateTime.Now.Minute;
            WaitForSecondsRealtime wait = new WaitForSecondsRealtime(1f);
            while (true)
            {
                yield return wait;
                DateTime now = DateTime.Now;
                if (now.Minute != shownMinute)
                {
                    shownMinute = now.Minute;
                    clock.SetText(ClockText(now));
                }
            }
        }

        private static string ClockText(DateTime time)
        {
            int hour = time.Hour % 12 == 0 ? 12 : time.Hour % 12;
            return (time.Hour < 12 ? "오전 " : "오후 ") + hour + ":" + time.Minute.ToString("00");
        }

        private static string DateText(DateTime time)
        {
            string[] days = { "일", "월", "화", "수", "목", "금", "토" };
            return time.Year + "년 " + time.Month + "월 " + time.Day + "일 " + days[(int)time.DayOfWeek] + "요일";
        }
    }
}
