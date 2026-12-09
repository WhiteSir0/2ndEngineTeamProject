using System;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Title.Settings
{
    internal sealed class GameSettingsPage
    {
        private const int IntroIconX = 4;
        private const int IntroTop = 2;
        private const int IntroTextX = 44;
        private const int IntroTextTop = 10;
        private const int IntroTextHeight = 16;
        private const int StartupTop = 40;
        private const int GroupChrome = 28;
        private const int GroupGap = 8;
        private const int CheckboxHeight = 16;
        private const int DescriptionIndent = 18;
        private const int DescriptionTop = 20;
        private const int ButtonHeight = 22;
        private const int ButtonPadding = 10;
        private const int MinButtonWidth = 72;

        private readonly SettingsDraft draft;
        private readonly Action changed;
        private readonly PixelCheckbox quickBoot;
        private readonly PixelCheckbox easyMode;

        public GameSettingsPage(PixelUi ui, PixelBuilder page, Vector2Int size, SettingsDraft draft, Action changed, Action restoreDefaults)
        {
            this.draft = draft;
            this.changed = changed;
            page.Icon(IntroIconX, IntroTop, PixelIcons.Joystick);
            page.Label(new RectInt(IntroTextX, IntroTextTop, size.x - IntroTextX, IntroTextHeight), Mal.gameintro);

            int rowWidth = size.x - PixelGroupBox.ContentInset * 2;
            PixelLabelStyle small = ui.Kit.Text(PixelFontStyle.Small);
            int descriptionHeight = PixelText.CountLines(Mal.quickboottip) * PixelText.Metrics(small.Font, small.PixelSize).LineHeight;
            int startupHeight = GroupChrome + DescriptionTop + descriptionHeight;
            PixelGroupBox startup = page.GroupBox(new RectInt(0, StartupTop, size.x, startupHeight), Mal.bootgroup);
            PixelBuilder startupRows = page.In(startup.Content);
            quickBoot = startupRows.Checkbox(new RectInt(0, 0, rowWidth, CheckboxHeight), Mal.quickboot, draft.QuickBoot, OnQuickBootChanged);
            startupRows.Label(new RectInt(DescriptionIndent, DescriptionTop, rowWidth - DescriptionIndent, descriptionHeight), Mal.quickboottip, PixelFontStyle.Small);

            int difficultyTop = StartupTop + startupHeight + GroupGap;
            PixelGroupBox difficulty = page.GroupBox(new RectInt(0, difficultyTop, size.x, GroupChrome + CheckboxHeight), Mal.diffgroup);
            PixelBuilder difficultyRows = page.In(difficulty.Content);
            easyMode = difficultyRows.WithTooltip(difficultyRows.Checkbox(new RectInt(0, 0, rowWidth, CheckboxHeight), Mal.easymode, draft.EasyMode, OnEasyModeChanged), Mal.easytip);

            int extraTop = difficultyTop + GroupChrome + CheckboxHeight + GroupGap;
            PixelGroupBox extra = page.GroupBox(new RectInt(0, extraTop, size.x, GroupChrome + ButtonHeight), Mal.etcgroup);
            PixelBuilder extraRows = page.In(extra.Content);
            PixelLabelStyle regular = ui.Kit.Text();
            int replayWidth = ButtonWidth(regular, Mal.replaytuto);
            PixelButton replay = extraRows.Button(new RectInt(0, 0, replayWidth, ButtonHeight), Mal.replaytuto, null);
            replay.interactable = false;
            extraRows.WithTooltip(replay, Mal.replaytutotip);
            int restoreWidth = ButtonWidth(regular, Mal.factoryreset);
            PixelButton restore = extraRows.Button(new RectInt(rowWidth - restoreWidth, 0, restoreWidth, ButtonHeight), Mal.factoryreset, restoreDefaults);
            extraRows.WithTooltip(restore, Mal.factoryresettip);
        }

        public void Refresh()
        {
            quickBoot.SetIsOn(draft.QuickBoot, false);
            easyMode.SetIsOn(draft.EasyMode, false);
        }

        private void OnQuickBootChanged(bool value)
        {
            draft.SetQuickBoot(value);
            changed();
        }

        private void OnEasyModeChanged(bool value)
        {
            draft.SetEasyMode(value);
            changed();
        }

        private static int ButtonWidth(PixelLabelStyle style, string text)
        {
            int textWidth = PixelText.MeasureWidth(style.Font, style.PixelSize, Mnemonic.Parse(text).Plain);
            return Mathf.Max(MinButtonWidth, textWidth + ButtonPadding * 2);
        }
    }
}
