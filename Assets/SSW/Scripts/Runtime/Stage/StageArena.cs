using System;
using System.Collections.Generic;
using SSW.Play;
using SSW.PixelUI;
using SSW.Tutorial;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Stage
{
    internal sealed class StageArena : IDisposable
    {
        private static readonly Vector2Int BaseClient = new Vector2Int(340, 92);
        private static readonly Vector2Int WaveClient = new Vector2Int(130, 34);
        private static readonly Vector2[] WaveSlots = { new Vector2(0.53f, 0.47f), new Vector2(0.71f, 0.34f), new Vector2(0.34f, 0.23f) };
        private static readonly (string Title, string Icon, string Body)[] WavePrograms =
        {
            (StageTexts.ScanWindowTitle, PixelIcons.Settings, StageTexts.ScanWindowBody),
            (StageTexts.MonitorWindowTitle, PixelIcons.Network, StageTexts.MonitorWindowBody),
            (StageTexts.TaskWindowTitle, PixelIcons.Computer, StageTexts.TaskWindowBody)
        };
        private const int BaseLeft = 12;
        private const int BaseBottomGap = 10;
        private const int PlayerStartX = 40;
        private const float ProgressSeconds = 6f;
        private static readonly Vector2Int TargetClient = new Vector2Int(118, 34);
        private const int TargetRightGap = 26;
        private const int TargetTop = 34;
        private static readonly Color[] WallpaperTints =
        {
            Color.white,
            new Color(0.86f, 0.8f, 1f, 1f),
            new Color(0.8f, 1f, 0.82f, 1f),
            new Color(1f, 0.74f, 0.74f, 1f)
        };

        private readonly PixelUi ui;
        private readonly RectTransform desktop;
        private readonly PlayerInput input;
        private readonly FloorHint floorHint;
        private readonly List<WindowPlatform> waveWindows = new List<WindowPlatform>(3);
        private bool layoutLocked;
        private PixelProgressBar targetBar;
        private PixelLabel targetLabel;

        public StageArena(PixelUi ui, PlaySprites sprites, StageInfo stage, PlayerStats stats, int health)
        {
            this.ui = ui;
            desktop = PixelNode.Create("StageDesktop", ui.Layer(PixelLayer.Desktop));
            PixelNode.Stretch(desktop, 0, 0, 0, 0);
            RectTransform wallpaper = PixelNode.Create("Wallpaper", desktop);
            PixelNode.Stretch(wallpaper, 0, 0, 0, 0);
            Image wallpaperImage = PixelNode.AddTiledImage(wallpaper, ui.Theme.Brand.WallpaperTile, WallpaperTints[stage.ComputerIndex % WallpaperTints.Length]);
            wallpaperImage.raycastTarget = true;
            RectTransform icons = PixelNode.Create("Programs", desktop);
            PixelNode.Stretch(icons, 0, 0, 0, 0);

            Field = new Playfield(ui, sprites);
            BaseWindow = OpenWindow(string.Format(StageTexts.BaseWindowFormat, stage.Computer.Name), PixelIcons.FolderOpen, BaseClient, BasePosition(), BuildBase, false);
            Field.AddPlatform(new WindowPlatform(BaseWindow));
            Field.World.RefreshSurfaces();

            input = new PlayerInput();
            Field.Player = new VirusPlayer(Field, input, SpawnPoint, stats);
            Field.Player.Health.Set(health, stats.MaxHealth);
            Augments = new AugmentRuntime(Field);
            Spawner = new EnemySpawner(Field);
            Programs = new AugmentDesktop(ui, icons, Augments);
            Hud = new StatusHud(ui, Field.Player.Health, sprites.HudHeart);
            floorHint = new FloorHint(ui, Field.Player.Body, StageTexts.FloorHint);
            ui.Screen.MetricsChanged += OnMetricsChanged;
        }

        public Playfield Field { get; }
        public OsWindow BaseWindow { get; }
        public AugmentRuntime Augments { get; }
        public AugmentDesktop Programs { get; }
        public EnemySpawner Spawner { get; }
        public WindowPlatform Target { get; private set; }
        public StatusHud Hud { get; }
        public VirusPlayer Player => Field.Player;
        public Vector2 SpawnPoint => new Vector2(BaseWindow.Bounds.x + PlayerStartX, BaseWindow.Bounds.y);

        public void Install(AugmentInfo info)
        {
            Augments.Install(info);
            Programs.Add(info);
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

        public void LockLayout()
        {
            layoutLocked = true;
        }

        public void SetControls(bool enabled)
        {
            input.SetEnabled(enabled);
            Player.ControlsEnabled = enabled;
        }

        public void OpenWaveWindows(int count, int waveIndex)
        {
            Vector2Int size = ui.Screen.VirtualSize;
            for (int i = 0; i < count && i < WaveSlots.Length; i++)
            {
                (string title, string icon, string body) = WavePrograms[(waveIndex + i) % WavePrograms.Length];
                Vector2Int position = new Vector2Int(Mathf.RoundToInt(WaveSlots[i].x * size.x), Mathf.RoundToInt(WaveSlots[i].y * size.y));
                OsWindow window = OpenWindow(title, icon, WaveClient, position, opened => BuildProgram(opened, body), true);
                WindowPlatform platform = new WindowPlatform(window);
                waveWindows.Add(platform);
                Field.AddPlatform(platform);
            }
        }

        public void OpenHelperWindows(int count)
        {
            Vector2Int size = ui.Screen.VirtualSize;
            for (int i = 0; i < count && i < WaveSlots.Length; i++)
            {
                Vector2Int position = new Vector2Int(Mathf.RoundToInt(WaveSlots[i].x * size.x), Mathf.RoundToInt(WaveSlots[i].y * size.y));
                OsWindow window = OpenWindow(StageTexts.HelperWindowTitle, PixelIcons.Folder, WaveClient, position, BuildHelper, true);
                WindowPlatform platform = new WindowPlatform(window);
                waveWindows.Add(platform);
                Field.AddPlatform(platform);
            }
        }

        public void OpenTarget()
        {
            Vector2Int frame = OsWindowMetrics.FrameSize(TargetClient);
            Vector2Int position = new Vector2Int(ui.Screen.VirtualSize.x - frame.x - TargetRightGap, TargetTop);
            OsWindow window = OpenWindow(StageTexts.CaptureWindowTitle, PixelIcons.Encrypt, TargetClient, position, BuildTarget, false);
            Target = new WindowPlatform(window);
            waveWindows.Add(Target);
            Field.AddPlatform(Target);
        }

        public void ShowCapture(float ratio)
        {
            targetBar.SetValue(ratio);
            targetLabel.SetText(ratio >= 1f ? StageTexts.CaptureDoneBody : StageTexts.CaptureWindowBody);
        }

        public void CloseWaveWindows()
        {
            Target = null;
            foreach (WindowPlatform platform in waveWindows)
            {
                Field.RemovePlatform(platform);
                if (platform.Window != null && !platform.Window.IsClosing)
                {
                    platform.Window.Close();
                }
            }

            waveWindows.Clear();
            Field.World.RefreshSurfaces();
        }

        public void ResetForRetry()
        {
            Field.ClearActors();
            CloseWaveWindows();
            Player.Health.Set(Player.Stats.MaxHealth, Player.Stats.MaxHealth);
            Player.Respawn(SpawnPoint);
            Augments.Reset();
        }

        public void Dispose()
        {
            ui.Screen.MetricsChanged -= OnMetricsChanged;
            CloseWaveWindows();
            floorHint.Destroy();
            Hud.Dispose();
            Programs.Dispose();
            Augments.Dispose();
            Field.Dispose();
            input.Dispose();
            if (BaseWindow != null && !BaseWindow.IsClosing)
            {
                BaseWindow.Close();
            }

            Object.Destroy(desktop.gameObject);
        }

        private void OnMetricsChanged(PixelScreenMetrics metrics)
        {
            if (layoutLocked)
            {
                return;
            }

            BaseWindow.MoveTo(BasePosition());
            PlatformBody body = Player.Body;
            body.Detach();
            body.PlaceFeet(SpawnPoint);
            body.Velocity = Vector2.zero;
        }

        private Vector2Int BasePosition()
        {
            Vector2Int frame = OsWindowMetrics.FrameSize(BaseClient);
            return new Vector2Int(BaseLeft, ui.Screen.VirtualSize.y - frame.y - BaseBottomGap);
        }

        private OsWindow OpenWindow(string title, string icon, Vector2Int client, Vector2Int position, Action<OsWindow> build, bool movable)
        {
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = title,
                Icon = ui.Theme.Icon(icon, PixelIconSize.Small),
                ClientSize = client,
                Position = position,
                Buttons = TitleBarButtons.None,
                Movable = movable,
                OpenSound = null
            };
            return ui.Windows.Open(spec, build);
        }

        private void BuildBase(OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            builder.Panel(new RectInt(0, 0, BaseClient.x, BaseClient.y), PixelPanel.Sunken);
            builder.Label(new RectInt(6, 4, BaseClient.x - 12, BaseClient.y - 8), StageTexts.BaseWindowBody, PixelFontStyle.Regular);
        }

        private void BuildHelper(OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            builder.Panel(new RectInt(0, 0, WaveClient.x, WaveClient.y), PixelPanel.Sunken);
            builder.Label(new RectInt(4, 2, WaveClient.x - 8, 16), StageTexts.HelperWindowBody, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
        }

        private void BuildTarget(OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            targetLabel = builder.Label(new RectInt(4, 0, TargetClient.x - 8, 16), StageTexts.CaptureWindowBody, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            targetBar = builder.ProgressBar(new RectInt(4, 17, TargetClient.x - 8, 14));
        }

        private void BuildProgram(OsWindow window, string body)
        {
            PixelBuilder builder = ui.Build(window);
            builder.Label(new RectInt(4, 0, WaveClient.x - 8, 16), body, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelProgressBar bar = builder.ProgressBar(new RectInt(4, 17, WaveClient.x - 8, 14));
            ui.Tweens.Value(0f, 1f, new PixelTweenSettings(ProgressSeconds).WithLoop(PixelTweenLoop.Restart), bar.SetValue, null, window);
        }
    }
}
