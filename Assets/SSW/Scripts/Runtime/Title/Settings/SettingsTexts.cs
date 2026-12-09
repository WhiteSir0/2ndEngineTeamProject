namespace SSW.Title.Settings
{
    internal static class SettingsTexts
    {
        public static readonly string[] Tabs = { Mal.soundtab, Mal.screentab, Mal.gametab };

        public static string VolumeLabel(VolumeChannel channel)
        {
            switch (channel)
            {
                case VolumeChannel.Music:
                    return Mal.bgmknob;
                case VolumeChannel.Effects:
                    return Mal.sfxknob;
                default:
                    return Mal.masterknob;
            }
        }

        public static string HelpFor(int tabIndex)
        {
            switch (tabIndex)
            {
                case SettingsTabs.Display:
                    return Mal.screenhelp;
                case SettingsTabs.Game:
                    return Mal.gamehelp;
                default:
                    return Mal.soundhelp;
            }
        }
    }

    internal static class SettingsTabs
    {
        public const int Sound = 0;
        public const int Display = 1;
        public const int Game = 2;
    }
}
