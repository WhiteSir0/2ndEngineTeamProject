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
        private const int Top = 22;
        private const int Row = 52;
        private const int RowsPerColumn = 4;
        private const int ColumnGap = 2;
        private const int BadgeSize = 13;
        private const int CooldownTagWidth = 20;
        private const int CooldownTagHeight = 14;
        private const float ProgramWindowSeconds = 0.55f;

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
        public event Action Added;

        public int Count => slots.Count;
        public RectInt Area => AreaOf(slots.Count);

        public static Vector2Int SlotPosition(int index)
        {
            return new Vector2Int(Left + index / RowsPerColumn * (ShellIconView.Width + ColumnGap), Top + index % RowsPerColumn * Row);
        }

        public static RectInt AreaOf(int count)
        {
            return new RectInt(0, 0, Left + (count + RowsPerColumn - 1) / RowsPerColumn * (ShellIconView.Width + ColumnGap), Top + Mathf.Min(count, RowsPerColumn) * Row);
        }

        public void Add(AugmentInfo info)
        {
            int index = slots.Count;
            ShellIconView view = new ShellIconView(ui, sprites, root, ui.Theme.Icon(info.IconName, PixelIconSize.Large), info.ExeName, Color.white);
            Vector2Int home = SlotPosition(index);
            view.MoveTo(home);
            RectInt picture = ShellIconView.PictureRect;
            RectTransform shadeRect = PixelNode.Create("Cooldown", view.Root);
            PixelNode.Place(shadeRect, picture.x, picture.y, picture.width, 0);
            PixelNode.AddTiledImage(shadeRect, ui.Theme.Ui.Dither50, Color.white);
            RectTransform cooldownTag = PixelNode.Create("CooldownTag", view.Root);
            PixelNode.Place(cooldownTag, picture.x + (picture.width - CooldownTagWidth) / 2, picture.y + 4, CooldownTagWidth, CooldownTagHeight);
            PixelBuilder tagBuilder = ui.Build(cooldownTag);
            tagBuilder.Panel(new RectInt(0, 0, CooldownTagWidth, CooldownTagHeight), PixelPanel.Tooltip);
            PixelLabel seconds = tagBuilder.Label(new RectInt(0, 0, CooldownTagWidth, CooldownTagHeight), string.Empty, PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Bold, ui.Theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle), false);
            cooldownTag.gameObject.SetActive(false);
            AddHotkeyBadge(view.Root, index);
            Slot slot = new Slot(info, view, shadeRect, cooldownTag, seconds);
            slots.Add(slot);
            view.Relay.Down += _ => Select(slot);
            view.Relay.Clicked += eventData => OnClicked(slot, eventData);
            ui.Tweens.Move(view.Root, home + new Vector2Int(0, -10), home, new PixelTweenSettings(0.35f, PixelEase.OutBounce).WithSteps(7));
            Added?.Invoke();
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
                bool active = whole > 0;
                if (slot.CooldownTag.gameObject.activeSelf != active)
                {
                    slot.CooldownTag.gameObject.SetActive(active);
                }

                if (active)
                {
                    slot.Seconds.SetText(whole.ToString());
                }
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
            RectInt badge = new RectInt(picture.x - 4, picture.y + picture.height - BadgeSize, BadgeSize, BadgeSize);
            PixelBuilder builder = ui.Build(icon);
            builder.Panel(badge, PixelPanel.Raised);
            builder.Label(badge, (index + 1).ToString(), PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Tiny, ui.Theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle), false);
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
                ClientSize = new Vector2Int(168, 46),
                Position = new Vector2Int(position.x + ShellIconView.Width + 4, position.y),
                Buttons = TitleBarButtons.Close,
                OpenSound = null
            };
            OsWindow window = ui.Windows.Open(spec, opened =>
            {
                PixelBuilder builder = ui.Build(opened);
                builder.Icon(8, 7, slot.Info.IconName);
                builder.Label(new RectInt(46, 6, 114, 15), Mal.running, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
                PixelProgressBar bar = builder.ProgressBar(new RectInt(46, 24, 114, 14));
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
            public Slot(AugmentInfo info, ShellIconView view, RectTransform shade, RectTransform cooldownTag, PixelLabel seconds)
            {
                Info = info;
                View = view;
                Shade = shade;
                CooldownTag = cooldownTag;
                Seconds = seconds;
            }

            public AugmentInfo Info { get; }
            public ShellIconView View { get; }
            public RectTransform Shade { get; }
            public RectTransform CooldownTag { get; }
            public PixelLabel Seconds { get; }
            public int ShownHeight { get; set; } = -1;
            public int ShownSeconds { get; set; } = -1;
        }
    }
}
