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
        private const int StartBottomGap = 12;
        private const int PlayerStartX = 64;

        private readonly PixelUi ui;
        private readonly RectTransform desktop;
        private readonly List<OsWindow> windows = new List<OsWindow>(4);
        private readonly PlayerInput input;
        private readonly Sprite photo;
        private readonly FloorHint floorHint;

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
            OpenWindow(TutorialTexts.PictureWindowTitle, PixelIcons.Display, PictureClient, new Vector2Int(ui.Screen.VirtualSize.x - 182, 150), BuildPicture);
            OpenWindow(TutorialTexts.MusicWindowTitle, PixelIcons.Sound, MusicClient, new Vector2Int(250, 92), BuildMusic);
            Field.World.RefreshSurfaces();

            input = new PlayerInput();
            Field.Player = new VirusPlayer(Field, input, SpawnPoint);
            Augments = new AugmentRuntime(Field);
            Programs = new AugmentDesktop(ui, Icons, Augments);
            Hud = new StatusHud(ui, Field.Player.Health, sprites.HudHeart);
            floorHint = new FloorHint(ui, Field.Player.Body, TutorialTexts.FloorHint);
        }

        public Playfield Field { get; }
        public OsWindow StartWindow { get; }
        public RectTransform Icons { get; }
        public AugmentRuntime Augments { get; }
        public AugmentDesktop Programs { get; }
        public StatusHud Hud { get; }
        public VirusPlayer Player => Field.Player;
        public Vector2 SpawnPoint => new Vector2(StartWindow.Bounds.x + PlayerStartX, StartWindow.Bounds.y);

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
            Programs.Tick();
            Hud.Tick(deltaTime);
            floorHint.Tick(deltaTime);
        }

        public void SetControls(bool enabled)
        {
            input.SetEnabled(enabled);
            Field.Player.ControlsEnabled = enabled;
        }

        public void Dispose()
        {
            floorHint.Destroy();
            Hud.Dispose();
            Programs.Dispose();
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
            Field.AddPlatform(new WindowPlatform(window));
            return window;
        }

        private void BuildNotes(OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            builder.Panel(new RectInt(0, 0, StartClient.x, StartClient.y), PixelPanel.Sunken);
            builder.Label(new RectInt(6, 4, StartClient.x - 12, StartClient.y - 8), TutorialTexts.StartWindowBody, PixelFontStyle.Regular);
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
            builder.Label(new RectInt(4, 0, MusicClient.x - 8, 16), TutorialTexts.MusicTrack, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelProgressBar bar = builder.ProgressBar(new RectInt(4, 17, MusicClient.x - 8, 14));
            ui.Tweens.Value(0f, 1f, new PixelTweenSettings(18f).WithLoop(PixelTweenLoop.Restart), bar.SetValue, null, window);
        }
    }
}
