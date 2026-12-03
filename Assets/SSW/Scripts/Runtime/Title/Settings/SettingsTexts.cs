namespace SSW.Title.Settings
{
    internal static class SettingsTexts
    {
        public const string Title = "UIOS 98 등록 정보";

        public const string SoundTab = "소리(&S)";
        public const string DisplayTab = "화면(&D)";
        public const string GameTab = "게임(&G)";

        public const string Ok = "확인";
        public const string Cancel = "취소";
        public const string Apply = "적용(&A)";

        public const string SoundIntro = "UIOS 98의 소리 크기를 조절합니다.\n막대를 놓으면 소리를 미리 들려 줍니다.";
        public const string VolumeGroup = "볼륨";
        public const string MasterVolume = "전체 볼륨(&V):";
        public const string MusicVolume = "배경음(&B):";
        public const string EffectsVolume = "효과음(&E):";
        public const string Low = "낮음";
        public const string High = "높음";
        public const string Mute = "모두 음소거(&M)";

        public const string DisplayGroup = "표시 방법";
        public const string Fullscreen = "전체 화면으로 표시(&F)";
        public const string FullscreenTip = "[적용]이나 [확인]을 누르면 화면 방식이 바뀝니다.";
        public const string CrtFilter = "CRT 필터 사용(&C)";
        public const string CrtFilterTip = "옛날 브라운관처럼 주사선과 가장자리 그늘을 그립니다.";
        public const string ScreenShake = "화면 흔들림 효과(&H)";
        public const string ScreenShakeTip = "공격을 받거나 폭발이 일어날 때 화면을 흔듭니다.";

        public const string GameIntro = "게임 진행과 관련된 설정입니다.";
        public const string StartupGroup = "시작";
        public const string QuickBoot = "빠른 부팅 사용(&Q)";
        public const string QuickBootDescription = "BIOS 검사와 시작 화면을 짧게 줄여\n바탕 화면을 더 빨리 표시합니다.";
        public const string ExtraGroup = "기타";
        public const string ReplayTutorial = "튜토리얼 다시 보기(&T)";
        public const string ReplayTutorialTip = "튜토리얼을 마친 뒤에 사용할 수 있습니다.";
        public const string RestoreDefaults = "기본값 복원(&R)";
        public const string RestoreDefaultsTip = "모든 탭의 설정을 처음 상태로 되돌립니다.";

        public const string HelpTitle = "도움말";
        public const string SoundHelp = "볼륨 막대를 끌어 소리 크기를 조절합니다.\n막대를 놓으면 바뀐 크기로 소리를 들려 줍니다.";
        public const string DisplayHelp = "CRT 필터와 화면 흔들림은 바로 미리 보입니다.\n전체 화면은 [적용]을 눌러야 바뀝니다.";
        public const string GameHelp = "빠른 부팅은 다음에 UIOS 98을\n시작할 때부터 적용됩니다.";

        public const string SaveFailed = "설정을 저장할 수 없습니다.\n디스크 공간이 충분한지, 쓰기 금지되어 있지 않은지\n확인하십시오.";

        public static readonly string[] Tabs = { SoundTab, DisplayTab, GameTab };

        public static string VolumeLabel(VolumeChannel channel)
        {
            switch (channel)
            {
                case VolumeChannel.Music:
                    return MusicVolume;
                case VolumeChannel.Effects:
                    return EffectsVolume;
                default:
                    return MasterVolume;
            }
        }

        public static string HelpFor(int tabIndex)
        {
            switch (tabIndex)
            {
                case SettingsTabs.Display:
                    return DisplayHelp;
                case SettingsTabs.Game:
                    return GameHelp;
                default:
                    return SoundHelp;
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
