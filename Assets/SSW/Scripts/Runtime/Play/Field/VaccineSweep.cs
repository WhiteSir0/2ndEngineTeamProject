using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class VaccineSweep : IWaveHazard
    {
        private const float WarnSeconds = 1.6f;
        private const float Speed = 125f;
        private const int BeamWidth = 6;
        private const int TrailWidth = 22;
        private const int TrailInnerWidth = 10;
        private const int TrailOuterWidth = TrailWidth - TrailInnerWidth;
        private const int TrailInnerDither = 6;
        private const int TrailOuterDither = 3;
        private const int Damage = 14;
        private const int ShelterCost = 2;
        private const int ScrubCost = 2;
        private const float SlowScale = 0.6f;
        private const float SlowSeconds = 1.5f;
        private const int PopupWidth = 236;
        private const int PopupHeight = 64;
        private const int PopupTop = 62;
        private const float WarnFlashHz = 4f;
        private const string TitleText = "백신 실시간 검사";
        private const string WarnText = "감염 창에 숨거나 대시로 통과!";
        private const string HiddenText = "숨음!";
        private const string CaughtText = "걸림!";
        private static readonly Color ScanCore = new Color32(0x00, 0x88, 0x44, 0xFF);
        private static readonly Color ScanShadow = new Color32(0x00, 0x48, 0x24, 0xFF);
        private static readonly Color ScanTrailColor = new Color32(0x00, 0x68, 0x34, 0xFF);
        private static readonly Color WarnCore = new Color32(0xE0, 0xB0, 0x00, 0xFF);
        private static readonly Color WarnShadow = new Color32(0x80, 0x60, 0x00, 0xFF);
        private static readonly Color HiddenNumber = new Color32(0xFF, 0xFF, 0xE1, 0xFF);
        private static readonly Color CaughtNumber = new Color32(0xE0, 0x20, 0x20, 0xFF);

        private readonly Playfield field;
        private readonly PixelTheme theme;
        private readonly RectTransform root;
        private readonly RectTransform beam;
        private readonly Image beamCore;
        private readonly Image beamShadow;
        private readonly RectTransform trail;
        private readonly Image titleBar;
        private readonly PixelLabel titleLabel;
        private readonly PixelProgressBar progress;
        private readonly int direction;
        private float x;
        private float time;
        private bool resolved;
        private int shownState = -1;
        private int shownBeamX = int.MinValue;
        private int shownTop = int.MinValue;
        private int shownHeight = int.MinValue;

        public VaccineSweep(Playfield field)
        {
            this.field = field;
            theme = field.Ui.Theme;
            Rect area = field.World.Area;
            direction = field.Player.Body.Center.x > area.center.x ? 1 : -1;
            x = direction > 0 ? area.xMin : area.xMax;
            root = PixelNode.Create("VaccineSweep", field.ActorRoot);
            PixelNode.Stretch(root, 0, 0, 0, 0);

            trail = PixelNode.Create("Trail", root);
            int outerX = direction > 0 ? 0 : TrailInnerWidth;
            int innerX = direction > 0 ? TrailOuterWidth : 0;
            CreateDitherStrip("Outer", trail, outerX, TrailOuterWidth, theme.Ui.DitherFade[TrailOuterDither], ScanTrailColor);
            CreateDitherStrip("Inner", trail, innerX, TrailInnerWidth, theme.Ui.DitherFade[TrailInnerDither], ScanTrailColor);

            beam = PixelNode.Create("Beam", root);
            CreateBeamColumn("BorderLeft", beam, 0, 1, theme.Palette.Black);
            CreateBeamColumn("Highlight", beam, 1, 1, theme.Palette.Highlight);
            beamCore = CreateBeamColumn("Core", beam, 2, 2, WarnCore);
            beamShadow = CreateBeamColumn("Shadow", beam, 4, 1, WarnShadow);
            CreateBeamColumn("BorderRight", beam, 5, 1, theme.Palette.Black);

            RectTransform popup = PixelNode.Create("Banner", root);
            PixelNode.Place(popup, Mathf.RoundToInt(area.center.x - PopupWidth * 0.5f), Mathf.RoundToInt(area.yMin) + PopupTop, PopupWidth, PopupHeight);
            PixelNode.AddImage(popup, theme.Ui.WindowFrame, Color.white);

            int titleInset = OsWindowMetrics.TitleInset;
            int titleHeight = OsWindowMetrics.TitleHeight;
            titleBar = PixelNode.CreateImage("TitleBar", popup, new RectInt(titleInset, titleInset, PopupWidth - titleInset * 2, titleHeight), theme.Ui.TitlebarActive, Color.white);
            titleBar.type = Image.Type.Simple;

            int iconX = titleInset + 2;
            int iconY = titleInset + (titleHeight - OsWindowMetrics.TitleIconSize) / 2;
            PixelNode.CreateImage("TitleIcon", popup, new RectInt(iconX, iconY, OsWindowMetrics.TitleIconSize, OsWindowMetrics.TitleIconSize), theme.Icon(PixelIcons.Lock, PixelIconSize.Small), Color.white);
            int closeX = PopupWidth - titleInset - OsWindowMetrics.TitleButtonRight - OsWindowMetrics.TitleButtonWidth;
            int closeY = titleInset + OsWindowMetrics.TitleButtonTop;
            PixelNode.CreateImage("Close", popup, new RectInt(closeX, closeY, OsWindowMetrics.TitleButtonWidth, OsWindowMetrics.TitleButtonHeight), theme.Ui.TitleClose, Color.white);

            int titleTextX = iconX + OsWindowMetrics.TitleIconSize + OsWindowMetrics.TitleTextGap;
            PixelLabelStyle titleStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Highlight, PixelTextAlign.Left, PixelTextVertical.Middle);
            titleLabel = PixelLabel.Create(popup, new RectInt(titleTextX, titleInset, closeX - titleTextX - 2, titleHeight), titleStyle, TitleText, false);

            PixelNode.CreateImage("WarningIcon", popup, new RectInt(8, 25, 32, 32), theme.Ui.MessageWarning, Color.white);
            PixelLabelStyle bodyStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelLabel.Create(popup, new RectInt(46, 25, PopupWidth - 54, 13), bodyStyle, WarnText, false);
            progress = field.Ui.Build(popup).ProgressBar(new RectInt(46, 42, PopupWidth - 54, 14));

            field.Infection.ResetScrub();
            field.Play(UiSound.Alarm);
            Refresh();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            time += deltaTime;
            if (time >= WarnSeconds)
            {
                Sweep(deltaTime);
            }

            Refresh();
        }

        public void Dispose()
        {
            Object.Destroy(root.gameObject);
        }

        private void Sweep(float deltaTime)
        {
            if (time - deltaTime < WarnSeconds)
            {
                field.Play(UiSound.Shockwave);
            }

            float from = x;
            x += direction * Speed * deltaTime;
            field.Infection.Scrub(from, x, ScrubCost);
            Rect area = field.World.Area;
            if (x < area.xMin - TrailWidth || x > area.xMax + TrailWidth)
            {
                IsFinished = true;
                return;
            }

            VirusPlayer player = field.Player;
            Rect box = player.Hurtbox;
            Rect beamRect = new Rect(x - BeamWidth * 0.5f, area.yMin, BeamWidth, area.height);
            if (player.TryGraze(beamRect))
            {
                resolved = true;
                return;
            }

            if (resolved || box.xMax < x - BeamWidth * 0.5f || box.xMin > x + BeamWidth * 0.5f)
            {
                return;
            }

            if (field.Infection.TryShelter(player.Body, ShelterCost))
            {
                resolved = true;
                field.Numbers.Show(new Vector2(box.center.x, box.yMin - 6f), HiddenText, HiddenNumber);
                return;
            }

            if (player.IsInvulnerable)
            {
                return;
            }

            resolved = true;
            field.Numbers.Show(new Vector2(box.center.x, box.yMin - 10f), CaughtText, CaughtNumber);
            player.TakeDamage(Damage, new Vector2(x, box.center.y));
            player.Slow(SlowScale, SlowSeconds);
        }

        private void Refresh()
        {
            Rect area = field.World.Area;
            int top = Mathf.RoundToInt(area.yMin);
            int height = Mathf.RoundToInt(area.height);
            bool sweeping = time >= WarnSeconds;
            bool warnFlash = !sweeping && Mathf.FloorToInt(time * WarnFlashHz) % 2 == 0;
            int state = sweeping ? 2 : warnFlash ? 1 : 0;
            if (state != shownState)
            {
                bool activeTitle = sweeping || warnFlash;
                titleBar.sprite = activeTitle ? theme.Ui.TitlebarActive : theme.Ui.TitlebarInactive;
                titleLabel.SetColor(activeTitle ? (Color)theme.Palette.Highlight : theme.Palette.InactiveTitleText);
                beam.gameObject.SetActive(activeTitle);
                trail.gameObject.SetActive(sweeping);
                if (sweeping != (shownState == 2))
                {
                    beamCore.color = sweeping ? ScanCore : WarnCore;
                    beamShadow.color = sweeping ? ScanShadow : WarnShadow;
                }

                shownState = state;
            }

            float ratio = sweeping ? (direction > 0 ? (x - area.xMin) / area.width : (area.xMax - x) / area.width) : time / WarnSeconds;
            progress.SetValue(ratio);

            int edge = direction > 0 ? Mathf.RoundToInt(area.xMin) : Mathf.RoundToInt(area.xMax) - BeamWidth;
            int beamX = sweeping ? Mathf.RoundToInt(x - BeamWidth * 0.5f) : edge;
            if (beamX == shownBeamX && top == shownTop && height == shownHeight)
            {
                return;
            }

            shownBeamX = beamX;
            shownTop = top;
            shownHeight = height;
            PixelNode.Place(beam, beamX, top, BeamWidth, height);
            int trailX = direction > 0 ? beamX - TrailWidth : beamX + BeamWidth;
            PixelNode.Place(trail, trailX, top, TrailWidth, height);
        }

        private static Image CreateBeamColumn(string name, Transform parent, int left, int width, Color color)
        {
            RectTransform column = CreateVerticalStrip(name, parent, left, width);
            return PixelNode.AddImage(column, null, color);
        }

        private static void CreateDitherStrip(string name, Transform parent, int left, int width, Sprite pattern, Color color)
        {
            RectTransform strip = CreateVerticalStrip(name, parent, left, width);
            PixelNode.AddTiledImage(strip, pattern, Color.white);
            Mask mask = strip.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;
            PixelNode.CreateStretchedImage("Fill", strip, null, color);
        }

        private static RectTransform CreateVerticalStrip(string name, Transform parent, int left, int width)
        {
            RectTransform strip = PixelNode.Create(name, parent);
            strip.anchorMin = new Vector2(0f, 0f);
            strip.anchorMax = new Vector2(0f, 1f);
            strip.pivot = new Vector2(0f, 1f);
            strip.offsetMin = new Vector2(left, 0f);
            strip.offsetMax = new Vector2(left + width, 0f);
            return strip;
        }
    }
}
