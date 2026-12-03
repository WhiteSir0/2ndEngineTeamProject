namespace SSW.Shell
{
    internal static class ShellTexts
    {
        public const string Start = "시작";
        public const string WelcomeTitle = "UIOS 98에 오신 것을 환영합니다";
        public const string WelcomeTitleForUserFormat = "{0}님, 환영합니다";
        public const string WelcomeBody = "여기를 눌러 시작하십시오.";

        public const string MyComputer = "내 컴퓨터";
        public const string MyDocuments = "내 문서";
        public const string RecycleBin = "휴지통";
        public const string Network = "네트워크 환경";
        public const string Readme = "읽어보세요.txt";
        public const string Virus = "바이러스.exe";

        public const string NetworkTrayTip = "학교 네트워크: 연결 안 됨";
        public const string VolumeTrayTip = "볼륨";
        public const string VolumeTitle = "볼륨";
        public const string Mute = "음소거(&M)";

        public const string ObjectCountFormat = "개체 {0}개";

        public const string MenuFile = "파일(&F)";
        public const string MenuEdit = "편집(&E)";
        public const string MenuView = "보기(&V)";
        public const string MenuSearch = "검색(&S)";
        public const string MenuHelp = "도움말(&H)";
        public const string MenuOpen = "열기(&O)";
        public const string MenuNew = "새로 만들기(&N)";
        public const string MenuOpenFile = "열기(&O)...";
        public const string MenuSave = "저장(&S)";
        public const string MenuExit = "끝내기(&X)";
        public const string MenuClose = "닫기(&C)";
        public const string MenuUndo = "실행 취소(&U)";
        public const string MenuCut = "잘라내기(&T)";
        public const string MenuCopy = "복사(&C)";
        public const string MenuPaste = "붙여넣기(&P)";
        public const string MenuSelectAll = "모두 선택(&A)";
        public const string MenuFind = "찾기(&F)...";
        public const string MenuLargeIcons = "큰 아이콘(&G)";
        public const string MenuSmallIcons = "작은 아이콘(&M)";
        public const string MenuEmptyBin = "휴지통 비우기(&B)";
        public const string MenuAboutNotepad = "메모장 정보(&A)";
        public const string MenuAboutUios = "UIOS 98 정보(&A)";
        public const string MenuDelete = "삭제(&D)";
        public const string MenuRename = "이름 바꾸기(&M)";
        public const string MenuArrange = "아이콘 정렬(&I)";
        public const string MenuRefresh = "새로 고침(&E)";
        public const string MenuNewItem = "새로 만들기(&W)";
        public const string MenuNewFolder = "폴더(&F)";
        public const string MenuNewText = "텍스트 문서(&T)";
        public const string MenuProperties = "등록 정보(&R)";

        public const string NotepadTitleFormat = "{0} - 메모장";
        public const string NotepadAboutTitle = "메모장 정보";
        public const string NotepadAbout = "UIOS 98 메모장\n버전 4.10.1998\n\n이 프로그램은 바이러스에 감염되지 않았습니다.\n(아마도요.)";
        public const string ReadOnlyFormat = "{0}은(는) 읽기 전용 파일입니다.\n\n변경 내용을 저장할 수 없습니다.";

        public const string UiosAboutTitle = "UIOS 98 정보";
        public const string UiosAbout = "UIOS 98\n버전 4.10.1998\n\n이 제품은 다음 사용자에게 사용이 허가되었습니다:\n학교 컴퓨터실";

        public const string FloppyDrive = "3½ 플로피 (A:)";
        public const string VirusDrive = "바이러스 (C:)";
        public const string CdDrive = "CD-ROM (D:)";
        public const string ControlPanel = "제어판";
        public const string DriveNotReadyFormat = "{0}\\에 액세스할 수 없습니다.\n\n장치가 준비되지 않았습니다.";
        public const string VirusDriveDenied = "C:\\에 액세스할 수 없습니다.\n\n액세스가 거부되었습니다.\n관리자 권한이 필요합니다… 아직은.";

        public const string HomeworkFile = "과제 최종 진짜최종.txt";
        public const string LunchFile = "급식표.txt";

        public const string NetworkConnectTitle = "네트워크에 연결";
        public const string NetworkConnecting = "\\\\\\\\학교서버에 연결하는 중입니다...";
        public const string NetworkChecking = "사용자 이름과 암호를 확인하는 중...";
        public const string NetworkStalled = "보안 프로그램을 확인하는 중...";
        public const string NetworkFailed = "\\\\\\\\학교서버에 액세스할 수 없습니다.\n\n아직 침입할 권한이 부족합니다.\n선생님 컴퓨터부터 하나씩 점령하십시오.";
        public const string Cancel = "취소";

        public const string DeleteTitle = "파일 삭제 오류";
        public const string DeleteFormat = "{0}을(를) 삭제할 수 없습니다.\n\n{1}";
        public const string DeleteSystem = "UIOS가 이 항목을 보호하고 있습니다.";
        public const string DeleteVirus = "프로그램이 실행 중입니다.\n바로 당신이요.";
        public const string DeleteRecycleBin = "휴지통을 휴지통에 버릴 수는 없습니다.";

        public const string NewItemTitle = "새로 만들기";
        public const string NewItemFailed = "새 항목을 만들 수 없습니다.\n\n디스크 공간이 부족합니다.\n(바이러스가 이미 다 차지했습니다.)";

        public const string ReadmeBody =
            "UIOS 98에 오신 것을 환영합니다.\n\n" +
            "당신은 학교 컴퓨터에 몰래 설치된\n" +
            "작은 바이러스입니다.\n" +
            "선생님들의 컴퓨터를 하나씩 해킹해\n" +
            "학교 네트워크를 점령하십시오.\n\n" +
            "[조작법]\n" +
            "A / D : 좌우 이동\n" +
            "Space : 점프\n" +
            "F / 클릭 : 기본 공격\n" +
            "왼쪽 Shift : 대시\n" +
            "S / ↓ : 창 아래로 내려가기\n" +
            "제목 표시줄 끌기 : 창 이동\n" +
            "숫자 키 / 아이콘 더블클릭 : 프로그램 실행\n" +
            "아이콘 끌기 : 아이콘 옮기기\n" +
            "Win 키 또는 Ctrl+Esc : 시작 메뉴\n\n" +
            "[만든 사람들]\n" +
            "송시우 - 개발\n" +
            "김은영 - 개발, VFX\n" +
            "김현규 - UI, VFX\n" +
            "정현준 - 사운드\n" +
            "박예진 - 기획\n\n" +
            "글꼴: 갈무리(Galmuri) by quiple\n" +
            "SIL Open Font License 1.1";

        public const string HomeworkBody =
            "정보 수행평가 보고서\n\n" +
            "주제: 컴퓨터 바이러스의 위험성\n\n" +
            "1. 출처를 알 수 없는 파일은 실행하지 않는다.\n" +
            "2. 특히 이름이 '바이러스.exe'인 파일은\n" +
            "   절대로, 절대로 실행하지 않는다.\n" +
            "3. 백신 프로그램을 항상 최신으로 유지한다.\n\n" +
            "결론: 우리 학교 컴퓨터는 안전하다.\n\n" +
            "(선생님 이번엔 진짜 최종입니다)";

        public const string LunchBody =
            "이번 주 급식표\n\n" +
            "월  규카츠, 도쿄 스테이크, 라무네\n" +
            "화  스파게티, 마늘빵, 스프\n" +
            "수  카레라이스, 깍두기, 요구르트\n" +
            "목  장어 오니기리, 우동, 김치\n" +
            "금  샌드위치, 치킨마요, 콘\n\n" +
            "※ 금요일 치킨마요는 1인 1개입니다.";
    }
}
