using System;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Play
{
    public sealed class StatusHud : IDisposable
    {
        private const int Width = 176;
        private const int Height = 50;
        private const int Margin = 4;
        public const int ReservedWidth = Width + Margin * 2;
        private const int TitleInset = 3;
        private const int TitleHeight = 14;
        private const int BarLeft = 23;
        private const int BarTop = 22;
        private const int BarWidth = 92;
        private const int BarHeight = 9;
        private const int ExpTop = 35;
        private const int ExpHeight = 10;
        private const int StatusGap = 2;
        private const int StatusHeight = 17;
        private const int ActionGap = 2;
        private const int ActionHeight = 16;
        private const float LagDelay = 0.35f;
        private const float LagSpeed = 60f;
        private const string TitleText = "바이러스.exe";
        private const string LevelFormat = "Lv.{0}";
        private const string HealthFormat = "{0}/{1}";
        private const string ComboFormat = "{0} 콤보";
        private const string DeleteReadyFormat = "우클릭 드래그: DEL {0}/{1}";
        private const string DeleteWaitFormat = "DEL {0:0.0}s";
        private const string DeleteEmptyFormat = "DEL 다 씀 0/{0}";
        private static readonly Color HealthColor = new Color32(0xC0, 0x18, 0x20, 0xFF);
        private static readonly Color LagColor = new Color32(0xFF, 0xFF, 0xE1, 0xFF);
        private static readonly Color HealColor = new Color32(0x00, 0x80, 0x00, 0xFF);
        private static readonly Color ComboHot = new Color32(0xB0, 0x20, 0x00, 0xFF);

        private readonly PixelUi ui;
        private readonly Health health;
        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly RectTransform fill;
        private readonly RectTransform lag;
        private readonly Image fillImage;
        private readonly PixelLabel value;
        private readonly PixelLabel level;
        private readonly PixelProgressBar expBar;
        private readonly RectTransform statusRoot;
        private readonly PixelLabel status;
        private readonly PixelLabel actionLabel;
        private float shownLag;
        private float lagWait;
        private float healFlash;
        private bool shownHealFlash;
        private int shownHealthCurrent = -1;
        private int shownHealthMax = -1;
        private int shownFillWidth = -1;
        private int shownLagWidth = -1;
        private int shownLevels = int.MinValue;
        private string shownStatus = string.Empty;
        private string shownAction = string.Empty;

        public StatusHud(PixelUi ui, Health health, Sprite heart, Playfield field = null)
        {
            this.ui = ui;
            this.health = health;
            this.field = field;
            PixelTheme theme = ui.Theme;
            root = PixelNode.Create("StatusHud", ui.Layer(PixelLayer.Taskbar));
            PixelNode.PlaceTopRight(root, Margin, Margin, Width, Height + StatusGap + StatusHeight + ActionGap + ActionHeight);
            PixelBuilder builder = ui.Build(root);
            builder.Panel(new RectInt(0, 0, Width, Height), PixelPanel.Window);

            Image titleBar = PixelNode.CreateImage("TitleBar", root, new RectInt(TitleInset, TitleInset, Width - TitleInset * 2, TitleHeight), theme.Ui.TitlebarActive, Color.white);
            titleBar.type = Image.Type.Simple;
            PixelLabelStyle titleStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Highlight, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(6, TitleInset, 102, TitleHeight), TitleText, titleStyle, false);
            level = builder.Label(new RectInt(110, TitleInset, Width - 116, TitleHeight), string.Empty, titleStyle.With(PixelTextAlign.Right, PixelTextVertical.Middle), false);

            builder.Image(new RectInt(6, 21, 11, 10), heart);
            builder.Panel(new RectInt(BarLeft - 2, BarTop - 2, BarWidth + 4, BarHeight + 4), PixelPanel.SunkenFace);
            lag = PixelNode.Create("Lag", root);
            PixelNode.AddImage(lag, null, LagColor);
            fill = PixelNode.Create("Fill", root);
            fillImage = PixelNode.AddImage(fill, null, HealthColor);

            builder.Panel(new RectInt(121, 20, 49, 13), PixelPanel.ThinSunken);
            value = builder.Label(new RectInt(123, 20, 45, 13), string.Empty, PixelFontStyle.Small, PixelTextAlign.Right, PixelTextVertical.Middle);

            expBar = builder.ProgressBar(new RectInt(6, ExpTop, Width - 12, ExpHeight));
            expBar.SetValue(0f);

            statusRoot = PixelNode.Create("StatusBar", root);
            PixelNode.Place(statusRoot, 0, Height + StatusGap, Width, StatusHeight);
            PixelBuilder statusBuilder = ui.Build(statusRoot);
            statusBuilder.Panel(new RectInt(0, 0, Width, StatusHeight), PixelPanel.Raised);
            statusBuilder.Panel(new RectInt(2, 2, Width - 4, StatusHeight - 4), PixelPanel.ThinSunken);
            status = statusBuilder.Label(new RectInt(5, 2, Width - 10, StatusHeight - 4), string.Empty, PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Right, PixelTextVertical.Middle), false);
            statusRoot.gameObject.SetActive(false);

            RectTransform actionRoot = PixelNode.Create("ActionBar", root);
            PixelNode.Place(actionRoot, 0, Height + StatusGap + StatusHeight + ActionGap, Width, ActionHeight);
            PixelBuilder actionBuilder = ui.Build(actionRoot);
            actionBuilder.Panel(new RectInt(0, 0, Width, ActionHeight), PixelPanel.Raised);
            actionBuilder.Panel(new RectInt(2, 2, Width - 4, ActionHeight - 4), PixelPanel.Tooltip);
            actionLabel = actionBuilder.Label(new RectInt(5, 2, Width - 10, ActionHeight - 4), string.Empty, PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle), false);
            actionRoot.gameObject.SetActive(field != null);

            shownLag = health.Current;
            health.Damaged += OnDamaged;
            health.Healed += OnHealed;
            health.Changed += OnChanged;
            Refresh();
        }

        public void SetStatus(string text)
        {
            string normalized = text ?? string.Empty;
            if (normalized == shownStatus)
            {
                return;
            }

            shownStatus = normalized;
            bool visible = normalized.Length > 0;
            if (statusRoot.gameObject.activeSelf != visible)
            {
                statusRoot.gameObject.SetActive(visible);
            }

            if (visible)
            {
                status.SetText(normalized);
            }
        }

        public void SetLevel(int levels, float expRatio)
        {
            if (levels != shownLevels)
            {
                shownLevels = levels;
                level.SetText(string.Format(LevelFormat, levels));
            }

            expBar.SetValue(expRatio);
        }

        public void Tick(float deltaTime)
        {
            RefreshActionBar();
            if (healFlash > 0f)
            {
                healFlash -= deltaTime;
                bool flashOn = healFlash > 0f && Mathf.FloorToInt(healFlash * 10f) % 2 == 0;
                if (flashOn != shownHealFlash)
                {
                    shownHealFlash = flashOn;
                    fillImage.color = flashOn ? HealColor : HealthColor;
                }
            }

            if (lagWait > 0f)
            {
                lagWait -= deltaTime;
                return;
            }

            if (shownLag > health.Current)
            {
                shownLag = Mathf.Max(health.Current, shownLag - LagSpeed * deltaTime);
                PlaceBars();
            }
        }

        public void Dispose()
        {
            health.Damaged -= OnDamaged;
            health.Healed -= OnHealed;
            health.Changed -= OnChanged;
            Object.Destroy(root.gameObject);
        }

        private void RefreshActionBar()
        {
            if (field == null)
            {
                return;
            }

            int combo = field.Combo.Count;
            string left = combo >= 2 ? string.Format(ComboFormat, combo) : string.Empty;
            string right = DeleteText(field.Selector);
            string text = left.Length > 0 && right.Length > 0 ? left + "  |  " + right : left + right;
            if (text == shownAction)
            {
                return;
            }

            shownAction = text;
            actionLabel.SetText(text);
            actionLabel.SetColor(combo >= 10 ? ComboHot : ui.Theme.Palette.Text);
        }

        private static string DeleteText(DesktopSelector selector)
        {
            if (!selector.IsUnlocked)
            {
                return string.Empty;
            }

            if (selector.UsesLeft == 0)
            {
                return string.Format(DeleteEmptyFormat, selector.MaxUses);
            }

            float cd = selector.CooldownRemaining;
            return cd > 0f ? string.Format(DeleteWaitFormat, cd) : string.Format(DeleteReadyFormat, selector.UsesLeft, selector.MaxUses);
        }

        private void OnDamaged(int amount)
        {
            lagWait = LagDelay;
            ui.Tweens.Offset(root, new Vector2Int(-3, 0), Vector2Int.zero, new PixelTweenSettings(0.25f, PixelEase.OutBounce).WithSteps(5));
            Refresh();
        }

        private void OnHealed(int amount)
        {
            healFlash = 0.6f;
            shownLag = health.Current;
            Refresh();
        }

        private void OnChanged()
        {
            lagWait = 0f;
            shownLag = health.Current;
            Refresh();
        }

        private void Refresh()
        {
            shownLag = Mathf.Min(shownLag, health.Max);
            if (health.Current != shownHealthCurrent || health.Max != shownHealthMax)
            {
                shownHealthCurrent = health.Current;
                shownHealthMax = health.Max;
                value.SetText(string.Format(HealthFormat, health.Current, health.Max));
            }

            PlaceBars();
        }

        private void PlaceBars()
        {
            int current = Mathf.RoundToInt(BarWidth * health.Ratio);
            int lagged = Mathf.Max(current, Mathf.RoundToInt(BarWidth * Mathf.Clamp01(shownLag / health.Max)));
            if (current != shownFillWidth)
            {
                shownFillWidth = current;
                PixelNode.Place(fill, BarLeft, BarTop, current, BarHeight);
            }

            if (lagged != shownLagWidth)
            {
                shownLagWidth = lagged;
                PixelNode.Place(lag, BarLeft, BarTop, lagged, BarHeight);
            }
        }
    }
}
