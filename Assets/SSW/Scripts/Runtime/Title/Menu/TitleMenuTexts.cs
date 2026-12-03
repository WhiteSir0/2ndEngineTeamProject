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
        public const string OverwriteQuestion = "기존 기록을 덮어쓰고 처음부터 할까요?\n이전 진행은 다 날아가요.";

        public const string ContinueTitle = "이어하기";
        public const string CorruptedFormat = "세이브 파일이 깨져서 못 읽었어요.\n깨진 파일은 아래 이름으로 옮겨 뒀습니다.\n\n{0}";
        public const string SaveMissing = "저장된 기록이 없어요.";

        public const string EraseTitle = "기록 지우기";
        public const string EraseQuestion = "진짜 다 지울까요?\n지우면 복구 못 해요.";
        public const string EraseDone = "기록을 깨끗이 지웠어요.";

        public const string ShutdownTitle = "UIOS 종료";
        public const string ShutdownQuestion = "UIOS를 끌까요?";

        public const string NotInstalled = "아직 안 깔린 프로그램이에요.";
        public const string LaunchFailed = "실행에 실패했어요. 다시 해 보세요.";

        public const string ReadFailedFormat = "세이브({0})를 못 읽었어요.\n다른 프로그램이 잡고 있는지 확인해 보세요.";
        public const string WriteFailedFormat = "세이브({0})를 못 썼어요.\n디스크 공간이나 권한을 확인해 보세요.";
        public const string DeleteFailedFormat = "세이브({0})를 못 지웠어요.\n쓰기 금지 상태인지 확인해 보세요.";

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
