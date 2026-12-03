using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class BearBoss : SpriteBoss
    {
        private const float ReadySeconds = 0.45f;
        private const float ChargeSeconds = 1.4f;
        private const float FireSeconds = 3.8f;
        private const float TurnStart = 24f;
        private const float TurnEnd = 74f;
        private const float BeamThickness = 6f;
        private const int BeamDamage = 10;
        private const float EyeHeight = 30f;
        private const float OverloadSeconds = 2.6f;
        private const float SmokeSeconds = 1.9f;
        private const float SmokeInterval = 0.25f;
        private const float ReflectTick = 0.14f;
        private const float CallSeconds = 1.1f;
        private const int MaxSites = 2;
        private const float SiteInset = 10f;
        private const float SiteTop = 64f;
        private const float SitePhase = 1.7f;
        private const float GlideSeconds = 0.55f;
        private const float GlideHeight = 30f;
        private const string EntryText = "곰돌이 등장!";
        private const string ReadyText = "노려보는 중...";
        private const string ChargeText = "레이저 충전 99% (창으로 막아!)";
        private const string FireText = "레이저 발사! 창으로 반사!";
        private const string MirrorText = "내 레이저잖아!! 과부하!";
        private const string OverloadText = "과부하!! 연기 난다!";
        private const string SmokeText = "과열됐다... 잠깐 쉼";
        private const string CallText = "동아리 사이트 호출!";
        private const string MoveText = "자리 옮기는 중";

        private readonly TrackingLaser laser;
        private readonly IBossAttack chart;
        private BearState state = BearState.Relocate;
        private int cycle;
        private int sitesCalled;
        private float puff;
        private float reflectTick;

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
                        reflectTick = 0f;
                        Begin(BearState.Fire, FireText, BossMood.Danger, BossGuard.Normal);
                        Field.Play(UiSound.Shockwave);
                        Field.Shake(2f, 0.25f);
                    }

                    break;
                case BearState.Fire:
                    bool mirrored = laser.Fire(Eyes, Mathf.Lerp(TurnStart, TurnEnd, StateTime / FireSeconds), BeamThickness, BeamDamage, deltaTime);
                    if (mirrored)
                    {
                        reflectTick -= deltaTime;
                        if (reflectTick <= 0f)
                        {
                            reflectTick = ReflectTick;
                            TakeHit(new Hit(Field.Player.Stats.Scaled(1.3f), Eyes, Vector2.zero, 28f, true));
                            if (IsDefeated || IsBroken)
                            {
                                return;
                            }
                        }
                    }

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

        protected override void OnHurt(int damage, bool isCounter)
        {
            if (state == BearState.Fire && isCounter && StateTime >= 0.4f)
            {
                laser.Hide();
                puff = 0f;
                Field.Play(UiSound.Error);
                Field.Shake(3f, 0.3f);
                Begin(BearState.Overload, MirrorText, BossMood.Exposed, BossGuard.Exposed);
            }
        }

        protected override void OnBreakStart()
        {
            laser.Hide();
            chart.Cancel();
            Say(OverloadText, BossMood.Exposed);
        }

        protected override void OnBreakEnd()
        {
            Relocate();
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
            GlideTo(PickArenaSpot(), GlideSeconds, GlideHeight);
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
                    Begin(BearState.Chart, chart.Message, BossMood.Danger, BossGuard.Normal);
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
