using System;
using System.IO;
using SSW.Core.Audio;
using SSW.Core.Settings;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Title.Settings
{
    internal sealed class SettingsSheet
    {
        private const int ClientWidth = 312;
        private const int ClientHeight = 270;
        private const int Margin = 6;
        private const int ButtonWidth = 72;
        private const int ButtonHeight = 22;
        private const int ButtonGap = 6;
        private const int HelpButtonCenterFromRight = OsWindowMetrics.TitleInset + OsWindowMetrics.TitleButtonRight + OsWindowMetrics.TitleButtonWidth + OsWindowMetrics.TitleButtonGap + OsWindowMetrics.TitleButtonWidth / 2;

        private readonly PixelUi ui;
        private readonly SettingsService settings;
        private readonly Action closed;
        private readonly SettingsDraft draft;
        private readonly OsWindow window;
        private readonly PixelTabControl tabs;
        private readonly SoundSettingsPage soundPage;
        private readonly DisplaySettingsPage displayPage;
        private readonly GameSettingsPage gamePage;
        private readonly PixelButton okButton;
        private readonly PixelButton applyButton;
        private PixelBalloon help;

        public SettingsSheet(PixelUi ui, SettingsService settings, Action closed)
        {
            this.ui = ui;
            this.settings = settings;
            this.closed = closed;
            draft = new SettingsDraft(settings.Committed, settings.Current);
            window = ui.Windows.Create(new OsWindowSpec
            {
                Title = SettingsTexts.Title,
                Icon = ui.Theme.Icon(PixelIcons.Settings, PixelIconSize.Small),
                ClientSize = new Vector2Int(ClientWidth, ClientHeight),
                Buttons = TitleBarButtons.HelpClose,
                CloseOnRequest = false
            });

            PixelBuilder builder = ui.Build(window);
            RectInt tabsBox = new RectInt(Margin, Margin, ClientWidth - Margin * 2, ClientHeight - Margin * 3 - ButtonHeight);
            tabs = builder.Tabs(tabsBox, SettingsTexts.Tabs);
            Vector2Int pageSize = new Vector2Int(tabsBox.width - PixelTabControl.PageInset * 2, tabsBox.height - PixelTabControl.PageTop - PixelTabControl.PageInset * 2);
            soundPage = new SoundSettingsPage(ui, builder.In(tabs.GetPage(SettingsTabs.Sound)), pageSize, draft, OnDraftChanged);
            displayPage = new DisplaySettingsPage(ui, builder.In(tabs.GetPage(SettingsTabs.Display)), pageSize, draft, OnDraftChanged);
            gamePage = new GameSettingsPage(ui, builder.In(tabs.GetPage(SettingsTabs.Game)), pageSize, draft, OnDraftChanged, RestoreDefaults);

            int buttonTop = ClientHeight - Margin - ButtonHeight;
            int applyX = ClientWidth - Margin - ButtonWidth;
            int cancelX = applyX - ButtonGap - ButtonWidth;
            int okX = cancelX - ButtonGap - ButtonWidth;
            okButton = builder.Button(new RectInt(okX, buttonTop, ButtonWidth, ButtonHeight), SettingsTexts.Ok, Confirm);
            PixelButton cancelButton = builder.Button(new RectInt(cancelX, buttonTop, ButtonWidth, ButtonHeight), SettingsTexts.Cancel, Cancel);
            applyButton = builder.Button(new RectInt(applyX, buttonTop, ButtonWidth, ButtonHeight), SettingsTexts.Apply, Apply);
            window.DefaultButton = okButton;
            window.CancelButton = cancelButton;
            builder.Focus(tabs);
            RegisterTabMnemonics();
            PropertySheetKeys.Attach(ui, window, tabs, SelectTab);

            window.CloseRequested += OnCloseRequested;
            window.HelpRequested += OnHelpRequested;
            window.Closed += OnClosed;
            tabs.SelectionChanged += OnTabChanged;
            RefreshApplyButton();
        }

        public void Show(RectInt? zoomFrom)
        {
            ui.Windows.Show(window, zoomFrom);
        }

        public void Attract()
        {
            window.Activate();
            window.FlashTitle();
        }

        public void Abandon()
        {
            settings.Revert();
            CloseHelp();
            if (window != null && !window.IsClosing)
            {
                window.Close();
            }
        }

        private void RegisterTabMnemonics()
        {
            for (int i = 0; i < SettingsTexts.Tabs.Length; i++)
            {
                window.Focus.AddMnemonic(Mnemonic.Parse(SettingsTexts.Tabs[i]).Key, new TabMnemonic(tabs, i, SelectTab));
            }
        }

        private void SelectTab(int index)
        {
            if (index == tabs.SelectedIndex)
            {
                return;
            }

            ui.Sound.Play(UiSound.Click);
            tabs.SelectTab(index);
        }

        private void OnDraftChanged()
        {
            settings.Preview(draft.PreviewSnapshot());
            RefreshApplyButton();
        }

        private void RestoreDefaults()
        {
            draft.ResetToDefaults();
            soundPage.Refresh();
            displayPage.Refresh();
            gamePage.Refresh();
            OnDraftChanged();
        }

        private void RefreshApplyButton()
        {
            bool canApply = draft.CanApply;
            if (!canApply && ReferenceEquals(window.Focus.Current, applyButton))
            {
                window.Focus.Focus(okButton);
            }

            applyButton.interactable = canApply;
        }

        private void Confirm()
        {
            if (draft.CanApply && !TryCommit())
            {
                return;
            }

            window.Close();
        }

        private void Apply()
        {
            TryCommit();
        }

        private void Cancel()
        {
            settings.Revert();
            window.Close();
        }

        private bool TryCommit()
        {
            try
            {
                settings.Commit(draft.CommitSnapshot());
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogException(exception);
                ui.MessageBoxes.Show(SettingsTexts.Title, SettingsTexts.SaveFailed, MessageBoxIcon.Error, MessageBoxButtons.Ok);
                return false;
            }

            draft.MarkCommitted();
            RefreshApplyButton();
            return true;
        }

        private void OnCloseRequested(OsWindow _)
        {
            Cancel();
        }

        private void OnHelpRequested(OsWindow _)
        {
            CloseHelp();
            RectInt bounds = window.Bounds;
            Vector2Int tip = new Vector2Int(bounds.xMax - HelpButtonCenterFromRight, bounds.y + OsWindowMetrics.TitleInset + OsWindowMetrics.TitleButtonTop);
            help = ui.Balloons.Show(tip, SettingsTexts.HelpTitle, SettingsTexts.HelpFor(tabs.SelectedIndex), ui.Theme.Icon(PixelIcons.Help, PixelIconSize.Small));
            help.Closed += OnHelpClosed;
        }

        private void OnHelpClosed()
        {
            help.Closed -= OnHelpClosed;
            help = null;
        }

        private void OnTabChanged(int _)
        {
            CloseHelp();
        }

        private void CloseHelp()
        {
            if (help != null)
            {
                help.Close();
            }
        }

        private void OnClosed(OsWindow _)
        {
            window.CloseRequested -= OnCloseRequested;
            window.HelpRequested -= OnHelpRequested;
            window.Closed -= OnClosed;
            tabs.SelectionChanged -= OnTabChanged;
            CloseHelp();
            closed();
        }
    }
}
