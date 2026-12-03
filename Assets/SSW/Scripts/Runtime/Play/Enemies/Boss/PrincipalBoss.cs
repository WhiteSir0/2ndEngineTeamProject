using System.Collections.Generic;
using SSW.Core.Audio;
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
        private const float PaperSpeed = 128f;
        private const int PaperDamage = 9;
        private const float ShieldVolleyInterval = 2.4f;
        private const float ShieldLineInterval = 3.8f;
        private const float StaggerSeconds = 2.6f;
        private const float GlideSeconds = 0.6f;
        private const float AnnounceSeconds = 1f;
        private const float RuleSeconds = 5.2f;
        private const float ViolationCooldown = 0.9f;
        private const int ViolationDamage = 8;
        private const int DemeritLimit = 3;
        private const int MinStandingWindows = 2;
        private const int ParentCount = 2;
        private const int MaxAdds = 4;
        private const int StampCount = 3;
        private const float InklessSeconds = 2.6f;
        private const float SpeechSeconds = 6.5f;
        private const float WordInterval = 0.6f;
        private const float WordSpeed = 42f;
        private const float WordCeiling = 55f;
        private const float NagInterval = 1.25f;
        private const float NagSpeed = 108f;
        private const float RainInterval = 0.38f;
        private const float RainSpeed = 105f;
        private const int CoreHeal = 18;
        private const float CoreHaste = 1.25f;
        private const float CoreHasteSeconds = 4f;
        private const float FinalRatio = 0.4f;
        private const float FinalPace = 0.82f;
        private const float FinalRantSeconds = 1.3f;
        private const float BlackoutInterval = 5.5f;
        private const float BlackoutWarn = 1.1f;
        private const float BlackoutSeconds = 3.2f;
        private const float SweepInterval = 11f;
        private const float DyingSeconds = 1.8f;
        private const float CollapseDelay = 1f;
        private const float PoofInterval = 0.15f;
        private const float OverloadLimit = 100f;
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
        private static readonly string[] ShieldLines = { "코어 3개가 날 지키지.", "코어 깨기 전엔 무적!", "코어부터 부숴 보시든가." };
        private static readonly string[] SpeechLines = { "마지막으로~", "진짜 마지막~", "...한 마디만 더." };
        private static readonly string[] Words = { "에~", "또~", "학생 여러분", "마지막으로", "요즘 애들은", "라떼는", "결론적으로", "에헴", "집중!" };
        private static readonly SchoolRule[] RuleOrder = { SchoolRule.NoJumping, SchoolRule.NoDragging, SchoolRule.KeepMoving, SchoolRule.NoAttacking };
        private static readonly BossKind[] CoreKinds = { BossKind.Morph, BossKind.Singer, BossKind.Bear };
        private static readonly Color HealColor = new Color32(0x60, 0xF0, 0x80, 0xFF);
        private static readonly Color PenaltyColor = new Color32(0xFF, 0x40, 0x40, 0xFF);
        private static readonly Color ShieldColor = new Color32(0x40, 0xE0, 0xFF, 0xFF);
        private static readonly Color ExposedNumber = new Color(1f, 0.55f, 0.2f, 1f);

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
        private float hurtFlash;
        private float shieldNotice;
        private float violationCooldown;
        private float blackoutTimer = BlackoutInterval;
        private float sweepTimer = SweepInterval;
        private float warnTime = -1f;
        private float overload;
        private WindowPlatform warnTarget;
        private int health;
        private int pattern;
        private int ruleIndex;
        private int ruleNumber;
        private int demerits;
        private bool violatedThisRule;
        private int stamps;
        private int spoken;
        private int shieldLine;
        private int summoned;
        private int phase = 1;
        private bool finalPending;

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
            Dying
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => new Rect(topLeft.x, topLeft.y, PrincipalView.Width, PrincipalView.Height);
        public bool CanBeHit => !IsDefeated && state != PrincipalState.Appearing;
        public float HealthRatio => health / (float)maxHealth;
        public int Bounty => 18;
        public bool IsGuarded => ShieldUp;
        public int Phase => phase;
        private bool ShieldUp => CoresAlive > 0;
        private float Pace => phase == 3 ? FinalPace : 1f;
        private Vector2 Mouth => new Vector2(topLeft.x + 31f, topLeft.y + PrincipalView.Height);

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
            if (IsDefeated || ShieldUp || state == PrincipalState.Stagger || state == PrincipalState.Inkless || amount <= 0f)
            {
                return;
            }

            overload += amount;
            if (overload < OverloadLimit)
            {
                return;
            }

            overload = 0f;
            rules.End();
            board.Hide();
            stamp.Cancel();
            field.HitStop(0.1f);
            field.SlowMo(0.35f, 0.2f);
            field.Shake(4.5f, 0.35f);
            field.Play(UiSound.Error);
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
            if (IsDefeated)
            {
                Die(deltaTime);
            }
            else
            {
                Think(deltaTime);
                if (phase == 3)
                {
                    TickFinalHazards(deltaTime);
                }
            }

            Glide(deltaTime);
            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit)
            {
                return;
            }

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

            bool exposed = guard == BossGuard.Exposed;
            int damage = Mathf.Max(1, Mathf.RoundToInt(hit.Damage * (exposed ? ExposedScale : 1f)));
            ApplyDirectDamage(damage, exposed);
            if (!IsDefeated && hit.Overload > 0f)
            {
                AddOverload(hit.Overload);
            }
        }

        public void Dispose()
        {
            rules.Dispose();
            blackout.RestoreAll();
            stamp.Destroy();
            board.Destroy();
            guardTag.Destroy();
            view.Destroy();
        }

        private void ApplyDirectDamage(int damage, bool exposed)
        {
            health = Mathf.Max(0, health - damage);
            field.Numbers.Show(new Vector2(Hurtbox.center.x, Hurtbox.yMax), damage, exposed ? ExposedNumber : BodyEnemy.DamageNumberColor);
            hurtFlash = HurtFlashSeconds;
            view.SetHealth(HealthRatio);
            if (health <= 0)
            {
                Defeat();
                return;
            }

            finalPending |= phase < 3 && HealthRatio <= FinalRatio;
        }

        private void OnStampBounced()
        {
            if (IsDefeated)
            {
                return;
            }

            stamp.Cancel();
            int chunk = Mathf.Max(25, Mathf.RoundToInt(maxHealth * 0.11f));
            ApplyDirectDamage(chunk, true);
            if (!IsDefeated)
            {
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
                    if (stateTime >= StaggerSeconds)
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
                        NextPattern();
                    }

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
                FirePaperFan(3, 16f, PaperSpeed);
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
                int blast = Mathf.Max(20, Mathf.RoundToInt(maxHealth * 0.14f));
                ApplyDirectDamage(blast, true);
                if (IsDefeated)
                {
                    return;
                }
            }

            cores.RemoveAll(core => core.IsDefeated);
            if (cores.Count > 0)
            {
                return;
            }

            field.Play(UiSound.Shockwave);
            field.Shake(4.5f, 0.5f);
            Enter(PrincipalState.Stagger, BossGuard.Exposed);
            view.Say(ShieldDownText, BossMood.Exposed);
        }

        private void NextPattern()
        {
            if (finalPending)
            {
                finalPending = false;
                phase = 3;
                Enter(PrincipalState.FinalRant, BossGuard.Normal);
                view.Say(FinalText, BossMood.Danger);
                goal = HighSpot(field.World.Area.center.x - PrincipalView.Width * 0.5f);
                field.Play(UiSound.Alarm);
                field.Shake(4f, 0.6f);
                return;
            }

            switch (pattern++ % 3)
            {
                case 0:
                    BeginAnnounce();
                    break;
                case 1:
                    BeginStamp();
                    break;
                default:
                    BeginSpeech();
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
            field.Play(UiSound.Notify);
            goal = HighSpot(topLeft.x);
        }

        private void BeginRule()
        {
            rules.Begin(currentRule);
            Enter(PrincipalState.Rule, BossGuard.Normal);
            timer = 0.45f;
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
                Enter(PrincipalState.Stagger, BossGuard.Exposed);
                view.Say(GoodStudentText, BossMood.Exposed);
                return;
            }

            BeginGlide();
        }

        private void RuleVolley(SchoolRule rule)
        {
            switch (rule)
            {
                case SchoolRule.NoJumping:
                    timer = 1.15f * Pace;
                    FirePaperFan(3, 16f, PaperSpeed);
                    break;
                case SchoolRule.NoAttacking:
                    timer = RainInterval * Pace;
                    Rect area = field.World.Area;
                    Fire(new Vector2(Random.Range(area.xMin + 8f, area.xMax - 8f), area.yMin + 2f), new Vector2(0f, RainSpeed));
                    break;
                case SchoolRule.KeepMoving:
                    timer = 0.72f * Pace;
                    Fire(Mouth, Aim(Mouth) * 165f);
                    field.Play(UiSound.Shoot);
                    break;
                default:
                    timer = 1.3f * Pace;
                    FirePaperFan(5, 13f, PaperSpeed);
                    break;
            }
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
            Enter(PrincipalState.Stamp, BossGuard.Normal);
            view.Say(StampText, BossMood.Danger);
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
            Enter(PrincipalState.Speech, BossGuard.Exposed);
            view.Say(SpeechText, BossMood.Exposed);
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

            if (Mathf.FloorToInt((stateTime - deltaTime) / NagInterval) != Mathf.FloorToInt(stateTime / NagInterval))
            {
                Vector2 aim = Aim(Mouth);
                for (int i = -1; i <= 1; i++)
                {
                    Vector2 direction = Quaternion.Euler(0f, 0f, i * 18f) * aim;
                    Fire(Mouth, direction * NagSpeed, i == 0);
                }
            }

            int line = Mathf.FloorToInt(stateTime / (length / SpeechLines.Length));
            if (line > spoken && spoken < SpeechLines.Length)
            {
                view.Say(SpeechLines[spoken], BossMood.Exposed);
                spoken++;
            }

            if (stateTime >= length)
            {
                BeginGlide();
            }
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
            if (state == PrincipalState.Announce || state == PrincipalState.Rule)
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
            if (timer <= 0f)
            {
                timer = PoofInterval;
                Rect box = Hurtbox;
                field.Effects.Play(field.Sprites.FxPoof, new Vector2(Random.Range(box.xMin, box.xMax), Random.Range(box.yMin, box.yMax)), 16f);
                field.Play(UiSound.EnemyDie);
            }

            view.SetCollapse(Mathf.Clamp01((stateTime - CollapseDelay) / (DyingSeconds - CollapseDelay)));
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

        private void FirePaperFan(int count, float stepDegrees, float speed)
        {
            Vector2 from = Mouth;
            Vector2 aim = Aim(from);
            float start = -(count - 1) * 0.5f * stepDegrees;
            for (int i = 0; i < count; i++)
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, start + i * stepDegrees) * aim;
                Fire(from, direction * speed, i == count / 2);
            }

            field.Play(UiSound.Shoot);
        }

        private void Fire(Vector2 from, Vector2 velocity, bool encore = false)
        {
            field.Spawn(new Bullet(field, from, velocity, null, PaperDamage, field.Sprites.FxCode, encore));
        }

        private void Refresh()
        {
            view.Place(topLeft);
            view.SetHurt(hurtFlash > 0f);
            view.SetShield(ShieldUp, age);
            view.Talk(state == PrincipalState.Speech || state == PrincipalState.Announce || state == PrincipalState.FinalRant, age);
            guardTag.Show(IsDefeated || state == PrincipalState.Appearing ? BossGuard.Normal : guard, new Vector2(Hurtbox.center.x, topLeft.y), stateTime);
        }
    }
}
