using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class PrincipalBoss : IBoss, IStunImmune
    {
        private const float AppearSeconds = 0.65f;
        private const float HoverTop = 28f;
        private const float MoveSpeed = 140f;
        private const float SwayWidth = 130f;
        private const float HurtFlashSeconds = 0.1f;
        private const float ExposedScale = 2f;
        private const float ShieldNoticeSeconds = 0.3f;
        private const float PaperSpeed = 94f;
        private const int PaperDamage = 9;
        private const float ShieldVolleyInterval = 1.35f;
        private const float ShieldLineInterval = 3.8f;
        private const float StaggerSeconds = 1.8f;
        private const float SurviveStaggerSeconds = 2.2f;
        private const float GlideSeconds = 0.6f;
        private const float AnnounceSeconds = 1f;
        private const float RuleSeconds = 5.4f;
        private const float ViolationCooldown = 0.9f;
        private const int ViolationDamage = 8;
        private const int DemeritLimit = 3;
        private const int MinStandingWindows = 2;
        private const int ParentCount = 2;
        private const int MaxAdds = 4;
        private const int StampCount = 3;
        private const float StampPulseInterval = 1.15f;
        private const float InklessSeconds = 2f;
        private const float SpeechSeconds = 6.5f;
        private const float WordInterval = 0.6f;
        private const float WordSpeed = 42f;
        private const float WordCeiling = 55f;
        private const float NagInterval = 1.05f;
        private const float NagSpeed = 88f;
        private const float SpeechSpiralInterval = 0.22f;
        private const float RainInterval = 0.36f;
        private const float RainSpeed = 74f;
        private const float CoreBlastRatio = 0.08f;
        private const float StampBounceRatio = 0.06f;
        private const int CoreHeal = 9;
        private const float CoreHaste = 1.25f;
        private const float CoreHasteSeconds = 4f;
        private const float FinalRatio = 0.4f;
        private const float FinalPace = 0.82f;
        private const float FinalRantSeconds = 1.3f;
        private const float BlackoutInterval = 5.5f;
        private const float BlackoutWarn = 1.1f;
        private const float BlackoutSeconds = 3.2f;
        private const float SweepInterval = 11f;
        private const float DyingSeconds = BroadcastShutdown.ClosedAt + 0.1f;
        private const float PoofSeconds = 1.5f;
        private const float PoofInterval = 0.15f;
        private const float OverloadLimit = 160f;
        private const float OverloadScale = 0.6f;
        private const int CardStripTop = 4;
        private const float CardDamageScale = 0.6f;
        private const float CardWindupGlideScale = 2.2f;
        private const float RuleSafeHalfWidth = 34f;
        private const int PatternCycle = 8;
        private const float LaserRestSeconds = 1.5f;
        private const float WindupGap = 0.16f;
        private const float MicPoseSeconds = 0.8f;
        private const int MicArms = 8;
        private const float MicWidth = 12f;
        private const float MicReach = 260f;
        private const float MicWarn = 0.7f;
        private const float MicCharge = 0.8f;
        private const float MicSustain = 3.2f;
        private const float MicFade = 0.3f;
        private const float MicSpin = 26f;
        private const float MicRingGap = 4.6f;
        private const float MicBurstInterval = 0.8f;
        private const float LockPoseSeconds = 0.5f;
        private const float LockGap = 1.6f;
        private const int LockWaves = 2;
        private const float LockSpacing = 64f;
        private const float LockWidth = 10f;
        private const float LockWarn = 0.75f;
        private const float LockCharge = 0.6f;
        private const float LockLead = 0.35f;
        private const float LockSustain = 0.45f;
        private const float LockFade = 0.15f;
        private const float LockPaperInterval = 0.9f;
        private const int ScanPasses = 2;
        private const float ScanPoseSeconds = 0.9f;
        private const float ScanPassPause = 0.45f;
        private const float ScanWidth = 16f;
        private const float ScanGapHalf = 34f;
        private const float ScanWarn = 0.8f;
        private const float ScanCharge = 0.8f;
        private const float ScanSustain = 2.6f;
        private const float ScanFade = 0.25f;
        private const float ScanGapMin = 80f;
        private const float ScanGapMax = 200f;
        private const float ScanBigInterval = 1.3f;
        private const int RollCallSeats = 12;
        private const int RollCallSeatsFinal = 16;
        private const float RollCallPoseSeconds = 0.6f;
        private const float RollCallInterval = 0.28f;
        private const float RollCallTailSeconds = 1f;
        private const float RollCallRow = 22f;
        private const float RollCallLeft = 24f;
        private const float RollCallRight = 200f;
        private const float RollCallNumberDrop = 12f;
        private const float RollCallSpeed = 90f;
        private const float RollCallSpeedStep = 15f;
        private const int RollCallLine = 3;
        private const int RollCallRingEvery = 4;
        private const int RollCallRing = 10;
        private const float RollCallRingSpeed = 60f;
        private const float RollCallMarkFrom = 26f;
        private const float RollCallMarkTo = 4f;
        private const float RollCallMarkSeconds = 0.3f;
        private const float TimetableSeconds = 10f;
        private const float TimetableRingInterval = 1.5f;
        private const int TimetableRing = 16;
        private const float TimetableRingSpeed = 50f;
        private const float TimetableRingTurn = 9f;
        private const int TimetablePaperEvery = 3;
        private const float TimetableRestSeconds = 1.6f;
        private const string EntryText = "에~ 교장입니다.\n바이러스는 교칙 위반!";
        private const string CoreBrokenFormat = "아니, {0}가?!";
        private const string AbsorbText = "코어 폭파! 회복+가속";
        private const string ShieldDownText = "보호막 깨졌다!\n...잠깐만, 당황했네";
        private const string AnnounceFormat = "교칙 발표!\n{0}!";
        private const string GoodStudentText = "어? 모범생?!\n...할 말이 없네";
        private const string BouncedText = "억! 내 도장이!!";
        private const string ViolationFormat = "벌점 {0}/{1}!";
        private const string ParentsText = "학부모 호출!";
        private const string StampText = "결재 들어갑니다!\n창으로 튕겨 봐!";
        private const string InklessText = "인주 다 말랐네...\n잠깐만!";
        private const string SpeechText = "에~ 훈화 말씀\n시작합니다~";
        private const string FinalText = "전교생 하교!\n컴퓨터 다 꺼!";
        private const string NotRespondingText = "응답 없음";
        private const string ShieldHitText = "코어 먼저!";
        private const string DefeatText = "에... 오늘 훈화는\n여기까지...";
        private const string MicRestText = "에... 마이크가\n좀 이상하네?";
        private const string LockRestText = "감지기 과열...\n잠깐 쉬자";
        private const string ScanRestText = "헉헉...\n전원 다시 켜야지";
        private static readonly string[] ShieldLines = { "코어 3개가 날 지키지.", "코어 깨기 전엔 무적!", "코어부터 부숴 보시든가." };
        private static readonly string[] SpeechLines = { "마지막으로~", "진짜 마지막~", "...한 마디만 더." };
        private static readonly string[] Words = { "에~", "또~", "학생 여러분", "마지막으로", "요즘 애들은", "라떼는", "결론적으로", "에헴", "집중!" };
        private static readonly SchoolRule[] RuleOrder = { SchoolRule.NoJumping, SchoolRule.NoDragging, SchoolRule.KeepMoving, SchoolRule.NoAttacking };
        private static readonly BossKind[] CoreKinds = { BossKind.Morph, BossKind.Singer, BossKind.Bear };
        private static readonly Color HealColor = new Color32(0x60, 0xF0, 0x80, 0xFF);
        private static readonly Color PenaltyColor = new Color32(0xFF, 0x40, 0x40, 0xFF);
        private static readonly Color ShieldColor = new Color32(0x40, 0xE0, 0xFF, 0xFF);
        private static readonly Color ExposedNumber = new Color(1f, 0.55f, 0.2f, 1f);
        private static readonly Color MicColor = new Color32(0x70, 0xF0, 0xFF, 0xFF);
        private static readonly Color LockColor = new Color32(0xFF, 0x48, 0x48, 0xFF);
        private static readonly Color ScanColor = new Color32(0x55, 0xFF, 0xFF, 0xFF);
        private static readonly Color RollCallColor = new Color32(0xFF, 0xE0, 0x60, 0xFF);

        private readonly Playfield field;
        private readonly EnemySpawner spawner;
        private readonly IReadOnlyList<WaveSpawnKind> adds;
        private readonly int maxHealth;
        private readonly PrincipalView view;
        private readonly GuardTag guardTag;
        private readonly RuleBoard board;
        private readonly RuleWatch rules;
        private readonly WindowBlackout blackout = new WindowBlackout();
        private readonly ApprovalStamp stamp;
        private readonly BossCardRunner cards;
        private readonly PatternDeclaration declaration;
        private readonly BossLaserSet beams;
        private readonly LaserWindup windup;
        private readonly LockOnGrid grid;
        private readonly ScanLine scan;
        private readonly List<PrincipalCore> cores = new List<PrincipalCore>(3);
        private readonly List<WindowPlatform> candidates = new List<WindowPlatform>(8);
        private PrincipalState state = PrincipalState.Appearing;
        private BossGuard guard = BossGuard.Guarded;
        private SchoolRule currentRule;
        private Vector2 topLeft;
        private Vector2 goal;
        private float age;
        private float stateTime;
        private float timer;
        private float auxTimer;
        private float spiralAngle;
        private float staggerLength = StaggerSeconds;
        private float hurtFlash;
        private float shieldNotice;
        private float violationCooldown;
        private float blackoutTimer = BlackoutInterval;
        private float sweepTimer = SweepInterval;
        private float warnTime = -1f;
        private float overload;
        private WindowPlatform warnTarget;
        private TimetableGrid timetable;
        private int health;
        private int pattern;
        private int ruleIndex;
        private int ruleNumber;
        private int demerits;
        private bool violatedThisRule;
        private int stamps;
        private int spoken;
        private int shieldLine;
        private int shieldVolley;
        private int spiralStep;
        private int summoned;
        private int phase = 1;
        private int volleys;
        private bool finalPending;
        private bool rollLeftward;

        public PrincipalBoss(Playfield field, EnemySpawner spawner, string title, int maxHealth, IReadOnlyList<WaveSpawnKind> adds)
        {
            this.field = field;
            this.spawner = spawner;
            this.adds = adds;
            this.maxHealth = maxHealth;
            health = maxHealth;
            view = new PrincipalView(field, title);
            guardTag = new GuardTag(field);
            board = new RuleBoard(field);
            rules = new RuleWatch(field);
            stamp = new ApprovalStamp(field, blackout, OnStampBounced);
            declaration = new PatternDeclaration(field, PixelIcons.Boss);
            cards = new BossCardRunner(field, maxHealth, CardStripTop, CardDamageScale, declaration);
            cards.SetCards(PrincipalBossCards.Create());
            beams = new BossLaserSet(field.Lasers);
            windup = new LaserWindup(field);
            grid = new LockOnGrid(field);
            scan = new ScanLine(field);
            Rect area = field.World.Area;
            topLeft = new Vector2(area.center.x - PrincipalView.Width * 0.5f, area.yMin + HoverTop);
            goal = topLeft;
            view.Place(topLeft);
            view.SetCollapse(1f);
            view.Say(EntryText, BossMood.Danger);
            SpawnCores();
            field.Play(UiSound.Error);
        }

        private enum PrincipalState
        {
            Appearing,
            Shielded,
            Stagger,
            Glide,
            Announce,
            Rule,
            Stamp,
            Inkless,
            Speech,
            FinalRant,
            MicRing,
            LockOn,
            Scan,
            RollCall,
            Timetable,
            Dying
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => new Rect(topLeft.x, topLeft.y, PrincipalView.Width, PrincipalView.Height);
        public bool CanBeHit => !IsDefeated && state != PrincipalState.Appearing;
        public float HealthRatio => health / (float)maxHealth;
        public int Bounty => 18;
        public bool IsGuarded => ShieldUp || cards.IsInvulnerable;
        public int Phase => phase;
        private bool ShieldUp => CoresAlive > 0;
        private float Pace => phase == 3 ? FinalPace : 1f;
        private Vector2 Mouth => topLeft + PrincipalView.MouthOffset;
        private Vector2 CardOrigin => topLeft + PrincipalView.EyeOffset;

        private bool IsLaserState => state == PrincipalState.MicRing || state == PrincipalState.LockOn || state == PrincipalState.Scan;

        private int CoresAlive
        {
            get
            {
                int alive = 0;
                foreach (PrincipalCore core in cores)
                {
                    if (!core.IsDefeated)
                    {
                        alive++;
                    }
                }

                return alive;
            }
        }

        public void AddOverload(float amount)
        {
            if (IsDefeated || ShieldUp || cards.IsActive || state == PrincipalState.Stagger || state == PrincipalState.Inkless || amount <= 0f)
            {
                return;
            }

            overload += amount * OverloadScale;
            if (overload < OverloadLimit)
            {
                return;
            }

            overload = 0f;
            rules.End();
            board.Hide();
            stamp.Cancel();
            StopLasers();
            EndTimetable();
            declaration.Dismiss();
            field.HitStop(0.1f);
            field.SlowMo(0.35f, 0.2f);
            field.Shake(4.5f, 0.35f);
            field.Play(UiSound.Error);
            staggerLength = StaggerSeconds;
            Enter(PrincipalState.Stagger, BossGuard.Exposed);
            view.Say(ShieldDownText, BossMood.Exposed);
        }

        public void Tick(float deltaTime)
        {
            age += deltaTime;
            stateTime += deltaTime;
            hurtFlash -= deltaTime;
            shieldNotice -= deltaTime;
            violationCooldown -= deltaTime;

            board.Follow(field.World.Area);
            blackout.Tick(deltaTime);
            declaration.Tick(deltaTime);
            float glideDelta = deltaTime;
            if (IsDefeated)
            {
                cards.Tick(deltaTime, CardOrigin);
                Die(deltaTime);
            }
            else if (cards.IsActive)
            {
                glideDelta = cards.IsWindup ? deltaTime * CardWindupGlideScale : deltaTime;
                TickCard(deltaTime);
            }
            else
            {
                cards.Tick(deltaTime, CardOrigin);
                Think(deltaTime);
                if (phase == 3 && !cards.IsActive)
                {
                    TickFinalHazards(deltaTime);
                }
            }

            Glide(glideDelta);
            beams.Follow(CardOrigin);
            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit)
            {
                return;
            }

            bool bypass = hit.Damage >= PlayCheats.OneHitDamage;
            if (ShieldUp)
            {
                if (shieldNotice <= 0f)
                {
                    shieldNotice = ShieldNoticeSeconds;
                    field.Numbers.Show(new Vector2(Hurtbox.center.x, Hurtbox.yMax), ShieldHitText, ShieldColor);
                    field.Play(UiSound.Deny);
                }

                return;
            }

            if (!bypass && cards.IsInvulnerable)
            {
                if (shieldNotice <= 0f)
                {
                    shieldNotice = ShieldNoticeSeconds;
                    field.Numbers.Show(new Vector2(Hurtbox.center.x, Hurtbox.yMax), BossCardTexts.InvulnerableCallout, ShieldColor);
                    field.Play(UiSound.Deny);
                }

                return;
            }

            bool exposed = !cards.IsActive && guard == BossGuard.Exposed;
            float scale = cards.IsActive ? cards.DamageScale : exposed ? ExposedScale : 1f;
            int damage = bypass ? hit.Damage : Mathf.Max(1, Mathf.RoundToInt(hit.Damage * scale));
            ApplyDirectDamage(damage, exposed, bypass);
            if (!IsDefeated && !cards.IsActive && hit.Overload > 0f)
            {
                AddOverload(hit.Overload);
            }
        }

        public void Dispose()
        {
            cards.Dispose();
            rules.Dispose();
            blackout.RestoreAll();
            stamp.Destroy();
            board.Destroy();
            guardTag.Destroy();
            declaration.Destroy();
            EndTimetable();
            view.Destroy();
        }

        private void ApplyDirectDamage(int damage, bool exposed, bool bypass)
        {
            int applied = cards.ClampDamage(health, damage, bypass);
            if (applied <= 0)
            {
                return;
            }

            health = Mathf.Max(0, health - applied);
            field.Numbers.Show(new Vector2(Hurtbox.center.x, Hurtbox.yMax), applied, exposed ? ExposedNumber : BodyEnemy.DamageNumberColor);
            hurtFlash = HurtFlashSeconds;
            view.SetHealth(HealthRatio);
            if (health <= 0)
            {
                Defeat();
                return;
            }

            finalPending |= phase < 3 && HealthRatio <= FinalRatio;
            if (cards.IsActive)
            {
                if (cards.RecordDamage(applied, Hurtbox.center))
                {
                    FinishCard(BossCardOutcome.Cleared);
                }

                return;
            }

            if (cards.TryTrigger(HealthRatio, Hurtbox.center, !ShieldUp))
            {
                StartCard();
            }
        }

        private void OnStampBounced()
        {
            if (IsDefeated || cards.IsActive)
            {
                return;
            }

            stamp.Cancel();
            int chunk = Mathf.Max(25, Mathf.RoundToInt(maxHealth * StampBounceRatio));
            ApplyDirectDamage(chunk, true, false);
            if (!IsDefeated && !cards.IsActive)
            {
                staggerLength = StaggerSeconds;
                Enter(PrincipalState.Stagger, BossGuard.Exposed);
                view.Say(BouncedText, BossMood.Exposed);
            }
        }

        private void Think(float deltaTime)
        {
            switch (state)
            {
                case PrincipalState.Appearing:
                    view.SetCollapse(1f - Mathf.Clamp01(Mathf.Floor(stateTime / AppearSeconds * 6f) / 6f));
                    if (stateTime >= AppearSeconds)
                    {
                        view.SetCollapse(0f);
                        Enter(PrincipalState.Shielded, BossGuard.Guarded);
                        timer = ShieldVolleyInterval;
                    }

                    break;
                case PrincipalState.Shielded:
                    Shielded(deltaTime);
                    break;
                case PrincipalState.Stagger:
                    goal = MidSpot();
                    if (stateTime >= staggerLength)
                    {
                        if (phase < 2)
                        {
                            phase = 2;
                        }

                        BeginGlide();
                    }

                    break;
                case PrincipalState.Glide:
                    if (stateTime >= GlideSeconds * Pace)
                    {
                        NextPattern();
                    }

                    break;
                case PrincipalState.Announce:
                    board.SetRemaining(1f);
                    if (stateTime >= AnnounceSeconds)
                    {
                        BeginRule();
                    }

                    break;
                case PrincipalState.Rule:
                    TickRule(deltaTime);
                    break;
                case PrincipalState.Stamp:
                    EmitStampPulse(deltaTime);
                    if (stamp.Tick(deltaTime))
                    {
                        StampDone();
                    }

                    break;
                case PrincipalState.Inkless:
                    goal = MidSpot();
                    if (stateTime >= InklessSeconds * Pace)
                    {
                        BeginGlide();
                    }

                    break;
                case PrincipalState.Speech:
                    TickSpeech(deltaTime);
                    break;
                case PrincipalState.FinalRant:
                    if (stateTime >= FinalRantSeconds)
                    {
                        BeginScan();
                    }

                    break;
                case PrincipalState.MicRing:
                    TickMicRing(deltaTime);
                    break;
                case PrincipalState.LockOn:
                    TickLockOn(deltaTime);
                    break;
                case PrincipalState.Scan:
                    TickScan(deltaTime);
                    break;
                case PrincipalState.RollCall:
                    TickRollCall(deltaTime);
                    break;
                case PrincipalState.Timetable:
                    TickTimetable(deltaTime);
                    break;
            }
        }

        private void Shielded(float deltaTime)
        {
            Rect area = field.World.Area;
            goal = new Vector2(area.center.x - PrincipalView.Width * 0.5f + Mathf.Sin(age * 0.8f) * SwayWidth, area.yMin + HoverTop);
            int line = Mathf.FloorToInt(stateTime / ShieldLineInterval);
            if (line != shieldLine)
            {
                shieldLine = line;
                view.Say(ShieldLines[(line - 1) % ShieldLines.Length], BossMood.Calm);
            }

            timer -= deltaTime;
            if (timer <= 0f)
            {
                timer = ShieldVolleyInterval;
                shieldVolley++;
                FireShieldDanmaku();
            }

            CheckCores();
        }

        private void CheckCores()
        {
            foreach (PrincipalCore core in cores)
            {
                if (!core.IsDefeated)
                {
                    continue;
                }

                VirusPlayer player = field.Player;
                player.Health.Heal(CoreHeal);
                player.Haste(CoreHaste, CoreHasteSeconds);
                field.Numbers.Show(new Vector2(player.Body.Center.x, player.Body.Top - 10f), AbsorbText, HealColor);
                field.Play(UiSound.PowerUp);
                view.Say(string.Format(CoreBrokenFormat, PrincipalCore.Describe(core.Kind)), BossMood.Danger);
                int blast = Mathf.Max(20, Mathf.RoundToInt(maxHealth * CoreBlastRatio));
                ApplyDirectDamage(blast, true, false);
                if (IsDefeated)
                {
                    return;
                }
            }

            cores.RemoveAll(core => core.IsDefeated);
            if (cores.Count > 0 || cards.IsActive)
            {
                return;
            }

            field.Play(UiSound.Shockwave);
            field.Shake(4.5f, 0.5f);
            staggerLength = StaggerSeconds;
            Enter(PrincipalState.Stagger, BossGuard.Exposed);
            view.Say(ShieldDownText, BossMood.Exposed);
        }

        private void NextPattern()
        {
            if (finalPending)
            {
                finalPending = false;
                phase = 3;
                StopLasers();
                Enter(PrincipalState.FinalRant, BossGuard.Normal);
                view.Say(FinalText, BossMood.Danger);
                declaration.Show(BossPatternTexts.PrincipalFinal);
                goal = HighSpot(field.World.Area.center.x - PrincipalView.Width * 0.5f);
                field.Play(UiSound.Alarm);
                field.Shake(4f, 0.6f);
                return;
            }

            switch (pattern++ % PatternCycle)
            {
                case 0:
                    BeginAnnounce();
                    break;
                case 1:
                    BeginMicRing();
                    break;
                case 2:
                    BeginStamp();
                    break;
                case 3:
                    BeginLockOn();
                    break;
                case 4:
                    BeginSpeech();
                    break;
                case 5:
                    BeginRollCall();
                    break;
                case 6:
                    BeginTimetable();
                    break;
                default:
                    if (phase == 3)
                    {
                        declaration.Show(BossPatternTexts.PrincipalScan);
                        BeginScan();
                    }
                    else
                    {
                        BeginLockOn();
                    }

                    break;
            }
        }

        private void BeginAnnounce()
        {
            currentRule = RuleOrder[ruleIndex++ % RuleOrder.Length];
            ruleNumber++;
            violatedThisRule = false;
            board.Show(ruleNumber, currentRule);
            Enter(PrincipalState.Announce, BossGuard.Normal);
            view.Say(string.Format(AnnounceFormat, RuleWatch.Describe(currentRule)), BossMood.Danger);
            declaration.Show(BossPatternTexts.PrincipalRule);
            field.Play(UiSound.Notify);
            goal = HighSpot(topLeft.x);
        }

        private void BeginRule()
        {
            rules.Begin(currentRule);
            Enter(PrincipalState.Rule, BossGuard.Normal);
            timer = 0.35f;
            auxTimer = 0.85f;
            view.Say(RuleLine(currentRule), BossMood.Danger);
        }

        private static string RuleLine(SchoolRule rule)
        {
            switch (rule)
            {
                case SchoolRule.NoJumping:
                    return "대시하면 벌점!\n걸어서 피해 봐!";
                case SchoolRule.NoAttacking:
                    return "쏘면 벌점!\n버티면 내가 당황함";
                case SchoolRule.KeepMoving:
                    return "멈추면 벌점!\n계속 움직여!";
                default:
                    return "창 건드리면 벌점!";
            }
        }

        private void TickRule(float deltaTime)
        {
            float length = RuleSeconds * Pace;
            board.SetRemaining(1f - stateTime / length);
            if (rules.Tick(deltaTime) && violationCooldown <= 0f && !field.Player.IsInvulnerable)
            {
                violatedThisRule = true;
                Punish();
            }

            timer -= deltaTime;
            if (currentRule == SchoolRule.NoAttacking)
            {
                goal = MidSpot();
            }

            if (timer <= 0f)
            {
                RuleVolley(currentRule);
            }

            auxTimer -= deltaTime;
            if (auxTimer <= 0f)
            {
                RuleAccent(currentRule);
            }

            if (stateTime < length)
            {
                return;
            }

            rules.End();
            board.Hide();
            if (!violatedThisRule)
            {
                field.Play(UiSound.PowerUp);
                field.Combo.Add(4);
                staggerLength = StaggerSeconds;
                Enter(PrincipalState.Stagger, BossGuard.Exposed);
                view.Say(GoodStudentText, BossMood.Exposed);
                return;
            }

            BeginGlide();
        }

        private void RuleVolley(SchoolRule rule)
        {
            DanmakuField danmaku = field.Danmaku;
            Vector2 origin = CardOrigin;
            float aim = danmaku.AngleTo(origin);
            switch (rule)
            {
                case SchoolRule.NoJumping:
                    timer = 0.92f * Pace;
                    DanmakuShot walkRing = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Blue, origin, spiralAngle, 64f).Hurting(5);
                    DanmakuShot walkFan = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.White, origin, aim, 82f);
                    danmaku.Ring(in walkRing, danmaku.Scaled(16));
                    danmaku.Fan(in walkFan, danmaku.Scaled(7), 68f);
                    spiralAngle = Mathf.Repeat(spiralAngle + 14f, 360f);
                    field.Play(UiSound.Shoot);
                    break;
                case SchoolRule.NoAttacking:
                    timer = RainInterval * Pace;
                    Rect area = field.World.Area;
                    int columns = danmaku.Scaled(9);
                    float stepX = area.width / columns;
                    float safeX = area.center.x + Mathf.Sin(stateTime * 1.15f) * (area.width * 0.32f);
                    for (int i = 0; i < columns; i++)
                    {
                        float x = area.xMin + (i + 0.5f) * stepX;
                        if (BossCardMath.InSafeLane(x, safeX, RuleSafeHalfWidth))
                        {
                            continue;
                        }

                        DanmakuShot rain = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Cyan, new Vector2(x, area.yMin + 4f), 90f, RainSpeed).Hurting(5);
                        danmaku.Fire(in rain);
                    }

                    break;
                case SchoolRule.KeepMoving:
                    timer = 0.42f * Pace;
                    DanmakuShot stream = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Red, origin, aim, 102f);
                    danmaku.Fan(in stream, danmaku.Scaled(5), 26f);
                    field.Play(UiSound.Shoot);
                    break;
                default:
                    timer = 0.85f * Pace;
                    float curve = spiralStep % 2 == 0 ? 12f : -12f;
                    DanmakuShot wave = DanmakuShot.Of(DanmakuStyle.Arrow, spiralStep % 2 == 0 ? DanmakuTint.Blue : DanmakuTint.Yellow, origin, aim, 78f).Curving(curve);
                    danmaku.Fan(in wave, danmaku.Scaled(10), 84f);
                    spiralStep++;
                    field.Play(UiSound.Shoot);
                    break;
            }
        }

        private void RuleAccent(SchoolRule rule)
        {
            DanmakuField danmaku = field.Danmaku;
            Vector2 origin = CardOrigin;
            if (rule == SchoolRule.NoAttacking)
            {
                auxTimer = 1.35f * Pace;
                DanmakuShot big = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.Blue, origin, spiralAngle, 52f).Hurting(7);
                danmaku.Ring(in big, danmaku.Scaled(12));
                spiralAngle = Mathf.Repeat(spiralAngle + 15f, 360f);
                return;
            }

            auxTimer = 1.05f * Pace;
            DanmakuTint tint = rule == SchoolRule.KeepMoving ? DanmakuTint.Yellow : DanmakuTint.White;
            DanmakuShot ring = DanmakuShot.Of(DanmakuStyle.Rice, tint, origin, -spiralAngle, 64f).Hurting(5);
            danmaku.Ring(in ring, danmaku.Scaled(14));
            spiralAngle = Mathf.Repeat(spiralAngle + 18f, 360f);
        }

        private void Punish()
        {
            violationCooldown = ViolationCooldown;
            demerits++;
            VirusPlayer player = field.Player;
            Vector2 head = new Vector2(player.Body.Center.x, player.Body.Top);
            field.Numbers.Show(head - new Vector2(0f, 12f), string.Format(ViolationFormat, demerits, DemeritLimit), PenaltyColor);
            field.Effects.Play(field.Sprites.FxHit, head, 24f);
            field.Play(UiSound.Error);
            player.TakeDamage(ViolationDamage, head - new Vector2(0f, 30f));
            if (demerits < DemeritLimit)
            {
                return;
            }

            demerits = 0;
            view.Say(ParentsText, BossMood.Danger);
            int alive = field.CountEnemiesAlive() - 1;
            for (int i = 0; i < ParentCount && alive < MaxAdds && adds.Count > 0; i++)
            {
                spawner.Spawn(adds[summoned % adds.Count], summoned, 2);
                summoned++;
                alive++;
            }

            field.Play(UiSound.Alarm);
        }

        private void BeginStamp()
        {
            stamps = 0;
            auxTimer = StampPulseInterval * 0.6f;
            Enter(PrincipalState.Stamp, BossGuard.Normal);
            view.Say(StampText, BossMood.Danger);
            declaration.Show(BossPatternTexts.PrincipalStamp);
            goal = HighSpot(topLeft.x);
            stamp.Begin();
        }

        private void StampDone()
        {
            stamps++;
            if (stamps < StampCount + (phase == 3 ? 1 : 0))
            {
                stamp.Begin();
                return;
            }

            Enter(PrincipalState.Inkless, BossGuard.Exposed);
            view.Say(InklessText, BossMood.Exposed);
            field.Play(UiSound.Static);
        }

        private void BeginSpeech()
        {
            spoken = 0;
            timer = 0f;
            auxTimer = 0.15f;
            spiralStep = 0;
            Enter(PrincipalState.Speech, BossGuard.Normal);
            view.Say(SpeechText, BossMood.Danger);
            declaration.Show(BossPatternTexts.PrincipalSpeech);
            Rect area = field.World.Area;
            goal = HighSpot(area.center.x - PrincipalView.Width * 0.5f);
            field.Play(UiSound.Notify);
        }

        private void TickSpeech(float deltaTime)
        {
            float length = SpeechSeconds * Pace;
            timer -= deltaTime;
            if (timer <= 0f)
            {
                timer = WordInterval;
                SpawnWord();
            }

            auxTimer -= deltaTime;
            if (auxTimer <= 0f)
            {
                auxTimer = SpeechSpiralInterval * Pace;
                spiralAngle = Mathf.Repeat(spiralAngle + 15f, 360f);
                DanmakuField danmaku = field.Danmaku;
                bool even = spiralStep % 2 == 0;
                DanmakuShot spoke = DanmakuShot.Of(even ? DanmakuStyle.Rice : DanmakuStyle.Arrow, even ? DanmakuTint.Blue : DanmakuTint.Yellow, CardOrigin, spiralAngle, 76f).Hurting(5);
                danmaku.Ring(in spoke, danmaku.Scaled(5));
                spiralStep++;
            }

            if (Mathf.FloorToInt((stateTime - deltaTime) / NagInterval) != Mathf.FloorToInt(stateTime / NagInterval))
            {
                DanmakuField danmaku = field.Danmaku;
                Vector2 from = Mouth;
                float aim = danmaku.AngleTo(from);
                DanmakuShot fan = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Red, from, aim, NagSpeed);
                DanmakuShot outer = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.White, from, aim, NagSpeed * 0.72f).Hurting(7);
                danmaku.Fan(in fan, danmaku.Scaled(7), 54f);
                danmaku.Fan(in outer, danmaku.Scaled(3), 38f);
                Fire(from, Aim(from) * NagSpeed, true);
                field.Play(UiSound.Shoot);
            }

            int line = Mathf.FloorToInt(stateTime / (length / SpeechLines.Length));
            if (line > spoken && spoken < SpeechLines.Length)
            {
                view.Say(SpeechLines[spoken], BossMood.Danger);
                spoken++;
            }

            if (stateTime >= length)
            {
                BeginGlide();
            }
        }

        private void BeginMicRing()
        {
            volleys = 0;
            auxTimer = MicBurstInterval;
            windup.Reset();
            Enter(PrincipalState.MicRing, BossGuard.Normal);
            view.Say(BossLaserTexts.PrincipalFeedback, BossMood.Danger);
            declaration.Show(BossPatternTexts.PrincipalMic);
            goal = topLeft;
            field.Play(UiSound.Static);
        }

        private void TickMicRing(float deltaTime)
        {
            int planned = phase == 3 ? 2 : 1;
            float nextAt = MicPoseSeconds + volleys * MicRingGap;
            if (volleys < planned && stateTime >= nextAt - MicPoseSeconds)
            {
                windup.Gather(CardOrigin, MicColor, 64f, WindupGap, deltaTime);
                if (stateTime >= nextAt)
                {
                    FireMicRing();
                }
            }

            if (beams.IsFiring)
            {
                EmitMicBurst(deltaTime);
            }

            if (volleys >= planned && !beams.IsBusy)
            {
                RestAfterLasers(MicRestText);
            }
        }

        private void FireMicRing()
        {
            volleys++;
            Vector2 origin = CardOrigin;
            bool odd = volleys % 2 == 1;
            float spin = odd ? MicSpin : -MicSpin;
            float offset = odd ? 22.5f : 0f;
            for (int i = 0; i < MicArms; i++)
            {
                LaserShot arm = LaserShot.Of(DanmakuTint.Cyan, origin, offset + i * 360f / MicArms, MicWidth)
                    .Reaching(MicReach)
                    .Spinning(spin)
                    .Timed(MicWarn, MicCharge, MicSustain, MicFade)
                    .Marked();
                beams.Attach(in arm, origin);
            }

            windup.Pose(origin, MicColor, 96f);
            field.Play(UiSound.Warning);
        }

        private void EmitMicBurst(float deltaTime)
        {
            auxTimer -= deltaTime;
            if (auxTimer > 0f)
            {
                return;
            }

            auxTimer = MicBurstInterval * Pace;
            spiralAngle = Mathf.Repeat(spiralAngle + 13f, 360f);
            DanmakuField danmaku = field.Danmaku;
            DanmakuShot rice = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Blue, CardOrigin, spiralAngle, 58f).Hurting(5);
            danmaku.Ring(in rice, danmaku.Scaled(8));
        }

        private void BeginLockOn()
        {
            grid.Reset();
            timer = LockPaperInterval;
            windup.Reset();
            Enter(PrincipalState.LockOn, BossGuard.Normal);
            view.Say(BossLaserTexts.PrincipalLockOn, BossMood.Danger);
            declaration.Show(BossPatternTexts.PrincipalLockOn);
            goal = HighSpot(topLeft.x);
            field.Play(UiSound.Alarm);
        }

        private void TickLockOn(float deltaTime)
        {
            grid.Tick(deltaTime);
            int planned = phase == 3 ? LockOnGrid.MaxWaves : LockWaves;
            if (grid.Waves < planned)
            {
                windup.Gather(CardOrigin, LockColor, 52f, WindupGap, deltaTime);
                if (stateTime >= LockPoseSeconds + grid.Waves * LockGap)
                {
                    FireLockWave();
                }
            }

            timer -= deltaTime;
            if (timer <= 0f)
            {
                timer = LockPaperInterval * Pace;
                Fire(Mouth, Aim(Mouth) * PaperSpeed);
                field.Play(UiSound.Shoot);
            }

            if (grid.Waves >= planned && !grid.IsBusy)
            {
                RestAfterLasers(LockRestText);
            }
        }

        private void FireLockWave()
        {
            LaserShot template = LaserShot.Of(DanmakuTint.Red, CardOrigin, 0f, LockWidth)
                .Timed(LockWarn, LockCharge, LockSustain, LockFade);
            grid.Launch(in template, LockSpacing, LockLead);
            if (grid.Waves > 1)
            {
                view.Say(BossLaserTexts.PrincipalLockOnFire, BossMood.Danger);
            }

            windup.Pose(CardOrigin, LockColor, 60f);
            field.Play(UiSound.Warning);
        }

        private void BeginScan()
        {
            volleys = 0;
            timer = ScanPoseSeconds;
            auxTimer = ScanBigInterval;
            windup.Reset();
            scan.Cancel();
            Enter(PrincipalState.Scan, BossGuard.Normal);
            view.Say(BossLaserTexts.PrincipalScan, BossMood.Danger);
            goal = HighSpot(field.World.Area.center.x - PrincipalView.Width * 0.5f);
            field.Play(UiSound.Alarm);
        }

        private void TickScan(float deltaTime)
        {
            scan.Tick(deltaTime);
            bool busy = scan.IsBusy;
            if (volleys < ScanPasses && !busy)
            {
                timer -= deltaTime;
                windup.Gather(CardOrigin, ScanColor, 80f, WindupGap, deltaTime);
                if (timer <= 0f)
                {
                    LaunchScan();
                }
            }

            if (busy)
            {
                EmitScanRing(deltaTime);
            }

            if (volleys >= ScanPasses && !scan.IsBusy)
            {
                RestAfterLasers(ScanRestText);
            }
        }

        private void LaunchScan()
        {
            volleys++;
            timer = ScanPassPause;
            Rect area = field.World.Area;
            float playerX = field.Player.Body.Center.x;
            float side = Random.value < 0.5f ? -1f : 1f;
            float distance = Random.Range(ScanGapMin, ScanGapMax);
            float x = playerX + side * distance;
            if (x < area.xMin + ScanGapHalf * 2f || x > area.xMax - ScanGapHalf * 2f)
            {
                x = playerX - side * distance;
            }

            LaserShot template = LaserShot.Of(DanmakuTint.Cyan, CardOrigin, 0f, ScanWidth)
                .Timed(ScanWarn, ScanCharge, ScanSustain, ScanFade);
            scan.Launch(in template, x, ScanGapHalf, volleys % 2 == 1);
            windup.Pose(CardOrigin, ScanColor, 110f);
            view.Say(BossLaserTexts.PrincipalScanFire, BossMood.Danger);
            field.Play(UiSound.Warning);
        }

        private void EmitScanRing(float deltaTime)
        {
            auxTimer -= deltaTime;
            if (auxTimer > 0f)
            {
                return;
            }

            auxTimer = ScanBigInterval;
            spiralAngle = Mathf.Repeat(spiralAngle + 17f, 360f);
            DanmakuField danmaku = field.Danmaku;
            DanmakuShot big = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.White, CardOrigin, spiralAngle, 44f).Hurting(7);
            danmaku.Ring(in big, danmaku.Scaled(8));
        }

        private void BeginRollCall()
        {
            volleys = 0;
            timer = RollCallPoseSeconds;
            rollLeftward = !rollLeftward;
            Enter(PrincipalState.RollCall, BossGuard.Normal);
            view.Say(BossPatternTexts.PrincipalRollCallBanner, BossMood.Danger);
            declaration.Show(BossPatternTexts.PrincipalRollCall);
            goal = HighSpot(field.World.Area.center.x - PrincipalView.Width * 0.5f);
            field.Play(UiSound.Notify);
        }

        private void TickRollCall(float deltaTime)
        {
            timer -= deltaTime;
            if (timer > 0f)
            {
                return;
            }

            int seats = phase == 3 ? RollCallSeatsFinal : RollCallSeats;
            if (volleys >= seats)
            {
                BeginGlide();
                return;
            }

            CallSeat(seats);
            timer = volleys >= seats ? RollCallTailSeconds : RollCallInterval * Pace;
        }

        private void CallSeat(int seats)
        {
            Rect area = field.World.Area;
            float progress = volleys / (float)(seats - 1);
            float x = Mathf.Lerp(area.xMin + RollCallLeft, area.xMax - RollCallRight, rollLeftward ? 1f - progress : progress);
            Vector2 seat = new Vector2(x, area.yMin + RollCallRow);
            field.Numbers.Show(seat + new Vector2(0f, RollCallNumberDrop), BossPatternTexts.RollCallNumbers[volleys], RollCallColor);
            field.Rings.Burst(seat, RollCallColor, RollCallMarkFrom, RollCallMarkTo, RollCallMarkSeconds);
            DanmakuField danmaku = field.Danmaku;
            float aim = danmaku.AngleTo(seat);
            for (int i = 0; i < RollCallLine; i++)
            {
                DanmakuShot shot = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Red, seat, aim, RollCallSpeed + i * RollCallSpeedStep);
                danmaku.Fire(in shot);
            }

            volleys++;
            if (volleys % RollCallRingEvery == 0)
            {
                spiralAngle = Mathf.Repeat(spiralAngle + 11f, 360f);
                DanmakuShot rice = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Blue, CardOrigin, spiralAngle, RollCallRingSpeed).Hurting(5);
                danmaku.Ring(in rice, danmaku.Scaled(RollCallRing));
            }

            field.Play(UiSound.Shoot);
        }

        private void BeginTimetable()
        {
            auxTimer = TimetableRingInterval * Pace;
            volleys = 0;
            Enter(PrincipalState.Timetable, BossGuard.Normal);
            view.Say(BossPatternTexts.PrincipalTimetableBanner, BossMood.Danger);
            declaration.Show(BossPatternTexts.PrincipalTimetable);
            goal = HighSpot(field.World.Area.center.x - PrincipalView.Width * 0.5f);
            timetable = new TimetableGrid(field, field.Player.Body.Center, 1f / Pace);
            field.Spawn(timetable);
        }

        private void TickTimetable(float deltaTime)
        {
            if (!timetable.IsFlowing)
            {
                return;
            }

            if (stateTime >= TimetableSeconds)
            {
                EndTimetable();
                staggerLength = TimetableRestSeconds;
                Enter(PrincipalState.Stagger, BossGuard.Exposed);
                view.Say(BossPatternTexts.PrincipalTimetableRest, BossMood.Exposed);
                return;
            }

            auxTimer -= deltaTime;
            if (auxTimer <= 0f)
            {
                auxTimer = TimetableRingInterval * Pace;
                FireTimetableRing();
            }
        }

        private void FireTimetableRing()
        {
            volleys++;
            spiralAngle = Mathf.Repeat(spiralAngle + TimetableRingTurn, 360f);
            DanmakuField danmaku = field.Danmaku;
            DanmakuShot ring = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Red, CardOrigin, spiralAngle, TimetableRingSpeed).Hurting(5);
            danmaku.Ring(in ring, danmaku.Scaled(TimetableRing));
            if (volleys % TimetablePaperEvery == 0)
            {
                Fire(Mouth, Aim(Mouth) * PaperSpeed, true);
            }

            field.Play(UiSound.Shoot);
        }

        private void EndTimetable()
        {
            if (timetable == null)
            {
                return;
            }

            timetable.Stop();
            timetable = null;
        }

        private void RestAfterLasers(string line)
        {
            staggerLength = LaserRestSeconds;
            Enter(PrincipalState.Stagger, BossGuard.Exposed);
            view.Say(line, BossMood.Exposed);
        }

        private void StopLasers()
        {
            beams.CancelAll();
            grid.Reset();
            scan.Cancel();
        }

        private void SpawnWord()
        {
            Rect area = field.World.Area;
            float x = Random.Range(area.xMin + 30f, area.xMax - 30f);
            string text = Words[Random.Range(0, Words.Length)];
            field.Spawn(new SpeechWord(field, text, x, WordSpeed, area.yMin + WordCeiling));
        }

        private void BeginGlide()
        {
            Enter(PrincipalState.Glide, BossGuard.Normal);
            Rect area = field.World.Area;
            float x = Random.Range(area.xMin + 8f, area.xMax - PrincipalView.Width - 8f);
            goal = HighSpot(x);
        }

        private void TickFinalHazards(float deltaTime)
        {
            if (state == PrincipalState.Announce || state == PrincipalState.Rule || state == PrincipalState.Timetable || IsLaserState)
            {
                return;
            }

            sweepTimer -= deltaTime;
            if (sweepTimer <= 0f)
            {
                sweepTimer = SweepInterval;
                if (field.CountActive<VaccineSweep>() == 0)
                {
                    field.Spawn(new VaccineSweep(field));
                }
            }

            if (warnTime >= 0f)
            {
                warnTime += deltaTime;
                if (warnTime >= BlackoutWarn)
                {
                    warnTime = -1f;
                    blackout.Minimize(warnTarget, BlackoutSeconds);
                    warnTarget = null;
                }

                return;
            }

            blackoutTimer -= deltaTime;
            if (blackoutTimer > 0f)
            {
                return;
            }

            blackoutTimer = BlackoutInterval;
            warnTarget = PickBlackoutTarget();
            if (warnTarget == null)
            {
                return;
            }

            warnTime = 0f;
            warnTarget.Window.FlashTitle();
            warnTarget.Window.Shake();
            RectInt bounds = warnTarget.Window.Bounds;
            field.Numbers.Show(new Vector2(bounds.center.x, bounds.yMin), NotRespondingText, PenaltyColor);
            field.Play(UiSound.Warning);
        }

        private WindowPlatform PickBlackoutTarget()
        {
            candidates.Clear();
            IReadOnlyList<WindowPlatform> platforms = field.Platforms;
            for (int i = 0; i < platforms.Count; i++)
            {
                WindowPlatform platform = platforms[i];
                if (platform.IsSolid && platform.Window.IsMovable && !blackout.IsBlackedOut(platform))
                {
                    candidates.Add(platform);
                }
            }

            if (candidates.Count < MinStandingWindows)
            {
                return null;
            }

            return candidates[Random.Range(0, candidates.Count)];
        }

        private void SpawnCores()
        {
            candidates.Clear();
            foreach (WindowPlatform platform in field.Platforms)
            {
                if (platform.Window.IsMovable && platform.Ledges.Count > 0)
                {
                    candidates.Add(platform);
                }
            }

            candidates.Sort((a, b) => TopLedgeY(a).CompareTo(TopLedgeY(b)));
            for (int i = 0; i < CoreKinds.Length && i < candidates.Count; i++)
            {
                WindowPlatform platform = candidates[i];
                PrincipalCore core = new PrincipalCore(field, platform, TopLedge(platform), CoreKinds[i]);
                cores.Add(core);
                field.Spawn(core);
            }
        }

        private static int TopLedge(WindowPlatform platform)
        {
            int best = 0;
            for (int i = 1; i < platform.Ledges.Count; i++)
            {
                if (platform.Ledges[i].y < platform.Ledges[best].y)
                {
                    best = i;
                }
            }

            return best;
        }

        private static float TopLedgeY(WindowPlatform platform)
        {
            return platform.LedgePoint(TopLedge(platform), 0f).y;
        }

        private void Defeat()
        {
            IsDefeated = true;
            timer = 0f;
            goal = topLeft;
            rules.End();
            board.Hide();
            stamp.Cancel();
            EndTimetable();
            cards.Abort();
            declaration.Dismiss();
            blackout.RestoreAll();
            warnTarget = null;
            warnTime = -1f;
            field.RequestDismissEnemies(this);
            field.SpawnExpBits(Hurtbox.center, Bounty);
            field.HitStop(0.25f);
            field.SlowMo(0.25f, 0.35f);
            field.Shake(6f, 0.9f);
            field.Play(UiSound.EnemyDie);
            Enter(PrincipalState.Dying, BossGuard.Normal);
            view.Say(DefeatText, BossMood.Calm);
        }

        private void Die(float deltaTime)
        {
            timer -= deltaTime;
            if (timer <= 0f && stateTime < PoofSeconds)
            {
                timer = PoofInterval;
                Rect box = Hurtbox;
                field.Effects.Play(field.Sprites.FxPoof, new Vector2(Random.Range(box.xMin, box.xMax), Random.Range(box.yMin, box.yMax)), 16f);
                field.Play(UiSound.EnemyDie);
            }

            view.Shutdown(stateTime, deltaTime);
            if (stateTime >= DyingSeconds)
            {
                IsFinished = true;
            }
        }

        private void Enter(PrincipalState next, BossGuard nextGuard)
        {
            state = next;
            guard = nextGuard;
            stateTime = 0f;
        }

        private PrincipalPose Pose()
        {
            if (IsDefeated)
            {
                return PrincipalPose.Death;
            }

            if (IsLaserState || state == PrincipalState.FinalRant || cards.IsWindup)
            {
                return PrincipalPose.Glare;
            }

            if (cards.IsActive || state == PrincipalState.Announce || state == PrincipalState.Rule || state == PrincipalState.Stamp || state == PrincipalState.RollCall || state == PrincipalState.Timetable)
            {
                return PrincipalPose.Knife;
            }

            return PrincipalPose.Idle;
        }

        private Vector2 HighSpot(float x)
        {
            Rect area = field.World.Area;
            return new Vector2(Mathf.Clamp(x, area.xMin + 4f, area.xMax - PrincipalView.Width - 4f), area.yMin + HoverTop);
        }

        private Vector2 MidSpot()
        {
            Rect area = field.World.Area;
            float x = Mathf.Clamp(area.center.x - PrincipalView.Width * 0.5f, area.xMin + 8f, area.xMax - PrincipalView.Width - 8f);
            return new Vector2(x, area.center.y - PrincipalView.Height * 0.5f);
        }

        private void Glide(float deltaTime)
        {
            float speed = MoveSpeed / Pace * deltaTime;
            topLeft = Vector2.MoveTowards(topLeft, goal, speed);
        }

        private Vector2 Aim(Vector2 from)
        {
            return (field.Player.Body.Center - from).normalized;
        }

        private void FireShieldDanmaku()
        {
            DanmakuField danmaku = field.Danmaku;
            Vector2 origin = CardOrigin;
            float aim = danmaku.AngleTo(origin);
            DanmakuShot fan = DanmakuShot.Of(DanmakuStyle.Arrow, shieldVolley % 2 == 0 ? DanmakuTint.Blue : DanmakuTint.White, origin, aim, PaperSpeed);
            danmaku.Fan(in fan, danmaku.Scaled(9), 64f);
            DanmakuShot ring = DanmakuShot.Of(DanmakuStyle.Orb, DanmakuTint.Cyan, origin, shieldVolley * 17f, 62f).Hurting(5);
            danmaku.Ring(in ring, danmaku.Scaled(16));
            Fire(Mouth, Aim(Mouth) * PaperSpeed, true);
            field.Play(UiSound.Shoot);
        }

        private void EmitStampPulse(float deltaTime)
        {
            auxTimer -= deltaTime;
            if (auxTimer > 0f)
            {
                return;
            }

            auxTimer = StampPulseInterval * Pace;
            spiralAngle = Mathf.Repeat(spiralAngle + 19f, 360f);
            DanmakuField danmaku = field.Danmaku;
            DanmakuShot pulse = DanmakuShot.Of(DanmakuStyle.Rice, DanmakuTint.Blue, CardOrigin, spiralAngle, 64f).Hurting(5);
            danmaku.Ring(in pulse, danmaku.Scaled(10));
        }

        private void StartCard()
        {
            rules.End();
            board.Hide();
            stamp.Cancel();
            EndTimetable();
            warnTarget = null;
            warnTime = -1f;
            overload = 0f;
            guard = BossGuard.Normal;
            if (phase < 2)
            {
                phase = 2;
            }

            if (HealthRatio <= FinalRatio && phase < 3)
            {
                phase = 3;
                finalPending = false;
            }

            view.Say(cards.IsSurviveActive ? BossCardTexts.PrincipalSurviveLine : BossCardTexts.PrincipalCardLine, BossMood.Danger);
            goal = CardTopLeft(cards.DesiredCenter(field.World.Area));
        }

        private void TickCard(float deltaTime)
        {
            Rect area = field.World.Area;
            Vector2 anchor = cards.DesiredCenter(area);
            if (cards.IsRunning)
            {
                anchor.x += Mathf.Sin(cards.CardElapsed * 0.9f) * 24f;
            }

            goal = CardTopLeft(anchor);
            BossCardOutcome outcome = cards.Tick(deltaTime, CardOrigin);
            if (outcome == BossCardOutcome.Cleared || outcome == BossCardOutcome.Survived || outcome == BossCardOutcome.TimedOut)
            {
                FinishCard(outcome);
            }
        }

        private void FinishCard(BossCardOutcome outcome)
        {
            if (outcome == BossCardOutcome.Survived)
            {
                staggerLength = SurviveStaggerSeconds;
                Enter(PrincipalState.Stagger, BossGuard.Exposed);
                view.Say(BossCardTexts.PrincipalSurviveDoneLine, BossMood.Exposed);
                return;
            }

            BeginGlide();
        }

        private Vector2 CardTopLeft(Vector2 center)
        {
            Rect area = field.World.Area;
            float x = Mathf.Clamp(center.x - PrincipalView.Width * 0.5f, area.xMin + 8f, area.xMax - PrincipalView.Width - 8f);
            float y = Mathf.Clamp(center.y - PrincipalView.Height * 0.5f, area.yMin + 38f, area.center.y - PrincipalView.Height * 0.25f);
            return new Vector2(x, y);
        }

        private void Fire(Vector2 from, Vector2 velocity, bool encore = false)
        {
            field.Spawn(new Bullet(field, from, velocity, null, PaperDamage, field.Sprites.FxCode, encore));
        }

        private void Refresh()
        {
            view.Place(topLeft);
            view.SetHurt(hurtFlash > 0f);
            view.SetShield(ShieldUp || cards.IsSurviveActive, age);
            view.Pose(Pose(), age);
            guardTag.Show(IsDefeated || state == PrincipalState.Appearing || cards.IsActive ? BossGuard.Normal : guard, new Vector2(Hurtbox.center.x, topLeft.y), stateTime);
        }
    }
}
