using System;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Title.Settings
{
    internal sealed class SoundSettingsPage
    {
        private const int IntroIconX = 4;
        private const int IntroTop = 2;
        private const int IntroTextX = 44;
        private const int IntroHeight = 32;
        private const int GroupTop = 40;
        private const int GroupChrome = 28;
        private const int RowPitch = 30;
        private const int MuteGap = 2;
        private const int MuteHeight = 16;

        private static readonly VolumeChannel[] Channels = { VolumeChannel.Master, VolumeChannel.Music, VolumeChannel.Effects };

        private readonly SettingsDraft draft;
        private readonly Action changed;
        private readonly PixelSlider[] sliders = new PixelSlider[Channels.Length];
        private readonly PixelCheckbox mute;

        public SoundSettingsPage(PixelUi ui, PixelBuilder page, Vector2Int size, SettingsDraft draft, Action changed)
        {
            this.draft = draft;
            this.changed = changed;
            page.Icon(IntroIconX, IntroTop, PixelIcons.Sound);
            page.Label(new RectInt(IntroTextX, IntroTop, size.x - IntroTextX, IntroHeight), SettingsTexts.SoundIntro);

            int rowWidth = size.x - PixelGroupBox.ContentInset * 2;
            int muteTop = RowPitch * Channels.Length + MuteGap;
            PixelGroupBox group = page.GroupBox(new RectInt(0, GroupTop, size.x, GroupChrome + muteTop + MuteHeight), SettingsTexts.VolumeGroup);
            PixelBuilder rows = page.In(group.Content);
            VolumeRowLayout layout = MeasureLayout(ui.Kit, rowWidth);
            foreach (VolumeChannel channel in Channels)
            {
                sliders[(int)channel] = BuildRow(rows, layout, channel, ui.Sound);
            }

            mute = rows.Checkbox(new RectInt(0, muteTop, rowWidth, MuteHeight), SettingsTexts.Mute, draft.IsMuted, OnMuteChanged);
        }

        public void Refresh()
        {
            foreach (VolumeChannel channel in Channels)
            {
                sliders[(int)channel].SetValue(draft.VolumeStep(channel), false);
            }

            mute.SetIsOn(draft.IsMuted, false);
        }

        private PixelSlider BuildRow(PixelBuilder rows, VolumeRowLayout layout, VolumeChannel channel, IUiSoundPlayer sound)
        {
            int top = (int)channel * RowPitch;
            int height = VolumeRowLayout.SliderBodyHeight;
            rows.Label(new RectInt(0, top, layout.LabelWidth, height), SettingsTexts.VolumeLabel(channel), PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            rows.Label(new RectInt(layout.LowX, top, layout.LowWidth, height), SettingsTexts.Low, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelSlider slider = rows.Slider(new RectInt(layout.SliderX, top, layout.SliderWidth, PixelSlider.PreferredHeight), 0, VolumeScale.Steps, draft.VolumeStep(channel), step => OnVolumeChanged(channel, step));
            rows.Label(new RectInt(layout.HighX, top, layout.HighWidth, height), SettingsTexts.High, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            if (channel != VolumeChannel.Music)
            {
                SliderReleaseRelay.Attach(slider, () => sound.Play(UiSound.Notify));
            }

            return slider;
        }

        private void OnVolumeChanged(VolumeChannel channel, int step)
        {
            draft.SetVolumeStep(channel, step);
            if (channel == VolumeChannel.Master)
            {
                mute.SetIsOn(draft.IsMuted, false);
            }

            changed();
        }

        private void OnMuteChanged(bool muted)
        {
            draft.SetMuted(muted);
            sliders[(int)VolumeChannel.Master].SetValue(draft.VolumeStep(VolumeChannel.Master), false);
            changed();
        }

        private static VolumeRowLayout MeasureLayout(PixelKit kit, int rowWidth)
        {
            PixelLabelStyle regular = kit.Text();
            PixelLabelStyle small = kit.Text(PixelFontStyle.Small);
            int labelWidth = 0;
            foreach (VolumeChannel channel in Channels)
            {
                labelWidth = Mathf.Max(labelWidth, Measure(regular, SettingsTexts.VolumeLabel(channel)));
            }

            return new VolumeRowLayout(labelWidth, Measure(small, SettingsTexts.Low), Measure(small, SettingsTexts.High), rowWidth);
        }

        private static int Measure(PixelLabelStyle style, string text)
        {
            return PixelText.MeasureWidth(style.Font, style.PixelSize, Mnemonic.Parse(text).Plain);
        }
    }
}
