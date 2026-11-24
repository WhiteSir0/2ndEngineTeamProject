using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.UserSelect
{
    internal readonly struct AccountTileState
    {
        public AccountTileState(string name, Sprite avatar, bool unlocked, bool captured, int cleared)
        {
            Name = name;
            Avatar = avatar;
            Unlocked = unlocked;
            Captured = captured;
            Cleared = cleared;
        }

        public string Name { get; }
        public Sprite Avatar { get; }
        public bool Unlocked { get; }
        public bool Captured { get; }
        public int Cleared { get; }
    }

    internal sealed class AccountTile
    {
        private const int AvatarSize = 48;
        private const int FrameInset = 2;
        private const int FrameTop = 8;
        private const int FrameSize = AvatarSize + FrameInset * 2;
        private const int BadgeSize = 16;
        private const int BadgeOverhang = 4;
        private const int NameTop = 66;
        private const int StatusTop = 83;
        private const int StripTop = 101;
        private const int StripHeight = 10;
        private const int BlockWidth = 18;
        private const int BlockHeight = 6;
        private const int BlockGap = 2;
        private const int StripPadding = 3;
        private const float ShakeSeconds = 0.35f;
        private const int ShakeAmplitude = 2;
        private const float ShakeCycles = 3f;

        private readonly PixelTweenRunner tweens;
        private readonly RectTransform root;
        private Vector2Int home;
        private int introOffset;
        private int shakeOffset;
        private bool raised;
        private PixelTweenHandle shake;

        public AccountTile(PixelUi ui, Transform parent, AccountTileState state)
        {
            tweens = ui.Tweens;
            root = PixelNode.Create(state.Name, parent);
            PixelNode.Place(root, 0, 0, UserSelectLayout.TileWidth, UserSelectLayout.TileHeight);
            PixelBuilder tile = ui.Build(root);
            tile.Panel(new RectInt(0, 0, UserSelectLayout.TileWidth, UserSelectLayout.TileHeight), PixelPanel.Raised, true);
            BuildAvatar(ui, tile, state);
            BuildCaptions(ui, tile, state);
            BuildProgress(ui, tile, state);
            Relay = PixelPointerRelay.Attach(root.gameObject);
            PixelCursorRegion.Attach(root.gameObject, ui.Cursor, PixelCursorShape.Hand);
        }

        public PixelPointerRelay Relay { get; }
        public RectTransform Root => root;
        public static Vector2Int Size => new Vector2Int(UserSelectLayout.TileWidth, UserSelectLayout.TileHeight);
        public RectInt Bounds => new RectInt(home.x, home.y - (raised ? 1 : 0), UserSelectLayout.TileWidth, UserSelectLayout.TileHeight);
        public RectInt HomeRect => new RectInt(home, Size);

        public void SetHome(Vector2Int value)
        {
            home = value;
            Apply();
        }

        public void SetRaised(bool value)
        {
            raised = value;
            Apply();
        }

        public void SetVisible(bool value)
        {
            root.gameObject.SetActive(value);
        }

        public void SetIntroOffset(int value)
        {
            introOffset = value;
            SetVisible(true);
            Apply();
        }

        public void Shake()
        {
            shake.Cancel();
            shake = tweens.Play(new PixelTweenSettings(ShakeSeconds), ApplyShake, StopShake, root);
        }

        private void ApplyShake(float t)
        {
            shakeOffset = Mathf.RoundToInt(Mathf.Sin(t * Mathf.PI * 2f * ShakeCycles) * ShakeAmplitude * (1f - t));
            Apply();
        }

        private void StopShake()
        {
            shakeOffset = 0;
            Apply();
        }

        private void Apply()
        {
            RectInt bounds = Bounds;
            PixelNode.Move(root, new Vector2Int(bounds.x + shakeOffset, bounds.y + introOffset));
        }

        private static void BuildAvatar(PixelUi ui, PixelBuilder tile, AccountTileState state)
        {
            int frameLeft = (UserSelectLayout.TileWidth - FrameSize) / 2;
            tile.Panel(new RectInt(frameLeft, FrameTop, FrameSize, FrameSize), PixelPanel.Sunken);
            tile.Image(new RectInt(frameLeft + FrameInset, FrameTop + FrameInset, AvatarSize, AvatarSize), state.Avatar);
            if (!state.Captured)
            {
                return;
            }

            int badgeLeft = frameLeft + FrameSize - BadgeSize + BadgeOverhang;
            int badgeTop = FrameTop + FrameSize - BadgeSize + BadgeOverhang;
            tile.Image(new RectInt(badgeLeft, badgeTop, BadgeSize, BadgeSize), ui.Theme.Icon(PixelIcons.Virus, PixelIconSize.Small));
        }

        private static void BuildCaptions(PixelUi ui, PixelBuilder tile, AccountTileState state)
        {
            PixelPalette palette = ui.Theme.Palette;
            Color nameColor = state.Unlocked ? palette.Text : palette.DisabledText;
            Color statusColor = state.Captured ? palette.Magenta : nameColor;
            PixelLabelStyle nameStyle = ui.Kit.Text(nameColor, PixelFontStyle.Bold, PixelTextAlign.Center);
            PixelLabelStyle statusStyle = ui.Kit.Text(statusColor, PixelFontStyle.Small, PixelTextAlign.Center);
            tile.Label(new RectInt(0, NameTop, UserSelectLayout.TileWidth, UserSelectLayout.TitleHeight), state.Name, nameStyle, false);
            string statusText = UserSelectTexts.Status(state.Unlocked, state.Captured, state.Cleared);
            tile.Label(new RectInt(0, StatusTop, UserSelectLayout.TileWidth, UserSelectLayout.SubtitleHeight), statusText, statusStyle, false);
        }

        private static void BuildProgress(PixelUi ui, PixelBuilder tile, AccountTileState state)
        {
            int count = TeacherComputers.StagesPerComputer;
            int blocksWidth = count * BlockWidth + (count - 1) * BlockGap;
            int stripWidth = blocksWidth + StripPadding * 2;
            int stripLeft = (UserSelectLayout.TileWidth - stripWidth) / 2;
            tile.Panel(new RectInt(stripLeft, StripTop, stripWidth, StripHeight), PixelPanel.ThinSunken);
            PixelPalette palette = ui.Theme.Palette;
            int blockTop = StripTop + (StripHeight - BlockHeight) / 2;
            for (int i = 0; i < count; i++)
            {
                Color color = i < state.Cleared ? palette.HotPink : palette.Shadow;
                Image block = tile.Fill(new RectInt(stripLeft + StripPadding + i * (BlockWidth + BlockGap), blockTop, BlockWidth, BlockHeight), color);
                block.name = "Stage" + (i + 1);
            }
        }
    }
}
