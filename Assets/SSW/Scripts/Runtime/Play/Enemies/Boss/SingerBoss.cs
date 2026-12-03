using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class SingerBoss : SpriteBoss
    {
        private const float ReadySeconds = 0.45f;
        private const float EncoreSeconds = 0.7f;
        private const int EncoreAdds = 2;
        private const float SongSeconds = 4f;
        private const float SongInterval = 0.2f;
        private const int SongArms = 4;
        private const float SongTurn = 19f;
        private const float SongSpeed = 88f;
        private const float HasteScale = 1.25f;
        private const float HasteRefresh = 0.25f;
        private const float RestSeconds = 2f;
        private const float StunSeconds = 2.2f;
        private const float PoundRestSeconds = 1.6f;
        private const float LullabyNotesAt = 0.55f;
        private const float FirstRingAt = 1f;
        private const float RingGap = 0.55f;
        private const int LullabyRings = 2;
        private const float LullabyEnd = 2.3f;
        private const int SleepNotes = 3;
        private const float SleepSpread = 26f;
        private const float SleepSpeed = 58f;
        private const float SleepSeconds = 1.6f;
        private const int RingCount = 12;
        private const float RingSpeed = 72f;
        private const int NoteDamage = 6;
        private const float PoundSeconds = 0.5f;
        private const float PoundHeight = 44f;
        private const int PoundDamage = 12;
        private const int PoundRing = 10;
        private const float PoundRingSpeed = 100f;
        private const float GlideSeconds = 0.6f;
        private const float GlideHeight = 32f;
        private const float NoteFxInterval = 0.45f;
        private const string EntryText = "푸린 등장!";
        private const string ReadyText = "마이크 테스트...";
        private const string EncoreText = "앵콜! 친구들 불러!";
        private const string SongText = "열창 중! 금색 음표 쳐내!";
        private const string RestText = "목 쉬었어...";
        private const string StunText = "마이크 터졌다!! 어질어질";
        private const string LullabyText = "자장가 튼다~ (분홍 음표 반사!)";
        private const string PoundText = "졸리지? 덮친다!";
        private const string MoveText = "둥실둥실 이동 중";

        private readonly IReadOnlyList<WaveSpawnKind> adds;
        private SingerState state = SingerState.Relocate;
        private bool songNext = true;
        private float timer;
        private float noteFx;
        private float spin;
        private int volley;
        private int beat;

        public SingerBoss(Playfield field, EnemySpawner spawner, string title, int maxHealth, IReadOnlyList<WaveSpawnKind> adds)
            : base(field, spawner, "SingerBoss", title, maxHealth, new Vector2(44f, 40f))
        {
            this.adds = adds;
            Say(EntryText, BossMood.Calm);
        }

        private enum SingerState
        {
            Relocate,
            Ready,
            Encore,
            Song,
            Rest,
            Stunned,
            Lullaby,
            Pound
        }

        protected override IReadOnlyList<Sprite> DieFrames => Field.Sprites.SingerBossDie;

        protected override void Think(float deltaTime)
        {
            switch (state)
            {
                case SingerState.Relocate:
                    Begin(SingerState.Ready, ReadyText, BossMood.Calm, BossGuard.Normal);
                    break;
                case SingerState.Ready:
                    FacePlayer();
                    if (Player.IsAsleep)
                    {
                        BeginPound();
                    }
                    else if (StateTime >= ReadySeconds)
                    {
                        NextPattern();
                    }

                    break;
                case SingerState.Encore:
                    if (StateTime >= EncoreSeconds)
                    {
                        SummonAdds(adds, EncoreAdds);
                        BeginSong();
                    }

                    break;
                case SingerState.Song:
                    Sing(deltaTime);
                    break;
                case SingerState.Rest:
                    if (StateTime >= RestSeconds)
                    {
                        Relocate();
                    }

                    break;
                case SingerState.Stunned:
                    if (StateTime >= StunSeconds)
                    {
                        Relocate();
                    }

                    break;
                case SingerState.Lullaby:
                    Lullaby();
                    break;
                case SingerState.Pound:
                    if (StateTime >= PoundRestSeconds)
                    {
                        Relocate();
                    }

                    break;
            }
        }

        protected override Sprite Frame()
        {
            IReadOnlyList<Sprite> idle = Field.Sprites.SingerBossIdle;
            IReadOnlyList<Sprite> die = Field.Sprites.SingerBossDie;
            switch (state)
            {
                case SingerState.Song:
                case SingerState.Lullaby:
                case SingerState.Encore:
                    return idle[Mathf.FloorToInt(StateTime * 6f) % 2];
                case SingerState.Rest:
                    return idle[Mathf.Min(3, idle.Count - 1)];
                case SingerState.Stunned:
                    return die[Mathf.Min(1 + Mathf.FloorToInt(StateTime * 4f) % 2, die.Count - 1)];
                default:
                    return Clock.Loop(idle, 6.7f);
            }
        }

        protected override void OnHurt(int damage, bool isCounter)
        {
            if (state == SingerState.Song && isCounter)
            {
                Field.Play(UiSound.Error);
                Field.Shake(3f, 0.25f);
                Begin(SingerState.Stunned, StunText, BossMood.Exposed, BossGuard.Exposed);
            }
        }

        protected override void OnBreakStart()
        {
            Say(StunText, BossMood.Exposed);
        }

        protected override void OnBreakEnd()
        {
            Relocate();
        }

        protected override void OnLanded()
        {
            if (state != SingerState.Pound)
            {
                return;
            }

            HurtOnTouch(PoundDamage);
            FireRing(Body.Center, PoundRing, PoundRingSpeed, 0f, NoteDamage, Field.Sprites.FxNote, 0);
            Field.Shake(4f, 0.3f);
            Field.Play(UiSound.Shockwave);
            Say(RestText, BossMood.Exposed);
            Guard = BossGuard.Exposed;
            Enter();
        }

        private void Begin(SingerState next, string text, BossMood mood, BossGuard guard)
        {
            state = next;
            Guard = guard;
            Enter();
            Say(text, mood);
        }

        private void Relocate()
        {
            Begin(SingerState.Relocate, MoveText, BossMood.Calm, BossGuard.Normal);
            GlideTo(PickArenaSpot(), GlideSeconds, GlideHeight);
        }

        private void NextPattern()
        {
            bool song = songNext;
            songNext = !songNext;
            if (!song)
            {
                beat = 0;
                Begin(SingerState.Lullaby, LullabyText, BossMood.Danger, BossGuard.Normal);
                Field.Play(UiSound.Notify);
                return;
            }

            if (AddsAlive < EncoreAdds)
            {
                Begin(SingerState.Encore, EncoreText, BossMood.Calm, BossGuard.Normal);
                return;
            }

            BeginSong();
        }

        private void BeginSong()
        {
            timer = 0f;
            noteFx = 0f;
            volley = 0;
            Begin(SingerState.Song, SongText, BossMood.Danger, BossGuard.Normal);
            Field.Play(UiSound.Notify);
        }

        private void Sing(float deltaTime)
        {
            FacePlayer();
            Vector2 drift = new Vector2(Mathf.Cos(StateTime * 2.2f) * 34f, Mathf.Sin(StateTime * 3.1f) * 24f);
            Body.Velocity = drift;
            Field.HasteEnemies(HasteScale, HasteRefresh);
            timer -= deltaTime;
            if (timer <= 0f)
            {
                timer = SongInterval;
                spin += SongTurn;
                volley++;
                int encoreIndex = volley % 3 == 0 ? volley % SongArms : -1;
                FireRing(Muzzle, SongArms, SongSpeed, spin, NoteDamage, Field.Sprites.FxNote, encoreIndex);
            }

            noteFx -= deltaTime;
            if (noteFx <= 0f)
            {
                noteFx = NoteFxInterval;
                Field.Effects.Play(Field.Sprites.FxNote, Body.Center + new Vector2(Facing * 14f, -Body.Size.y * 0.6f), 6f);
                Field.Play(UiSound.Shoot);
            }

            if (StateTime < SongSeconds)
            {
                return;
            }

            Body.Velocity = Vector2.zero;
            Begin(SingerState.Rest, RestText, BossMood.Exposed, BossGuard.Exposed);
        }

        private void Lullaby()
        {
            FacePlayer();
            if (beat == 0 && StateTime >= LullabyNotesAt)
            {
                beat++;
                Vector2 mouth = Muzzle;
                Vector2 aim = AimAtPlayer(mouth);
                float start = -(SleepNotes - 1) * 0.5f * SleepSpread;
                for (int i = 0; i < SleepNotes; i++)
                {
                    Field.Spawn(new SleepNote(Field, mouth, Quaternion.Euler(0f, 0f, start + i * SleepSpread) * aim, SleepSpeed, SleepSeconds));
                }

                Field.Play(UiSound.Notify);
            }
            else if (beat >= 1 && beat <= LullabyRings && StateTime >= FirstRingAt + (beat - 1) * RingGap)
            {
                FireRing(Muzzle, RingCount, RingSpeed, beat * 180f / RingCount, NoteDamage, Field.Sprites.FxNote, 0);
                Field.Play(UiSound.Shoot);
                beat++;
            }

            if (StateTime < LullabyEnd)
            {
                return;
            }

            if (Player.IsAsleep)
            {
                BeginPound();
                return;
            }

            Relocate();
        }

        private void BeginPound()
        {
            Begin(SingerState.Pound, PoundText, BossMood.Danger, BossGuard.Normal);
            GlideTo(Player.Body.Feet, PoundSeconds, PoundHeight);
            Field.Play(UiSound.Jump);
        }
    }
}
