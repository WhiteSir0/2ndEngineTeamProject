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
        private const int QuakeBullets = 18;
        private const float QuakeRingSpeed = 88f;
        private const int SlamDamage = 7;
        private const float LaserWarnSeconds = 0.4f;
        private const float LaserChargeSeconds = 0.6f;
        private const float LaserFireSeconds = 2.6f;
        private const float LaserLockLead = 0.3f;
        private const float LaserTurn = 40f;
        private const float LaserWidth = 8f;
        private const int LaserDamage = 8;
        private const float LaserBurstInterval = 0.48f;
        private const int PatternCycle = 5;
        private const int MirrorSlot = 1;
        private const int TridentSlot = 3;
        private const int MarqueeSlot = 4;
        private const float MirrorPoseSeconds = 0.55f;
        private const float MirrorVolleyGap = 1.6f;
        private const int MirrorVolleys = 2;
        private const int MirrorVolleysEnraged = 3;
        private const float MirrorStagger = 0.4f;
        private const float MirrorMinGap = 150f;
        private const float MirrorEdge = 30f;
        private const float MirrorWidth = 12f;
        private const float MirrorWarn = 0.55f;
        private const float MirrorCharge = 0.7f;
        private const float MirrorSustain = 0.55f;
        private const float MirrorLockLead = 0.3f;
        private const float MirrorFlickerHz = 12f;
        private const float TridentPoseSeconds = 0.65f;
        private const int TridentArms = 3;
        private const float TridentWidth = 14f;
        private const float TridentWarn = 0.6f;
        private const float TridentCharge = 0.8f;
        private const float TridentSustain = 2.8f;
        private const float TridentFade = 0.3f;
        private const float TridentSpin = 44f;
        private const float TridentReach = 200f;
        private const float TridentOrbInterval = 0.95f;
        private const float TridentOrbSpeed = 46f;
        private const float TridentSplitRadius = 22f;
        private const float MarqueePoseSeconds = 0.55f;
        private const float MarqueeGap = 1.5f;
        private const int MarqueeSelections = 3;
        private const int MarqueeSelectionsEnraged = 4;
        private const float MarqueeEndSeconds = 1.5f;
        private const float MarqueeHalfWidth = 76f;
        private const float MarqueeHalfHeight = 58f;
        private const float MarqueeEdge = 8f;
        private const float MarqueeSpacing = 12f;
        private const float MarqueeExitHalf = 22f;
        private const float MarqueePull = 68f;
        private const float MarqueeLimit = 96f;
        private const float MarqueeStarSpeed = 50f;
        private const float WindupGap = 0.16f;
        private const float EnragedRatio = 0.5f;
        private const float EyeForward = 8f;
        private const float EyeLift = 10f;
        private const float SongSeconds = 4.2f;
        private const float SongInterval = 0.17f;
        private const float SongTurn = 18f;
        private const int SongArms = 6;
        private const float SongSpeed = 76f;
        private const float CopyPulseInterval = 0.55f;
        private const float HasteScale = 1.2f;
        private const float HasteRefresh = 0.25f;
        private const int BlobVolleys = 6;
        private const float BlobInterval = 0.42f;
        private const int BlobFan = 9;
        private const float BlobSpread = 76f;
        private const float BlobSpeed = 82f;
        private const int BlobRing = 20;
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
        private static readonly Color MirrorColor = new Color32(0x60, 0xE8, 0xFF, 0xFF);
        private static readonly Color MirrorFade = new Color32(0x60, 0xE8, 0xFF, 0x90);
        private static readonly Color TridentColor = new Color32(0xFF, 0x7C, 0xD8, 0xFF);
        private static readonly Color MarqueeExitColor = new Color32(0x60, 0xF0, 0x80, 0xFF);

        private readonly IReadOnlyList<WaveSpawnKind> adds;
        private readonly BeamView chain;
        private readonly SteeredLaser laser;
        private readonly ActorView mirror;
        private readonly LaserWindup windup;
        private readonly IBossAttack cubeRain;
        private readonly IBossAttack errorSweep;
        private MorphState state = MorphState.Relocate;
        private CopyForm form;
        private IReadOnlyList<Sprite> copyFrames;
        private IEnemy chained;
        private int prepareDamage;
        private int count;
        private float timer;
        private float auxTimer;
        private float spin;
        private int cycle;
        private int volleys;
        private float tridentTurn;
        private Vector2 mirrorFeet;

        public MorphBoss(Playfield field, EnemySpawner spawner, string title, int maxHealth, IReadOnlyList<WaveSpawnKind> adds)
            : base(field, spawner, "MorphBoss", title, maxHealth, new Vector2(40f, 32f))
        {
            this.adds = adds;
            chain = new BeamView(field.Fx, "MorphChain");
            laser = new SteeredLaser(field, "MorphLaserMirror");
            mirror = ActorView.Feet(field.ActorRoot, "MorphMirror");
            mirror.SetVisible(false);
            windup = new LaserWindup(field);
            cubeRain = new CubeRainAttack(field);
            errorSweep = new ErrorSweepAttack(field);
            SetCards(MorphBossCards.Create());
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
            Fizzle,
            Mirror,
            Trident,
            Marquee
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

        private Vector2 Eyes => Body.Center + new Vector2(Facing * EyeForward, -EyeLift);
        private int MirrorFacing => Player.Body.Center.x < mirrorFeet.x ? -1 : 1;
        private Vector2 MirrorEyes => mirrorFeet + new Vector2(MirrorFacing * EyeForward, -Body.Size.y * 0.5f - EyeLift);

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
                        NextPattern();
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
                case MorphState.Mirror:
                    TickMirror(deltaTime);
                    break;
                case MorphState.Trident:
                    TickTrident(deltaTime);
                    break;
                case MorphState.Marquee:
                    TickMarquee(deltaTime);
                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            if (IsCardActive)
            {
                return Clock.Loop(sprites.MorphBossIdle, 16f);
            }

            switch (state)
            {
                case MorphState.Copy:
                    return Clock.Loop(copyFrames, form == CopyForm.Blob ? 14f : 8f);
                case MorphState.Split:
                case MorphState.Prepare:
                case MorphState.Mirror:
                case MorphState.Trident:
                case MorphState.Marquee:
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
            StopAll();
            Say(FizzleText, BossMood.Exposed);
        }

        protected override void OnBreakEnd()
        {
            Relocate();
        }

        protected override void OnCardStarted()
        {
            StopAll();
        }

        protected override void OnCardEnded()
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
            StopAll();
        }

        protected override void OnDispose()
        {
            chain.Destroy();
            laser.Destroy();
            mirror.Destroy();
            cubeRain.Dispose();
            errorSweep.Dispose();
        }

        private void StopAll()
        {
            chain.Hide();
            laser.Cancel();
            mirror.SetVisible(false);
            cubeRain.Cancel();
            errorSweep.Cancel();
            View.SetScale(1);
            Tint = Color.white;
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

        private void NextPattern()
        {
            int slot = cycle % PatternCycle;
            cycle++;
            if (slot == MirrorSlot)
            {
                BeginMirror();
            }
            else if (slot == TridentSlot)
            {
                BeginTrident();
            }
            else if (slot == MarqueeSlot)
            {
                BeginMarquee();
            }
            else if (AddsAlive <= 0)
            {
                Begin(MorphState.Split, SplitText, BossMood.Calm, BossGuard.Normal);
            }
            else
            {
                BeginChain();
            }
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
            timer = 0.25f;
            auxTimer = 0.35f;
            spin = 0f;
            SpawnFakeWindow();
            Begin(MorphState.Copy, CopyText(), BossMood.Danger, BossGuard.Normal);
            Declare(CopyPattern());
            if (form == CopyForm.Cube)
            {
                cubeRain.Begin(Hurtbox);
            }
            else if (form == CopyForm.Sweep)
            {
                errorSweep.Begin(Hurtbox);
            }
            else if (form == CopyForm.Laser)
            {
                FacePlayer();
                LaserShot shot = LaserShot.Of(DanmakuTint.Red, Eyes, 0f, LaserWidth)
                    .Hurting(LaserDamage)
                    .Timed(LaserWarnSeconds, LaserChargeSeconds, LaserFireSeconds, LaserShot.DefaultFade);
                laser.Charge(in shot, LaserLockLead);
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

        private string CopyPattern()
        {
            switch (form)
            {
                case CopyForm.Cube:
                    return BossPatternTexts.MorphCube;
                case CopyForm.Slam:
                    return BossPatternTexts.MorphSlam;
                case CopyForm.Laser:
                    return BossPatternTexts.MorphLaser;
                case CopyForm.Sweep:
                    return BossPatternTexts.MorphSweep;
                case CopyForm.Song:
                    return BossPatternTexts.MorphSong;
                default:
                    return BossPatternTexts.MorphBlob;
            }
        }

        private bool TickCopy(float deltaTime)
        {
            switch (form)
            {
                case CopyForm.Cube:
                    FacePlayer();
                    EmitCopyPulse(deltaTime, DanmakuTint.Cyan);
                    return cubeRain.Tick(deltaTime, Hurtbox);
                case CopyForm.Sweep:
                    FacePlayer();
                    EmitCopyPulse(deltaTime, DanmakuTint.Purple);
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
            laser.Cancel();
            View.SetScale(1);
            Tint = Color.white;
            Field.Effects.Play(Field.Sprites.FxPoof, Body.Center, 16f);
            Field.Play(UiSound.Static);
            Begin(MorphState.Tired, TiredText, BossMood.Exposed, BossGuard.Exposed);
        }

        private bool TickLaser(float deltaTime)
        {
            Vector2 eyes = Eyes;
            laser.Tick(deltaTime, eyes, LaserTurn);
            if (!laser.IsFiring)
            {
                FacePlayer();
                return !laser.IsAlive;
            }

            if (laser.IsMirrored)
            {
                AddOverload(42f * deltaTime);
            }

            auxTimer -= deltaTime;
            if (auxTimer <= 0f)
            {
                auxTimer = LaserBurstInterval;
                spin = Mathf.Repeat(spin + 17f, 360f);
                DanmakuField danmaku = Field.Danmaku;
                DanmakuShot stars = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Purple, eyes, spin, 66f).Hurting(5);
                DanmakuShot bubbles = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Cyan, eyes, spin + 15f, 52f).Hurting(5);
                danmaku.Ring(in stars, danmaku.Scaled(10));
                danmaku.Ring(in bubbles, danmaku.Scaled(5));
            }

            return false;
        }

        private void BeginMirror()
        {
            FacePlayer();
            Rect area = Field.World.Area;
            float here = Body.Center.x;
            float x = area.center.x * 2f - here;
            if (Mathf.Abs(x - here) < MirrorMinGap)
            {
                x = here < area.center.x ? here + MirrorMinGap : here - MirrorMinGap;
            }

            mirrorFeet = new Vector2(Mathf.Clamp(x, area.xMin + MirrorEdge, area.xMax - MirrorEdge), Body.Feet.y);
            volleys = 0;
            windup.Reset();
            Tint = MirrorColor;
            mirror.SetVisible(true);
            mirror.Place(mirrorFeet);
            Field.Effects.Play(Field.Sprites.FxPoof, mirrorFeet - new Vector2(0f, Body.Size.y * 0.5f), 16f);
            Field.Play(UiSound.Static);
            Begin(MorphState.Mirror, BossLaserTexts.MorphMirror, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.MorphMirror);
        }

        private void TickMirror(float deltaTime)
        {
            FacePlayer();
            ShowMirror();
            int planned = HealthRatio <= EnragedRatio ? MirrorVolleysEnraged : MirrorVolleys;
            float nextAt = MirrorPoseSeconds + volleys * MirrorVolleyGap;
            if (volleys < planned)
            {
                windup.Gather(Eyes, MirrorColor, 34f, WindupGap, deltaTime);
                if (StateTime >= nextAt)
                {
                    FireMirrorVolley();
                }

                return;
            }

            if (!Beams.IsBusy)
            {
                mirror.SetVisible(false);
                Field.Effects.Play(Field.Sprites.FxPoof, mirrorFeet - new Vector2(0f, Body.Size.y * 0.5f), 16f);
                EndCopy();
            }
        }

        private void ShowMirror()
        {
            mirror.Show(Clock.Loop(Field.Sprites.MorphBossIdle, 8f));
            mirror.Face(MirrorFacing);
            mirror.SetColor(Mathf.FloorToInt(StateTime * MirrorFlickerHz) % 2 == 0 ? MirrorColor : MirrorFade);
        }

        private void FireMirrorVolley()
        {
            float stagger = volleys % 2 == 0 ? 0f : MirrorStagger;
            volleys++;
            LaserShot own = LaserShot.Of(DanmakuTint.Purple, Eyes, 0f, MirrorWidth)
                .Aimed(MirrorLockLead)
                .Timed(MirrorWarn, MirrorCharge, MirrorSustain, LaserShot.DefaultFade);
            LaserShot copy = own.At(MirrorEyes).Colored(DanmakuTint.Cyan).Warned(MirrorWarn + stagger);
            Beams.Attach(in own, Body.Center);
            Beams.Fire(in copy);
            windup.Pose(Eyes, MirrorColor, 40f);
            windup.Pose(MirrorEyes, MirrorColor, 40f);
            Field.Play(UiSound.Warning);
            DanmakuField danmaku = Field.Danmaku;
            DanmakuShot stars = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Purple, Eyes, volleys * 17f, 58f).Hurting(5);
            DanmakuShot bubbles = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Cyan, MirrorEyes, volleys * 17f + 15f, 50f).Hurting(5);
            danmaku.Ring(in stars, danmaku.Scaled(8));
            danmaku.Ring(in bubbles, danmaku.Scaled(8));
        }

        private void BeginTrident()
        {
            FacePlayer();
            volleys = 0;
            auxTimer = TridentOrbInterval;
            tridentTurn = Random.value < 0.5f ? 1f : -1f;
            windup.Reset();
            Tint = TridentColor;
            View.SetScale(2);
            Field.Play(UiSound.PowerUp);
            Begin(MorphState.Trident, BossLaserTexts.MorphTrident, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.MorphTrident);
        }

        private void TickTrident(float deltaTime)
        {
            if (volleys == 0)
            {
                windup.Gather(Body.Center, TridentColor, 48f, WindupGap, deltaTime);
                if (StateTime >= TridentPoseSeconds)
                {
                    SplitTrident();
                }

                return;
            }

            if (Beams.IsFiring)
            {
                EmitTridentOrbs(deltaTime);
            }

            if (!Beams.IsBusy)
            {
                EndCopy();
            }
        }

        private void SplitTrident()
        {
            volleys = 1;
            View.SetScale(1);
            Vector2 center = Body.Center;
            float baseAngle = Field.Danmaku.AngleTo(center) + 180f / TridentArms;
            for (int i = 0; i < TridentArms; i++)
            {
                float angle = baseAngle + i * 360f / TridentArms;
                LaserShot arm = LaserShot.Of(DanmakuTint.Pink, center, angle, TridentWidth)
                    .Reaching(TridentReach)
                    .Spinning(tridentTurn * TridentSpin)
                    .Timed(TridentWarn, TridentCharge, TridentSustain, TridentFade)
                    .Marked();
                Beams.Attach(in arm, center);
                float radians = angle * Mathf.Deg2Rad;
                Field.Effects.Play(Field.Sprites.SlimeMorph, center + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * TridentSplitRadius, 14f);
            }

            windup.Pose(center, TridentColor, 64f);
            Field.Play(UiSound.Warning);
            Say(BossLaserTexts.MorphTridentFire, BossMood.Danger);
        }

        private void EmitTridentOrbs(float deltaTime)
        {
            auxTimer -= deltaTime;
            if (auxTimer > 0f)
            {
                return;
            }

            auxTimer = TridentOrbInterval;
            spin = Mathf.Repeat(spin + 23f, 360f);
            DanmakuField danmaku = Field.Danmaku;
            DanmakuShot orbs = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Purple, Body.Center, spin, TridentOrbSpeed).Hurting(5);
            danmaku.Ring(in orbs, danmaku.Scaled(9));
            Field.Play(UiSound.Shoot);
        }

        private void BeginMarquee()
        {
            FacePlayer();
            volleys = 0;
            windup.Reset();
            Tint = MarqueeExitColor;
            Field.Play(UiSound.Static);
            Begin(MorphState.Marquee, BossPatternTexts.MorphMarqueeBanner, BossMood.Danger, BossGuard.Normal);
            Declare(BossPatternTexts.MorphMarquee);
        }

        private void TickMarquee(float deltaTime)
        {
            FacePlayer();
            int planned = HealthRatio <= EnragedRatio ? MarqueeSelectionsEnraged : MarqueeSelections;
            if (volleys < planned)
            {
                windup.Gather(Eyes, MarqueeExitColor, 36f, WindupGap, deltaTime);
                if (StateTime >= MarqueePoseSeconds + volleys * MarqueeGap)
                {
                    SelectAll();
                }

                return;
            }

            if (StateTime >= MarqueePoseSeconds + (planned - 1) * MarqueeGap + MarqueeEndSeconds)
            {
                EndCopy();
            }
        }

        private void SelectAll()
        {
            volleys++;
            Rect area = Field.World.Area;
            Vector2 player = Player.Body.Center;
            float halfWidth = Mathf.Min(MarqueeHalfWidth, area.width * 0.5f - MarqueeEdge);
            float halfHeight = Mathf.Min(MarqueeHalfHeight, area.height * 0.5f - MarqueeEdge);
            Vector2 center = new Vector2(
                Mathf.Clamp(player.x, area.xMin + MarqueeEdge + halfWidth, area.xMax - MarqueeEdge - halfWidth),
                Mathf.Clamp(player.y, area.yMin + MarqueeEdge + halfHeight, area.yMax - MarqueeEdge - halfHeight));
            Rect box = new Rect(center.x - halfWidth, center.y - halfHeight, halfWidth * 2f, halfHeight * 2f);
            float exitX = center.x <= area.center.x ? box.xMax : box.xMin;
            float exitY = center.y <= area.center.y ? box.yMax : box.yMin;
            Vector2 exit = Random.value < 0.5f ? new Vector2(exitX, center.y) : new Vector2(center.x, exitY);
            DanmakuField danmaku = Field.Danmaku;
            float spacing = MarqueeSpacing / danmaku.Density;
            int columns = Mathf.Max(1, Mathf.RoundToInt(box.width / spacing));
            int rows = Mathf.Max(1, Mathf.RoundToInt(box.height / spacing));
            for (int i = 0; i < columns; i++)
            {
                float step = box.width * i / columns;
                MarchingAnt(danmaku, new Vector2(box.xMin + step, box.yMin), center, exit, i);
                MarchingAnt(danmaku, new Vector2(box.xMax - step, box.yMax), center, exit, i);
            }

            for (int i = 0; i < rows; i++)
            {
                float step = box.height * i / rows;
                MarchingAnt(danmaku, new Vector2(box.xMax, box.yMin + step), center, exit, i + 1);
                MarchingAnt(danmaku, new Vector2(box.xMin, box.yMax - step), center, exit, i + 1);
            }

            DanmakuShot stars = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Purple, Eyes, volleys * 17f, MarqueeStarSpeed).Hurting(5);
            danmaku.Ring(in stars, danmaku.Scaled(8));
            windup.Pose(Eyes, MarqueeExitColor, 44f);
            Field.Rings.Burst(exit, MarqueeExitColor, 34f, 6f, 0.5f);
            Field.Numbers.Show(exit, BossLaserTexts.SafeCallout, MarqueeExitColor);
            Field.Play(UiSound.Warning);
        }

        private static void MarchingAnt(DanmakuField danmaku, Vector2 point, Vector2 center, Vector2 exit, int index)
        {
            if ((point - exit).sqrMagnitude < MarqueeExitHalf * MarqueeExitHalf)
            {
                return;
            }

            Vector2 inward = center - point;
            float angle = Mathf.Atan2(inward.y, inward.x) * Mathf.Rad2Deg;
            DanmakuShot ant = DanmakuShot.Of(DanmakuStyle.Pellet, index % 2 == 0 ? DanmakuTint.White : DanmakuTint.Purple, point, angle, 0f)
                .Accelerating(MarqueePull, MarqueeLimit)
                .Hurting(5);
            danmaku.Fire(in ant);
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
            DanmakuField danmaku = Field.Danmaku;
            DanmakuShot stars = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Purple, center, 15f, QuakeRingSpeed).Hurting(SmallDamage);
            DanmakuShot bubbles = DanmakuShot.Of(DanmakuStyle.Bubble, DanmakuTint.Pink, center, 0f, 54f).Accelerating(18f, 90f).Hurting(SmallDamage);
            DanmakuShot leftWave = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Cyan, center, 180f, 96f).Hurting(SmallDamage);
            DanmakuShot rightWave = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Cyan, center, 0f, 96f).Hurting(SmallDamage);
            danmaku.Ring(in stars, danmaku.Scaled(QuakeBullets));
            danmaku.Ring(in bubbles, danmaku.Scaled(14));
            danmaku.Fan(in leftWave, danmaku.Scaled(5), 36f);
            danmaku.Fan(in rightWave, danmaku.Scaled(5), 36f);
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
                spin = Mathf.Repeat(spin + SongTurn, 360f);
                count++;
                DanmakuField danmaku = Field.Danmaku;
                Vector2 mouth = Muzzle;
                DanmakuShot stars = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Pink, mouth, spin, SongSpeed).Curving(9f).Hurting(5);
                danmaku.Ring(in stars, danmaku.Scaled(SongArms));
                if (count % 2 == 0)
                {
                    DanmakuShot notes = DanmakuShot.Of(DanmakuStyle.Note, DanmakuTint.Cyan, mouth, -spin, 60f).Curving(-9f).Hurting(5);
                    danmaku.Ring(in notes, danmaku.Scaled(SongArms));
                }

                if (count % 4 == 0)
                {
                    Fire(mouth, AimAtPlayer(mouth) * SongSpeed, SmallDamage, Field.Sprites.FxNote, true);
                    Field.Play(UiSound.Shoot);
                }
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
            DanmakuField danmaku = Field.Danmaku;
            float aim = danmaku.AngleTo(mouth);
            DanmakuTint primary = count % 2 == 0 ? DanmakuTint.Pink : DanmakuTint.Purple;
            DanmakuShot fan = DanmakuShot.Of(DanmakuStyle.Bubble, primary, mouth, aim, BlobSpeed).Hurting(SmallDamage);
            DanmakuShot inner = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.White, mouth, aim, 102f).Hurting(5);
            danmaku.Fan(in fan, danmaku.Scaled(BlobFan), BlobSpread);
            danmaku.Fan(in inner, danmaku.Scaled(5), 36f);
            if (count % 2 == 0)
            {
                DanmakuShot midRing = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Cyan, mouth, count * 13f, 64f).Hurting(5);
                danmaku.Ring(in midRing, danmaku.Scaled(16));
            }

            if (count == BlobVolleys)
            {
                DanmakuShot endRing = DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Pink, mouth, Random.Range(0f, 30f), 76f).Hurting(SmallDamage);
                danmaku.Ring(in endRing, danmaku.Scaled(BlobRing));
                Fire(mouth, AimAtPlayer(mouth) * 96f, SmallDamage, null, true);
            }

            Field.Play(UiSound.Shoot);
            return false;
        }

        private void EmitCopyPulse(float deltaTime, DanmakuTint tint)
        {
            auxTimer -= deltaTime;
            if (auxTimer > 0f)
            {
                return;
            }

            auxTimer = CopyPulseInterval;
            spin = Mathf.Repeat(spin + 19f, 360f);
            DanmakuField danmaku = Field.Danmaku;
            DanmakuShot pulse = DanmakuShot.Of(DanmakuStyle.Star, tint, Muzzle, spin, 64f).Hurting(5);
            danmaku.Ring(in pulse, danmaku.Scaled(12));
        }
    }
}
