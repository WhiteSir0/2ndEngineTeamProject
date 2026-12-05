using UnityEngine;

namespace SSW.Play
{
    internal enum BossCardOutcome
    {
        None,
        Continued,
        Cleared,
        Survived,
        TimedOut
    }

    internal readonly struct BossCardSpec
    {
        public BossCardSpec(string header, string clearedHeader, string declaration, float triggerRatio, float healthChunkRatio, float duration, float windupSeconds, bool isSurvive, Color accentColor)
        {
            Header = header;
            ClearedHeader = clearedHeader;
            Declaration = declaration;
            TriggerRatio = triggerRatio;
            HealthChunkRatio = healthChunkRatio;
            Duration = duration;
            WindupSeconds = windupSeconds;
            IsSurvive = isSurvive;
            AccentColor = accentColor;
        }

        public string Header { get; }
        public string ClearedHeader { get; }
        public string Declaration { get; }
        public float TriggerRatio { get; }
        public float HealthChunkRatio { get; }
        public float Duration { get; }
        public float WindupSeconds { get; }
        public bool IsSurvive { get; }
        public Color AccentColor { get; }
    }

    internal interface IBossCard
    {
        BossCardSpec Spec { get; }
        Vector2 Anchor(Rect area);
        void Begin(Playfield field, Vector2 origin);
        void Tick(Playfield field, Vector2 origin, float elapsed, float deltaTime);
    }
}
