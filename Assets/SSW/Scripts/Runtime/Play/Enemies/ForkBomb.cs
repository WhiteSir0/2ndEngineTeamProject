using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class ForkBomb : BodyEnemy
    {
        private const float BodyWidth = 18f;
        private const float BodyHeight = 14f;
        private const int MaxHealth = 16;
        private const int ForkBounty = 1;
        private const float DriftSpeed = 32f;
        private const float JitterSpeed = 14f;
        private const float JitterFreqX = 5.2f;
        private const float JitterFreqY = 6.7f;
        private const float SplitIntervalMin = 4f;
        private const float SplitIntervalMax = 5.5f;
        private const float SplitRetryDelay = 1f;
        private const float SplitSeconds = 0.5f;
        private const float SplitOffsetX = 20f;
        private const int MaxActiveForks = 14;
        private const int ContactDamage = 5;
        private const float ContactCooldown = 0.6f;
        private const int SplitRingCount = 6;
        private const float SplitBulletSpeed = 56f;
        private const int DeathRingCount = 4;
        private const float DeathBulletSpeed = 54f;
        private const float IdleFps = 6f;
        private const string ForkText = "fork()!";
        private static readonly Color ForkColor = new Color32(0x78, 0xFF, 0x8C, 0xFF);

        private readonly float jitterPhase;
        private ForkState state = ForkState.Drift;
        private float splitTimer;
        private float contactCooldown;
        private bool isCopy;

        public ForkBomb(Playfield field, Vector2 feet, int facing)
            : base(field, "ForkBomb", new Vector2(BodyWidth, BodyHeight), feet, MaxHealth, facing)
        {
            jitterPhase = Random.Range(0f, Mathf.PI * 2f);
            splitTimer = NextSplitDelay();
        }

        private enum ForkState
        {
            Drift,
            Splitting
        }

        public override int Bounty => isCopy ? 0 : ForkBounty;

        protected override Vector2 ViewAnchor => state == ForkState.Splitting
            ? Body.Feet + new Vector2(Mathf.FloorToInt(StateTime * 28f) % 2 == 0 ? -1f : 1f, 0f)
            : Body.Feet;

        protected override void Think(float deltaTime)
        {
            contactCooldown = Mathf.Max(0f, contactCooldown - deltaTime);
            switch (state)
            {
                case ForkState.Drift:
                    DriftTowardPlayer();
                    splitTimer -= deltaTime;
                    if (splitTimer <= 0f)
                    {
                        TryBeginSplit();
                    }

                    break;
                case ForkState.Splitting:
                    Stop();
                    FacePlayer();
                    if (StateTime >= SplitSeconds)
                    {
                        CompleteSplit();
                    }

                    break;
            }

            HurtPlayerOnContact();
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            return state == ForkState.Splitting
                ? Clock.Once(sprites.ForkSplit, sprites.ForkSplit.Count / SplitSeconds)
                : Clock.Loop(sprites.ForkIdle, IdleFps);
        }

        protected override void OnDefeated()
        {
            if (isCopy)
            {
                return;
            }

            DanmakuField danmaku = Field.Danmaku;
            danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Green, Body.Center, danmaku.AngleTo(Body.Center) + 45f, DeathBulletSpeed), danmaku.Scaled(DeathRingCount));
        }

        private void DriftTowardPlayer()
        {
            Vector2 to = ToPlayer;
            FacePlayer();
            Vector2 chase = to.sqrMagnitude > 4f ? to.normalized * DriftSpeed : Vector2.zero;
            Vector2 jitter = new Vector2(
                Mathf.Sin(Clock.Time * JitterFreqX + jitterPhase),
                Mathf.Cos(Clock.Time * JitterFreqY + jitterPhase)) * JitterSpeed;
            Body.Velocity = chase + jitter;
        }

        private void TryBeginSplit()
        {
            if (Field.CountActive<ForkBomb>() >= MaxActiveForks)
            {
                splitTimer = SplitRetryDelay;
                return;
            }

            state = ForkState.Splitting;
            Enter();
            Field.Play(UiSound.Static);
        }

        private void CompleteSplit()
        {
            if (Field.CountActive<ForkBomb>() < MaxActiveForks)
            {
                Vector2 copyFeet = PickCopyFeet();
                Field.Spawn(new ForkBomb(Field, copyFeet, Facing) { isCopy = true });
                DanmakuField danmaku = Field.Danmaku;
                danmaku.Ring(DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Green, Body.Center, danmaku.AngleTo(Body.Center), SplitBulletSpeed), danmaku.Scaled(SplitRingCount));
                Field.Numbers.Show(new Vector2(Body.Center.x, Body.Top), ForkText, ForkColor);
            }

            splitTimer = NextSplitDelay();
            state = ForkState.Drift;
            Enter();
        }

        private Vector2 PickCopyFeet()
        {
            Rect area = Field.World.Area;
            float halfWidth = BodyWidth * 0.5f;
            int side = Random.value < 0.5f ? -1 : 1;
            float candidateX = Body.Feet.x + side * SplitOffsetX;
            if (candidateX < area.xMin + halfWidth || candidateX > area.xMax - halfWidth)
            {
                candidateX = Body.Feet.x - side * SplitOffsetX;
            }

            return new Vector2(
                Mathf.Clamp(candidateX, area.xMin + halfWidth, area.xMax - halfWidth),
                Mathf.Clamp(Body.Feet.y, area.yMin + BodyHeight, area.yMax));
        }

        private void HurtPlayerOnContact()
        {
            VirusPlayer player = Player;
            player.TryGraze(Body.Bounds);
            if (contactCooldown > 0f || player.IsInvulnerable || !Body.Bounds.Overlaps(player.Hurtbox))
            {
                return;
            }

            contactCooldown = ContactCooldown;
            player.TakeDamage(ContactDamage, Body.Center);
        }

        private static float NextSplitDelay()
        {
            return Random.Range(SplitIntervalMin, SplitIntervalMax);
        }
    }
}
