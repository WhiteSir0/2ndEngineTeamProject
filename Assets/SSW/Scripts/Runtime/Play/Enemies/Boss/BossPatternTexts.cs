namespace SSW.Play
{
    internal static class BossPatternTexts
    {
        private const string MorphSign = "복사「";
        private const string SingerSign = "노래「";
        private const string BearSign = "광선「";
        private const string PrincipalSign = "교장「";
        private const string SignClose = "」";

        public const string MorphCube = MorphSign + "큐브 비" + SignClose;
        public const string MorphSlam = MorphSign + "돌진 박치기" + SignClose;
        public const string MorphLaser = MorphSign + "곰돌이 빔" + SignClose;
        public const string MorphSweep = MorphSign + "컴파일 에러" + SignClose;
        public const string MorphSong = MorphSign + "풍선 메들리" + SignClose;
        public const string MorphBlob = MorphSign + "가짜 창 투하" + SignClose;
        public const string MorphMirror = MorphSign + "거울 레이저" + SignClose;
        public const string MorphTrident = MorphSign + "3분할 회전 빔" + SignClose;
        public const string MorphMarquee = MorphSign + "전체 선택" + SignClose;
        public const string MorphMarqueeBanner = "Ctrl+A 전체 선택! 초록 틈으로 빠져!";

        public const string SingerSong = SingerSign + "열창" + SignClose;
        public const string SingerLullaby = SingerSign + "자장가" + SignClose;
        public const string SingerHighNote = SingerSign + "고음 레이저" + SignClose;
        public const string SingerChord = SingerSign + "화음 레이저" + SignClose;
        public const string SingerPound = SingerSign + "꿈속 덮치기" + SignClose;
        public const string SingerCanon = SingerSign + "돌림노래" + SignClose;
        public const string SingerCanonBanner = "돌림노래~ 메아리 쪽도 조심!";
        public const string SingerStandby = SingerSign + "검은 화면 세레나데" + SignClose;
        public const string SingerStandbyBanner = "모니터 절전 모드~ 쉿, 소리로 들어 봐";
        public const string SingerStandbyWake = "화면 켜졌다! 앗, 들켰네?";

        public const string BearChest = BearSign + "가슴 메가 빔" + SignClose;
        public const string BearChart = BearSign + "주가 폭락" + SignClose;
        public const string BearRain = BearSign + "천장 레이저 비" + SignClose;
        public const string BearCross = BearSign + "포효 십자 빔" + SignClose;
        public const string BearCage = BearSign + "곰 우리" + SignClose;
        public const string BearCageBanner = "곰 우리 설치! 칸 안에서 버텨!";
        public const string BearCageFireBanner = "갇혔다! 화살 피해!";

        public const string PrincipalRule = PrincipalSign + "교칙 발표" + SignClose;
        public const string PrincipalStamp = PrincipalSign + "결재 도장" + SignClose;
        public const string PrincipalSpeech = PrincipalSign + "훈화 말씀" + SignClose;
        public const string PrincipalMic = PrincipalSign + "마이크 하울링" + SignClose;
        public const string PrincipalLockOn = PrincipalSign + "위반 감지" + SignClose;
        public const string PrincipalScan = PrincipalSign + "전원 차단" + SignClose;
        public const string PrincipalFinal = PrincipalSign + "전교생 하교" + SignClose;
        public const string PrincipalRollCall = PrincipalSign + "출석 부르기" + SignClose;
        public const string PrincipalRollCallBanner = "출석 부르겠습니다!\n불린 자리에서 날아간다!";
        public const string PrincipalTimetable = PrincipalSign + "빈틈없는 시간표" + SignClose;
        public const string PrincipalTimetableBanner = "가정통신문 배부!\n칸 안에서 틈을 노려!";
        public const string PrincipalTimetableRest = "종례 끝...\n종이 다 걷어 와";

        public static readonly string[] TimetableDays = { "월", "화", "수", "목", "금" };

        public static readonly string[] RollCallNumbers =
        {
            "1번!", "2번!", "3번!", "4번!", "5번!", "6번!", "7번!", "8번!",
            "9번!", "10번!", "11번!", "12번!", "13번!", "14번!", "15번!", "16번!"
        };
    }
}
