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
        private const float SongSeconds = 4.2f;
        private const float SongInterval = 0.16f;
        private const int SongArms = 6;
        private const float SongTurn = 16f;
        private const float SongSpeed = 78f;
        private const float HasteScale = 1.25f;
        private const float HasteRefresh = 0.25f;
        private const float RestSeconds = 2f;
        private const float StunSeconds = 2.2f;
        private const float PoundRestSeconds = 1.6f;
        private const float LullabyNotesAt = 0.45f;
        private const float FirstRingAt = 0.85f;
        private const float RingGap = 0.44f;
        private const int LullabyRings = 4;
        private const float LullabyEnd = 2.75f;
        private const int SleepNotes = 3;
        private const float SleepSpread = 26f;
        private const float SleepSpeed = 58f;
        private const float SleepSeconds = 1.6f;
        private const int RingCount = 18;
        private const float RingSpeed = 74f;
        private const int NoteDamage = 6;
        private const float PoundSeconds = 0.5f;
        private const float PoundHeight = 44f;
        private const int PoundDamage = 12;
        private const int PoundRing = 22;
        private const float PoundRingSpeed = 92f;
        private const float GlideSeconds = 0.6f;
        private const float GlideHeight = 32f;
        private const float NoteFxInterval = 0.45f;
        private const int PatternCycle = 6;
        private const int CanonSlot = 4;
        private const int StandbySlot = 5;
        private const float CanonPoseSeconds = 0.6f;
        private const float CanonSeconds = 4.6f;
        private const float CanonPhrase = 0.275f;
        private const int CanonNotes = 10;
        private const float CanonSpeed = 58f;
        private const float CanonTurn = 22f;
        private const float CanonAccel = 30f;
        private const float CanonLimit = 110f;
        private const float CanonEchoGap = 140f;
        private const float CanonEchoClear = 56f;
        private const float CanonEdge = 40f;
        private const int CanonSoloEvery = 8;
        private const float HighPerchTop = 128f;
        private const float HighGlideSeconds = 0.5f;
        private const float HighPoseSeconds = 0.95f;
        private const float HighWidth = 26f;
        private const float HighWarnSeconds = 0.7f;
        private const float HighChargeSeconds = 1f;
        private const float HighSustainSeconds = 3f;
        private const float HighFadeSeconds = 0.3f;
        private const float HighStartAngle = 172f;
        private const float HighEndAngle = 8f;
        private const int HighDamage = 12;
        private const float HighRainInterval = 0.7f;
        private const int HighRainColumns = 8;
        private const float HighRainSafeHalf = 40f;
        private const float HighRainSpeed = 50f;
        private const float ChordPoseSeconds = 0.6f;
        private const int ChordSets = 3;
        private const float ChordGap = 1.5f;
        private const int ChordArms = 4;
        private const float ChordWidth = 12f;
        private const float ChordWarnSeconds = 0.5f;
        private const float ChordChargeSeconds = 0.6f;
        private const float ChordSustainSeconds = 0.8f;
        private const float ChordSpin = 20f;
        private const float WindupGap = 0.15f;
        private const float StandbyDimSeconds = 1.2f;
        private const float StandbySeconds = 7f;
        private const float StandbyTailSeconds = 0.5f;
        private const float StandbyPhrase = 0.95f;
        private const int StandbyNotes = 14;
        private const float StandbySpeed = 38f;
        private const float StandbyCurve = 9f;
        private const int StandbyAimEvery = 3;
        private const int StandbyAimed = 3;
        private const float StandbyAimSpread = 36f;
        private const float StandbyAimSpeed = 44f;
        private const float StandbySwayX = 16f;
        private const float StandbySwayY = 10f;
        private static readonly Color HighColor = new Color32(0xFF, 0x8C, 0xD8, 0xFF);
        private static readonly Color ChordColor = new Color32(0xFF, 0xE4, 0x58, 0xFF);
        private static readonly Color CanonColor = new Color32(0x60, 0xE8, 0xFF, 0xFF);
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
        private readonly LaserWindup windup;
        private SingerState state = SingerState.Relocate;
        private int cycle;
        private int sets;
        private bool sweepLeft = true;
        private float timer;
        private float noteFx;
        private float spin;
        private int volley;
        private int beat;
        private Vector2 echo;
        private StandbyScreen standby;

        public SingerBoss(Playfield field, EnemySpawner spawner, string title, int maxHealth, IReadOnlyList<WaveSpawnKind> adds)
            : base(field, spawner, "SingerBoss", title, maxHealth, new Vector2(44f, 40f))
        {
            this.adds = adds;
            windup = new LaserWindup(field);
            SetCards(SingerBossCards.Create());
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
            Pound,
            HighNote,
            Chord,
            Canon,
            Standby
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
                case SingerState.HighNote:
                    TickHighNote(deltaTime);
                    break;
                case SingerState.Chord:
                    TickChord(deltaTime);
                    break;
                case SingerState.Canon:
                    TickCanon(deltaTime);
                    break;
                case SingerState.Standby:
                    TickStandby(deltaTime);
                    break;
            }
        }

        protected override Sprite Frame()
        {
            IReadOnlyList<Sprite> idle = Field.Sprites.SingerBossIdle;
            IReadOnlyList<Sprite> die = Field.Sprites.SingerBossDie;
            if (IsCardActive)
            {
                return idle[Mathf.FloorToInt(StateTime * 8f) % 2];
            }

            switch (state)
            {
                case SingerState.Song:
                case SingerState.Lullaby:
                case SingerState.Encore:
                case SingerState.HighNote:
                case SingerState.Chord:
                case SingerState.Canon:
                case SingerState.Standby:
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
            bool singing = state == SingerState.Song || state == SingerState.Canon || state == SingerState.Standby || (state == SingerState.HighNote && Beams.IsFiring);
            if (singing && isCounter)
            {
                Beams.CancelAll();
                Wake();
                Deflate();
                Field.Play(UiSound.Error);
                Field.Shake(3f, 0.25f);
                Begin(SingerState.Stunned, StunText, BossMood.Exposed, BossGuard.Exposed);
            }
        }

        protected override void OnBreakStart()
        {
            Wake();
            Deflate();
            Say(StunText, BossMood.Exposed);
        }

        protected override void OnBreakEnd()
        {
            Relocate();
        }

        protected override void OnCardStarted()
        {
            Body.Velocity = Vector2.zero;
            Wake();
            Deflate();
        }

        protected override void OnDefeated()
        {
            Wake();
            Deflate();
        }

        protected override void OnDispose()
        {
            if (standby != null)
            {
                standby.Release();
            }
        }

        protected override void OnCardEnded()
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
            Vector2 center = Body.Center;
            DanmakuField danmaku = Field.Danmaku;
            DanmakuShot notes = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Yellow, center, 0f, PoundRingSpeed).Hurting(NoteDamage);
            DanmakuShot stars = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Pink, center, 11f, 64f).Hurting(5);
            DanmakuShot bubbles = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.White, center, 0f, 46f).Hurting(5);
            danmaku.Ring(in notes, danmaku.Scaled(PoundRing));
            danmaku.Ring(in stars, danmaku.Scaled(16));
            danmaku.Ring(in bubbles, danmaku.Scaled(12));
            Fire(center, AimAtPlayer(center) * PoundRingSpeed, NoteDamage, Field.Sprites.FxNote, true);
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
            int slot = cycle % PatternCycle;
            cycle++;
            if (slot == 1)
            {
                BeginHighNote();
                return;
            }

            if (slot == 2)
            {
                beat = 0;
                Begin(SingerState.Lullaby, LullabyText, BossMood.Danger, BossGuard.Normal);
                Declare(BossPatternTexts.SingerLullaby);
                Field.Play(UiSound.Notify);
                return;
            }

            if (slot == 3)
            {
                BeginChord();
                return;
            }

            if (slot == CanonSlot)
            {
                BeginCanon();
                return;
            }

            if (slot == StandbySlot)
            {
                BeginStandby();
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
            Declare(BossPatternTexts.SingerSong);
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
                spin = Mathf.Repeat(spin + SongTurn, 360f);
                volley++;
                DanmakuField danmaku = Field.Danmaku;
                Vector2 mouth = Muzzle;
                DanmakuShot notes = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Pink, mouth, spin, SongSpeed).Hurting(5);
                danmaku.Ring(in notes, danmaku.Scaled(SongArms));
                if (volley % 2 == 0)
                {
                    DanmakuTint tint = volley % 4 == 0 ? DanmakuTint.Yellow : DanmakuTint.Cyan;
                    DanmakuShot counter = DanmakuShot.Of(DanmakuStyle.Orb, tint, mouth, -spin, 58f).Curving(volley % 4 == 0 ? 12f : -12f).Hurting(5);
                    danmaku.Ring(in counter, danmaku.Scaled(SongArms));
                }

                if (volley % 4 == 0)
                {
                    Fire(mouth, AimAtPlayer(mouth) * SongSpeed, NoteDamage, Field.Sprites.FxNote, true);
                }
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
                Vector2 mouth = Muzzle;
                DanmakuField danmaku = Field.Danmaku;
                int notesCount = danmaku.Scaled(RingCount);
                float offset = beat * 180f / notesCount;
                DanmakuTint noteTint = beat % 2 == 0 ? DanmakuTint.Yellow : DanmakuTint.Pink;
                DanmakuShot noteRing = DanmakuShot.Of(DanmakuStyle.Note, noteTint, mouth, offset, RingSpeed).Hurting(NoteDamage);
                DanmakuShot bubbleRing = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Purple, mouth, offset + 15f, 52f).Hurting(5);
                danmaku.Ring(in noteRing, notesCount);
                danmaku.Ring(in bubbleRing, danmaku.Scaled(12));
                if (beat == 1 || beat == 3)
                {
                    Fire(mouth, AimAtPlayer(mouth) * RingSpeed, NoteDamage, Field.Sprites.FxNote, true);
                }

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

        private void Deflate()
        {
            View.SetScale(1);
            Tint = Color.white;
        }

        private void Rest()
        {
            Deflate();
            Body.Velocity = Vector2.zero;
            Begin(SingerState.Rest, RestText, BossMood.Exposed, BossGuard.Exposed);
        }

        private void BeginHighNote()
        {
            sets = 0;
            timer = 0f;
            windup.Reset();
            Rect area = Field.World.Area;
            Begin(SingerState.HighNote, BossLaserTexts.SingerHighNote, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.SingerHighNote);
            GlideTo(new Vector2(area.center.x, area.yMin + HighPerchTop), HighGlideSeconds, 0f);
            Field.Play(UiSound.Notify);
        }

        private void TickHighNote(float deltaTime)
        {
            FacePlayer();
            if (sets == 0)
            {
                View.SetScale(StateTime >= HighPoseSeconds * 0.5f ? 2 : 1);
                Tint = HighColor;
                windup.Gather(Muzzle, HighColor, 44f, WindupGap, deltaTime);
                if (StateTime >= HighPoseSeconds)
                {
                    FireHighNote();
                }

                return;
            }

            EmitFx(deltaTime);
            if (Beams.IsFiring)
            {
                FallingNotes(deltaTime);
            }

            if (!Beams.IsBusy)
            {
                Rest();
            }
        }

        private void FireHighNote()
        {
            sets = 1;
            noteFx = 0f;
            float from = sweepLeft ? HighStartAngle : HighEndAngle;
            float to = sweepLeft ? HighEndAngle : HighStartAngle;
            sweepLeft = !sweepLeft;
            LaserShot note = LaserShot.Of(DanmakuTint.Pink, Muzzle, from, HighWidth)
                .Hurting(HighDamage)
                .Sweeping(to)
                .Timed(HighWarnSeconds, HighChargeSeconds, HighSustainSeconds, HighFadeSeconds)
                .Marked();
            Beams.Attach(in note, Body.Center);
            windup.Pose(Muzzle, HighColor, 70f);
            Say(BossLaserTexts.SingerHighNoteFire, BossMood.Danger);
            Field.Play(UiSound.Warning);
        }

        private void FallingNotes(float deltaTime)
        {
            timer -= deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = HighRainInterval;
            Rect area = Field.World.Area;
            DanmakuField danmaku = Field.Danmaku;
            int columns = danmaku.Scaled(HighRainColumns);
            float stepX = area.width / columns;
            float safeX = area.center.x + Mathf.Sin(StateTime * 0.9f) * (area.width * 0.3f);
            DanmakuTint tint = beat % 2 == 0 ? DanmakuTint.Yellow : DanmakuTint.Cyan;
            beat++;
            for (int i = 0; i < columns; i++)
            {
                float x = area.xMin + (i + 0.5f) * stepX;
                if (BossCardMath.InSafeLane(x, safeX, HighRainSafeHalf))
                {
                    continue;
                }

                DanmakuShot note = DanmakuShot.Of(DanmakuStyle.Note, tint, new Vector2(x, area.yMin + 4f), 90f, HighRainSpeed).Hurting(5);
                danmaku.Fire(in note);
            }
        }

        private void EmitFx(float deltaTime)
        {
            noteFx -= deltaTime;
            if (noteFx > 0f)
            {
                return;
            }

            noteFx = NoteFxInterval;
            Field.Effects.Play(Field.Sprites.FxNote, Body.Center + new Vector2(Facing * 14f, -Body.Size.y * 0.6f), 6f);
        }

        private void BeginChord()
        {
            sets = 0;
            windup.Reset();
            Begin(SingerState.Chord, BossLaserTexts.SingerChord, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.SingerChord);
            Field.Play(UiSound.Notify);
        }

        private void TickChord(float deltaTime)
        {
            FacePlayer();
            float nextAt = ChordPoseSeconds + sets * ChordGap;
            if (sets < ChordSets)
            {
                windup.Gather(Muzzle, ChordColor, 40f, WindupGap, deltaTime);
                if (StateTime >= nextAt)
                {
                    FireChord();
                }

                return;
            }

            if (!Beams.IsBusy)
            {
                Rest();
            }
        }

        private void FireChord()
        {
            bool cross = sets % 2 == 0;
            float offset = cross ? 0f : 45f;
            float spin = cross ? ChordSpin : -ChordSpin;
            DanmakuTint tint = cross ? DanmakuTint.Yellow : DanmakuTint.Cyan;
            Vector2 mouth = Muzzle;
            for (int i = 0; i < ChordArms; i++)
            {
                LaserShot arm = LaserShot.Of(tint, mouth, offset + i * 90f, ChordWidth)
                    .Spinning(spin)
                    .Timed(ChordWarnSeconds, ChordChargeSeconds, ChordSustainSeconds, LaserShot.DefaultFade);
                Beams.Attach(in arm, Body.Center);
            }

            sets++;
            windup.Pose(mouth, ChordColor, 52f);
            DanmakuField danmaku = Field.Danmaku;
            DanmakuShot notes = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Pink, mouth, offset + 22.5f, 60f).Hurting(5);
            danmaku.Ring(in notes, danmaku.Scaled(8));
            Field.Play(UiSound.Shoot);
        }

        private void BeginCanon()
        {
            timer = CanonPoseSeconds;
            volley = 0;
            Body.Velocity = Vector2.zero;
            echo = EchoPoint();
            Begin(SingerState.Canon, BossPatternTexts.SingerCanonBanner, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.SingerCanon);
            Field.Rings.Burst(echo, CanonColor, 44f, 6f, CanonPoseSeconds);
            Field.Effects.Play(Field.Sprites.FxNote, echo, 6f);
            Field.Play(UiSound.Notify);
        }

        private Vector2 EchoPoint()
        {
            Rect area = Field.World.Area;
            Vector2 mouth = Muzzle;
            float x = area.center.x * 2f - mouth.x;
            if (Mathf.Abs(x - mouth.x) < CanonEchoGap)
            {
                x = mouth.x < area.center.x ? mouth.x + CanonEchoGap : mouth.x - CanonEchoGap;
            }

            Vector2 player = Player.Body.Center;
            if (Mathf.Abs(x - player.x) < CanonEchoClear && Mathf.Abs(mouth.y - player.y) < CanonEchoClear)
            {
                x += x < player.x ? -CanonEchoClear : CanonEchoClear;
            }

            return new Vector2(Mathf.Clamp(x, area.xMin + CanonEdge, area.xMax - CanonEdge), mouth.y);
        }

        private void TickCanon(float deltaTime)
        {
            FacePlayer();
            EmitFx(deltaTime);
            timer -= deltaTime;
            if (timer <= 0f)
            {
                timer = CanonPhrase;
                SingPhrase();
            }

            if (StateTime >= CanonPoseSeconds + CanonSeconds)
            {
                Rest();
            }
        }

        private void SingPhrase()
        {
            bool lead = volley % 2 == 0;
            Vector2 origin = lead ? Muzzle : echo;
            DanmakuField danmaku = Field.Danmaku;
            int count = danmaku.Scaled(CanonNotes);
            float offset = volley / 2 * 180f / count;
            DanmakuShot note = DanmakuShot.Of(DanmakuStyle.Note, lead ? DanmakuTint.Pink : DanmakuTint.Cyan, origin, offset, CanonSpeed)
                .Curving(lead ? CanonTurn : -CanonTurn)
                .Accelerating(CanonAccel, CanonLimit)
                .Hurting(5);
            danmaku.Ring(in note, count);
            if (!lead)
            {
                Field.Effects.Play(Field.Sprites.FxNote, echo, 6f);
            }

            if (volley % CanonSoloEvery == CanonSoloEvery - 1)
            {
                Vector2 mouth = Muzzle;
                Fire(mouth, AimAtPlayer(mouth) * SongSpeed, NoteDamage, Field.Sprites.FxNote, true);
            }

            Field.Play(UiSound.Shoot);
            volley++;
        }

        private void BeginStandby()
        {
            timer = StandbyDimSeconds;
            volley = 0;
            Body.Velocity = Vector2.zero;
            standby = new StandbyScreen(Field, Banner);
            standby.Mark(Body.Center);
            Field.Spawn(standby);
            Begin(SingerState.Standby, BossPatternTexts.SingerStandbyBanner, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.SingerStandby);
            Field.Play(UiSound.CrtOff);
        }

        private void TickStandby(float deltaTime)
        {
            FacePlayer();
            Body.Velocity = new Vector2(Mathf.Cos(StateTime * 0.9f) * StandbySwayX, Mathf.Sin(StateTime * 1.3f) * StandbySwayY);
            standby.Mark(Body.Center);
            timer -= deltaTime;
            if (timer <= 0f && StateTime < StandbyDimSeconds + StandbySeconds)
            {
                timer = StandbyPhrase;
                HumInTheDark();
            }

            if (StateTime < StandbyDimSeconds + StandbySeconds + StandbyTailSeconds)
            {
                return;
            }

            Wake();
            Rest();
            Say(BossPatternTexts.SingerStandbyWake, BossMood.Exposed);
        }

        private void HumInTheDark()
        {
            Vector2 mouth = Muzzle;
            DanmakuField danmaku = Field.Danmaku;
            int count = danmaku.Scaled(StandbyNotes);
            bool odd = volley % 2 == 1;
            float offset = volley * 90f / count;
            DanmakuShot notes = DanmakuShot.Of(DanmakuStyle.Note, odd ? DanmakuTint.Cyan : DanmakuTint.Pink, mouth, offset, StandbySpeed)
                .Curving(odd ? -StandbyCurve : StandbyCurve)
                .Hurting(5);
            danmaku.Ring(in notes, count);
            if (volley % StandbyAimEvery == StandbyAimEvery - 1)
            {
                DanmakuShot aimed = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Yellow, mouth, danmaku.AngleTo(mouth), StandbyAimSpeed).Hurting(5);
                danmaku.Fan(in aimed, StandbyAimed, StandbyAimSpread);
            }

            standby.Flash(mouth);
            Field.Play(UiSound.Shoot);
            volley++;
        }

        private void Wake()
        {
            if (standby == null)
            {
                return;
            }

            standby.Release();
            standby = null;
            Field.Play(UiSound.CrtOn);
        }

        private void BeginPound()
        {
            Begin(SingerState.Pound, PoundText, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.SingerPound);
            GlideTo(Player.Body.Feet, PoundSeconds, PoundHeight);
            Field.Play(UiSound.Jump);
        }
    }
}
