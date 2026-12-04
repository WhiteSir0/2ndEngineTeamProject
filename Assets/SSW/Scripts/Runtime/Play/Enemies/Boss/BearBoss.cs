using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class BearBoss : SpriteBoss
    {
        private const float ReadySeconds = 0.9f;
        private const float ChargeSeconds = 2.5f;
        private const float FireSeconds = 5f;
        private const float TurnStart = 18f;
        private const float TurnEnd = 62f;
        private const float BeamThickness = 6f;
        private const int BeamDamage = 10;
        private const float EyeHeight = 30f;
        private const float OverloadSeconds = 2.6f;
        private const float SmokeSeconds = 2.1f;
        private const float SmokeInterval = 0.3f;
        private const float CallSeconds = 2f;
        private const int MaxSites = 2;
        private const float SiteInset = 8f;
        private const float SiteTop = 64f;
        private const float SitePhase = 1.7f;
        private const float HopSeconds = 0.9f;
        private const float HopHeight = 45f;
        private const string EntryText = "곰돌이가 쿵 떨어졌습니다!";
        private const string ReadyText = "곰돌이가 노려봅니다.";
        private const string ChargeText = "눈이 빨개집니다! 레이저 충전 중!";
        private const string FireText = "레이저 발사! 때리면 멈춥니다!";
        private const string OverloadText = "과부하! 지금 공격하세요!";
        private const string SmokeText = "과열로 연기가 납니다! 지금 공격!";
        private const string CallText = "동아리 사이트를 부릅니다!";
        private const string MoveText = "곰돌이가 자리를 옮깁니다.";

        private readonly TrackingLaser laser;
        private readonly IBossAttack chart;
        private BearState state = BearState.Relocate;
        private int cycle;
        private int sitesCalled;
        private float puff;

        public BearBoss(Playfield field, EnemySpawner spawner, string title, int maxHealth)
            : base(field, spawner, "BearBoss", title, maxHealth, new Vector2(40f, 50f))
        {
            laser = new TrackingLaser(field, "BearBossLaser");
            chart = new ChartCrashAttack(field);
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
            Call
        }

        protected override IReadOnlyList<Sprite> DieFrames => Field.Sprites.BearBossDie;

        private Vector2 Eyes => Body.Feet + new Vector2(0f, -EyeHeight);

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
                    FacePlayer();
                    laser.Telegraph(Eyes, StateTime);
                    if (StateTime >= ChargeSeconds)
                    {
                        Begin(BearState.Fire, FireText, BossMood.Danger, BossGuard.Normal);
                        Field.Play(UiSound.Shockwave);
                        Field.Shake(2f, 0.3f);
                    }

                    break;
                case BearState.Fire:
                    laser.Fire(Eyes, Mathf.Lerp(TurnStart, TurnEnd, StateTime / FireSeconds), BeamThickness, BeamDamage, deltaTime);
                    if (StateTime >= FireSeconds)
                    {
                        laser.Hide();
                        puff = 0f;
                        Begin(BearState.Smoke, SmokeText, BossMood.Exposed, BossGuard.Exposed);
                    }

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
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            switch (state)
            {
                case BearState.Charge:
                    return FrameClock.AtProgress(sprites.BearBossPattern, StateTime / ChargeSeconds);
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

        protected override void OnHurt(int damage)
        {
            if (state != BearState.Fire)
            {
                return;
            }

            laser.Hide();
            puff = 0f;
            Field.Play(UiSound.Error);
            Field.Shake(3f, 0.3f);
            Begin(BearState.Overload, OverloadText, BossMood.Exposed, BossGuard.Exposed);
        }

        protected override void OnDefeated()
        {
            laser.Hide();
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
            HopTo(PickPerch(), HopSeconds, HopHeight);
        }

        private void NextPattern()
        {
            int pattern = cycle % 3;
            cycle++;
            if (pattern == 2 && Field.CountActive<ClubSite>() >= MaxSites)
            {
                pattern = 0;
            }

            switch (pattern)
            {
                case 0:
                    Begin(BearState.Charge, ChargeText, BossMood.Danger, BossGuard.Normal);
                    Field.Play(UiSound.Alarm);
                    break;
                case 1:
                    Begin(BearState.Chart, chart.Message, BossMood.Danger, BossGuard.Guarded);
                    chart.Begin(Hurtbox);
                    break;
                default:
                    Begin(BearState.Call, CallText, BossMood.Calm, BossGuard.Normal);
                    Field.Play(UiSound.Alarm);
                    break;
            }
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

            Field.Play(UiSound.WindowOpen);
        }
    }
}
