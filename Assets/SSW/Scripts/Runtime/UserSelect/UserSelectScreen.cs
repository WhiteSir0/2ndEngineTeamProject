using System;
using System.Collections;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.Core.Settings;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

namespace SSW.UserSelect
{
    internal sealed class UserSelectScreen : IDisposable
    {
        private const float FadeSeconds = 0.4f;
        private const float TypeDelay = 0.3f;
        private const float TypeSeconds = 0.5f;
        private const float TileDelay = 0.85f;
        private const float TileInterval = 0.1f;
        private const float TileRiseSeconds = 0.26f;
        private const float OutlinePause = 0.08f;
        private const int TileRise = 18;
        private const int TileRiseSteps = 6;
        private const float LockedHintSeconds = 2.4f;
        private const int LockedHintGap = 3;
        private const int TooltipPadding = 3;
        private static readonly Color32 FooterColor = new Color32(0x5F, 0xA8, 0xA8, 0xFF);

        private readonly PixelUi ui;
        private readonly ComputerProgress progress;
        private readonly UserSelectSprites sprites;
        private readonly UserSelectBackdrop backdrop;
        private readonly RectTransform root;
        private readonly TitleCaption caption;
        private readonly AccountTile[] tiles;
        private readonly SelectionOutline outline;
        private readonly PixelButton startButton;
        private readonly PixelLabel footer;
        private readonly PowerMenu power;
        private readonly UserSelectKeys keys;
        private IntroSkip skip;
        private UserSelectLayout layout;
        private PixelTweenHandle hintTimer;
        private bool hintShown;
        private bool interactive;
        private int selected = -1;

        public UserSelectScreen(PixelUi ui, SettingsService settings, ComputerProgress progress, IReadOnlyList<Sprite> avatars, IReadOnlyList<Sprite> lockedAvatars)
        {
            this.ui = ui;
            this.progress = progress;
            PixelPalette palette = ui.Theme.Palette;
            sprites = new UserSelectSprites(palette.HotPink, palette.Magenta);
            backdrop = new UserSelectBackdrop(ui, sprites);
            root = PixelNode.Create("UserSelect", ui.Layer(PixelLayer.Desktop));
            PixelNode.Stretch(root, 0, 0, 0, 0);
            caption = new TitleCaption(ui, root);

            tiles = new AccountTile[progress.Count];
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i] = CreateTile(i, avatars, lockedAvatars);
            }

            outline = new SelectionOutline(ui, root, sprites);
            PixelBuilder builder = ui.Build(root);
            Sprite virus = ui.Theme.Icon(PixelIcons.Virus, PixelIconSize.Small);
            startButton = builder.Button(new RectInt(0, 0, UserSelectLayout.StartWidth, UserSelectLayout.StartHeight), UserSelectTexts.Start, RequestStart, PixelButtonOptions.Push(ui.Theme, virus, PixelFontStyle.Bold));
            startButton.IsDefault = true;
            startButton.interactable = false;
            footer = builder.Label(new RectInt(0, 0, 0, 0), UserSelectTexts.Hint, ui.Kit.Text(FooterColor, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle), false);
            power = new PowerMenu(ui, settings, builder, () => LogoffRequested?.Invoke(), () => ShutdownRequested?.Invoke());
            keys = new UserSelectKeys(ui.Windows, MoveHorizontal, MoveVertical, RequestStart, power.Toggle);

            ApplyLayout(ui.Screen.VirtualSize);
            ui.Screen.MetricsChanged += OnMetricsChanged;
        }

        public event Action<int> StartRequested;
        public event Action LogoffRequested;
        public event Action ShutdownRequested;

        public RectInt PowerRect => layout.PowerRect;

        public RectInt TileRect(int index)
        {
            return tiles[index].Bounds;
        }

        public IEnumerator PlayIntro()
        {
            caption.Hide();
            foreach (AccountTile tile in tiles)
            {
                tile.SetVisible(false);
            }

            skip = new IntroSkip(ui);
            List<PixelTweenHandle> steps = new List<PixelTweenHandle>(tiles.Length + 2)
            {
                ui.Transition.FadeIn(FadeSeconds),
                ui.Tweens.Play(new PixelTweenSettings(TypeSeconds).WithDelay(TypeDelay), caption.Reveal, null, root)
            };

            for (int i = 0; i < tiles.Length; i++)
            {
                PixelTweenSettings rise = new PixelTweenSettings(TileRiseSeconds, PixelEase.OutBack).WithSteps(TileRiseSteps).WithDelay(TileDelay + i * TileInterval);
                steps.Add(ui.Tweens.Pixels(TileRise, 0, rise, tiles[i].SetIntroOffset, null, root));
            }

            float end = Time.unscaledTime + TileDelay + (tiles.Length - 1) * TileInterval + TileRiseSeconds + OutlinePause;
            while (Time.unscaledTime < end && !skip.Requested)
            {
                yield return null;
            }

            foreach (PixelTweenHandle step in steps)
            {
                step.Finish();
            }

            skip.Dispose();
            skip = null;
            BecomeInteractive();
        }

        public void RefuseLocked(int index)
        {
            ui.Sound.Play(UiSound.Deny);
            tiles[index].Shake();
            ShowLockedHint(index, UserSelectTexts.LockedHint(progress, index));
        }

        public void Lock()
        {
            interactive = false;
            keys.Enabled = false;
            startButton.interactable = false;
            power.Close();
            HideLockedHint();
        }

        public void Unlock()
        {
            interactive = true;
            keys.Enabled = true;
            startButton.interactable = progress.IsUnlocked(selected);
        }

        public void Dispose()
        {
            ui.Screen.MetricsChanged -= OnMetricsChanged;
            ui.Keys.Remove(keys);
            skip?.Dispose();
            skip = null;
            HideLockedHint();
            power.Dispose();
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }

            backdrop.Dispose();
            sprites.Dispose();
        }

        private AccountTile CreateTile(int index, IReadOnlyList<Sprite> avatars, IReadOnlyList<Sprite> lockedAvatars)
        {
            bool unlocked = progress.IsUnlocked(index);
            AccountTileState state = new AccountTileState(progress.Computer(index).Name, unlocked ? avatars[index] : lockedAvatars[index], unlocked, progress.IsCaptured(index), progress.ClearedCount(index));
            AccountTile tile = new AccountTile(ui, root, state);
            tile.Relay.Down += eventData => OnTileDown(index, eventData);
            tile.Relay.Clicked += eventData => OnTileClicked(eventData);
            return tile;
        }

        private void BecomeInteractive()
        {
            ui.Keys.Push(keys);
            interactive = true;
            Select(progress.InitialSelection);
        }

        private void OnTileDown(int index, PointerEventData eventData)
        {
            if (interactive && eventData.button == PointerEventData.InputButton.Left)
            {
                Select(index);
            }
        }

        private void OnTileClicked(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && eventData.clickCount >= 2)
            {
                RequestStart();
            }
        }

        private void MoveHorizontal(int direction)
        {
            Select(TileNavigation.Horizontal(selected, tiles.Length, direction));
        }

        private void MoveVertical(int direction)
        {
            Select(TileNavigation.Vertical(selected, tiles.Length, layout.Columns, direction));
        }

        private void Select(int index)
        {
            if (index == selected)
            {
                return;
            }

            if (selected >= 0)
            {
                tiles[selected].SetRaised(false);
            }

            selected = index;
            AccountTile tile = tiles[index];
            tile.SetRaised(true);
            outline.AttachTo(tile.Root, AccountTile.Size);
            startButton.interactable = progress.IsUnlocked(index);
            HideLockedHint();
            ui.Sound.Play(UiSound.Select);
        }

        private void RequestStart()
        {
            if (interactive)
            {
                StartRequested?.Invoke(selected);
            }
        }

        private void ShowLockedHint(int index, string text)
        {
            int width = PixelText.MeasureWidth(ui.Theme.Fonts.Regular, PixelFonts.RegularSize, text) + TooltipPadding * 2;
            RectInt tile = tiles[index].HomeRect;
            ui.Tooltips.Show(text, new Vector2Int(tile.x + (tile.width - width) / 2, tile.yMax + LockedHintGap));
            hintShown = true;
            hintTimer.Cancel();
            hintTimer = ui.Tweens.Delay(LockedHintSeconds, HideLockedHint, root);
        }

        private void HideLockedHint()
        {
            hintTimer.Cancel();
            if (!hintShown)
            {
                return;
            }

            hintShown = false;
            ui.Tooltips.Hide();
        }

        private void OnMetricsChanged(PixelScreenMetrics metrics)
        {
            ApplyLayout(metrics.VirtualSize);
        }

        private void ApplyLayout(Vector2Int size)
        {
            layout = UserSelectLayout.Compute(size, tiles.Length);
            backdrop.Layout(size);
            caption.Layout(layout);
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i].SetHome(layout.TileHome(i));
            }

            PixelNode.Place((RectTransform)startButton.transform, layout.StartRect);
            PixelNode.Place(footer.Box, layout.HintBox);
            footer.Relayout();
            power.Place(layout.PowerRect);
            HideLockedHint();
        }
    }
}
