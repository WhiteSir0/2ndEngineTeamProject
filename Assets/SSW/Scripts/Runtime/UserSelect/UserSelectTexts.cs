namespace SSW.UserSelect
{
    internal static class UserSelectTexts
    {
        public const string Brand = "UIOS 98";
        public const string Title = "어느 컴퓨터부터 털어 볼까?";
        public const string Subtitle = "선생님 PC 하나씩 먹고 교장실까지 가 보자.";
        public const string Hint = "방향키로 고르고 Enter";
        public const string Start = "시작(&S)";
        public const string PowerTip = "전원";

        public const string StatusLocked = "잠김";
        public const string StatusCaptured = "점령 끝";
        public const string StatusProgressFormat = "노드 {0}/{1}";

        public const string VolumeItem = "볼륨(&V)";
        public const string LogoffItem = "로그오프(&L)";
        public const string ShutdownItem = "종료(&U)...";

        public const string LockedHintFormat = "{0} PC부터 먼저 점령해야 열려요.";
        public const string LockedFirstHint = "튜토리얼부터 끝내고 오세요.";

        public const string ProgramTitle = "사용자 선택";
        public const string ComputerTitleFormat = "{0} PC";
        public const string NotInstalledFormat = "{0} PC 침입 툴이 아직 안 깔렸어요.";
        public const string TutorialRequired = "튜토리얼 먼저 끝내고 오세요!";
        public const string CorruptedFormat = "세이브 파일이 깨져서 못 불러왔어요.\n깨진 파일은 여기로 옮겨 뒀습니다.\n\n{0}";
        public const string ReadFailedFormat = "세이브({0})를 못 읽었어요.\n다른 프로그램이 쓰고 있는지 확인해 보세요.";
        public const string WriteFailedFormat = "세이브({0}) 저장에 실패했어요.\n디스크 용량이나 읽기 전용인지 확인해 보세요.";
        public const string LaunchFailed = "실행이 안 돼요. 잠깐 뒤 다시 해 보세요.";

        public const string ShutdownTitle = "UIOS 종료";
        public const string ShutdownQuestion = "진짜 끌까요?";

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
