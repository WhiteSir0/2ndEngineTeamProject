using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class MorphBoss : SpriteBoss
    {
        private const float ReadySeconds = 0.4f;
        private const float SplitSeconds = 0.7f;
        private const float ChainSeconds = 0.65f;
        private const float PrepareSeconds = 1.25f;
        private const int FizzleDamage = 48;
        private const float FizzleSeconds = 2f;
        private const float TiredSeconds = 1.7f;
        private const float GlideSeconds = 0.55f;
        private const float GlideHeight = 45f;
        private const int CopyScale = 3;
        private const int SummonCount = 2;
        private const int SlamCount = 3;
        private const float SlamPause = 0.25f;
        private const float SlamHopSeconds = 0.5f;
        private const float SlamHeight = 55f;
        private const float QuakeSpeed = 145f;
        private const int QuakeBullets = 8;
        private const float QuakeRingSpeed = 95f;
        private const int SlamDamage = 7;
        private const float LaserChargeSeconds = 0.8f;
        private const float LaserFireSeconds = 2.6f;
        private const float LaserTurn = 48f;
        private const float LaserThickness = 4f;
        private const int LaserDamage = 8;
        private const float SongSeconds = 3.6f;
        private const float SongInterval = 0.2f;
        private const float SongTurn = 23f;
        private const int SongArms = 3;
        private const float SongSpeed = 76f;
        private const float HasteScale = 1.2f;
        private const float HasteRefresh = 0.25f;
        private const int BlobVolleys = 4;
        private const float BlobInterval = 0.55f;
        private const int BlobFan = 5;
        private const float BlobStep = 14f;
        private const float BlobSpeed = 122f;
        private const int BlobRing = 12;
        private const int SmallDamage = 6;
        private const string EntryText = "메타몽 등장!";
        private const string ReadyText = "복사할 거 찾는 중...";
        private const string SplitText = "분열한다!";
        private const string ChainText = "Ctrl+C 복사 중...";
        private const string PrepareText = "붙여넣기 준비! 지금 방해해!";
        private const string FizzleText = "Ctrl+V 실패! 흐물흐물";
        private const string TiredText = "메모리 부족... 변신 풀림!";
        private const string MoveText = "자리 옮기는 중";
        private const string CubeText = "큐브 복제! 큐브 비!";
        private const string SlamText = "돌진 박치기! 대시로 피해!";
        private const string LaserText = "곰돌이 복제! 창으로 막아!";
        private const string SweepText = "오류 창 복제! 초록 틈으로!";
        private const string SongText = "풍선 복제! 음표 쳐내!";
        private const string BlobText = "가짜 창 투하 + 탄막!";
        private static readonly Color ChainColor = new Color(0.78f, 0.5f, 1f, 1f);

        private readonly IReadOnlyList<WaveSpawnKind> adds;
        private readonly BeamView chain;
        private readonly TrackingLaser laser;
        private readonly IBossAttack cubeRain;
        private readonly IBossAttack errorSweep;
        private MorphState state = MorphState.Relocate;
        private CopyForm form;
        private IReadOnlyList<Sprite> copyFrames;
        private IEnemy chained;
        private int prepareDamage;
        private int count;
        private float timer;
        private float spin;

        public MorphBoss(Playfield field, EnemySpawner spawner, string title, int maxHealth, IReadOnlyList<WaveSpawnKind> adds)
            : base(field, spawner, "MorphBoss", title, maxHealth, new Vector2(40f, 32f))
        {
            this.adds = adds;
            chain = new BeamView(field.ActorRoot, "MorphChain");
            laser = new TrackingLaser(field, "MorphLaser");
            cubeRain = new CubeRainAttack(field);
            errorSweep = new ErrorSweepAttack(field);
            Say(EntryText, BossMood.Calm);
        }

        private enum MorphState
        {
            Relocate,
            Ready,
            Split,
            Chain,
            Prepare,
            Copy,
            Tired,
            Fizzle
        }

        private enum CopyForm
        {
            Blob,
            Cube,
            Slam,
            Laser,
            Sweep,
            Song
        }

        protected override IReadOnlyList<Sprite> DieFrames => Field.Sprites.MorphBossDie;

        protected override void Think(float deltaTime)
        {
            switch (state)
            {
                case MorphState.Relocate:
                    Begin(MorphState.Ready, ReadyText, BossMood.Calm, BossGuard.Normal);
                    break;
                case MorphState.Ready:
                    FacePlayer();
                    if (StateTime >= ReadySeconds)
                    {
                        if (AddsAlive <= 0)
                        {
                            Begin(MorphState.Split, SplitText, BossMood.Calm, BossGuard.Normal);
                        }
                        else
                        {
                            BeginChain();
                        }
                    }

                    break;
                case MorphState.Split:
                    if (StateTime >= SplitSeconds)
                    {
                        Field.Effects.Play(Field.Sprites.FxPoof, Body.Center, 16f);
                        SummonAdds(adds, SummonCount);
                        BeginChain();
                    }

                    break;
                case MorphState.Chain:
                    chained = NearestAdd();
                    DrawChain(Mathf.Clamp01(StateTime / ChainSeconds));
                    if (StateTime >= ChainSeconds)
                    {
                        form = Resolve(chained, out copyFrames);
                        prepareDamage = 0;
                        Begin(MorphState.Prepare, PrepareText, BossMood.Exposed, BossGuard.Exposed);
                    }

                    break;
                case MorphState.Prepare:
                    DrawChain(1f);
                    if (StateTime >= PrepareSeconds)
                    {
                        BeginCopy();
                    }

                    break;
                case MorphState.Copy:
                    if (TickCopy(deltaTime))
                    {
                        EndCopy();
                    }

                    break;
                case MorphState.Tired:
                    if (StateTime >= TiredSeconds)
                    {
                        Relocate();
                    }

                    break;
                case MorphState.Fizzle:
                    if (StateTime >= FizzleSeconds)
                    {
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
                case MorphState.Copy:
                    return Clock.Loop(copyFrames, form == CopyForm.Blob ? 14f : 8f);
                case MorphState.Split:
                case MorphState.Prepare:
                    return Clock.Loop(sprites.MorphBossIdle, 16f);
                case MorphState.Tired:
                case MorphState.Fizzle:
                    return sprites.MorphBossDie[Mathf.Min(2 + Mathf.FloorToInt(StateTime * 3f) % 2, sprites.MorphBossDie.Count - 1)];
                default:
                    return Clock.Loop(sprites.MorphBossIdle, 8f);
            }
        }

        protected override void OnHurt(int damage, bool isCounter)
        {
            if (state == MorphState.Prepare)
            {
                prepareDamage += damage;
                if (prepareDamage >= FizzleDamage || isCounter)
                {
                    chain.Hide();
                    Field.Play(UiSound.Error);
                    Field.Shake(3f, 0.25f);
                    Begin(MorphState.Fizzle, FizzleText, BossMood.Exposed, BossGuard.Exposed);
                }

                return;
            }

            if (state == MorphState.Copy && isCounter)
            {
                AddOverload(32f);
            }
        }

        protected override void OnBreakStart()
        {
            chain.Hide();
            laser.Hide();
            cubeRain.Cancel();
            errorSweep.Cancel();
            View.SetScale(1);
            Tint = Color.white;
            Say(FizzleText, BossMood.Exposed);
        }

        protected override void OnBreakEnd()
        {
            Relocate();
        }

        protected override void OnLanded()
        {
            if (state == MorphState.Copy && form == CopyForm.Slam)
            {
                Quake();
            }
        }

        protected override void OnDefeated()
        {
            chain.Hide();
            laser.Hide();
            cubeRain.Cancel();
            errorSweep.Cancel();
            View.SetScale(1);
            Tint = Color.white;
        }

        protected override void OnDispose()
        {
            chain.Destroy();
            laser.Destroy();
            cubeRain.Dispose();
            errorSweep.Dispose();
        }

        private void Begin(MorphState next, string text, BossMood mood, BossGuard guard)
        {
            state = next;
            Guard = guard;
            Enter();
            Say(text, mood);
        }

        private void Relocate()
        {
            chain.Hide();
            Begin(MorphState.Relocate, MoveText, BossMood.Calm, BossGuard.Normal);
            GlideTo(PickArenaSpot(), GlideSeconds, GlideHeight);
        }

        private void BeginChain()
        {
            chained = null;
            Begin(MorphState.Chain, ChainText, BossMood.Calm, BossGuard.Normal);
            Field.Play(UiSound.Static);
        }

        private void DrawChain(float progress)
        {
            if (chained == null || chained.IsDefeated)
            {
                chain.Hide();
                return;
            }

            Vector2 from = Body.Center;
            Vector2 to = Vector2.Lerp(from, chained.Hurtbox.center, progress);
            chain.Show(from, to, 2f, Mathf.FloorToInt(StateTime * 16f) % 2 == 0 ? ChainColor : Color.white);
        }

        private IEnemy NearestAdd()
        {
            IEnemy best = null;
            float bestDistance = float.MaxValue;
            IReadOnlyList<IPlayActor> actors = Field.Actors;
            for (int i = 0; i < actors.Count; i++)
            {
                if (!(actors[i] is IEnemy enemy) || ReferenceEquals(enemy, this) || enemy.IsDefeated || enemy is ClubSite || enemy is FakeWindow)
                {
                    continue;
                }

                float distance = (enemy.Hurtbox.center - Body.Center).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = enemy;
                }
            }

            return best;
        }

        private CopyForm Resolve(IEnemy target, out IReadOnlyList<Sprite> frames)
        {
            PlaySprites sprites = Field.Sprites;
            switch (target)
            {
                case UnityCube _:
                    frames = sprites.CubeCast;
                    return CopyForm.Cube;
                case ErrorPopup _:
                    frames = sprites.PopupEye;
                    return CopyForm.Sweep;
                case LaserBear _:
                    frames = sprites.BearCharge;
                    return CopyForm.Laser;
                case SingerBalloon _:
                    frames = sprites.SingerSing;
                    return CopyForm.Song;
                case MorphSlime _:
                    frames = sprites.SlimeWalk;
                    return CopyForm.Slam;
                case FileWorm _:
                    frames = sprites.WormWalk;
                    return CopyForm.Slam;
                case StudioCharger _:
                    frames = sprites.StudioWalk;
                    return CopyForm.Slam;
                case RiderThrower _:
                    frames = sprites.RiderWalk;
                    return CopyForm.Slam;
                case SecurityGuard _:
                    frames = sprites.GuardAlert;
                    return CopyForm.Slam;
                default:
                    frames = sprites.MorphBossIdle;
                    return CopyForm.Blob;
            }
        }

        private void BeginCopy()
        {
            chain.Hide();
            Field.Effects.Play(Field.Sprites.FxPoof, Body.Center, 16f);
            Field.Play(UiSound.PowerUp);
            bool copied = form != CopyForm.Blob;
            Tint = copied ? MorphSlime.MorphTint : Color.white;
            View.SetScale(copied ? CopyScale : 1);
            count = 0;
            timer = 0.3f;
            spin = 0f;
            SpawnFakeWindow();
            Begin(MorphState.Copy, CopyText(), BossMood.Danger, BossGuard.Normal);
            if (form == CopyForm.Cube)
            {
                cubeRain.Begin(Hurtbox);
            }
            else if (form == CopyForm.Sweep)
            {
                errorSweep.Begin(Hurtbox);
            }
        }

        private void SpawnFakeWindow()
        {
            if (Field.CountActive<FakeWindow>() >= 2)
            {
                return;
            }

            Rect area = Field.World.Area;
            Vector2 spot = new Vector2(Random.Range(area.xMin + 24f, area.xMax - 120f), Random.Range(area.yMin + 70f, area.yMax - 80f));
            Field.Spawn(new FakeWindow(Field, spot));
        }

        private string CopyText()
        {
            switch (form)
            {
                case CopyForm.Cube:
                    return CubeText;
                case CopyForm.Slam:
                    return SlamText;
                case CopyForm.Laser:
                    return LaserText;
                case CopyForm.Sweep:
                    return SweepText;
                case CopyForm.Song:
                    return SongText;
                default:
                    return BlobText;
            }
        }

        private bool TickCopy(float deltaTime)
        {
            switch (form)
            {
                case CopyForm.Cube:
                    FacePlayer();
                    return cubeRain.Tick(deltaTime, Hurtbox);
                case CopyForm.Sweep:
                    FacePlayer();
                    return errorSweep.Tick(deltaTime, Hurtbox);
                case CopyForm.Laser:
                    return TickLaser(deltaTime);
                case CopyForm.Slam:
                    return TickSlam(deltaTime);
                case CopyForm.Song:
                    return TickSong(deltaTime);
                default:
                    return TickBlob(deltaTime);
            }
        }

        private void EndCopy()
        {
            laser.Hide();
            View.SetScale(1);
            Tint = Color.white;
            Field.Effects.Play(Field.Sprites.FxPoof, Body.Center, 16f);
            Field.Play(UiSound.Static);
            Begin(MorphState.Tired, TiredText, BossMood.Exposed, BossGuard.Exposed);
        }

        private bool TickLaser(float deltaTime)
        {
            Vector2 eyes = Body.Center + new Vector2(Facing * 8f, -10f);
            if (StateTime < LaserChargeSeconds)
            {
                FacePlayer();
                laser.Telegraph(eyes, StateTime);
                return false;
            }

            if (laser.Fire(eyes, LaserTurn, LaserThickness, LaserDamage, deltaTime))
            {
                AddOverload(42f * deltaTime);
            }

            return StateTime >= LaserChargeSeconds + LaserFireSeconds;
        }

        private bool TickSlam(float deltaTime)
        {
            timer -= deltaTime;
            if (timer > 0f)
            {
                return false;
            }

            if (count >= SlamCount)
            {
                return true;
            }

            count++;
            timer = SlamPause;
            FacePlayer();
            GlideTo(Player.Body.Feet, SlamHopSeconds, SlamHeight);
            Field.Play(UiSound.Jump);
            return false;
        }

        private void Quake()
        {
            Vector2 center = Body.Center;
            FireRing(center, QuakeBullets, QuakeRingSpeed, 15f, SmallDamage);
            Fire(center, new Vector2(-QuakeSpeed, 0f), SlamDamage);
            Fire(center, new Vector2(QuakeSpeed, 0f), SlamDamage);
            HurtOnTouch(SlamDamage);
            Field.Shake(4f, 0.25f);
            Field.Play(UiSound.Shockwave);
        }

        private bool TickSong(float deltaTime)
        {
            FacePlayer();
            Field.HasteEnemies(HasteScale, HasteRefresh);
            timer -= deltaTime;
            if (timer <= 0f)
            {
                timer = SongInterval;
                spin += SongTurn;
                FireRing(Muzzle, SongArms, SongSpeed, spin, SmallDamage, Field.Sprites.FxNote, 0);
                Field.Play(UiSound.Shoot);
            }

            return StateTime >= SongSeconds;
        }

        private bool TickBlob(float deltaTime)
        {
            FacePlayer();
            timer -= deltaTime;
            if (timer > 0f)
            {
                return false;
            }

            if (count >= BlobVolleys)
            {
                return true;
            }

            count++;
            timer = BlobInterval;
            Vector2 mouth = Muzzle;
            FireFan(mouth, AimAtPlayer(mouth), BlobFan, BlobStep, BlobSpeed, SmallDamage);
            if (count == BlobVolleys)
            {
                FireRing(mouth, BlobRing, BlobSpeed * 0.78f, Random.Range(0f, 30f), SmallDamage, null, 0);
            }

            Field.Play(UiSound.Shoot);
            return false;
        }
    }
}
