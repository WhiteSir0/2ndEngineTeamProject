using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using SSW.Shell;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Play
{
    public sealed class AugmentDesktop : IDisposable
    {
        private const int Left = 2;
        private const int Top = 6;
        private const int Row = 56;
        private const int RowsPerColumn = 4;
        private const int ColumnGap = 2;
        private const int BadgeSize = 11;
        private const float ProgramWindowSeconds = 0.55f;
        private static readonly Color CooldownShade = new Color(0f, 0f, 0f, 0.7f);

        private readonly PixelUi ui;
        private readonly ShellSprites sprites;
        private readonly RectTransform root;
        private readonly AugmentRuntime runtime;
        private readonly List<Slot> slots = new List<Slot>(4);

        public AugmentDesktop(PixelUi ui, RectTransform root, AugmentRuntime runtime)
        {
            this.ui = ui;
            this.root = root;
            this.runtime = runtime;
            sprites = new ShellSprites();
        }

        public event Action<AugmentInfo> Launched;

        public int Count => slots.Count;

        public void Add(AugmentInfo info)
        {
            int index = slots.Count;
            ShellIconView view = new ShellIconView(ui, sprites, root, ui.Theme.Icon(info.IconName, PixelIconSize.Large), info.ExeName, Color.white);
            Vector2Int home = new Vector2Int(Left + index / RowsPerColumn * (ShellIconView.Width + ColumnGap), Top + index % RowsPerColumn * Row);
            view.MoveTo(home);
            RectInt picture = ShellIconView.PictureRect;
            RectTransform shadeRect = PixelNode.Create("Cooldown", view.Root);
            PixelNode.Place(shadeRect, picture.x, picture.y, picture.width, 0);
            PixelNode.AddTiledImage(shadeRect, sprites.Checker, CooldownShade);
            PixelLabel seconds = PixelLabel.Create(view.Root, picture, PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Bold, Color.white, PixelTextAlign.Center, PixelTextVertical.Middle), string.Empty, false);
            seconds.SetEmbossed(true);
            AddHotkeyBadge(view.Root, index);
            Slot slot = new Slot(info, view, shadeRect, seconds);
            slots.Add(slot);
            view.Relay.Down += _ => Select(slot);
            view.Relay.Clicked += eventData => OnClicked(slot, eventData);
            ui.Tweens.Move(view.Root, home + new Vector2Int(0, -10), home, new PixelTweenSettings(0.35f, PixelEase.OutBounce).WithSteps(7));
        }

        public void Launch(int index)
        {
            if (index >= slots.Count)
            {
                return;
            }

            Slot slot = slots[index];
            Select(slot);
            Run(slot);
        }

        public void Tick()
        {
            foreach (Slot slot in slots)
            {
                float remaining = runtime.Cooldowns.Remaining(slot.Info.Kind);
                int height = Mathf.CeilToInt(ShellIconView.PictureRect.height * Mathf.Clamp01(remaining / slot.Info.Cooldown));
                int whole = Mathf.CeilToInt(remaining);
                if (height == slot.ShownHeight && whole == slot.ShownSeconds)
                {
                    continue;
                }

                slot.ShownHeight = height;
                slot.ShownSeconds = whole;
                RectInt picture = ShellIconView.PictureRect;
                PixelNode.Place(slot.Shade, picture.x, picture.y, picture.width, height);
                slot.Seconds.SetText(whole > 0 ? whole.ToString() : string.Empty);
            }
        }

        public void Dispose()
        {
            foreach (Slot slot in slots)
            {
                slot.View.Destroy();
            }

            slots.Clear();
            sprites.Dispose();
        }

        private void Select(Slot selected)
        {
            foreach (Slot slot in slots)
            {
                slot.View.SetSelected(slot == selected, true);
            }
        }

        private void OnClicked(Slot slot, PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && eventData.clickCount >= 2)
            {
                Run(slot);
            }
        }

        private void Run(Slot slot)
        {
            if (!runtime.TryActivate(slot.Info))
            {
                ui.Sound.Play(UiSound.Deny);
                slot.View.Root.SetAsLastSibling();
                ui.Tweens.Offset(slot.View.Root, new Vector2Int(-2, 0), Vector2Int.zero, new PixelTweenSettings(0.18f, PixelEase.OutBounce).WithSteps(4));
                return;
            }

            ShowProgramWindow(slot);
            Launched?.Invoke(slot.Info);
        }

        private void AddHotkeyBadge(RectTransform icon, int index)
        {
            RectInt picture = ShellIconView.PictureRect;
            RectInt badge = new RectInt(picture.x - BadgeSize - 1, picture.y, BadgeSize, BadgeSize);
            PixelPalette palette = ui.Theme.Palette;
            PixelNode.CreateImage("HotkeyEdge", icon, badge, null, palette.Black);
            RectInt face = new RectInt(badge.x + 1, badge.y + 1, badge.width - 2, badge.height - 2);
            PixelNode.CreateImage("HotkeyFace", icon, face, null, palette.Face);
            PixelLabel.Create(icon, face, PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Tiny, palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle), (index + 1).ToString(), false);
        }

        private void ShowProgramWindow(Slot slot)
        {
            Vector2Int position = slot.View.Position;
            RectInt picture = ShellIconView.PictureRect;
            RectInt from = new RectInt(position.x + picture.x, position.y + picture.y, picture.width, picture.height);
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = slot.Info.ExeName,
                Icon = ui.Theme.Icon(slot.Info.IconName, PixelIconSize.Small),
                ClientSize = new Vector2Int(150, 40),
                Position = new Vector2Int(position.x + ShellIconView.Width + 4, position.y),
                Buttons = TitleBarButtons.Close,
                OpenSound = null
            };
            OsWindow window = ui.Windows.Open(spec, opened =>
            {
                PixelBuilder builder = ui.Build(opened);
                builder.Icon(4, 4, slot.Info.IconName);
                builder.Label(new RectInt(40, 2, 108, 14), "실행 중...", PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
                PixelProgressBar bar = builder.ProgressBar(new RectInt(40, 20, 106, 14));
                ui.Tweens.Value(0f, 1f, new PixelTweenSettings(ProgramWindowSeconds * 0.8f).WithSteps(8), bar.SetValue, null, opened);
            }, from);
            ui.Tweens.Delay(ProgramWindowSeconds, () =>
            {
                if (window != null && !window.IsClosing)
                {
                    window.Close();
                }
            }, window);
        }

        private sealed class Slot
        {
            public Slot(AugmentInfo info, ShellIconView view, RectTransform shade, PixelLabel seconds)
            {
                Info = info;
                View = view;
                Shade = shade;
                Seconds = seconds;
            }

            public AugmentInfo Info { get; }
            public ShellIconView View { get; }
            public RectTransform Shade { get; }
            public PixelLabel Seconds { get; }
            public int ShownHeight { get; set; } = -1;
            public int ShownSeconds { get; set; } = -1;
        }
    }
}
