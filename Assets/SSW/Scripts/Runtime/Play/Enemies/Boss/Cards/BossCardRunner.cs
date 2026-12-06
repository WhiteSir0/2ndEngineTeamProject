using System;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    internal sealed class BossCardRunner
    {
        private const float ResolvedHoldSeconds = 1.45f;
        private static readonly Color ClearColor = new Color32(0x55, 0xFF, 0xFF, 0xFF);
        private static readonly Color SurviveClearColor = new Color32(0xFF, 0xFF, 0x55, 0xFF);

        private readonly Playfield field;
        private readonly IPlayActor owner;
        private readonly BossCardStrip strip;
        private readonly PatternDeclaration declaration;
        private readonly int maxHealth;
        private readonly float activeDamageScale;
        private IBossCard[] cards = Array.Empty<IBossCard>();
        private IBossCard active;
        private RunnerState state;
        private int nextIndex;
        private int chunkTotal;
        private int chunkRemaining;
        private float elapsed;
        private float resolvedTimer;
        private bool midWindupRing;

        public BossCardRunner(Playfield field, IPlayActor owner, int maxHealth, int stripTopOffset, float activeDamageScale, PatternDeclaration declaration)
        {
            this.field = field;
            this.owner = owner;
            this.declaration = declaration;
            this.maxHealth = maxHealth;
            this.activeDamageScale = activeDamageScale;
            strip = new BossCardStrip(field, stripTopOffset);
        }

        private enum RunnerState
        {
            Idle,
            Windup,
            Running
        }

        public bool IsActive => active != null;
        public bool IsWindup => state == RunnerState.Windup;
        public bool IsRunning => state == RunnerState.Running;
        public bool IsSurviveActive => active != null && active.Spec.IsSurvive;
        public bool IsInvulnerable => state == RunnerState.Windup || (state == RunnerState.Running && active.Spec.IsSurvive);
        public float DamageScale => IsInvulnerable ? 0f : state == RunnerState.Running ? activeDamageScale : 1f;
        public float CardElapsed => elapsed;

        public void SetCards(IBossCard[] list)
        {
            cards = list;
            nextIndex = 0;
        }

        public Vector2 DesiredCenter(Rect area)
        {
            return active.Anchor(area);
        }

        public int ClampDamage(int currentHealth, int incomingDamage, bool bypass)
        {
            if (bypass)
            {
                return incomingDamage;
            }

            if (IsInvulnerable)
            {
                return 0;
            }

            if (state == RunnerState.Running)
            {
                int capped = Mathf.Min(incomingDamage, chunkRemaining);
                if (HasPendingSurvive() && currentHealth - capped <= 0)
                {
                    return Mathf.Max(0, currentHealth - 1);
                }

                return capped;
            }

            if (nextIndex < cards.Length)
            {
                int threshold = Mathf.Max(1, Mathf.RoundToInt(maxHealth * cards[nextIndex].Spec.TriggerRatio));
                if (currentHealth > threshold && currentHealth - incomingDamage < threshold)
                {
                    return currentHealth - threshold;
                }

                if (HasPendingSurvive() && currentHealth - incomingDamage <= 0)
                {
                    return Mathf.Max(0, currentHealth - 1);
                }
            }

            return incomingDamage;
        }

        public bool TryTrigger(float healthRatio, Vector2 bossCenter, bool canTrigger)
        {
            if (!canTrigger || active != null || nextIndex >= cards.Length)
            {
                return false;
            }

            BossCardSpec spec = cards[nextIndex].Spec;
            if (healthRatio > spec.TriggerRatio + 0.0001f)
            {
                return false;
            }

            active = cards[nextIndex++];
            state = RunnerState.Windup;
            elapsed = 0f;
            resolvedTimer = 0f;
            midWindupRing = false;
            chunkTotal = spec.IsSurvive ? 0 : Mathf.Max(1, Mathf.RoundToInt(maxHealth * spec.HealthChunkRatio));
            chunkRemaining = chunkTotal;

            field.RequestDismissEnemies(owner);
            field.Rings.Burst(bossCenter, spec.AccentColor, 112f, 16f, spec.WindupSeconds);
            field.Rings.Burst(bossCenter, Color.white, 14f, 88f, 0.36f);
            field.Shake(spec.IsSurvive ? 4.5f : 3.4f, spec.IsSurvive ? 0.4f : 0.28f);
            if (spec.IsSurvive)
            {
                field.SlowMo(0.45f, 0.18f);
            }

            field.Play(UiSound.Error);
            strip.ShowWindup(spec.Header, spec.Duration, spec.IsSurvive, 0f);
            declaration.Show(spec.Declaration);
            return true;
        }

        public bool RecordDamage(int appliedDamage, Vector2 bossCenter)
        {
            if (state != RunnerState.Running || active.Spec.IsSurvive || appliedDamage <= 0)
            {
                return false;
            }

            chunkRemaining -= appliedDamage;
            if (chunkRemaining > 0)
            {
                return false;
            }

            Complete(BossCardOutcome.Cleared, bossCenter);
            return true;
        }

        public BossCardOutcome Tick(float deltaTime, Vector2 origin)
        {
            strip.Follow(field.World.Area);
            if (active == null)
            {
                if (resolvedTimer > 0f)
                {
                    resolvedTimer -= deltaTime;
                    if (resolvedTimer <= 0f)
                    {
                        strip.Hide();
                    }
                }

                return BossCardOutcome.None;
            }

            BossCardSpec spec = active.Spec;
            elapsed += deltaTime;
            if (state == RunnerState.Windup)
            {
                if (!midWindupRing && elapsed >= spec.WindupSeconds * 0.5f)
                {
                    midWindupRing = true;
                    field.Rings.Burst(origin, spec.AccentColor, 76f, 12f, spec.WindupSeconds * 0.5f);
                }

                strip.ShowWindup(spec.Header, spec.Duration, spec.IsSurvive, elapsed);
                if (elapsed >= spec.WindupSeconds)
                {
                    state = RunnerState.Running;
                    elapsed = 0f;
                    active.Begin(field, origin);
                    field.Rings.Burst(origin, spec.AccentColor, 12f, 120f, 0.42f);
                    field.Play(spec.IsSurvive ? UiSound.Alarm : UiSound.Shockwave);
                    strip.ShowActive(spec.Header, spec.Duration, spec.Duration, 1f, spec.IsSurvive);
                }

                return BossCardOutcome.Continued;
            }

            float remaining = Mathf.Max(0f, spec.Duration - elapsed);
            if (remaining <= 0f)
            {
                BossCardOutcome outcome = spec.IsSurvive ? BossCardOutcome.Survived : BossCardOutcome.TimedOut;
                Complete(outcome, origin);
                return outcome;
            }

            active.Tick(field, origin, elapsed, deltaTime);
            float chunkRatio = spec.IsSurvive ? 1f : Mathf.Clamp01(chunkRemaining / (float)chunkTotal);
            strip.ShowActive(spec.Header, remaining, spec.Duration, chunkRatio, spec.IsSurvive);
            return BossCardOutcome.Continued;
        }

        public void Abort()
        {
            active = null;
            state = RunnerState.Idle;
            resolvedTimer = 0f;
            strip.Hide();
            field.Danmaku.CancelAll();
            field.Lasers.CancelAll();
        }

        public void Dispose()
        {
            strip.Destroy();
        }

        private bool HasPendingSurvive()
        {
            for (int i = nextIndex; i < cards.Length; i++)
            {
                if (cards[i].Spec.IsSurvive)
                {
                    return true;
                }
            }

            return false;
        }

        private void Complete(BossCardOutcome outcome, Vector2 center)
        {
            BossCardSpec spec = active.Spec;
            active = null;
            state = RunnerState.Idle;
            elapsed = 0f;
            resolvedTimer = ResolvedHoldSeconds;

            field.CancelEnemyShots();
            strip.ShowResolved(spec.ClearedHeader);
            bool survived = outcome == BossCardOutcome.Survived;
            string callout = survived ? Mal.dodged : Mal.handled;
            field.Numbers.Show(center + new Vector2(0f, -14f), callout, survived ? SurviveClearColor : ClearColor);
            field.Rings.Burst(center, Color.white, 10f, 130f, 0.44f);
            field.Rings.Burst(center, spec.AccentColor, 16f, 96f, 0.36f);
            field.Sparks.Burst(center, Vector2.up, 20, 210f, Color.white, spec.AccentColor, 180f, 0.38f, 3);
            field.Shake(3.6f, 0.28f);
            field.Combo.Add(survived ? 8 : 5);
            field.Play(UiSound.PowerUp);
        }
    }
}
