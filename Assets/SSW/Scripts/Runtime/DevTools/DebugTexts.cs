namespace SSW.DevTools
{
    internal static class DebugTexts
    {
        public const string Hotkey = "Ctrl+Shift+D";
        public const string TitleScene = "타이틀 바탕화면";
        public const string TutorialScene = "튜토리얼";
        public const string NetworkScene = "학교 네트워크";

        public const string BarButton = "디버그 모드";
        public const string BarTip = "시스템 디버거 (" + Hotkey + ")";
        public const string BarLocked = "잠겨 있습니다. [디버그 모드]를 눌러 관리자 암호를 입력하십시오.";
        public const string BarInvincible = "무적";
        public const string BarOneHit = "한 방";
        public const string BarNoCooldowns = "쿨타임 없음";
        public const string BarFreeze = "적 멈춤";
        public const string BarFast = "2배 속도";

        public const string LoginTitle = "디버그 모드";
        public const string LoginPrompt = "시스템 디버거를 쓰려면\n관리자 암호를 입력하십시오.";
        public const string LoginWrong = "암호가 올바르지 않습니다.\n다시 입력하십시오.";
        public const string PasswordLabel = "암호(&P):";
        public const string Ok = "확인";
        public const string Cancel = "취소";

        public const string ConsoleTitle = "시스템 디버거";
        public const string FooterFormat = "{0} · " + Hotkey + " 열기/닫기";
        public const string Close = "닫기";
        public static readonly string[] Tabs = { "능력", "적", "진행", "이동", "시스템" };

        public const string CheatGroup = "치트";
        public const string Invincible = "무적(&I)";
        public const string OneHitKill = "한 방 처치(&K)";
        public const string NoCooldowns = "쿨타임 없음(&C)";
        public const string MoveSpeed = "이동 속도";
        public const string JumpPower = "점프력";
        public const string HealthFormat = "체력 {0} / {1}";
        public const string NoBattle = "전투 화면이 아닙니다. 치트는 다음 전투에도 유지됩니다.";
        public const string Heal = "체력 회복(&H)";
        public const string Die = "즉사(&D)";

        public const string KillAll = "적 모두 처치(&A)";
        public const string FreezeEnemies = "적 멈춤(&F)";
        public const string EnemyCountFormat = "남은 적 {0}";
        public const string SpawnGroup = "적 소환";
        public const string SpawnOne = "소환(&S)";
        public const string SpawnFive = "5마리 소환(&5)";
        public static readonly string[] EnemyNames = { "파일 벌레", "오류 팝업", "보안 프로그램", "유니티 큐브", "라이더", "변신 젤리", "비주얼 스튜디오", "노래 풍선", "레이저 곰돌이", "동아리 사이트", "작업 관리자", "실시간 감시", "방화벽", "스팸 메일", "화면 보호기", "압축 파일", "fork 폭탄", "백신", "격리 드론" };

        public const string LevelsFormat = "저장된 레벨 {0}";
        public const string SceneGroup = "이 화면";
        public const string NoCommands = "이 화면에서 따로 쓸 명령이 없습니다.";
        public const string CaptureGroup = "점령 기록";
        public const string CaptureNext = "다음 컴퓨터 점령";
        public const string CaptureAll = "모두 점령";
        public const string ForgetCaptures = "기록 지우기";
        public const string ForgetQuestion = "점령 기록과 상점 방문 기록을 모두 지우시겠습니까?\n레벨과 프로그램은 그대로 남습니다.";
        public const string AllCaptured = "이미 모든 컴퓨터를 점령했습니다.";

        public const string SkipWave = "웨이브 건너뛰기";
        public const string ClearNode = "노드 즉시 클리어";
        public const string OfferCard = "증강 카드 받기";
        public const string LevelUp = "경험치 레벨 업";
        public const string InstallAll = "프로그램 모두 설치";
        public const string SkipTutorial = "튜토리얼 건너뛰기";

        public const string NodeGroup = "노드로 바로 가기";
        public static readonly string[] NodeNames = { "전투 1", "전투 2", "기믹", "보스" };
        public const string GoNode = "이동(&G)";
        public const string NodeNote = "노드로 이동하면 튜토리얼은 완료로 기록됩니다.";
        public const string SceneJumpGroup = "화면 이동";
        public const string GoTitle = "타이틀(&T)";
        public const string GoNetwork = "네트워크(&N)";
        public const string GoTutorial = "튜토리얼(&U)";

        public const string GameSpeed = "게임 속도";
        public const string Stopped = "정지";
        public const string NormalSpeed = "보통 속도(&R)";
        public const string ViewGroup = "표시";
        public const string ShowHitboxes = "히트박스 표시(&H)";
        public const string ShowFps = "FPS 표시(&F)";
        public const string SessionNote = "치트와 게임 속도는 디버그 모드를 끌 때까지\n모든 화면에 그대로 유지됩니다.";
        public const string LockDebug = "디버그 모드 끄기(&L)";

        public const string ScaleFormat = "{0:0.00}배";
        public const string BadgeTitle = "디버그";
        public const string BadgeInvincible = "무적";
        public const string BadgeOneHit = "한 방";
        public const string BadgeNoCooldowns = "쿨타임 없음";
        public const string BadgeFrozen = "적 멈춤";
        public const string BadgeMoveFormat = "이동 {0:0.00}배";
        public const string BadgeJumpFormat = "점프 {0:0.00}배";
        public const string BadgeSpeedFormat = "속도 {0:0.00}배";
        public const string BadgeFpsFormat = "{0} FPS";

        public const string SaveFailedFormat = "기록 파일({0})에 쓸 수 없습니다.";
        public const string TravelFailed = "지금은 화면을 옮길 수 없습니다.";

        public static string Scale(float value)
        {
            return string.Format(ScaleFormat, value);
        }
    }
}
