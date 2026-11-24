namespace SSW.UserSelect
{
    internal static class UserSelectTexts
    {
        public const string Brand = "UIOS 98";
        public const string Title = "해킹할 사용자를 선택하십시오.";
        public const string Subtitle = "선생님 컴퓨터를 하나씩 점령해 학교 네트워크를 손에 넣으십시오.";
        public const string Hint = "방향키로 사용자를 고르고 Enter 키를 누르십시오.";
        public const string Start = "시작(&S)";
        public const string PowerTip = "전원";

        public const string StatusLocked = "잠김";
        public const string StatusCaptured = "점령 완료";
        public const string StatusProgressFormat = "스테이지 {0}/{1}";

        public const string VolumeItem = "볼륨 조절(&V)";
        public const string LogoffItem = "로그오프(&L)";
        public const string ShutdownItem = "UIOS 종료(&U)...";

        public const string LockedHintFormat = "먼저 {0} 컴퓨터를 점령하십시오.";
        public const string LockedFirstHint = "먼저 튜토리얼을 완료하십시오.";

        public const string ProgramTitle = "사용자 선택";
        public const string ComputerTitleFormat = "{0} 컴퓨터";
        public const string NotInstalledFormat = "{0} 컴퓨터에 침입하는 프로그램은 아직 설치되지 않았습니다.\n(다음 업데이트에서 만나요!)";
        public const string TutorialRequired = "튜토리얼을 먼저 완료하십시오.";
        public const string CorruptedFormat = "기록 파일이 손상되어 불러올 수 없습니다.\n손상된 파일은 다음 이름으로 옮겨 두었습니다.\n\n{0}";
        public const string ReadFailedFormat = "기록 파일({0})을 읽을 수 없습니다.\n파일이 다른 프로그램에서 사용 중인지 확인하십시오.";
        public const string WriteFailedFormat = "기록 파일({0})에 쓸 수 없습니다.\n디스크 공간이 충분한지, 쓰기 금지되어 있지 않은지\n확인하십시오.";
        public const string LaunchFailed = "프로그램을 실행할 수 없습니다.\n잠시 후에 다시 시도하십시오.";

        public const string ShutdownTitle = "UIOS 종료";
        public const string ShutdownQuestion = "UIOS를 종료하시겠습니까?";

        public static string Status(bool unlocked, bool captured, int cleared)
        {
            if (captured)
            {
                return StatusCaptured;
            }

            return unlocked ? string.Format(StatusProgressFormat, cleared, TeacherComputers.StagesPerComputer) : StatusLocked;
        }

        public static string LockedHint(ComputerProgress progress, int index)
        {
            return index == 0 ? LockedFirstHint : string.Format(LockedHintFormat, progress.Computer(index - 1).Name);
        }
    }
}
