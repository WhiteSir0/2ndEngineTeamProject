namespace SSW.UserSelect
{
    internal static class NetworkTexts
    {
        public const string MapTitleFormat = "학교 네트워크 - {0} PC";
        public const string NodeLabelFormat = "노드 {0}(&{0})";
        public const string ShopLabel = "상점(&S)";
        public const string BossLabel = "보스(&B)";
        public const string StateLocked = "잠김";
        public const string StateOpen = "열림";
        public const string StateDone = "클리어";
        public const string BattleTitle = "전투 노드";
        public const string BattleBody = "몰려오는 프로세스 싹 밀어 버리기.";
        public const string CaptureTitle = "복호화 노드";
        public const string CaptureBody = "기밀 문서 창 안에서 버티며 암호 풀기.";
        public const string ShopTitle = "상점";
        public const string ShopBody = "레벨 써서 새 .exe 설치하고 체력 회복.";
        public const string BossTitle = "보스전";
        public const string BossBody = "이 컴퓨터 관리자 권한 뺏기!";
        public const string DangerFormat = "위험도 {0}";
        public const string BattleReward = "보상: 웨이브당 레벨 +1";
        public const string CaptureReward = "보상: 레벨 +3";
        public const string BossReward = "보상: 웨이브 +1, 보스 +5";
        public const string ShopReward = "컴퓨터당 한 번만 입장 가능";
        public const string WalletFormat = "레벨 {0}  |  체력 {1}/{2}";
        public const string EnterButton = "침입(&E)";
        public const string OpenShopButton = "열기(&E)";
        public const string CloseButton = "닫기(&C)";
        public const string LockedMessage = "이전 노드부터 깨고 오세요.";
        public const string ShopRequiredMessage = "상점을 먼저 들르고 오세요.";
        public const string DoneMessage = "이미 깬 노드예요.";

        public const string ShopWindowTitleFormat = "프로그램 상점 - {0}";
        public const string ShopHeader = "깔아 둘 프로그램을 골라 보세요.";
        public const string ShopHint = "전투 중 숫자 키(1~9)나 바탕화면 아이콘으로 바로 실행!";
        public const string CostFormat = "Lv.{0}";
        public const string InstallButton = "설치";
        public const string InstalledLabel = "설치됨";
        public const string HealName = "체력 회복";
        public const string HealSummaryFormat = "체력 +{0} 회복 (방문당 1회)";
        public const string HealButton = "회복";
        public const string HealDoneLabel = "회복 끝";
        public const string BuyTitle = "설치 확인";
        public const string BuyBodyFormat = "{0} (Lv.{1})\n\n바로 설치할까요?\n남는 레벨: {2}";
        public const string LeaveShopButton = "나가기(&X)";
        public const string LeaveShopTitle = "상점 나가기";
        public const string LeaveShopBody = "나가면 이 PC 상점은 다시 못 열어요.\n그래도 나갈까요?";
        public const string SaveFailedFormat = "세이브({0}) 저장 실패.";

        public static string Danger(int level)
        {
            return string.Format(DangerFormat, new string('★', level) + new string('☆', 4 - level));
        }
    }
}
