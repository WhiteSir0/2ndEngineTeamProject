using UnityEngine;

namespace SSW.Play
{
    internal static class BossCardTexts
    {
        public const string BadgeException = "0E";
        public const string BadgeSurvive = "생존";
        public const string BadgeCleared = "OK";
        public const string ClearedCallout = "예외 처리됨!";
        public const string SurvivedCallout = "예외 회피!";
        public const string InvulnerableCallout = "무적 예외!";
        public const string BannerActiveText = "치명적 예외 발생! 탄막 회피!";
        public const string BannerSurviveText = "무적 상태! 끝까지 버텨!";
        public const string BannerClearedText = "예외 처리됨!";
        public const string PrincipalSurviveDoneLine = "시... 시스템이...\n버텨냈다고?!";
        public const string PrincipalCardLine = "치명적 예외 가동!\n피할 수 있겠나?!";
        public const string PrincipalSurviveLine = "강제 종료 카운트다운!\n무적이다, 버텨 봐라!";

        private const string ExceptionPrefix = "치명적 예외 0E: ";
        private const string ClearedPrefix = "예외 처리됨 - ";
        private const string SurvivedPrefix = "예외 회피 - ";
        private const string DeclarationOpen = "예외「";
        private const string DeclarationClose = "」";

        public const string MorphShapeShiftName = "형태 변환 오류";
        public const string MorphShapeShiftHeader = ExceptionPrefix + MorphShapeShiftName;
        public const string MorphShapeShiftCleared = ClearedPrefix + MorphShapeShiftName;
        public const string MorphShapeShiftDeclaration = DeclarationOpen + MorphShapeShiftName + DeclarationClose;

        public const string MorphCloneLoopName = "복제 무한 루프";
        public const string MorphCloneLoopHeader = ExceptionPrefix + MorphCloneLoopName;
        public const string MorphCloneLoopCleared = ClearedPrefix + MorphCloneLoopName;
        public const string MorphCloneLoopDeclaration = DeclarationOpen + MorphCloneLoopName + DeclarationClose;

        public const string SingerLullabyName = "자장가 버퍼 오버플로";
        public const string SingerLullabyHeader = ExceptionPrefix + SingerLullabyName;
        public const string SingerLullabyCleared = ClearedPrefix + SingerLullabyName;
        public const string SingerLullabyDeclaration = DeclarationOpen + SingerLullabyName + DeclarationClose;

        public const string SingerStackName = "음표 스택 붕괴";
        public const string SingerStackHeader = ExceptionPrefix + SingerStackName;
        public const string SingerStackCleared = ClearedPrefix + SingerStackName;
        public const string SingerStackDeclaration = DeclarationOpen + SingerStackName + DeclarationClose;

        public const string SingerFeedbackName = "하울링 피드백 루프";
        public const string SingerFeedbackHeader = ExceptionPrefix + SingerFeedbackName;
        public const string SingerFeedbackCleared = ClearedPrefix + SingerFeedbackName;
        public const string SingerFeedbackDeclaration = DeclarationOpen + SingerFeedbackName + DeclarationClose;

        public const string BearRegistryName = "광선 레지스트리 손상";
        public const string BearRegistryHeader = ExceptionPrefix + BearRegistryName;
        public const string BearRegistryCleared = ClearedPrefix + BearRegistryName;
        public const string BearRegistryDeclaration = DeclarationOpen + BearRegistryName + DeclarationClose;

        public const string BearHoneyLeakName = "꿀단지 메모리 누수";
        public const string BearHoneyLeakHeader = ExceptionPrefix + BearHoneyLeakName;
        public const string BearHoneyLeakCleared = ClearedPrefix + BearHoneyLeakName;
        public const string BearHoneyLeakDeclaration = DeclarationOpen + BearHoneyLeakName + DeclarationClose;

        public const string BearKernelPanicName = "과열 커널 패닉";
        public const string BearKernelPanicHeader = ExceptionPrefix + BearKernelPanicName;
        public const string BearKernelPanicCleared = ClearedPrefix + BearKernelPanicName;
        public const string BearKernelPanicDeclaration = DeclarationOpen + BearKernelPanicName + DeclarationClose;

        public const string PrincipalLectureName = "훈화 무한 반복";
        public const string PrincipalLectureHeader = ExceptionPrefix + PrincipalLectureName;
        public const string PrincipalLectureCleared = ClearedPrefix + PrincipalLectureName;
        public const string PrincipalLectureDeclaration = DeclarationOpen + PrincipalLectureName + DeclarationClose;

        public const string PrincipalRuleReviseName = "교칙 전면 개정";
        public const string PrincipalRuleReviseHeader = ExceptionPrefix + PrincipalRuleReviseName;
        public const string PrincipalRuleReviseCleared = ClearedPrefix + PrincipalRuleReviseName;
        public const string PrincipalRuleReviseDeclaration = DeclarationOpen + PrincipalRuleReviseName + DeclarationClose;

        public const string PrincipalAssemblyName = "전교생 집합";
        public const string PrincipalAssemblyHeader = ExceptionPrefix + PrincipalAssemblyName;
        public const string PrincipalAssemblyCleared = ClearedPrefix + PrincipalAssemblyName;
        public const string PrincipalAssemblyDeclaration = DeclarationOpen + PrincipalAssemblyName + DeclarationClose;

        public const string PrincipalShutdownName = "강제 시스템 종료";
        public const string PrincipalShutdownHeader = ExceptionPrefix + PrincipalShutdownName;
        public const string PrincipalShutdownCleared = SurvivedPrefix + PrincipalShutdownName;
        public const string PrincipalShutdownDeclaration = DeclarationOpen + PrincipalShutdownName + DeclarationClose;

        public const string DefragCollapseName = "클러스터 붕괴";
        public const string DefragCollapseHeader = ExceptionPrefix + DefragCollapseName;
        public const string DefragCollapseCleared = ClearedPrefix + DefragCollapseName;
        public const string DefragCollapseDeclaration = DeclarationOpen + DefragCollapseName + DeclarationClose;

        public const string DefragBadSectorName = "배드 섹터 확산";
        public const string DefragBadSectorHeader = ExceptionPrefix + DefragBadSectorName;
        public const string DefragBadSectorCleared = ClearedPrefix + DefragBadSectorName;
        public const string DefragBadSectorDeclaration = DeclarationOpen + DefragBadSectorName + DeclarationClose;

        public const string CdRepeatName = "무한 반복 재생";
        public const string CdRepeatHeader = ExceptionPrefix + CdRepeatName;
        public const string CdRepeatCleared = ClearedPrefix + CdRepeatName;
        public const string CdRepeatDeclaration = DeclarationOpen + CdRepeatName + DeclarationClose;

        public const string CdUnderrunName = "버퍼 언더런";
        public const string CdUnderrunHeader = ExceptionPrefix + CdUnderrunName;
        public const string CdUnderrunCleared = ClearedPrefix + CdUnderrunName;
        public const string CdUnderrunDeclaration = DeclarationOpen + CdUnderrunName + DeclarationClose;

        public const string ModemRunawayName = "핸드셰이크 폭주";
        public const string ModemRunawayHeader = ExceptionPrefix + ModemRunawayName;
        public const string ModemRunawayCleared = ClearedPrefix + ModemRunawayName;
        public const string ModemRunawayDeclaration = DeclarationOpen + ModemRunawayName + DeclarationClose;

        public const string ModemOverloadName = "회선 과부하";
        public const string ModemOverloadHeader = ExceptionPrefix + ModemOverloadName;
        public const string ModemOverloadCleared = ClearedPrefix + ModemOverloadName;
        public const string ModemOverloadDeclaration = DeclarationOpen + ModemOverloadName + DeclarationClose;

        public const string PrinterSpoolerName = "스풀러 과부하";
        public const string PrinterSpoolerHeader = ExceptionPrefix + PrinterSpoolerName;
        public const string PrinterSpoolerCleared = ClearedPrefix + PrinterSpoolerName;
        public const string PrinterSpoolerDeclaration = DeclarationOpen + PrinterSpoolerName + DeclarationClose;

        public const string PrinterJamChainName = "용지 걸림 연쇄";
        public const string PrinterJamChainHeader = ExceptionPrefix + PrinterJamChainName;
        public const string PrinterJamChainCleared = ClearedPrefix + PrinterJamChainName;
        public const string PrinterJamChainDeclaration = DeclarationOpen + PrinterJamChainName + DeclarationClose;

        private const int MaxTenths = 600;
        private static readonly string[] TimerLabels = BuildTimerLabels();

        public static int TimerTenthIndex(float seconds)
        {
            return Mathf.Clamp(Mathf.CeilToInt(seconds * 10f), 0, MaxTenths);
        }

        public static string TimerText(int tenthIndex)
        {
            return TimerLabels[Mathf.Clamp(tenthIndex, 0, MaxTenths)];
        }

        private static string[] BuildTimerLabels()
        {
            string[] table = new string[MaxTenths + 1];
            for (int i = 0; i <= MaxTenths; i++)
            {
                int whole = i / 10;
                int frac = i % 10;
                table[i] = whole.ToString("00") + "." + frac.ToString();
            }

            return table;
        }
    }
}
