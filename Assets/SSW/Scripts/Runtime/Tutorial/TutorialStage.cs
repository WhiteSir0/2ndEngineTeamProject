using System;
using System.Collections.Generic;
using SSW.Play;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Tutorial
{
    public sealed class TutorialStage : IDisposable
    {
        private static readonly Vector2Int StartClient = new Vector2Int(300, 104);
        private static readonly Vector2Int PictureClient = new Vector2Int(150, 82);
        private static readonly Vector2Int MusicClient = new Vector2Int(130, 34);
        private const int StartLeft = 14;
        private const int StartBottomGap = 34;
        private const int PlayerStartX = 64;
        private const int PictureRightGap = 182;
        private const int PictureTop = 150;
        private const int LedgeTop = 30;
        private static readonly Vector2Int MusicPosition = new Vector2Int(250, 92);

        private readonly PixelUi ui;
        private readonly RectTransform desktop;
        private readonly List<OsWindow> windows = new List<OsWindow>(4);
        private readonly PlayerInput input;
        private readonly Sprite photo;
        private readonly FloorHint floorHint;
        private readonly HealDrops healDrops;
        private readonly OsWindow pictureWindow;
        private readonly OsWindow musicWindow;
        private readonly InstalledAppsDesktop apps;
        private bool layoutLocked;
        private WindowPlatform startPlatform;

        public TutorialStage(PixelUi ui, PlaySprites sprites)
        {
            this.ui = ui;
            photo = sprites.PhotoHallway;
            desktop = PixelNode.Create("TutorialDesktop", ui.Layer(PixelLayer.Desktop));
            PixelNode.Stretch(desktop, 0, 0, 0, 0);
            RectTransform wallpaper = PixelNode.Create("Wallpaper", desktop);
            PixelNode.Stretch(wallpaper, 0, 0, 0, 0);
            Image wallpaperImage = PixelNode.AddTiledImage(wallpaper, ui.Theme.Brand.WallpaperTile, Color.white);
            wallpaperImage.raycastTarget = true;
            Icons = PixelNode.Create("Programs", desktop);
            PixelNode.Stretch(Icons, 0, 0, 0, 0);

            Field = new Playfield(ui, sprites);
            StartWindow = OpenWindow(TutorialTexts.StartWindowTitle, PixelIcons.Notepad, StartClient, StartPosition(), BuildNotes);
            pictureWindow = OpenWindow(TutorialTexts.PictureWindowTitle, PixelIcons.Display, PictureClient, PicturePosition(), BuildPicture);
            musicWindow = OpenWindow(TutorialTexts.MusicWindowTitle, PixelIcons.Sound, MusicClient, MusicPosition, BuildMusic);
            Field.World.RefreshSurfaces();

            input = new PlayerInput(ui.Windows.IsControlUnder);
            Field.Player = new VirusPlayer(Field, input, SpawnPoint);
            UpgradeLoadout loadout = new UpgradeLoadout(Array.Empty<string>());
            Augments = new AugmentRuntime(Field);
            Weapons = new WeaponRuntime(Field, loadout);
            Programs = new AugmentDesktop(ui, Icons, Augments);
            apps = new InstalledAppsDesktop(ui, Icons, loadout, Weapons, Programs);
            healDrops = new HealDrops(Field);
            Hud = new StatusHud(ui, Field.Player.Health, sprites.HudHeart, Field);
            floorHint = new FloorHint(ui, Field.Player.Body, TutorialTexts.FloorHint);
            ui.Screen.MetricsChanged += OnMetricsChanged;
        }

        public Playfield Field { get; }
        public OsWindow StartWindow { get; }
        public RectTransform Icons { get; }
        public AugmentRuntime Augments { get; }
        public WeaponRuntime Weapons { get; }
        public AugmentDesktop Programs { get; }
        public StatusHud Hud { get; }
        public VirusPlayer Player => Field.Player;
        public Vector2 SpawnPoint => startPlatform.LedgePoint(0, 0f) + new Vector2(PlayerStartX, 0f);

        public float TotalDragged()
        {
            float total = 0f;
            foreach (WindowPlatform platform in Field.Platforms)
            {
                total += platform.DraggedDistance;
            }

            return total;
        }

        public void Tick(float deltaTime)
        {
            Field.Tick(deltaTime);
            if (Field.Paused)
            {
                return;
            }

            Augments.Tick(deltaTime);
            Weapons.Tick(deltaTime);
            Programs.Tick();
            apps.Tick();
            Hud.Tick(deltaTime);
        }

        public void LockLayout()
        {
            layoutLocked = true;
        }

        public void SetControls(bool enabled)
        {
            input.SetEnabled(enabled);
            Field.Player.ControlsEnabled = enabled;
        }

        public void Dispose()
        {
            ui.Screen.MetricsChanged -= OnMetricsChanged;
            floorHint.Destroy();
            healDrops.Dispose();
            Hud.Dispose();
            apps.Dispose();
            Programs.Dispose();
            Weapons.Dispose();
            Augments.Dispose();
            Field.Dispose();
            input.Dispose();
            foreach (OsWindow window in windows)
            {
                if (window != null && !window.IsClosing)
                {
                    window.Close();
                }
            }

            Object.Destroy(desktop.gameObject);
        }

        private void OnMetricsChanged(PixelScreenMetrics metrics)
        {
            if (layoutLocked)
            {
                return;
            }

            StartWindow.MoveTo(StartPosition());
            pictureWindow.MoveTo(PicturePosition());
            musicWindow.MoveTo(MusicPosition);
            PlatformBody body = Field.Player.Body;
            body.Detach();
            body.PlaceFeet(SpawnPoint);
            body.Velocity = Vector2.zero;
        }

        private Vector2Int PicturePosition()
        {
            return new Vector2Int(ui.Screen.VirtualSize.x - PictureRightGap, PictureTop);
        }

        private Vector2Int StartPosition()
        {
            Vector2Int frame = OsWindowMetrics.FrameSize(StartClient);
            return new Vector2Int(StartLeft, ui.Screen.VirtualSize.y - frame.y - StartBottomGap);
        }

        private OsWindow OpenWindow(string title, string icon, Vector2Int client, Vector2Int position, Action<OsWindow> build)
        {
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = title,
                Icon = ui.Theme.Icon(icon, PixelIconSize.Small),
                ClientSize = client,
                Position = position,
                Buttons = TitleBarButtons.None,
                OpenSound = null
            };
            OsWindow window = ui.Windows.Open(spec, build);
            windows.Add(window);
            WindowPlatform platform = new WindowPlatform(window, WindowPlatform.Shelf(client, LedgeTop));
            startPlatform ??= platform;
            Field.AddPlatform(platform);
            return window;
        }

        private void BuildNotes(OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            builder.Panel(new RectInt(0, 0, StartClient.x, StartClient.y), PixelPanel.Sunken);
            builder.Label(new RectInt(6, LedgeTop + 6, StartClient.x - 12, StartClient.y - LedgeTop - 8), TutorialTexts.StartWindowBody, PixelFontStyle.Regular);
        }

        private void BuildPicture(OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            builder.Panel(new RectInt(0, 0, PictureClient.x, PictureClient.y), PixelPanel.Sunken);
            builder.Image(new RectInt(2, 2, PictureClient.x - 4, PictureClient.y - 4), photo);
        }

        private void BuildMusic(OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            builder.Label(new RectInt(4, 0, MusicClient.x - 8, 14), TutorialTexts.MusicTrack, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelProgressBar bar = builder.ProgressBar(new RectInt(4, 14, MusicClient.x - 8, 12));
            ui.Tweens.Value(0f, 1f, new PixelTweenSettings(18f).WithLoop(PixelTweenLoop.Restart), bar.SetValue, null, window);
        }
    }
}
