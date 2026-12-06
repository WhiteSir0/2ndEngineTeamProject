using UnityEngine;

namespace SSW.Play
{
    internal static class BossCardTexts
    {
        public const string MorphShapeShiftHeader = Mal.oops0e + Mal.prefabbroke;
        public const string MorphShapeShiftCleared = Mal.handledpre + Mal.prefabbroke;
        public const string MorphShapeShiftDeclaration = Mal.cardopen + Mal.prefabbroke + Mal.cardclose;

        public const string MorphCloneLoopHeader = Mal.oops0e + Mal.infiniteinst;
        public const string MorphCloneLoopCleared = Mal.handledpre + Mal.infiniteinst;
        public const string MorphCloneLoopDeclaration = Mal.cardopen + Mal.infiniteinst + Mal.cardclose;

        public const string SingerLullabyHeader = Mal.oops0e + Mal.outofrange;
        public const string SingerLullabyCleared = Mal.handledpre + Mal.outofrange;
        public const string SingerLullabyDeclaration = Mal.cardopen + Mal.outofrange + Mal.cardclose;

        public const string SingerStackHeader = Mal.oops0e + Mal.stackboom;
        public const string SingerStackCleared = Mal.handledpre + Mal.stackboom;
        public const string SingerStackDeclaration = Mal.cardopen + Mal.stackboom + Mal.cardclose;

        public const string SingerFeedbackHeader = Mal.oops0e + Mal.whiletrue;
        public const string SingerFeedbackCleared = Mal.handledpre + Mal.whiletrue;
        public const string SingerFeedbackDeclaration = Mal.cardopen + Mal.whiletrue + Mal.cardclose;

        public const string BearRegistryHeader = Mal.oops0e + Mal.nullref;
        public const string BearRegistryCleared = Mal.handledpre + Mal.nullref;
        public const string BearRegistryDeclaration = Mal.cardopen + Mal.nullref + Mal.cardclose;

        public const string BearHoneyLeakHeader = Mal.oops0e + Mal.gcleak;
        public const string BearHoneyLeakCleared = Mal.handledpre + Mal.gcleak;
        public const string BearHoneyLeakDeclaration = Mal.cardopen + Mal.gcleak + Mal.cardclose;

        public const string BearKernelPanicHeader = Mal.oops0e + Mal.framedrop;
        public const string BearKernelPanicCleared = Mal.handledpre + Mal.framedrop;
        public const string BearKernelPanicDeclaration = Mal.cardopen + Mal.framedrop + Mal.cardclose;

        public const string PrincipalLectureHeader = Mal.oops0e + Mal.lecture;
        public const string PrincipalLectureCleared = Mal.handledpre + Mal.lecture;
        public const string PrincipalLectureDeclaration = Mal.cardopen + Mal.lecture + Mal.cardclose;

        public const string PrincipalRuleReviseHeader = Mal.oops0e + Mal.rulerevise;
        public const string PrincipalRuleReviseCleared = Mal.handledpre + Mal.rulerevise;
        public const string PrincipalRuleReviseDeclaration = Mal.cardopen + Mal.rulerevise + Mal.cardclose;

        public const string PrincipalAssemblyHeader = Mal.oops0e + Mal.allstudents;
        public const string PrincipalAssemblyCleared = Mal.handledpre + Mal.allstudents;
        public const string PrincipalAssemblyDeclaration = Mal.cardopen + Mal.allstudents + Mal.cardclose;

        public const string PrincipalShutdownHeader = Mal.oops0e + Mal.forceshutdown;
        public const string PrincipalShutdownCleared = Mal.dodgedpre + Mal.forceshutdown;
        public const string PrincipalShutdownDeclaration = Mal.cardopen + Mal.forceshutdown + Mal.cardclose;

        public const string EditorPhysicsHeader = Mal.oops0e + Mal.physicsboom;
        public const string EditorPhysicsCleared = Mal.handledpre + Mal.physicsboom;
        public const string EditorPhysicsDeclaration = Mal.cardopen + Mal.physicsboom + Mal.cardclose;

        public const string EditorMissingHeader = Mal.oops0e + Mal.missingref;
        public const string EditorMissingCleared = Mal.handledpre + Mal.missingref;
        public const string EditorMissingDeclaration = Mal.cardopen + Mal.missingref + Mal.cardclose;

        public const string CodeLoopHeader = Mal.oops0e + Mal.foreverloop;
        public const string CodeLoopCleared = Mal.handledpre + Mal.foreverloop;
        public const string CodeLoopDeclaration = Mal.cardopen + Mal.foreverloop + Mal.cardclose;

        public const string CodeStackHeader = Mal.oops0e + Mal.stackcard;
        public const string CodeStackCleared = Mal.handledpre + Mal.stackcard;
        public const string CodeStackDeclaration = Mal.cardopen + Mal.stackcard + Mal.cardclose;

        public const string RiderCoroutineHeader = Mal.oops0e + Mal.dupcoroutine;
        public const string RiderCoroutineCleared = Mal.handledpre + Mal.dupcoroutine;
        public const string RiderCoroutineDeclaration = Mal.cardopen + Mal.dupcoroutine + Mal.cardclose;

        public const string RiderThreadHeader = Mal.oops0e + Mal.mainfreeze;
        public const string RiderThreadCleared = Mal.handledpre + Mal.mainfreeze;
        public const string RiderThreadDeclaration = Mal.cardopen + Mal.mainfreeze + Mal.cardclose;

        public const string PrinterSpoolerHeader = Mal.oops0e + Mal.spooler;
        public const string PrinterSpoolerCleared = Mal.handledpre + Mal.spooler;
        public const string PrinterSpoolerDeclaration = Mal.cardopen + Mal.spooler + Mal.cardclose;

        public const string PrinterJamChainHeader = Mal.oops0e + Mal.jamchain;
        public const string PrinterJamChainCleared = Mal.handledpre + Mal.jamchain;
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
