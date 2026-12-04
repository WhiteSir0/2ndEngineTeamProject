namespace SSW.UserSelect
{
    internal static class NetworkTexts
    {
        public const string MapTitleFormat = "학교 네트워크 - {0} 컴퓨터";
        public const string NodeLabelFormat = "노드 {0}(&{0})";
        public const string ShopLabel = "상점(&S)";
        public const string BossLabel = "최종(&B)";
        public const string StateLocked = "잠김";
        public const string StateOpen = "진입 가능";
        public const string StateDone = "완료";
        public const string BattleTitle = "전투 노드";
        public const string BattleBody = "웨이브로 몰려오는 적을 모두 처치하십시오.";
        public const string CaptureTitle = "기믹 노드";
        public const string CaptureBody = "고정된 창을 타고 암호화된 창에 올라서서 복호화하십시오.";
        public const string ShopTitle = "상점 노드";
        public const string ShopBody = "레벨로 프로그램을 설치하고 체력을 회복합니다.";
        public const string BossTitle = "보스 노드";
        public const string BossBody = "이 컴퓨터의 관리자 권한을 무너뜨리십시오.";
        public const string DangerFormat = "위험도 {0}";
        public const string BattleReward = "보상: 웨이브마다 레벨 +1";
        public const string CaptureReward = "보상: 레벨 +3";
        public const string BossReward = "보상: 웨이브 +1, 관리자 +5";
        public const string ShopReward = "방문은 한 번만 할 수 있습니다.";
        public const string WalletFormat = "보유 레벨 {0}  ·  체력 {1}/{2}";
        public const string EnterButton = "침입(&E)";
        public const string OpenShopButton = "열기(&E)";
        public const string CloseButton = "닫기(&C)";
        public const string LockedMessage = "이전 노드를 먼저 완료하십시오.";
        public const string DoneMessage = "이미 완료한 노드입니다.";

        public const string ShopWindowTitleFormat = "프로그램 추가/제거 - {0} 상점";
        public const string ShopHeader = "설치할 프로그램을 고르십시오.";
        public const string ShopHint = "설치한 프로그램은 전투 중 숫자 키나 아이콘 더블클릭으로 실행합니다.";
        public const string CostFormat = "레벨 {0}";
        public const string InstallButton = "설치";
        public const string InstalledLabel = "설치됨";
        public const string HealName = "체력 회복";
        public const string HealSummaryFormat = "체력을 {0} 회복합니다. 방문당 한 번.";
        public const string HealButton = "회복";
        public const string HealDoneLabel = "회복함";
        public const string BuyTitle = "구매 확인";
        public const string BuyBodyFormat = "{0} - 레벨 {1}\n\n정말 구매하시겠습니까?\n구매 후 잔액 : {2} 레벨";
        public const string LeaveShopButton = "나가기(&X)";
        public const string LeaveShopTitle = "상점 나가기";
        public const string LeaveShopBody = "상점을 나가면 이 컴퓨터의 상점은 다시 열 수 없습니다.\n\n나가시겠습니까?";
        public const string SaveFailedFormat = "기록 파일({0})에 쓸 수 없습니다.";

        public static string Danger(int level)
        {
            return string.Format(DangerFormat, new string('★', level) + new string('☆', 4 - level));
        }
    }
}
