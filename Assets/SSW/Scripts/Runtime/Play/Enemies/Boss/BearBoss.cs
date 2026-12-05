using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class BearBoss : SpriteBoss
    {
        private const float ReadySeconds = 0.45f;
        private const float ChestWidth = 36f;
        private const float ChestWarnSeconds = 0.8f;
        private const float ChestChargeSeconds = 1.4f;
        private const float ChestSustainSeconds = 3.4f;
        private const float ChestFadeSeconds = 0.3f;
        private const float ChestLockLead = 0.4f;
        private const float ChestWindupSeconds = ChestWarnSeconds + ChestChargeSeconds;
        private const int ChestDamage = 12;
        private const float TurnStart = 14f;
        private const float TurnEnd = 34f;
        private const float ChestHeight = 22f;
        private const float EyeHeight = 30f;
        private const float OverloadSeconds = 2.6f;
        private const float SmokeSeconds = 1.9f;
        private const float SmokeInterval = 0.25f;
        private const float ReflectTick = 0.14f;
        private const float LaserBurstInterval = 0.3f;
        private const float LaserRingInterval = 1.1f;
        private const float WindupGap = 0.14f;
        private const float CallSeconds = 1.1f;
        private const int MaxSites = 2;
        private const float SiteInset = 10f;
        private const float SiteTop = 64f;
        private const float SitePhase = 1.7f;
        private const float GlideSeconds = 0.55f;
        private const float GlideHeight = 30f;
        private const int PatternCycle = 6;
        private const float EnragedRatio = 0.5f;
        private const float RainPoseSeconds = 0.6f;
        private const float RainWaveGap = 1.7f;
        private const int RainWaves = 2;
        private const int RainWavesEnraged = 3;
        private const float RainPitch = 68f;
        private const int MinRainColumns = 6;
        private const int MaxRainColumns = 10;
        private const float RainSafeReach = 150f;
        private const float RainWidth = 34f;
        private const float RainWarnSeconds = 0.75f;
        private const float RainChargeSeconds = 0.75f;
        private const float RainSustainSeconds = 0.55f;
        private const float RainMarkGap = 0.28f;
        private const float RainFanInterval = 1.1f;
        private const float CrossPoseSeconds = 0.7f;
        private const int CrossArms = 4;
        private const int CrossSweeps = 2;
        private const float CrossSweepGap = 2.6f;
        private const float CrossSwing = 45f;
        private const float CrossWidth = 18f;
        private const float CrossWarnSeconds = 0.6f;
        private const float CrossChargeSeconds = 0.8f;
        private const float CrossSustainSeconds = 1.8f;
        private const float CrossHintReach = 48f;
        private const int CrossHintSparks = 6;
        private const float CrossHintSpeed = 140f;
        private const float CrossFadeSeconds = 0.25f;
        private const float CagePoseSeconds = 0.7f;
        private const float CageHalfWidth = 74f;
        private const float CageHalfHeight = 62f;
        private const float CageEdge = 12f;
        private const float CageWidth = 10f;
        private const float CageWarnSeconds = 0.8f;
        private const float CageChargeSeconds = 0.5f;
        private const float CageSustainSeconds = 3.6f;
        private const float CageFadeSeconds = 0.25f;
        private const float CageArrowInterval = 0.6f;
        private const float CageArrowIntervalEnraged = 0.45f;
        private const int CageArrows = 3;
        private const float CageArrowSpread = 20f;
        private const float CageArrowSpeed = 84f;
        private const float CageRingInterval = 1.2f;
        private const int CageRing = 10;
        private const float CageRingSpeed = 56f;
        private const string EntryText = "곰돌이 등장!";
        private const string ReadyText = "노려보는 중...";
        private const string ChargeText = "가슴 빔 충전 99% (창으로 막아!)";
        private const string FireText = "메가 빔 발사! 창으로 반사!";
        private const string MirrorText = "내 레이저잖아!! 과부하!";
        private const string OverloadText = "과부하!! 연기 난다!";
        private const string SmokeText = "과열됐다... 잠깐 쉼";
        private const string CallText = "동아리 사이트 호출!";
        private const string MoveText = "자리 옮기는 중";
        private static readonly Color ChestColor = new Color32(0xFF, 0x60, 0x48, 0xFF);
        private static readonly Color RainColor = new Color32(0xFF, 0xC8, 0x30, 0xFF);
        private static readonly Color SafeColor = new Color32(0x60, 0xF0, 0x80, 0xFF);
        private static readonly Color CrossColor = new Color32(0xFF, 0x90, 0x30, 0xFF);

        private readonly SteeredLaser laser;
        private readonly LaserWindup windup;
        private readonly IBossAttack chart;
        private BearState state = BearState.Relocate;
        private int cycle;
        private int sitesCalled;
        private float puff;
        private float reflectTick;
        private float burstTimer;
        private float ringTimer;
        private float burstSpin;
        private int chargePulse;
        private int waves;
        private int safeColumn;
        private float markTimer;
        private float crossTurn;

        public BearBoss(Playfield field, EnemySpawner spawner, string title, int maxHealth)
            : base(field, spawner, "BearBoss", title, maxHealth, new Vector2(40f, 50f))
        {
            laser = new SteeredLaser(field, "BearChestMirror");
            windup = new LaserWindup(field);
            chart = new ChartCrashAttack(field);
            SetCards(BearBossCards.Create());
            Say(EntryText, BossMood.Calm);
        }

        private enum BearState
        {
            Relocate,
            Ready,
            Charge,
            Fire,
            Overload,
            Smoke,
            Chart,
            Call,
            Rain,
            Cross,
            Cage
        }

        protected override IReadOnlyList<Sprite> DieFrames => Field.Sprites.BearBossDie;

        private Vector2 Eyes => Body.Feet + new Vector2(0f, -EyeHeight);
        private Vector2 Chest => Body.Feet + new Vector2(0f, -ChestHeight);
        private int PlannedWaves => HealthRatio <= EnragedRatio ? RainWavesEnraged : RainWaves;

        protected override void Think(float deltaTime)
        {
            switch (state)
            {
                case BearState.Relocate:
                    Begin(BearState.Ready, ReadyText, BossMood.Calm, BossGuard.Normal);
                    break;
                case BearState.Ready:
                    FacePlayer();
                    if (StateTime >= ReadySeconds)
                    {
                        NextPattern();
                    }

                    break;
                case BearState.Charge:
                    TickCharge(deltaTime);
                    break;
                case BearState.Fire:
                    TickFire(deltaTime);
                    break;
                case BearState.Overload:
                    Smoke(deltaTime);
                    if (StateTime >= OverloadSeconds)
                    {
                        Relocate();
                    }

                    break;
                case BearState.Smoke:
                    Smoke(deltaTime);
                    if (StateTime >= SmokeSeconds)
                    {
                        Relocate();
                    }

                    break;
                case BearState.Chart:
                    FacePlayer();
                    if (chart.Tick(deltaTime, Hurtbox))
                    {
                        Relocate();
                    }

                    break;
                case BearState.Call:
                    if (StateTime >= CallSeconds)
                    {
                        CallSites();
                        Relocate();
                    }

                    break;
                case BearState.Rain:
                    TickRain(deltaTime);
                    break;
                case BearState.Cross:
                    TickCross(deltaTime);
                    break;
                case BearState.Cage:
                    TickCage(deltaTime);
                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            if (IsCardActive)
            {
                return IsCardWindup ? Clock.Loop(sprites.BearBossPattern, 8f) : sprites.BearBossPattern[sprites.BearBossPattern.Count - 1];
            }

            switch (state)
            {
                case BearState.Charge:
                    return FrameClock.AtProgress(sprites.BearBossPattern, StateTime / ChestWindupSeconds);
                case BearState.Rain:
                    return FrameClock.AtProgress(sprites.BearBossPattern, StateTime / RainPoseSeconds);
                case BearState.Cross:
                    return FrameClock.AtProgress(sprites.BearBossPattern, StateTime / CrossPoseSeconds);
                case BearState.Cage:
                    return FrameClock.AtProgress(sprites.BearBossPattern, StateTime / CagePoseSeconds);
                case BearState.Fire:
                    return sprites.BearBossPattern[sprites.BearBossPattern.Count - 1];
                case BearState.Call:
                    return Clock.Loop(sprites.BearBossPattern, 5f);
                case BearState.Overload:
                case BearState.Smoke:
                    return sprites.BearBossIdle[0];
                default:
                    return Clock.Loop(sprites.BearBossIdle, 5f);
            }
        }

        protected override void OnHurt(int damage, bool isCounter)
        {
            if (state == BearState.Fire && isCounter && StateTime >= 0.4f)
            {
                laser.Cancel();
                puff = 0f;
                Field.Play(UiSound.Error);
                Field.Shake(3f, 0.3f);
                Begin(BearState.Overload, MirrorText, BossMood.Exposed, BossGuard.Exposed);
            }
        }

        protected override void OnBreakStart()
        {
            laser.Cancel();
            chart.Cancel();
            Say(OverloadText, BossMood.Exposed);
        }

        protected override void OnBreakEnd()
        {
            Relocate();
        }

        protected override void OnCardStarted()
        {
            laser.Cancel();
            chart.Cancel();
        }

        protected override void OnCardEnded()
        {
            Relocate();
        }

        protected override void OnDefeated()
        {
            laser.Cancel();
            chart.Cancel();
        }

        protected override void OnDispose()
        {
            laser.Destroy();
            chart.Dispose();
        }

        private void Begin(BearState next, string text, BossMood mood, BossGuard guard)
        {
            state = next;
            Guard = guard;
            Enter();
            Say(text, mood);
        }

        private void Relocate()
        {
            Begin(BearState.Relocate, MoveText, BossMood.Calm, BossGuard.Normal);
            GlideTo(PickArenaSpot(), GlideSeconds, GlideHeight);
        }

        private void NextPattern()
        {
            int pattern = cycle % PatternCycle;
            cycle++;
            if (pattern == PatternCycle - 1 && Field.CountActive<ClubSite>() >= MaxSites)
            {
                pattern = 0;
            }

            switch (pattern)
            {
                case 0:
                    BeginChest();
                    break;
                case 1:
                    Begin(BearState.Chart, chart.Message, BossMood.Danger, BossGuard.Normal);
                    Declare(BossPatternTexts.BearChart);
                    chart.Begin(Hurtbox);
                    break;
                case 2:
                    BeginRain();
                    break;
                case 3:
                    BeginCross();
                    break;
                case 4:
                    BeginCage();
                    break;
                default:
                    Begin(BearState.Call, CallText, BossMood.Calm, BossGuard.Normal);
                    Field.Play(UiSound.Alarm);
                    break;
            }
        }

        private void BeginChest()
        {
            FacePlayer();
            chargePulse = 0;
            windup.Reset();
            LaserShot shot = LaserShot.Of(DanmakuTint.Red, Chest, 0f, ChestWidth)
                .Hurting(ChestDamage)
                .Timed(ChestWarnSeconds, ChestChargeSeconds, ChestSustainSeconds, ChestFadeSeconds)
                .Marked();
            laser.Charge(in shot, ChestLockLead);
            Begin(BearState.Charge, ChargeText, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.BearChest);
            Field.Play(UiSound.Alarm);
        }

        private void TickCharge(float deltaTime)
        {
            FacePlayer();
            Vector2 chest = Chest;
            laser.Tick(deltaTime, chest, TurnStart);
            windup.Gather(chest, ChestColor, 30f + 50f * Mathf.Clamp01(StateTime / ChestWindupSeconds), WindupGap, deltaTime);
            EmitChargePulse();
            if (laser.IsFiring)
            {
                reflectTick = 0f;
                burstTimer = 0.18f;
                ringTimer = 0.55f;
                windup.Pose(chest, ChestColor, 72f);
                Begin(BearState.Fire, FireText, BossMood.Danger, BossGuard.Normal);
            }
            else if (!laser.IsAlive)
            {
                Relocate();
            }
        }

        private void TickFire(float deltaTime)
        {
            laser.Tick(deltaTime, Chest, Mathf.Lerp(TurnStart, TurnEnd, StateTime / ChestSustainSeconds));
            EmitLaserDanmaku(deltaTime);
            if (laser.IsMirrored)
            {
                reflectTick -= deltaTime;
                if (reflectTick <= 0f)
                {
                    reflectTick = ReflectTick;
                    TakeHit(new Hit(Field.Player.Stats.Scaled(1.3f), Chest, Vector2.zero, 28f, true));
                    if (IsDefeated || IsBroken || IsCardActive || state != BearState.Fire)
                    {
                        return;
                    }
                }
            }

            if (!laser.IsFiring)
            {
                puff = 0f;
                Begin(BearState.Smoke, SmokeText, BossMood.Exposed, BossGuard.Exposed);
            }
        }

        private void BeginRain()
        {
            waves = 0;
            safeColumn = -1;
            markTimer = 0f;
            burstTimer = RainFanInterval;
            windup.Reset();
            Begin(BearState.Rain, BossLaserTexts.BearRain, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.BearRain);
            Field.Play(UiSound.Alarm);
        }

        private void TickRain(float deltaTime)
        {
            FacePlayer();
            Rect area = Field.World.Area;
            int columns = RainColumns(area);
            float pitch = area.width / columns;
            float nextAt = RainPoseSeconds + waves * RainWaveGap;
            if (waves < PlannedWaves && StateTime >= nextAt - RainPoseSeconds)
            {
                windup.Gather(Eyes, RainColor, 46f, WindupGap, deltaTime);
                if (StateTime >= nextAt)
                {
                    FireRainWave(area, columns, pitch);
                }
            }

            if (safeColumn >= 0 && Beams.IsBusy)
            {
                MarkSafeColumn(area, pitch, deltaTime);
            }

            EmitRainFan(deltaTime);
            if (waves >= PlannedWaves && !Beams.IsBusy)
            {
                puff = 0f;
                Begin(BearState.Smoke, SmokeText, BossMood.Exposed, BossGuard.Exposed);
            }
        }

        private static int RainColumns(Rect area)
        {
            return Mathf.Clamp(Mathf.RoundToInt(area.width / RainPitch), MinRainColumns, MaxRainColumns);
        }

        private void FireRainWave(Rect area, int columns, float pitch)
        {
            waves++;
            safeColumn = PickSafeColumn(area, columns, pitch);
            markTimer = 0f;
            for (int i = 0; i < columns; i++)
            {
                if (i == safeColumn)
                {
                    continue;
                }

                Vector2 top = new Vector2(area.xMin + (i + 0.5f) * pitch, area.yMin);
                LaserShot drop = LaserShot.Of(DanmakuTint.Yellow, top, 90f, RainWidth)
                    .Fixed()
                    .Timed(RainWarnSeconds, RainChargeSeconds, RainSustainSeconds, LaserShot.DefaultFade);
                Beams.Fire(in drop);
            }

            windup.Pose(Eyes, RainColor, 56f);
            Field.Numbers.Show(new Vector2(area.xMin + (safeColumn + 0.5f) * pitch, area.yMax - 34f), BossLaserTexts.SafeCallout, SafeColor);
            Field.Play(UiSound.Warning);
        }

        private int PickSafeColumn(Rect area, int columns, float pitch)
        {
            int playerColumn = Mathf.Clamp(Mathf.FloorToInt((Player.Body.Center.x - area.xMin) / pitch), 0, columns - 1);
            int reach = Mathf.Max(1, Mathf.FloorToInt(RainSafeReach / pitch));
            int step = Random.Range(1, reach + 1) * (Random.value < 0.5f ? -1 : 1);
            int pick = playerColumn + step;
            if (pick < 0 || pick >= columns)
            {
                pick = playerColumn - step;
            }

            pick = Mathf.Clamp(pick, 0, columns - 1);
            return pick == safeColumn ? Mathf.Clamp(playerColumn - step, 0, columns - 1) : pick;
        }

        private void MarkSafeColumn(Rect area, float pitch, float deltaTime)
        {
            markTimer -= deltaTime;
            if (markTimer > 0f)
            {
                return;
            }

            markTimer = RainMarkGap;
            float x = area.xMin + (safeColumn + 0.5f) * pitch;
            Field.Rings.Burst(new Vector2(x, area.yMax - 14f), SafeColor, pitch * 0.9f, 8f, RainMarkGap * 1.4f);
            Field.Rings.Burst(new Vector2(x, area.center.y), SafeColor, pitch * 0.6f, 6f, RainMarkGap * 1.4f);
        }

        private void EmitRainFan(float deltaTime)
        {
            burstTimer -= deltaTime;
            if (burstTimer > 0f)
            {
                return;
            }

            burstTimer = RainFanInterval;
            DanmakuField danmaku = Field.Danmaku;
            Vector2 eyes = Eyes;
            DanmakuShot arrows = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Orange, eyes, danmaku.AngleTo(eyes), 82f);
            danmaku.Fan(in arrows, danmaku.Scaled(3), 24f);
            Field.Play(UiSound.Shoot);
        }

        private void BeginCross()
        {
            FacePlayer();
            waves = 0;
            crossTurn = Random.value < 0.5f ? 1f : -1f;
            windup.Reset();
            Begin(BearState.Cross, BossLaserTexts.BearCross, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.BearCross);
            Field.Play(UiSound.Alarm);
        }

        private void TickCross(float deltaTime)
        {
            FacePlayer();
            Vector2 chest = Chest;
            float nextAt = CrossPoseSeconds + waves * CrossSweepGap;
            if (waves < CrossSweeps && StateTime >= nextAt - CrossPoseSeconds)
            {
                windup.Gather(chest, CrossColor, 54f, WindupGap, deltaTime);
                if (StateTime >= nextAt)
                {
                    FireCross(chest);
                }
            }

            if (waves >= CrossSweeps && !Beams.IsBusy)
            {
                puff = 0f;
                Begin(BearState.Smoke, SmokeText, BossMood.Exposed, BossGuard.Exposed);
            }
        }

        private void FireCross(Vector2 chest)
        {
            waves++;
            float swing = crossTurn * CrossSwing;
            float first = Field.Danmaku.AngleTo(chest) + 45f;
            for (int i = 0; i < CrossArms; i++)
            {
                float angle = first + i * 90f;
                LaserShot arm = LaserShot.Of(DanmakuTint.Orange, chest, angle, CrossWidth)
                    .Sweeping(angle + swing)
                    .Timed(CrossWarnSeconds, CrossChargeSeconds, CrossSustainSeconds, CrossFadeSeconds);
                Beams.Attach(in arm, Body.Center);
                HintSweep(chest, angle, crossTurn);
            }

            Say(crossTurn > 0f ? BossLaserTexts.BearCrossClockwise : BossLaserTexts.BearCrossCounter, BossMood.Danger);
            crossTurn = -crossTurn;
            windup.Pose(chest, CrossColor, 80f);
            DanmakuField danmaku = Field.Danmaku;
            DanmakuShot rice = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Yellow, chest, first + 45f, 58f).Hurting(5);
            danmaku.Ring(in rice, danmaku.Scaled(8));
            Field.Play(UiSound.Warning);
        }

        private void BeginCage()
        {
            FacePlayer();
            waves = 0;
            windup.Reset();
            Begin(BearState.Cage, BossPatternTexts.BearCageBanner, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.BearCage);
            Field.Play(UiSound.Alarm);
        }

        private void TickCage(float deltaTime)
        {
            FacePlayer();
            if (waves == 0)
            {
                windup.Gather(Chest, ChestColor, 50f, WindupGap, deltaTime);
                if (StateTime >= CagePoseSeconds)
                {
                    BuildCage();
                }

                return;
            }

            if (Beams.IsFiring)
            {
                EmitCageDanmaku(deltaTime);
            }

            if (!Beams.IsBusy)
            {
                puff = 0f;
                Begin(BearState.Smoke, SmokeText, BossMood.Exposed, BossGuard.Exposed);
            }
        }

        private void BuildCage()
        {
            waves = 1;
            burstTimer = 0f;
            ringTimer = CageRingInterval * 0.5f;
            Rect area = Field.World.Area;
            Vector2 player = Player.Body.Center;
            float x = Mathf.Clamp(player.x, area.xMin + CageEdge + CageHalfWidth, area.xMax - CageEdge - CageHalfWidth);
            float y = Mathf.Clamp(player.y, area.yMin + CageEdge + CageHalfHeight, area.yMax - CageEdge - CageHalfHeight);
            LaserShot post = LaserShot.Of(DanmakuTint.Red, new Vector2(x - CageHalfWidth, area.yMin), 90f, CageWidth)
                .Fixed()
                .Timed(CageWarnSeconds, CageChargeSeconds, CageSustainSeconds, CageFadeSeconds);
            LaserShot bar = post.At(new Vector2(area.xMin, y - CageHalfHeight)).Toward(0f);
            Beams.Fire(in post);
            Beams.Fire(post.At(new Vector2(x + CageHalfWidth, area.yMin)));
            Beams.Fire(in bar);
            Beams.Fire(bar.At(new Vector2(area.xMin, y + CageHalfHeight)));
            windup.Pose(Chest, ChestColor, 64f);
            Say(BossPatternTexts.BearCageFireBanner, BossMood.Danger);
            Field.Play(UiSound.Warning);
        }

        private void EmitCageDanmaku(float deltaTime)
        {
            DanmakuField danmaku = Field.Danmaku;
            Vector2 eyes = Eyes;
            burstTimer -= deltaTime;
            if (burstTimer <= 0f)
            {
                burstTimer = HealthRatio <= EnragedRatio ? CageArrowIntervalEnraged : CageArrowInterval;
                DanmakuShot arrows = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Orange, eyes, danmaku.AngleTo(eyes), CageArrowSpeed);
                danmaku.Fan(in arrows, danmaku.Scaled(CageArrows), CageArrowSpread);
                Field.Play(UiSound.Shoot);
            }

            ringTimer -= deltaTime;
            if (ringTimer <= 0f)
            {
                ringTimer = CageRingInterval;
                burstSpin = Mathf.Repeat(burstSpin + 13f, 360f);
                DanmakuShot rice = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Yellow, eyes, burstSpin, CageRingSpeed).Hurting(5);
                danmaku.Ring(in rice, danmaku.Scaled(CageRing));
            }
        }

        private void HintSweep(Vector2 chest, float angle, float turn)
        {
            float radians = angle * Mathf.Deg2Rad;
            float ahead = (angle + 90f * turn) * Mathf.Deg2Rad;
            Vector2 tip = chest + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * CrossHintReach;
            Vector2 tangent = new Vector2(Mathf.Cos(ahead), Mathf.Sin(ahead));
            Field.Sparks.Burst(tip, tangent, CrossHintSparks, CrossHintSpeed, Color.white, CrossColor, 30f, 0.35f, 2);
        }

        private void Smoke(float deltaTime)
        {
            puff -= deltaTime;
            if (puff > 0f)
            {
                return;
            }

            puff = SmokeInterval;
            Field.Effects.Play(Field.Sprites.FxPoof, Body.Feet + new Vector2(Random.Range(-12f, 12f), -Body.Size.y - 4f), 10f);
        }

        private void CallSites()
        {
            Rect area = Field.World.Area;
            int missing = MaxSites - Field.CountActive<ClubSite>();
            for (int i = 0; i < missing; i++)
            {
                bool leftSide = sitesCalled % 2 == 0;
                float x = leftSide ? area.xMin + SiteInset : area.xMax - ClubSite.Width - SiteInset;
                Field.Spawn(new ClubSite(Field, new Vector2(x, area.yMin + SiteTop), i * SitePhase));
                sitesCalled++;
            }

            DanmakuField danmaku = Field.Danmaku;
            DanmakuShot rice = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Yellow, Eyes, 0f, 74f).Hurting(5);
            DanmakuShot arrows = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Orange, Eyes, 15f, 94f);
            danmaku.Ring(in rice, danmaku.Scaled(18));
            danmaku.Ring(in arrows, danmaku.Scaled(12));
            Field.Play(UiSound.WindowOpen);
        }

        private void EmitChargePulse()
        {
            if (chargePulse == 0 && StateTime >= 0.6f)
            {
                chargePulse = 1;
                DanmakuField danmaku = Field.Danmaku;
                DanmakuShot warn = DanmakuShot.Of(DanmakuStyle.Pellet, DanmakuTint.Yellow, Eyes, 0f, 60f).Hurting(5);
                danmaku.Ring(in warn, danmaku.Scaled(14));
            }
            else if (chargePulse == 1 && StateTime >= 1.3f)
            {
                chargePulse = 2;
                DanmakuField danmaku = Field.Danmaku;
                DanmakuShot warn = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Orange, Eyes, 13f, 68f).Hurting(5);
                danmaku.Ring(in warn, danmaku.Scaled(14));
            }
        }

        private void EmitLaserDanmaku(float deltaTime)
        {
            DanmakuField danmaku = Field.Danmaku;
            burstTimer -= deltaTime;
            if (burstTimer <= 0f)
            {
                burstTimer = LaserBurstInterval;
                burstSpin = Mathf.Repeat(burstSpin + 15f, 360f);
                DanmakuTint tint = Mathf.FloorToInt(StateTime * 4f) % 2 == 0 ? DanmakuTint.Orange : DanmakuTint.Red;
                DanmakuShot rice = DanmakuShot.Of(DanmakuStyle.Rice, tint, Eyes, burstSpin, 74f).Hurting(5);
                danmaku.Ring(in rice, danmaku.Scaled(6));
            }

            ringTimer -= deltaTime;
            if (ringTimer <= 0f)
            {
                ringTimer = LaserRingInterval;
                DanmakuShot arrows = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Yellow, Eyes, -burstSpin, 60f);
                danmaku.Ring(in arrows, danmaku.Scaled(10));
            }
        }
    }
}
