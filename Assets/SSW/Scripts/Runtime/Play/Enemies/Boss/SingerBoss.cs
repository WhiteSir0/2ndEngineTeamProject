using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class SingerBoss : SpriteBoss
    {
        private const float ReadySeconds = 0.8f;
        private const float EncoreSeconds = 1.2f;
        private const int EncoreAdds = 2;
        private const float SongSeconds = 5f;
        private const float FloatHeight = 44f;
        private const float RiseSpeed = 90f;
        private const float SongInterval = 0.16f;
        private const int SongArms = 4;
        private const float SongTurn = 17f;
        private const float SongSpeed = 80f;
        private const float HasteScale = 1.2f;
        private const float HasteRefresh = 0.25f;
        private const float RestSeconds = 2.5f;
        private const float StunSeconds = 2f;
        private const float PoundRestSeconds = 2f;
        private const float LullabyNotesAt = 1f;
        private const float FirstRingAt = 1.5f;
        private const float RingGap = 0.6f;
        private const int LullabyRings = 2;
        private const float LullabyEnd = 2.9f;
        private const int SleepNotes = 3;
        private const float SleepSpread = 25f;
        private const float SleepSpeed = 45f;
        private const float SleepSeconds = 2f;
        private const int RingCount = 14;
        private const float RingSpeed = 60f;
        private const int NoteDamage = 6;
        private const float PoundSeconds = 0.7f;
        private const float PoundHeight = 60f;
        private const int PoundDamage = 12;
        private const int PoundRing = 8;
        private const float PoundRingSpeed = 90f;
        private const float HopSeconds = 1f;
        private const float HopHeight = 50f;
        private const float NoteFxInterval = 0.5f;
        private const string EntryText = "푸린이 둥실 내려왔습니다!";
        private const string ReadyText = "푸린이 마이크를 고릅니다.";
        private const string EncoreText = "앵콜! 친구들을 부릅니다!";
        private const string SongText = "노래 중! 때리면 멈춥니다!";
        private const string RestText = "숨 고르는 중! 지금 공격하세요!";
        private const string StunText = "노래 중단! 어지러워합니다!";
        private const string LullabyText = "자장가! 분홍 음표에 맞으면 잠듭니다!";
        private const string PoundText = "잠들었다! 푸린이 덮칩니다!";
        private const string MoveText = "둥실둥실 자리를 옮깁니다.";

        private readonly IReadOnlyList<WaveSpawnKind> adds;
        private SingerState state = SingerState.Relocate;
        private bool songNext = true;
        private float singBottom;
        private float timer;
        private float noteFx;
        private float spin;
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

        protected override void OnHurt(int damage)
        {
            if (state != SingerState.Song)
            {
                return;
            }

            Body.GravityScale = 1f;
            Field.Play(UiSound.Error);
            Field.Shake(3f, 0.3f);
            Begin(SingerState.Stunned, StunText, BossMood.Exposed, BossGuard.Exposed);
        }

        protected override void OnLanded()
        {
            if (state != SingerState.Pound)
            {
                return;
            }

            HurtOnTouch(PoundDamage);
            FireRing(Body.Center, PoundRing, PoundRingSpeed, 0f, NoteDamage, Field.Sprites.FxNote);
            Field.Shake(4f, 0.35f);
            Field.Play(UiSound.Shockwave);
            Say(RestText, BossMood.Exposed);
            Guard = BossGuard.Exposed;
            Enter();
        }

        protected override void OnDefeated()
        {
            Body.GravityScale = 1f;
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
            Body.GravityScale = 1f;
            Begin(SingerState.Relocate, MoveText, BossMood.Calm, BossGuard.Normal);
            HopTo(PickPerch(), HopSeconds, HopHeight);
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
            singBottom = Body.Bottom - FloatHeight;
            timer = 0f;
            noteFx = 0f;
            Body.Detach();
            Body.GravityScale = 0f;
            Begin(SingerState.Song, SongText, BossMood.Danger, BossGuard.Normal);
            Field.Play(UiSound.Notify);
        }

        private void Sing(float deltaTime)
        {
            FacePlayer();
            Body.Velocity = new Vector2(0f, Body.Bottom > singBottom ? -RiseSpeed : 0f);
            Field.HasteEnemies(HasteScale, HasteRefresh);
            timer -= deltaTime;
            if (timer <= 0f)
            {
                timer = SongInterval;
                spin += SongTurn;
                FireRing(Muzzle, SongArms, SongSpeed, spin, NoteDamage, Field.Sprites.FxNote);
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
            Body.GravityScale = 1f;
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
                FireRing(Muzzle, RingCount, RingSpeed, beat * 180f / RingCount, NoteDamage, Field.Sprites.FxNote);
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
            Body.GravityScale = 1f;
            Begin(SingerState.Pound, PoundText, BossMood.Danger, BossGuard.Normal);
            HopTo(PerchUnderPlayer(), PoundSeconds, PoundHeight);
            Field.Play(UiSound.Jump);
        }
    }
}
