using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class MorphBoss : SpriteBoss
    {
        private const float ReadySeconds = 0.8f;
        private const float SplitSeconds = 1.2f;
        private const float ChainSeconds = 1f;
        private const float PrepareSeconds = 1.8f;
        private const int FizzleDamage = 60;
        private const float FizzleSeconds = 2.2f;
        private const float TiredSeconds = 2.1f;
        private const float HopSeconds = 0.8f;
        private const float HopHeight = 70f;
        private const int CopyScale = 3;
        private const int SummonCount = 2;
        private const int SlamCount = 3;
        private const float SlamPause = 0.35f;
        private const float SlamHopSeconds = 0.65f;
        private const float SlamHeight = 90f;
        private const float QuakeSpeed = 150f;
        private const int QuakeBullets = 7;
        private const float QuakeRingSpeed = 85f;
        private const int SlamDamage = 7;
        private const float LaserChargeSeconds = 1f;
        private const float LaserFireSeconds = 3f;
        private const float LaserTurn = 40f;
        private const float LaserThickness = 4f;
        private const int LaserDamage = 8;
        private const float SongSeconds = 4.5f;
        private const float SongInterval = 0.2f;
        private const float SongTurn = 23f;
        private const int SongArms = 3;
        private const float SongSpeed = 70f;
        private const float HasteScale = 1.2f;
        private const float HasteRefresh = 0.25f;
        private const int BlobVolleys = 4;
        private const float BlobInterval = 0.7f;
        private const int BlobFan = 5;
        private const float BlobStep = 14f;
        private const float BlobSpeed = 110f;
        private const int BlobRing = 12;
        private const int SmallDamage = 6;
        private const string EntryText = "메타몽이 떨어졌습니다!";
        private const string ReadyText = "메타몽이 주위를 살핍니다.";
        private const string SplitText = "몸을 나누는 중...";
        private const string ChainText = "가까운 적을 흉내 내려 합니다!";
        private const string PrepareText = "변신 준비 중! 지금 공격하세요!";
        private const string FizzleText = "변신 실패! 흐물흐물해졌습니다!";
        private const string TiredText = "변신이 풀렸습니다! 지금 공격!";
        private const string MoveText = "다른 자리로 뛰어갑니다.";
        private const string CubeText = "큐브 변신! 떨어지는 큐브 주의!";
        private const string SlamText = "몸통 박치기! 충격파는 점프!";
        private const string LaserText = "곰돌이 변신! 레이저를 피하세요!";
        private const string SweepText = "오류 창 변신! 초록 틈으로!";
        private const string SongText = "노래 풍선 변신! 음표를 피하세요!";
        private const string BlobText = "흉내 실패! 덩어리를 뱉습니다!";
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

        protected override void OnHurt(int damage)
        {
            if (state != MorphState.Prepare)
            {
                return;
            }

            prepareDamage += damage;
            if (prepareDamage < FizzleDamage)
            {
                return;
            }

            chain.Hide();
            Field.Play(UiSound.Error);
            Field.Shake(3f, 0.3f);
            Begin(MorphState.Fizzle, FizzleText, BossMood.Exposed, BossGuard.Exposed);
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
            HopTo(PickPerch(), HopSeconds, HopHeight);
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
                if (!(actors[i] is IEnemy enemy) || ReferenceEquals(enemy, this) || enemy.IsDefeated || enemy is ClubSite)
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
            timer = 0.4f;
            spin = 0f;
            Begin(MorphState.Copy, CopyText(), BossMood.Danger, BossGuard.Guarded);
            if (form == CopyForm.Cube)
            {
                cubeRain.Begin(Hurtbox);
            }
            else if (form == CopyForm.Sweep)
            {
                errorSweep.Begin(Hurtbox);
            }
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

            laser.Fire(eyes, LaserTurn, LaserThickness, LaserDamage, deltaTime);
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
            HopTo(PerchUnderPlayer(), SlamHopSeconds, SlamHeight);
            Field.Play(UiSound.Jump);
            return false;
        }

        private void Quake()
        {
            Vector2 feet = Body.Feet;
            Fire(feet + new Vector2(-Body.Size.x * 0.5f, -5f), new Vector2(-QuakeSpeed, 0f), SlamDamage);
            Fire(feet + new Vector2(Body.Size.x * 0.5f, -5f), new Vector2(QuakeSpeed, 0f), SlamDamage);
            for (int i = 0; i < QuakeBullets; i++)
            {
                float angle = Mathf.Lerp(195f, 345f, i / (QuakeBullets - 1f)) * Mathf.Deg2Rad;
                Fire(Body.Center, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * QuakeRingSpeed, SmallDamage);
            }

            HurtOnTouch(SlamDamage);
            Field.Shake(4f, 0.3f);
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
                FireRing(Muzzle, SongArms, SongSpeed, spin, SmallDamage, Field.Sprites.FxNote);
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
                FireRing(mouth, BlobRing, BlobSpeed * 0.75f, Random.Range(0f, 30f), SmallDamage);
            }

            Field.Play(UiSound.Shoot);
            return false;
        }
    }
}
