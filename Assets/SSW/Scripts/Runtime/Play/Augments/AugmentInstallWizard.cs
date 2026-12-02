using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class AugmentInstallWizard
    {
        private const int ClientWidth = 372;
        private const int ClientHeight = 176;
        private const int BannerWidth = 56;
        private const int RowTop = 34;
        private const int RowHeight = 46;
        private const float CopySeconds = 1.4f;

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
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = "프로그램 설치 마법사",
                Icon = ui.Theme.Icon(PixelIcons.Settings, PixelIconSize.Small),
                ClientSize = new Vector2Int(ClientWidth, ClientHeight),
                Buttons = TitleBarButtons.None,
                Modal = true,
                CloseOnRequest = false,
                OpenSound = UiSound.Notify
            };
            window = ui.Windows.Open(spec, BuildChoices);
        }

        private void BuildChoices(OsWindow target)
        {
            PixelBuilder builder = ui.Build(target);
            builder.Fill(new RectInt(0, 0, BannerWidth, ClientHeight - 32), ui.Theme.Palette.Navy);
            builder.Image(new RectInt((BannerWidth - 32) / 2, 10, 32, 32), ui.Theme.Icon(PixelIcons.Virus, PixelIconSize.Large));
            builder.Label(new RectInt(BannerWidth + 8, 4, ClientWidth - BannerWidth - 12, 16), "설치할 프로그램을 고르십시오.", PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            builder.Label(new RectInt(BannerWidth + 8, 18, ClientWidth - BannerWidth - 12, 14), "설치한 프로그램은 바탕 화면 아이콘으로 실행합니다.", PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            group = builder.RadioGroup();
            for (int i = 0; i < choices.Count; i++)
            {
                AugmentInfo info = choices[i];
                int top = RowTop + i * RowHeight;
                builder.Image(new RectInt(BannerWidth + 8, top + 2, 32, 32), ui.Theme.Icon(info.IconName, PixelIconSize.Large));
                builder.Radio(group, new RectInt(BannerWidth + 44, top, 180, 16), info.Name + "(&" + (i + 1) + ")");
                builder.Label(new RectInt(BannerWidth + 60, top + 16, ClientWidth - BannerWidth - 64, 28), info.Summary, PixelFontStyle.Small);
            }

            group.Select(0, false);
            builder.Separator(0, ClientHeight - 30, ClientWidth);
            PixelButton install = builder.Button(new RectInt(ClientWidth - 84, ClientHeight - 24, 80, 22), "설치(&I)", Install);
            target.DefaultButton = install;
            builder.Focus(install);
        }

        private void Install()
        {
            AugmentInfo choice = choices[Mathf.Max(0, group.SelectedIndex)];
            OsWindow old = window;
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = "프로그램 설치 마법사",
                Icon = ui.Theme.Icon(PixelIcons.Settings, PixelIconSize.Small),
                ClientSize = new Vector2Int(ClientWidth, 74),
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
            PixelBuilder builder = ui.Build(target);
            builder.Icon(6, 6, choice.IconName);
            builder.Label(new RectInt(46, 4, ClientWidth - 50, 16), choice.ExeName + " 설치 중...", PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelLabel file = builder.Label(new RectInt(46, 20, ClientWidth - 50, 14), string.Empty, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelProgressBar bar = builder.ProgressBar(new RectInt(46, 38, ClientWidth - 54, PixelProgressBar.PreferredHeight));
            string[] files = { "setup.dll", choice.Id + ".exe", choice.Id + ".dat", "virus.ini" };
            string copying = "복사 중: ";
            ui.Sound.Play(UiSound.DiskSeek);
            ui.Tweens.Value(0f, 1f, new PixelTweenSettings(CopySeconds, PixelEase.InOutSine).WithSteps(12), value =>
            {
                bar.SetValue(value);
                file.SetText(copying + files[Mathf.Min(files.Length - 1, Mathf.FloorToInt(value * files.Length))]);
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
