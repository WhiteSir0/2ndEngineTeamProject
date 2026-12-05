namespace SSW.Play
{
    internal static class ProgramBossTexts
    {
        public const string HungSuffix = " (응답 없음)";
        public const string HungStatus = "프로그램이 응답하지 않습니다";
        public const string CrashStatus = "잘못된 연산을 수행했으므로 종료됩니다.";
        public const string WeakSpotCallout = "[X] 명중!";
        public const string BreakCallout = "BREAK!";
        public const string BreakBanner = "응답 없음! 지금 몰아쳐!";
        public const string RestBanner = "다음 작업 대기 중…";
        public const string SafeGapCallout = "안전!";
        public const string LockCallout = "고정!";

        private const string DefragSign = "조각모음「";
        private const string CdSign = "음반「";
        private const string ModemSign = "통신「";
        private const string PrinterSign = "인쇄「";
        private const string SignClose = "」";

        public const string DefragTitle = "드라이브 C 조각 모음 중";
        public const string DefragEntry = "조각 모음 시작! 블록 정리 중";
        public const string DefragDefeat = "조각 모음이 취소되었습니다.";
        public const string DefragProgressFormat = "조각 모음 중… {0}%";
        public const string DefragIdleStatus = "드라이브 C의 클러스터 확인 중";
        public const string DefragEjectBanner = "블록 방출! 빈 칸으로 빠져";
        public const string DefragEjectStatus = "조각난 블록을 밀어내는 중";
        public const string DefragRainBanner = "컬럼 강하! 흰 줄은 빈 클러스터";
        public const string DefragRainStatus = "열 단위로 다시 쓰는 중";
        public const string DefragShuffleBanner = "클러스터 재배치! 멈추면 날아온다";
        public const string DefragShuffleStatus = "클러스터 재배치 중";
        public const string DefragReadHeadBanner = "판독 헤드 스캔! 초록 틈으로 빠져";
        public const string DefragReadHeadStatus = "판독 헤드 예열 중…";
        public const string DefragReadHeadFireStatus = "판독 헤드 행 스캔 중";
        public const string DefragSectorBanner = "섹터 검사 빔! 고정되면 비켜";
        public const string DefragSectorStatus = "섹터 조준 중…";
        public const string DefragSectorFireStatus = "불량 섹터 레이저 검사 중";
        public const string DefragFragmentBanner = "파일 조각화! 멈춘 블록이 터진다";
        public const string DefragFragmentStatus = "파일을 조각내는 중";
        public const string DefragLatticeBanner = "클러스터 격자! 마름모 틈에 숨어";
        public const string DefragLatticeStatus = "클러스터 격자 정렬 중";
        public const string DefragEjectPattern = DefragSign + "블록 방출" + SignClose;
        public const string DefragReadHeadPattern = DefragSign + "판독 헤드" + SignClose;
        public const string DefragRainPattern = DefragSign + "컬럼 강하" + SignClose;
        public const string DefragSectorPattern = DefragSign + "섹터 검사" + SignClose;
        public const string DefragShufflePattern = DefragSign + "클러스터 재배치" + SignClose;
        public const string DefragFragmentPattern = DefragSign + "파일 조각화" + SignClose;
        public const string DefragLatticePattern = DefragSign + "클러스터 격자" + SignClose;

        public const string CdTitle = "CD 플레이어";
        public const string CdEntry = "재생 버튼 눌렀다! 끝까지 듣고 가";
        public const string CdDefeat = "디스크를 꺼냈습니다.";
        public const string CdArtist = "아티스트: 학교 방송부";
        public const string CdAlbum = "제목: 반복 재생 CD";
        public const string CdIdleStatus = "총 재생 시간: 45:12 m:s";
        public const string CdSpiralBanner = "회전 재생! 나선 틈을 따라 돌아";
        public const string CdSpiralStatus = "트랙 재생 중";
        public const string CdNoteBanner = "음표 링! 링 사이 빈틈 노려";
        public const string CdNoteStatus = "음표 출력 중";
        public const string CdSkipBanner = "트랙 건너뛰기! 점선 창 조심";
        public const string CdSkipStatus = "다음 트랙으로 건너뛰는 중";
        public const string CdPickupBanner = "픽업 레이저 회전! 틈 따라 돌아";
        public const string CdPickupStatus = "광학 픽업 출력 상승 중…";
        public const string CdPickupFireStatus = "픽업 레이저 회전 중";
        public const string CdSeekBanner = "트랙 탐색 스윕! 양옆이나 위로 피해";
        public const string CdSeekStatus = "탐색 헤드 정렬 중…";
        public const string CdSeekFireStatus = "트랙 탐색 빔 조사 중";
        public const string CdRewindBanner = "되감기! 멈췄다가 몰려온다";
        public const string CdRewindStatus = "트랙 되감는 중";
        public const string CdEqualizerBanner = "이퀄라이저! 바닥 표시 사이로";
        public const string CdEqualizerStatus = "음장 효과 적용 중";
        public const string CdSpiralPattern = CdSign + "회전 재생" + SignClose;
        public const string CdPickupPattern = CdSign + "픽업 레이저" + SignClose;
        public const string CdNotePattern = CdSign + "음표 링" + SignClose;
        public const string CdSeekPattern = CdSign + "트랙 탐색" + SignClose;
        public const string CdSkipPattern = CdSign + "트랙 건너뛰기" + SignClose;
        public const string CdRewindPattern = CdSign + "되감기" + SignClose;
        public const string CdEqualizerPattern = CdSign + "이퀄라이저" + SignClose;

        public const string ModemTitle = "학교망에 연결 중";
        public const string ModemEntry = "삐- 지지직- 연결 시도 중!";
        public const string ModemDefeat = "연결이 끊어졌습니다.";
        public const string ModemTarget = "연결 대상: 교무실 서버";
        public const string ModemCancel = "취소";
        public const string ModemIdleStatus = "사용자 이름과 암호 확인 중";
        public const string ModemNoiseBanner = "핸드셰이크 잡음! 거품 사이로";
        public const string ModemNoiseStatus = "모뎀 협상 중";
        public const string ModemPacketBanner = "패킷 스트림! 줄 사이로 비켜";
        public const string ModemPacketStatus = "데이터 보내는 중";
        public const string ModemDropBanner = "연결 끊김 폭발! 멀리 떨어져";
        public const string ModemDropStatus = "회선이 불안정합니다";
        public const string ModemDialBanner = "회선 연결 빔! 신호 고정 조심";
        public const string ModemDialStatus = "반송파 동기화 중…";
        public const string ModemDialFireStatus = "고출력 회선 연결됨";
        public const string ModemFanBanner = "패킷 빔 연사! 줄 사이로 피해";
        public const string ModemFanStatus = "패킷 버퍼 충전 중…";
        public const string ModemFanFireStatus = "분할 패킷 빔 송신 중";
        public const string ModemCarrierBanner = "반송파! 파형 바깥으로 돌아";
        public const string ModemCarrierStatus = "반송파 송출 중";
        public const string ModemRouterBanner = "라우터 폭주! 초록 고리 피해";
        public const string ModemRouterStatus = "경로 재설정 중";
        public const string ModemNoisePattern = ModemSign + "핸드셰이크" + SignClose;
        public const string ModemDialPattern = ModemSign + "회선 연결 빔" + SignClose;
        public const string ModemPacketPattern = ModemSign + "패킷 스트림" + SignClose;
        public const string ModemFanPattern = ModemSign + "패킷 빔 연사" + SignClose;
        public const string ModemDropPattern = ModemSign + "연결 끊김" + SignClose;
        public const string ModemCarrierPattern = ModemSign + "반송파" + SignClose;
        public const string ModemRouterPattern = ModemSign + "라우터 폭주" + SignClose;
        public const string ModemDropped = "상태: 연결 끊김!";
        public const string LedTx = "TX";
        public const string LedRx = "RX";
        public const string LedCd = "CD";
        public const string LedOh = "OH";

        public const string PrinterTitle = "교무실 레이저 프린터";
        public const string PrinterEntry = "인쇄 시작! 용지 넉넉함";
        public const string PrinterDefeat = "인쇄 작업이 취소되었습니다.";
        public const string PrinterIdleStatus = "대기 중인 문서 4개";
        public const string PrinterFeedBanner = "용지 공급! 큰 종이는 느리다";
        public const string PrinterFeedStatus = "용지 공급 중";
        public const string PrinterSweepBanner = "인쇄 헤드 스윕! 글자 사이 틈으로";
        public const string PrinterSweepStatus = "인쇄 중";
        public const string PrinterJamBanner = "용지 걸림! 터지기 전에 거리 벌려";
        public const string PrinterJamStatus = "용지 걸림! 프린터를 확인하세요";
        public const string PrinterHeadBeamBanner = "인쇄 헤드 빔! 창 아래 스윕 조심";
        public const string PrinterHeadBeamStatus = "레이저 드럼 예열 중…";
        public const string PrinterHeadBeamFireStatus = "하단 인쇄 헤드 출력 중";
        public const string PrinterScanBanner = "문서 스캔! 초록 틈으로 통과해";
        public const string PrinterScanStatus = "스캐너 램프 가열 중…";
        public const string PrinterScanFireStatus = "문서 상하 스캔 중";
        public const string PrinterFaxBanner = "팩스 수신! 빈 줄로 통과해";
        public const string PrinterFaxStatus = "팩스 수신 중";
        public const string PrinterMarginBanner = "여백 맞춤! 틈 안에서 토너 피해";
        public const string PrinterMarginStatus = "여백 맞추는 중";
        public const string PrinterFeedPattern = PrinterSign + "용지 공급" + SignClose;
        public const string PrinterHeadBeamPattern = PrinterSign + "헤드 빔" + SignClose;
        public const string PrinterSweepPattern = PrinterSign + "헤드 스윕" + SignClose;
        public const string PrinterScanPattern = PrinterSign + "문서 스캔" + SignClose;
        public const string PrinterJamPattern = PrinterSign + "용지 걸림" + SignClose;
        public const string PrinterFaxPattern = PrinterSign + "팩스 수신" + SignClose;
        public const string PrinterMarginPattern = PrinterSign + "여백 맞춤" + SignClose;
        public const string PrinterColumnName = "문서 이름";
        public const string PrinterColumnState = "상태";
        public const string PrinterColumnPages = "진행률";
        public const string PrinterPagesFormat = "{0}/99 쪽";
        public const string PrinterPrinting = "인쇄 중";
        public const string PrinterSpooling = "스풀 중";
        public const string PrinterWaiting = "대기";
        public const string PrinterJammed = "용지 걸림";

        public static readonly string[] CdMenu = { "디스크(&D)", "보기(&V)", "옵션(&O)", "도움말(&H)" };
        public static readonly string[] PrinterMenu = { "프린터(&P)", "문서(&D)", "보기(&V)", "도움말(&H)" };
        public static readonly string[] ModemBauds =
        {
            "상태: 연결 중… 2400 bps",
            "상태: 연결 중… 9600 bps",
            "상태: 연결 중… 14400 bps",
            "상태: 연결 중… 28800 bps",
            "상태: 연결 중… 33600 bps",
            "상태: 연결 중… 56000 bps"
        };
        public static readonly string[] PrinterDocuments = { "가정통신문.hwp", "기말고사 (최종).hwp", "출석부.xls", "바이러스 경고.doc" };
    }
}
