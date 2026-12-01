using SSW.Core.Scenes;

namespace SSW.Title.Menu
{
    internal static class TitleMenuTexts
    {
        public const string NewGameItem = "새로 시작(&N)";
        public const string ContinueItem = "이어하기(&C)";
        public const string SettingsItem = "설정(&S)";
        public const string EraseItem = "기록 지우기(&D)";
        public const string RunItem = "실행(&R)...";
        public const string ShutdownItem = "종료(&U)...";

        public const string NewGameTitle = "새로 시작";
        public const string OverwriteQuestion = "기존 기록을 덮어쓰고 새로 시작하시겠습니까?\n지금까지 진행한 내용은 모두 사라집니다.";

        public const string ContinueTitle = "이어하기";
        public const string CorruptedFormat = "기록 파일이 손상되어 불러올 수 없습니다.\n손상된 파일은 다음 이름으로 옮겨 두었습니다.\n\n{0}";
        public const string SaveMissing = "저장된 기록을 찾을 수 없습니다.";

        public const string EraseTitle = "기록 지우기";
        public const string EraseQuestion = "정말 모든 기록을 지우시겠습니까?\n지운 기록은 되돌릴 수 없습니다.";
        public const string EraseDone = "기록을 지웠습니다.";

        public const string ShutdownTitle = "UIOS 종료";
        public const string ShutdownQuestion = "UIOS를 종료하시겠습니까?";

        public const string NotInstalled = "이 프로그램은 아직 설치되지 않았습니다.\n(다음 업데이트에서 만나요!)";
        public const string LaunchFailed = "프로그램을 실행할 수 없습니다.\n잠시 후에 다시 시도하십시오.";

        public const string ReadFailedFormat = "기록 파일({0})을 읽을 수 없습니다.\n파일이 다른 프로그램에서 사용 중인지 확인하십시오.";
        public const string WriteFailedFormat = "기록 파일({0})에 쓸 수 없습니다.\n디스크 공간이 충분한지, 쓰기 금지되어 있지 않은지\n확인하십시오.";
        public const string DeleteFailedFormat = "기록 파일({0})을 지울 수 없습니다.\n파일이 쓰기 금지되어 있지 않은지 확인하십시오.";

        public static string ProgramName(string sceneName)
        {
            switch (sceneName)
            {
                case SceneNames.Tutorial:
                    return "튜토리얼";
                case SceneNames.UserSelect:
                    return "사용자 선택";
                default:
                    return sceneName;
            }
        }
    }
}
