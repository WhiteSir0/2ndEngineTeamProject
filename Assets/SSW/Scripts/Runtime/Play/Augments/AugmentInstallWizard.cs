using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class AugmentInstallWizard
    {
        private const int ClientWidth = 384;
        private const int BannerMargin = 6;
        private const int BannerWidth = 60;
        private const int GroupTop = 38;
        private const int GroupChromeHeight = 28;
        private const int RowHeight = 44;
        private const int FooterHeight = 34;
        private const int ProgressClientHeight = 96;
        private const float CopySeconds = 1.4f;
        private const string WindowTitle = "프로그램 설치 마법사";
        private const string ComponentsTitle = "설치 구성 요소";
        private const string DestinationText = "대상 폴더: C:\\UIOS\\SYSTEM";
        private const string BrandStamp = "UIOS 98";

        private readonly PixelUi ui;
        private readonly IReadOnlyList<AugmentInfo> choices;
        private readonly Action<AugmentInfo> installed;
        private OsWindow window;
        private PixelRadioGroup group;

        public AugmentInstallWizard(PixelUi ui, IReadOnlyList<AugmentInfo> choices, Action<AugmentInfo> installed)
        {
            this.ui = ui;
            this.choices = choices;
            this.installed = installed;
        }

        public void Open()
        {
            int rows = Mathf.Max(2, choices.Count);
            int clientHeight = GroupTop + GroupChromeHeight + rows * RowHeight + FooterHeight;
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = WindowTitle,
                Icon = ui.Theme.Icon(PixelIcons.Settings, PixelIconSize.Small),
                ClientSize = new Vector2Int(ClientWidth, clientHeight),
                Buttons = TitleBarButtons.None,
                Modal = true,
                CloseOnRequest = false,
                OpenSound = UiSound.Notify
            };
            window = ui.Windows.Open(spec, target => BuildChoices(target, clientHeight));
        }

        private void BuildChoices(OsWindow target, int clientHeight)
        {
            PixelTheme theme = ui.Theme;
            PixelBuilder builder = ui.Build(target);
            int separatorTop = clientHeight - FooterHeight;
            int bannerHeight = separatorTop - BannerMargin * 2;
            BuildSidebar(builder, theme, bannerHeight);

            int contentLeft = BannerMargin + BannerWidth + 8;
            int contentWidth = ClientWidth - contentLeft - 8;
            builder.Label(new RectInt(contentLeft, 6, contentWidth, 16), "깔아 둘 프로그램을 고르세요.", PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(contentLeft, 22, contentWidth, 13), "숫자 키(1~9)나 바탕화면 아이콘으로 바로 씁니다.", PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);

            int groupHeight = separatorTop - GroupTop - 4;
            PixelGroupBox groupBox = builder.GroupBox(new RectInt(contentLeft, GroupTop, contentWidth, groupHeight), ComponentsTitle);
            PixelBuilder list = builder.In(groupBox.Content);
            int listWidth = contentWidth - PixelGroupBox.ContentInset * 2;
            group = list.RadioGroup();
            for (int i = 0; i < choices.Count; i++)
            {
                AugmentInfo info = choices[i];
                int top = i * RowHeight;
                if (i > 0)
                {
                    list.Separator(0, top - 2, listWidth);
                }

                list.Panel(new RectInt(0, top + 3, 36, 36), PixelPanel.ThinSunken);
                list.Icon(2, top + 5, info.IconName);
                list.Radio(group, new RectInt(42, top + 1, listWidth - 44, 15), info.Name + "(&" + (i + 1) + ")");
                list.Label(new RectInt(59, top + 16, listWidth - 60, 26), info.Summary, PixelFontStyle.Small);
            }

            group.Select(0, false);
            builder.Separator(0, separatorTop, ClientWidth);
            PixelButton install = builder.Button(new RectInt(ClientWidth - 88, separatorTop + 6, 80, 22), "설치(&I)", Install);
            target.DefaultButton = install;
            builder.Focus(install);
        }

        private static void BuildSidebar(PixelBuilder builder, PixelTheme theme, int bannerHeight)
        {
            builder.Panel(new RectInt(BannerMargin, BannerMargin, BannerWidth, bannerHeight), PixelPanel.SunkenFace);
            int innerLeft = BannerMargin + 2;
            int innerTop = BannerMargin + 2;
            int innerWidth = BannerWidth - 4;
            int innerHeight = bannerHeight - 4;
            int upperHeight = 52;
            builder.Fill(new RectInt(innerLeft, innerTop, innerWidth, innerHeight), theme.Palette.Navy);
            builder.Fill(new RectInt(innerLeft, innerTop, innerWidth, upperHeight), theme.Palette.TitleBlue);
            builder.Fill(new RectInt(innerLeft, innerTop + upperHeight, innerWidth, 1), theme.Palette.Highlight);
            builder.Fill(new RectInt(innerLeft, innerTop + upperHeight + 1, innerWidth, 1), theme.Palette.Black);
            int shadeHeight = Mathf.Max(0, innerHeight - upperHeight - 24);
            if (shadeHeight > 0)
            {
                builder.Tiled(new RectInt(innerLeft, innerTop + innerHeight - shadeHeight, innerWidth, shadeHeight), theme.Ui.Dither50, Color.white);
            }

            builder.Icon(innerLeft + (innerWidth - 32) / 2, innerTop + 10, PixelIcons.Virus);
            PixelLabelStyle stampStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Highlight, PixelTextAlign.Center, PixelTextVertical.Middle);
            builder.Label(new RectInt(innerLeft, innerTop + innerHeight - 18, innerWidth, 14), BrandStamp, stampStyle, false);
        }

        private void Install()
        {
            AugmentInfo choice = choices[Mathf.Max(0, group.SelectedIndex)];
            OsWindow old = window;
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = WindowTitle,
                Icon = ui.Theme.Icon(PixelIcons.Settings, PixelIconSize.Small),
                ClientSize = new Vector2Int(ClientWidth, ProgressClientHeight),
                Position = old.Bounds.position,
                Buttons = TitleBarButtons.None,
                Modal = true,
                CloseOnRequest = false,
                OpenSound = null
            };
            old.Close();
            window = ui.Windows.Open(spec, target => BuildProgress(target, choice));
        }

        private void BuildProgress(OsWindow target, AugmentInfo choice)
        {
            PixelTheme theme = ui.Theme;
            PixelBuilder builder = ui.Build(target);
            builder.Panel(new RectInt(8, 8, 36, 36), PixelPanel.ThinSunken);
            builder.Icon(10, 10, choice.IconName);
            builder.Label(new RectInt(52, 8, ClientWidth - 60, 16), choice.ExeName + " 설치 중...", PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Panel(new RectInt(52, 27, ClientWidth - 60, 17), PixelPanel.ThinSunken);
            PixelLabel file = builder.Label(new RectInt(56, 27, ClientWidth - 68, 17), string.Empty, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelProgressBar bar = builder.ProgressBar(new RectInt(8, 52, ClientWidth - 16, PixelProgressBar.PreferredHeight));
            builder.Separator(8, 73, ClientWidth - 16);
            builder.Panel(new RectInt(8, 78, ClientWidth - 16, 14), PixelPanel.ThinSunken);
            PixelLabelStyle destinationStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(12, 78, ClientWidth - 24, 14), DestinationText, destinationStyle, false);

            string[] files = { "setup.dll", choice.Id + ".exe", choice.Id + ".dat", "virus.ini" };
            string copying = "복사 중: ";
            int shownFile = -1;
            ui.Sound.Play(UiSound.DiskSeek);
            ui.Tweens.Value(0f, 1f, new PixelTweenSettings(CopySeconds, PixelEase.InOutSine).WithSteps(12), value =>
            {
                bar.SetValue(value);
                int index = Mathf.Min(files.Length - 1, Mathf.FloorToInt(value * files.Length));
                if (index != shownFile)
                {
                    shownFile = index;
                    file.SetText(copying + files[index]);
                }
            }, () => Finish(target, choice), target);
        }

        private void Finish(OsWindow target, AugmentInfo choice)
        {
            ui.Sound.Play(UiSound.Install);
            target.Close();
            installed(choice);
        }
    }
}
