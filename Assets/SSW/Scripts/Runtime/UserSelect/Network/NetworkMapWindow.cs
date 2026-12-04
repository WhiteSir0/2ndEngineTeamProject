using System;
using SSW.Core.Audio;
using SSW.Core.Save;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.UserSelect
{
    internal sealed class NetworkMapWindow
    {
        private const int ClientWidth = 420;
        private const int ClientHeight = 170;
        private const int CellLeft = 10;
        private const int CellWidth = 80;
        private const int ButtonWidth = 80;
        private const int ButtonHeight = 22;
        private static readonly Color LockedTint = new Color(1f, 1f, 1f, 0.4f);

        private readonly PixelUi ui;
        private readonly NodeMap map;
        private readonly SaveData data;
        private readonly Action<MapNode> chosen;
        private PixelRadioGroup group;
        private PixelLabel title;
        private PixelLabel body;
        private PixelLabel meta;
        private PixelButton enter;

        public NetworkMapWindow(PixelUi ui, NodeMap map, SaveData data, Action<MapNode> chosen)
        {
            this.ui = ui;
            this.map = map;
            this.data = data;
            this.chosen = chosen;
        }

        public OsWindow Window { get; private set; }

        public void Open(RectInt? zoomFrom)
        {
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = string.Format(NetworkTexts.MapTitleFormat, map.Computer.Name),
                Icon = ui.Theme.Icon(PixelIcons.Network, PixelIconSize.Small),
                ClientSize = new Vector2Int(ClientWidth, ClientHeight),
                Buttons = TitleBarButtons.Close,
                Modal = true,
                OpenSound = UiSound.WindowOpen
            };
            Window = ui.Windows.Open(spec, Build, zoomFrom);
        }

        private MapNode Selected => map.Nodes[Mathf.Clamp(group.SelectedIndex, 0, map.Nodes.Count - 1)];

        private void Build(OsWindow window)
        {
            PixelBuilder builder = ui.Build(window);
            group = builder.RadioGroup(_ => ShowSelected());
            for (int i = 0; i < map.Nodes.Count; i++)
            {
                BuildCell(builder, i);
            }

            builder.Panel(new RectInt(8, 76, ClientWidth - 16, 52), PixelPanel.Sunken);
            title = builder.Label(new RectInt(14, 79, ClientWidth - 28, 16), string.Empty, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            body = builder.Label(new RectInt(14, 95, ClientWidth - 28, 14), string.Empty, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            meta = builder.Label(new RectInt(14, 110, ClientWidth - 28, 14), string.Empty, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(10, ClientHeight - ButtonHeight - 6, 220, ButtonHeight), string.Format(NetworkTexts.WalletFormat, data.levels, data.currentHealth, data.maxHealth), PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            int top = ClientHeight - ButtonHeight - 6;
            enter = builder.Button(new RectInt(ClientWidth - ButtonWidth * 2 - 14, top, ButtonWidth, ButtonHeight), NetworkTexts.EnterButton, Enter);
            PixelButton close = builder.Button(new RectInt(ClientWidth - ButtonWidth - 8, top, ButtonWidth, ButtonHeight), NetworkTexts.CloseButton, window.Close);
            window.DefaultButton = enter;
            window.CancelButton = close;
            group.Select(map.DefaultIndex, false);
            ShowSelected();
            builder.Focus(enter);
        }

        private void BuildCell(PixelBuilder builder, int index)
        {
            MapNode node = map.Nodes[index];
            int x = CellLeft + index * CellWidth;
            if (index + 1 < map.Nodes.Count)
            {
                builder.Fill(new RectInt(x + 58, 21, CellWidth - 36, 2), ui.Theme.Palette.Shadow);
            }

            Image icon = builder.Icon(x + 24, 6, IconName(node.Kind));
            if (node.State == MapNodeState.Locked)
            {
                icon.color = LockedTint;
            }

            builder.Label(new RectInt(x, 40, CellWidth, 12), StateText(node.State), PixelFontStyle.Small, PixelTextAlign.Center, PixelTextVertical.Middle);
            builder.Radio(group, new RectInt(x + 10, 55, CellWidth - 14, 16), Label(node));
        }

        private void ShowSelected()
        {
            MapNode node = Selected;
            title.SetText(KindTitle(node.Kind) + "  |  " + StateText(node.State));
            body.SetText(KindBody(node.Kind));
            meta.SetText(node.Kind == MapNodeKind.Shop ? NetworkTexts.ShopReward : NetworkTexts.Danger(node.Danger) + "  |  " + Reward(node.Kind));
            enter.SetText(node.Kind == MapNodeKind.Shop ? NetworkTexts.OpenShopButton : NetworkTexts.EnterButton);
        }

        private void Enter()
        {
            int index = Mathf.Clamp(group.SelectedIndex, 0, map.Nodes.Count - 1);
            MapNode node = map.Nodes[index];
            if (node.State == MapNodeState.Open)
            {
                chosen(node);
                return;
            }

            ui.Sound.Play(UiSound.Deny);
            Window.Shake();
            bool waitingShop = node.State == MapNodeState.Locked
                && index > 0
                && map.Nodes[index - 1].Kind == MapNodeKind.Shop
                && map.Nodes[index - 1].State == MapNodeState.Open;
            meta.SetText(waitingShop ? NetworkTexts.ShopRequiredMessage : node.State == MapNodeState.Locked ? NetworkTexts.LockedMessage : NetworkTexts.DoneMessage);
        }

        private static string Label(MapNode node)
        {
            switch (node.Kind)
            {
                case MapNodeKind.Shop:
                    return NetworkTexts.ShopLabel;
                case MapNodeKind.Boss:
                    return NetworkTexts.BossLabel;
                default:
                    return string.Format(NetworkTexts.NodeLabelFormat, node.Danger);
            }
        }

        private static string StateText(MapNodeState state)
        {
            switch (state)
            {
                case MapNodeState.Done:
                    return NetworkTexts.StateDone;
                case MapNodeState.Open:
                    return NetworkTexts.StateOpen;
                default:
                    return NetworkTexts.StateLocked;
            }
        }

        private static string IconName(MapNodeKind kind)
        {
            switch (kind)
            {
                case MapNodeKind.Capture:
                    return PixelIcons.Encrypt;
                case MapNodeKind.Shop:
                    return PixelIcons.Shop;
                case MapNodeKind.Boss:
                    return PixelIcons.Boss;
                default:
                    return PixelIcons.Virus;
            }
        }

        private static string KindTitle(MapNodeKind kind)
        {
            switch (kind)
            {
                case MapNodeKind.Capture:
                    return NetworkTexts.CaptureTitle;
                case MapNodeKind.Shop:
                    return NetworkTexts.ShopTitle;
                case MapNodeKind.Boss:
                    return NetworkTexts.BossTitle;
                default:
                    return NetworkTexts.BattleTitle;
            }
        }

        private static string KindBody(MapNodeKind kind)
        {
            switch (kind)
            {
                case MapNodeKind.Capture:
                    return NetworkTexts.CaptureBody;
                case MapNodeKind.Shop:
                    return NetworkTexts.ShopBody;
                case MapNodeKind.Boss:
                    return NetworkTexts.BossBody;
                default:
                    return NetworkTexts.BattleBody;
            }
        }

        private static string Reward(MapNodeKind kind)
        {
            switch (kind)
            {
                case MapNodeKind.Capture:
                    return NetworkTexts.CaptureReward;
                case MapNodeKind.Boss:
                    return NetworkTexts.BossReward;
                default:
                    return NetworkTexts.BattleReward;
            }
        }
    }
}
