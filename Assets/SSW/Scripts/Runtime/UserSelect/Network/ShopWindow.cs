using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.Play;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.UserSelect
{
    internal sealed class ShopWindow
    {
        private const int ClientWidth = 430;
        private const int HeaderHeight = 30;
        private const int RowHeight = 24;
        private const int FooterHeight = 34;
        private const int ActionWidth = 54;
        private const int ActionHeight = 20;

        private readonly PixelUi ui;
        private readonly string title;
        private readonly ShopLedger ledger;
        private readonly Action purchased;
        private readonly Action left;
        private readonly List<PixelButton> installButtons = new List<PixelButton>(8);
        private PixelButton healButton;
        private PixelLabel wallet;
        private OsWindow window;
        private bool leaving;

        public ShopWindow(PixelUi ui, string title, ShopLedger ledger, Action purchased, Action left)
        {
            this.ui = ui;
            this.title = title;
            this.ledger = ledger;
            this.purchased = purchased;
            this.left = left;
        }

        public void Open()
        {
            int rows = ledger.Stock.Count + 1;
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = title,
                Icon = ui.Theme.Icon(PixelIcons.Shop, PixelIconSize.Small),
                ClientSize = new Vector2Int(ClientWidth, HeaderHeight + rows * RowHeight + FooterHeight),
                Buttons = TitleBarButtons.None,
                Modal = true,
                CloseOnRequest = false,
                OpenSound = UiSound.Notify
            };
            window = ui.Windows.Open(spec, Build);
            window.Closed += _ => left();
        }

        public void Close()
        {
            if (window != null && !window.IsClosing)
            {
                leaving = true;
                window.Close();
            }
        }

        private void Build(OsWindow target)
        {
            PixelBuilder builder = ui.Build(target);
            builder.Label(new RectInt(8, 2, ClientWidth - 16, 14), NetworkTexts.ShopHeader, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(8, 15, ClientWidth - 16, 12), NetworkTexts.ShopHint, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            int rows = ledger.Stock.Count + 1;
            builder.Panel(new RectInt(4, HeaderHeight - 2, ClientWidth - 8, rows * RowHeight + 4), PixelPanel.Sunken);
            for (int i = 0; i < ledger.Stock.Count; i++)
            {
                AugmentInfo info = ledger.Stock[i];
                int top = HeaderHeight + i * RowHeight;
                BuildRow(builder, top, info.IconName, info.Name, info.Summary, info.Cost);
                installButtons.Add(builder.Button(ActionBox(top), NetworkTexts.InstallButton, () => Install(info)));
            }

            int healTop = HeaderHeight + ledger.Stock.Count * RowHeight;
            BuildRow(builder, healTop, PixelIcons.Heal, NetworkTexts.HealName, string.Format(NetworkTexts.HealSummaryFormat, ShopLedger.HealAmount), ShopLedger.HealCost);
            healButton = builder.Button(ActionBox(healTop), NetworkTexts.HealButton, Heal);
            int footerTop = HeaderHeight + rows * RowHeight + 6;
            wallet = builder.Label(new RectInt(8, footerTop, 260, 22), string.Empty, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelButton leave = builder.Button(new RectInt(ClientWidth - 88, footerTop, 80, 22), NetworkTexts.LeaveShopButton, AskLeave);
            target.DefaultButton = leave;
            target.CancelButton = leave;
            builder.Focus(leave);
            Refresh();
        }

        private void BuildRow(PixelBuilder builder, int top, string icon, string name, string summary, int cost)
        {
            builder.Icon(10, top + 4, icon, PixelIconSize.Small);
            builder.Label(new RectInt(30, top, 64, RowHeight), name, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(96, top + 1, 230, RowHeight - 2), summary, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(326, top, 38, RowHeight), string.Format(NetworkTexts.CostFormat, cost), PixelFontStyle.Regular, PixelTextAlign.Right, PixelTextVertical.Middle);
        }

        private static RectInt ActionBox(int top)
        {
            return new RectInt(ClientWidth - ActionWidth - 8, top + (RowHeight - ActionHeight) / 2, ActionWidth, ActionHeight);
        }

        private void Install(AugmentInfo info)
        {
            ConfirmPurchase(info.Name, info.Cost, () => Complete(ledger.TryInstall(info), UiSound.Install));
        }

        private void Heal()
        {
            ConfirmPurchase(NetworkTexts.HealName, ShopLedger.HealCost, () => Complete(ledger.TryHeal(), UiSound.PowerUp));
        }

        private void ConfirmPurchase(string name, int cost, Action buy)
        {
            string body = string.Format(NetworkTexts.BuyBodyFormat, name, cost, ledger.Levels - cost);
            ui.MessageBoxes.Show(NetworkTexts.BuyTitle, body, MessageBoxIcon.Question, MessageBoxButtons.YesNo, result =>
            {
                if (result == MessageBoxResult.Yes)
                {
                    buy();
                }
            });
        }

        private void Complete(bool bought, UiSound sound)
        {
            if (!bought)
            {
                ui.Sound.Play(UiSound.Deny);
                return;
            }

            ui.Sound.Play(sound);
            purchased();
            Refresh();
        }

        private void Refresh()
        {
            for (int i = 0; i < installButtons.Count; i++)
            {
                AugmentInfo info = ledger.Stock[i];
                bool owned = ledger.Owns(info);
                installButtons[i].SetText(owned ? NetworkTexts.InstalledLabel : NetworkTexts.InstallButton);
                installButtons[i].interactable = ledger.CanInstall(info);
            }

            healButton.SetText(ledger.HasHealed ? NetworkTexts.HealDoneLabel : NetworkTexts.HealButton);
            healButton.interactable = ledger.CanHeal;
            wallet.SetText(string.Format(NetworkTexts.WalletFormat, ledger.Levels, ledger.Health, ledger.MaxHealth));
        }

        private void AskLeave()
        {
            if (leaving)
            {
                return;
            }

            ui.MessageBoxes.Show(NetworkTexts.LeaveShopTitle, NetworkTexts.LeaveShopBody, MessageBoxIcon.Question, MessageBoxButtons.YesNo, result =>
            {
                if (result == MessageBoxResult.Yes)
                {
                    Close();
                }
            }, 1);
        }
    }
}
