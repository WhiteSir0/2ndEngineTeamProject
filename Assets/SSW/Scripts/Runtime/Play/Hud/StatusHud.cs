using System;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Play
{
    public sealed class StatusHud : IDisposable
    {
        private const int Width = 164;
        private const int Height = 30;
        private const int Margin = 4;
        private const int BarLeft = 22;
        private const int BarTop = 6;
        private const int BarWidth = 86;
        private const int BarHeight = 9;
        private const float LagDelay = 0.35f;
        private const float LagSpeed = 60f;
        private static readonly Color HealthColor = new Color32(0xE0, 0x30, 0x48, 0xFF);
        private static readonly Color LagColor = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        private static readonly Color HealColor = new Color32(0x7C, 0xFF, 0x6B, 0xFF);
        private static readonly Color ExpColor = new Color32(0x4F, 0xD8, 0xFF, 0xFF);
        private const int ExpTop = 26;
        private const int ExpHeight = 2;
        private const string LevelFormat = "레벨 {0}";

        private readonly PixelUi ui;
        private readonly Health health;
        private readonly RectTransform root;
        private readonly RectTransform fill;
        private readonly RectTransform lag;
        private readonly Image fillImage;
        private readonly PixelLabel value;
        private readonly PixelLabel status;
        private readonly PixelLabel level;
        private readonly RectTransform exp;
        private float shownLag;
        private float lagWait;
        private float healFlash;

        public StatusHud(PixelUi ui, Health health, Sprite heart)
        {
            this.ui = ui;
            this.health = health;
            root = PixelNode.Create("StatusHud", ui.Layer(PixelLayer.Taskbar));
            PixelNode.PlaceTopRight(root, Margin, Margin, Width, Height + 16);
            PixelBuilder builder = ui.Build(root);
            builder.Panel(new RectInt(0, 0, Width, Height), PixelPanel.Window);
            builder.Image(new RectInt(6, 6, 11, 10), heart);
            builder.Panel(new RectInt(BarLeft - 2, BarTop - 2, BarWidth + 4, BarHeight + 4), PixelPanel.Sunken);
            lag = PixelNode.Create("Lag", root);
            PixelNode.AddImage(lag, null, LagColor);
            fill = PixelNode.Create("Fill", root);
            fillImage = PixelNode.AddImage(fill, null, HealthColor);
            value = builder.Label(new RectInt(BarLeft + BarWidth + 4, 2, Width - BarLeft - BarWidth - 8, 16), string.Empty, PixelFontStyle.Bold, PixelTextAlign.Right, PixelTextVertical.Middle);
            builder.Label(new RectInt(6, 16, 90, 10), "바이러스 무결성", PixelFontStyle.Tiny, PixelTextAlign.Left, PixelTextVertical.Middle);
            level = builder.Label(new RectInt(Width - 70, 16, 64, 10), string.Empty, PixelFontStyle.Tiny, PixelTextAlign.Right, PixelTextVertical.Middle);
            builder.Fill(new RectInt(6, ExpTop, Width - 12, ExpHeight), ui.Theme.Palette.Shadow);
            exp = PixelNode.Create("Exp", root);
            PixelNode.AddImage(exp, null, ExpColor);
            PixelNode.Place(exp, 6, ExpTop, 0, ExpHeight);
            status = builder.Label(new RectInt(0, Height + 2, Width, 13), string.Empty, PixelFontStyle.Small, PixelTextAlign.Right, PixelTextVertical.Middle);
            status.SetColor(Color.white);
            shownLag = health.Current;
            health.Damaged += OnDamaged;
            health.Healed += OnHealed;
            health.Changed += OnChanged;
            Refresh();
        }

        public void SetStatus(string text)
        {
            status.SetText(text);
        }

        public void SetLevel(int levels, float expRatio)
        {
            level.SetText(string.Format(LevelFormat, levels));
            PixelNode.Place(exp, 6, ExpTop, Mathf.RoundToInt((Width - 12) * Mathf.Clamp01(expRatio)), ExpHeight);
        }

        public void Tick(float deltaTime)
        {
            if (healFlash > 0f)
            {
                healFlash -= deltaTime;
                fillImage.color = healFlash > 0f && Mathf.FloorToInt(healFlash * 10f) % 2 == 0 ? HealColor : HealthColor;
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
            value.SetText(health.Current.ToString());
            PlaceBars();
        }

        private void PlaceBars()
        {
            int current = Mathf.RoundToInt(BarWidth * health.Ratio);
            int lagged = Mathf.RoundToInt(BarWidth * Mathf.Clamp01(shownLag / health.Max));
            PixelNode.Place(fill, BarLeft, BarTop, current, BarHeight);
            PixelNode.Place(lag, BarLeft, BarTop, Mathf.Max(current, lagged), BarHeight);
        }
    }
}
