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
        private static readonly Vector2Int BaseClient = new Vector2Int(300, 64);
        private static readonly Vector2Int TargetClient = new Vector2Int(118, 40);
        private const int BaseLeft = 12;
        private const int BaseBottomGap = 8;
        private const int PlayerStartX = 40;
        private const int TargetRightGap = 20;
        private const int TargetTop = 40;
        private const int TierLedgeTop = 40;
        private const int TierLedgeLeft = 78;
        private const int LiftInset = 22;
        private const int LiftTop = 18;
        private const float LiftSpeed = 34f;
        private const int SpringLeft = 54;
        private const int RecycleCapacity = 3;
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
        private readonly HealDrops healDrops;
        private readonly List<WindowPlatform> wavePlatforms = new List<WindowPlatform>(4);
        private readonly List<OsWindow> waveWindows = new List<OsWindow>(4);
        private readonly StageInfo stage;
        private readonly WindowPlatform basePlatform;
        private bool layoutLocked;
        private PixelProgressBar targetBar;
        private PixelLabel targetLabel;
        private PixelLabel recycleLabel;

        public StageArena(PixelUi ui, PlaySprites sprites, StageInfo stage, PlayerStats stats, int health)
        {
            this.ui = ui;
            this.stage = stage;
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
            basePlatform = new WindowPlatform(BaseWindow, WindowPlatform.Floor(BaseClient));
            Field.AddPlatform(basePlatform);
            Field.World.RefreshSurfaces();

            input = new PlayerInput();
            Field.Player = new VirusPlayer(Field, input, SpawnPoint, stats);
            Field.Player.Health.Set(health, stats.MaxHealth);
            Augments = new AugmentRuntime(Field);
            Spawner = new EnemySpawner(Field);
            healDrops = new HealDrops(Field);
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
        public Vector2 SpawnPoint => basePlatform.LedgePoint(0, 0f) + new Vector2(PlayerStartX, 0f);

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

        public void OpenWindows(IReadOnlyList<StageWindowSpec> layout)
        {
            Vector2Int size = ui.Screen.VirtualSize;
            for (int i = 0; i < layout.Count; i++)
            {
                StageWindowSpec spec = layout[i];
                Vector2Int position = new Vector2Int(spec.Position.x * size.x / StageLayouts.ReferenceWidth, spec.Position.y * size.y / StageLayouts.ReferenceHeight);
                OpenPart(spec, position, StageLayouts.Title(spec, stage.ComputerIndex, i));
            }
        }

        public void OpenTarget()
        {
            Vector2Int frame = OsWindowMetrics.FrameSize(TargetClient);
            Vector2Int position = new Vector2Int(ui.Screen.VirtualSize.x - frame.x - TargetRightGap, TargetTop);
            OsWindow window = OpenWindow(StageTexts.CaptureWindowTitle, PixelIcons.Encrypt, TargetClient, position, BuildTarget, false);
            Target = AddPlatform(window, WindowPlatform.Floor(TargetClient));
        }

        public void ShowCapture(float ratio)
        {
            targetBar.SetValue(ratio);
            targetLabel.SetText(ratio >= 1f ? StageTexts.CaptureDoneBody : StageTexts.CaptureWindowBody);
        }

        public void CloseWaveWindows()
        {
            Target = null;
            foreach (WindowPlatform platform in wavePlatforms)
            {
                Field.RemovePlatform(platform);
            }

            foreach (OsWindow window in waveWindows)
            {
                if (window != null && !window.IsClosing)
                {
                    window.Close();
                }
            }

            wavePlatforms.Clear();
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
            healDrops.Dispose();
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

        private void OpenPart(StageWindowSpec spec, Vector2Int position, string title)
        {
            Vector2Int client = spec.ClientSize;
            OsWindow window = OpenWindow(title, StageLayouts.Icon(spec.Kind), client, position, opened => BuildPart(opened, spec), true);
            switch (spec.Kind)
            {
                case StageWindowKind.Tiers:
                    AddPlatform(window, new[]
                    {
                        new RectInt(0, client.y - WindowPlatform.LedgeThickness, client.x, WindowPlatform.LedgeThickness),
                        new RectInt(TierLedgeLeft, TierLedgeTop, client.x - TierLedgeLeft, WindowPlatform.LedgeThickness)
                    });
                    break;
                case StageWindowKind.Lift:
                    WindowPlatform shaft = new WindowPlatform(window, Array.Empty<RectInt>());
                    waveWindows.Add(window);
                    Field.Spawn(new WindowLift(Field, shaft, LiftInset, client.x - LiftInset * 2, LiftTop, client.y - WindowPlatform.LedgeThickness - 4, LiftSpeed));
                    break;
                case StageWindowKind.Spring:
                    Field.Spawn(new WindowSpring(Field, AddPlatform(window, WindowPlatform.Floor(client)), 0, SpringLeft));
                    break;
                case StageWindowKind.Scanner:
                    Field.Spawn(new WindowScanner(Field, AddPlatform(window, WindowPlatform.Floor(client))));
                    break;
                case StageWindowKind.Recycle:
                    waveWindows.Add(window);
                    Field.Spawn(new WindowRecycler(Field, new WindowPlatform(window, Array.Empty<RectInt>()), recycleLabel, RecycleCapacity));
                    break;
                default:
                    AddPlatform(window, WindowPlatform.Floor(client));
                    break;
            }
        }

        private WindowPlatform AddPlatform(OsWindow window, IReadOnlyList<RectInt> ledges)
        {
            WindowPlatform platform = new WindowPlatform(window, ledges);
            waveWindows.Add(window);
            wavePlatforms.Add(platform);
            Field.AddPlatform(platform);
            return platform;
        }

        private void BuildBase(OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            builder.Panel(new RectInt(0, 0, BaseClient.x, BaseClient.y), PixelPanel.Sunken);
            builder.Label(new RectInt(6, 3, BaseClient.x - 12, 28), StageTexts.BaseWindowBody, PixelFontStyle.Small);
        }

        private void BuildPart(OsWindow window, StageWindowSpec spec)
        {
            PixelBuilder builder = ui.Build(window);
            Vector2Int client = spec.ClientSize;
            switch (spec.Kind)
            {
                case StageWindowKind.Recycle:
                    builder.Icon(4, 4, PixelIcons.RecycleFull);
                    recycleLabel = builder.Label(new RectInt(40, 4, client.x - 44, 32), string.Empty, PixelFontStyle.Small);
                    break;
                case StageWindowKind.Scanner:
                    builder.Fill(new RectInt(0, 0, client.x, client.y), ui.Theme.Palette.NightNavy);
                    builder.Label(new RectInt(4, 2, client.x - 8, 12), StageTexts.ScannerBody, PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Small, ui.Theme.Palette.TerminalGreen, PixelTextAlign.Left, PixelTextVertical.Middle), false);
                    break;
                case StageWindowKind.Lift:
                    builder.Panel(new RectInt(0, 0, client.x, client.y), PixelPanel.Sunken);
                    builder.Fill(new RectInt(LiftInset - 3, 4, 1, client.y - 8), ui.Theme.Palette.Shadow);
                    builder.Fill(new RectInt(client.x - LiftInset + 2, 4, 1, client.y - 8), ui.Theme.Palette.Shadow);
                    break;
                default:
                    builder.Panel(new RectInt(0, 0, client.x, client.y), PixelPanel.Sunken);
                    break;
            }
        }

        private void BuildTarget(OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            targetLabel = builder.Label(new RectInt(4, 0, TargetClient.x - 8, 14), StageTexts.CaptureWindowBody, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            targetBar = builder.ProgressBar(new RectInt(4, 14, TargetClient.x - 8, 12));
        }
    }
}
