using System;
using System.Collections.Generic;
using SSW.Play;
using SSW.PixelUI;
using SSW.Tutorial;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.Stage
{
    internal sealed class StageArena : IDisposable
    {
        private const int PlayerStartX = 40;
        private const int TierLedgeTop = 40;
        private const int TierLedgeLeft = 78;
        private const int RecycleCapacity = 3;
        private const int HudReserveWidth = 190;
        private const int HudReserveHeight = 112;
        private const float BattleVignette = 0.34f;
        private static readonly Color WindowDim = new Color32(0x05, 0x08, 0x18, 0xA8);
        private static readonly Color[] WallpaperTints =
        {
            new Color(0.5f, 0.5f, 0.5f, 1f),
            new Color(0.43f, 0.4f, 0.5f, 1f),
            new Color(0.4f, 0.5f, 0.41f, 1f),
            new Color(0.5f, 0.37f, 0.37f, 1f)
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
        private readonly InstalledAppsDesktop apps;
        private bool layoutLocked;
        private PixelProgressBar targetBar;
        private PixelLabel targetLabel;
        private PixelLabel recycleLabel;

        public StageArena(PixelUi ui, PlaySprites sprites, StageInfo stage, PlayerStats stats, UpgradeLoadout loadout, int health)
        {
            this.ui = ui;
            this.stage = stage;
            desktop = PixelNode.Create("StageDesktop", ui.Layer(PixelLayer.Desktop));
            PixelNode.Stretch(desktop, 0, 0, 0, 0);
            RectTransform wallpaper = PixelNode.Create("Wallpaper", desktop);
            PixelNode.Stretch(wallpaper, 0, 0, 0, 0);
            PixelNode.AddTiledImage(wallpaper, ui.Theme.Brand.WallpaperTile, WallpaperTints[stage.ComputerIndex % WallpaperTints.Length]).raycastTarget = true;
            ui.Post.SetVignette(BattleVignette);
            RectTransform icons = PixelNode.Create("Programs", desktop);
            PixelNode.Stretch(icons, 0, 0, 0, 0);

            Field = new Playfield(ui, sprites);
            Field.Infection.Enabled = true;
            BaseWindow = OpenWindow(string.Format(StageTexts.BaseWindowFormat, stage.Computer.Name), PixelIcons.FolderOpen, ArenaLayout.BaseClient, ArenaLayout.BasePosition(ui.Screen.VirtualSize), BuildBase, false);
            basePlatform = new WindowPlatform(BaseWindow, WindowPlatform.Floor(ArenaLayout.BaseClient));
            Field.AddPlatform(basePlatform);
            Field.World.RefreshSurfaces();

            input = new PlayerInput(ui.Windows.IsControlUnder);
            Field.Player = new VirusPlayer(Field, input, SpawnPoint, stats);
            Field.Player.Health.Set(health, stats.MaxHealth);
            Augments = new AugmentRuntime(Field);
            Weapons = new WeaponRuntime(Field, loadout);
            Spawner = new EnemySpawner(Field);
            healDrops = new HealDrops(Field);
            Programs = new AugmentDesktop(ui, icons, Augments);
            apps = new InstalledAppsDesktop(ui, icons, loadout, Weapons, Programs);
            Hud = new StatusHud(ui, Field.Player.Health, sprites.HudHeart, Field);
            floorHint = new FloorHint(ui, Field.Player.Body, StageTexts.FloorHint);
            ui.Screen.MetricsChanged += OnMetricsChanged;
        }

        public Playfield Field { get; }
        public OsWindow BaseWindow { get; }
        public AugmentRuntime Augments { get; }
        public WeaponRuntime Weapons { get; }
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
            Weapons.Tick(deltaTime);
            Programs.Tick();
            apps.Tick();
            Hud.Tick(deltaTime);
        }

        public void LockLayout()
        {
            layoutLocked = true;
        }

        public void Expand(int zoomOut)
        {
            Vector2Int before = ui.Screen.VirtualSize;
            ui.Screen.SetZoomOut(zoomOut);
            Vector2Int after = ui.Screen.VirtualSize;
            BaseWindow.MoveTo(ArenaLayout.BasePosition(after));
            Player.Body.Position += (Vector2)(after - before) * 0.5f;
        }

        public void SetControls(bool enabled)
        {
            input.SetEnabled(enabled);
            Player.ControlsEnabled = enabled;
        }

        public void OpenWindows(IReadOnlyList<StageWindowSpec> layout)
        {
            Vector2Int screen = ui.Screen.VirtualSize;
            for (int i = 0; i < layout.Count; i++)
            {
                StageWindowSpec spec = layout[i];
                OpenPart(spec, ArenaLayout.Scaled(spec, screen), spec.ClientSize, i, true);
            }
        }

        public void OpenCapture(IReadOnlyList<StageWindowSpec> layout)
        {
            Vector2Int screen = ui.Screen.VirtualSize;
            for (int i = 0; i < layout.Count; i++)
            {
                StageWindowSpec spec = layout[i];
                OpenPart(spec, ArenaLayout.Scaled(spec, screen), spec.ClientSize, i, false);
            }

            Vector2Int client = ArenaLayout.TargetClient;
            OsWindow window = OpenWindow(StageTexts.CaptureWindowTitle, PixelIcons.Encrypt, client, ArenaLayout.TargetPosition(screen), BuildTarget, false);
            Target = AddPlatform(window, WindowPlatform.Floor(client));
        }

        public void ScatterProps()
        {
            Vector2Int screen = ui.Screen.VirtualSize;
            List<RectInt> blocked = new List<RectInt>(waveWindows.Count + 3)
            {
                BaseWindow.Bounds,
                apps.Area,
                new RectInt(screen.x - HudReserveWidth, 0, HudReserveWidth, HudReserveHeight)
            };
            foreach (OsWindow window in waveWindows)
            {
                blocked.Add(window.Bounds);
            }

            DesktopClutter.Scatter(Field, screen, blocked);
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
            CloseWaveWindows();
            Field.ClearActors();
            Player.Health.Set(Player.Stats.MaxHealth, Player.Stats.MaxHealth);
            Player.Respawn(SpawnPoint);
            Augments.Reset();
            Weapons.Reset();
        }

        public void Dispose()
        {
            ui.Screen.MetricsChanged -= OnMetricsChanged;
            ui.Post.SetVignette(0f);
            CloseWaveWindows();
            floorHint.Destroy();
            healDrops.Dispose();
            Hud.Dispose();
            apps.Dispose();
            Programs.Dispose();
            Weapons.Dispose();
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

            BaseWindow.MoveTo(ArenaLayout.BasePosition(ui.Screen.VirtualSize));
            PlatformBody body = Player.Body;
            body.Detach();
            body.PlaceFeet(SpawnPoint);
            body.Velocity = Vector2.zero;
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
            OsWindow window = ui.Windows.Open(spec, build);
            PixelNode.CreateStretchedImage("NightDim", window.Rect, ui.Theme.Ui.White, WindowDim);
            return window;
        }

        private void OpenPart(StageWindowSpec spec, Vector2Int position, Vector2Int client, int order, bool movable)
        {
            string title = StageLayouts.Title(spec, stage.ComputerIndex, order);
            OsWindow window = OpenWindow(title, StageLayouts.Icon(spec.Kind), client, position, opened => BuildPart(opened, spec.Kind, client), movable);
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
                    Field.Spawn(new WindowLift(Field, shaft, ArenaLayout.LiftInset, client.x - ArenaLayout.LiftInset * 2, ArenaLayout.LiftTop, ArenaLayout.LiftBottom(client), ArenaLayout.LiftSpeedFor(client)));
                    break;
                case StageWindowKind.Spring:
                    Field.Spawn(new WindowSpring(Field, AddPlatform(window, WindowPlatform.Floor(client)), 0, ArenaLayout.SpringLeft));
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
            Vector2Int client = ArenaLayout.BaseClient;
            builder.Panel(new RectInt(0, 0, client.x, client.y), PixelPanel.Sunken);
            builder.Label(new RectInt(6, 3, client.x - 12, 28), StageTexts.BaseWindowBody, PixelFontStyle.Small);
        }

        private void BuildPart(OsWindow window, StageWindowKind kind, Vector2Int client)
        {
            PixelBuilder builder = ui.Build(window);
            switch (kind)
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
                    builder.Fill(new RectInt(ArenaLayout.LiftInset - 3, 4, 1, client.y - 8), ui.Theme.Palette.Shadow);
                    builder.Fill(new RectInt(client.x - ArenaLayout.LiftInset + 2, 4, 1, client.y - 8), ui.Theme.Palette.Shadow);
                    break;
                default:
                    builder.Panel(new RectInt(0, 0, client.x, client.y), PixelPanel.Sunken);
                    break;
            }
        }

        private void BuildTarget(OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            int width = ArenaLayout.TargetClient.x - 8;
            targetLabel = builder.Label(new RectInt(4, 0, width, 14), StageTexts.CaptureWindowBody, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            targetBar = builder.ProgressBar(new RectInt(4, 14, width, 12));
        }
    }
}
