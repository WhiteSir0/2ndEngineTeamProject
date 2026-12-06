using UnityEngine;

namespace SSW.Play
{
    internal static class BossCardTexts
    {
        public const string MorphShapeShiftDeclaration = Mal.cardopen + Mal.prefabbroke + Mal.cardclose;
        public const string MorphCloneLoopDeclaration = Mal.cardopen + Mal.infiniteinst + Mal.cardclose;
        public const string SingerLullabyDeclaration = Mal.cardopen + Mal.outofrange + Mal.cardclose;
        public const string SingerStackDeclaration = Mal.cardopen + Mal.stackboom + Mal.cardclose;
        public const string SingerFeedbackDeclaration = Mal.cardopen + Mal.whiletrue + Mal.cardclose;
        public const string BearRegistryDeclaration = Mal.cardopen + Mal.nullref + Mal.cardclose;
        public const string BearHoneyLeakDeclaration = Mal.cardopen + Mal.gcleak + Mal.cardclose;
        public const string BearKernelPanicDeclaration = Mal.cardopen + Mal.framedrop + Mal.cardclose;
        public const string PrincipalLectureDeclaration = Mal.cardopen + Mal.lecture + Mal.cardclose;
        public const string PrincipalRuleReviseDeclaration = Mal.cardopen + Mal.rulerevise + Mal.cardclose;
        public const string PrincipalAssemblyDeclaration = Mal.cardopen + Mal.allstudents + Mal.cardclose;
        public const string PrincipalShutdownDeclaration = Mal.cardopen + Mal.forceshutdown + Mal.cardclose;
        public const string EditorPhysicsDeclaration = Mal.cardopen + Mal.physicsboom + Mal.cardclose;
        public const string EditorMissingDeclaration = Mal.cardopen + Mal.missingref + Mal.cardclose;
        public const string CodeLoopDeclaration = Mal.cardopen + Mal.foreverloop + Mal.cardclose;
        public const string CodeStackDeclaration = Mal.cardopen + Mal.stackcard + Mal.cardclose;
        public const string RiderCoroutineDeclaration = Mal.cardopen + Mal.dupcoroutine + Mal.cardclose;
        public const string RiderThreadDeclaration = Mal.cardopen + Mal.mainfreeze + Mal.cardclose;
        public const string PrinterSpoolerDeclaration = Mal.cardopen + Mal.spooler + Mal.cardclose;
        public const string PrinterJamChainDeclaration = Mal.cardopen + Mal.jamchain + Mal.cardclose;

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
