using System;
using SSW.Core.Audio;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SSW.Play
{
    internal readonly struct ProgramProfile
    {
        public ProgramProfile(string bannerTitle, int maxHealth, string entryText, string defeatText, string idleStatus, Color accent)
        {
            BannerTitle = bannerTitle;
            MaxHealth = maxHealth;
            EntryText = entryText;
            DefeatText = defeatText;
            IdleStatus = idleStatus;
            Accent = accent;
        }

        public string BannerTitle { get; }
        public int MaxHealth { get; }
        public string EntryText { get; }
        public string DefeatText { get; }
        public string IdleStatus { get; }
        public Color Accent { get; }
    }

    internal abstract class ProgramBoss : IBoss, IStunImmune, IProgramHost
    {
        private const float OpenSeconds = 0.75f;
        private const float TelegraphSeconds = 0.6f;
        private const float RestSeconds = 0.7f;
        private const float DragSeconds = 0.75f;
        private const float TeleportWarnSeconds = 0.45f;
        private const float GhostSeconds = 0.32f;
        private const float BlinkRate = 14f;
        private const float HurtFlashSeconds = 0.08f;
        private const float ShakeSeconds = 0.14f;
        private const float ClosePressSeconds = 0.14f;
        private const float WeakSpotScale = 1.6f;
        private const float WeakSpotPadding = 6f;
        private const float WeakSpotOverload = 6f;
        private const float WeakCalloutGap = 1.2f;
        private const float ExposedScale = 2f;
        private const float OverloadLimit = 100f;
        private const float BreakSeconds = 3f;
        private const int CardStripTop = 68;
        private const float CardDamageScale = 0.78f;
        private const float CardGlideSpeed = 320f;
        private const float CardDriftSpeed = 90f;
        private const float DyingSeconds = 1.6f;
        private const float CollapseAt = 1.25f;
        private const float PoofInterval = 0.14f;
        private const float InvulnerableNoticeSeconds = 0.35f;
        private const float EdgeMargin = 6f;
        private const float BannerClearance = 72f;
        private const float RelocateDistance = 110f;
        private const float PlayerClearance = 40f;
        private const int SpotAttempts = 10;
        private static readonly Color ExposedNumber = new Color(1f, 0.55f, 0.2f, 1f);
        private static readonly Color WeakNumber = new Color32(0xFF, 0xD8, 0x40, 0xFF);
        private static readonly Color BreakColor = new Color32(0x50, 0xF8, 0xFF, 0xFF);
        private static readonly Color InvulnerableColor = new Color32(0x60, 0xE8, 0xFF, 0xFF);
        private static readonly Color HurtTint = new Color(1f, 0.6f, 0.6f, 1f);

        private readonly ProgramProfile profile;
        private readonly Color chargeTint;
        private readonly ProgramWindowView view;
        private readonly DragOutline destination;
        private readonly DragOutline ghost;
        private readonly BossBanner banner;
        private readonly PatternDeclaration declaration;
        private readonly GuardTag guardTag;
        private readonly BossCardRunner cards;
        private readonly BossLaserSet beams;
        private ProgramMove[] moves = Array.Empty<ProgramMove>();
        private ProgramState state = ProgramState.Opening;
        private MoveMode moveMode;
        private Vector2 topLeft;
        private Vector2 moveFrom;
        private Vector2 moveTo;
        private Vector2 ghostAt;
        private float moveTime;
        private float moveSeconds;
        private float ghostTimer;
        private float stateTime;
        private float age;
        private float hurtFlash;
        private float chargeFlash;
        private float shake;
        private float closePress;
        private float weakCallout;
        private float invulnerableNotice;
        private float poofTimer;
        private float overload;
        private int moveIndex;
        private int health;

        protected ProgramBoss(Playfield field, ProgramWindowSpec spec, ProgramProfile profile)
        {
            Field = field;
            this.profile = profile;
            chargeTint = Color.Lerp(Color.white, profile.Accent, 0.5f);
            health = profile.MaxHealth;
            view = new ProgramWindowView(field, spec);
            view.SetVisible(false);
            view.SetStatus(profile.IdleStatus);
            destination = new DragOutline(field, "ProgramOutline", view.Size);
            ghost = new DragOutline(field, "ProgramGhost", view.Size);
            banner = new BossBanner(field, profile.BannerTitle);
            declaration = new PatternDeclaration(field, spec.Icon);
            guardTag = new GuardTag(field);
            cards = new BossCardRunner(field, profile.MaxHealth, CardStripTop, CardDamageScale, declaration);
            beams = new BossLaserSet(field.Lasers);
            Rect area = field.World.Area;
            float side = field.Player.Body.Center.x < area.center.x ? 1f : -1f;
            Vector2 center = new Vector2(area.center.x + side * area.width * 0.18f, area.yMin + BannerClearance + view.Size.y * 0.5f + 8f);
            topLeft = ClampTopLeft(center - (Vector2)view.Size * 0.5f);
            banner.Say(profile.EntryText, BossMood.Danger);
            field.Play(UiSound.Alarm);
        }

        private enum ProgramState
        {
            Opening,
            Relocating,
            Telegraph,
            Attacking,
            Resting,
            Broken,
            Card,
            Dying
        }

        private enum MoveMode
        {
            None,
            Drag,
            Teleport
        }

        public IHittable Owner => this;
        public BossLaserSet Beams => beams;
        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => Bounds;
        public bool CanBeHit => !IsDefeated && state != ProgramState.Opening;
        public float HealthRatio => health / (float)profile.MaxHealth;
        public int Bounty => 10;
        public bool IsGuarded => cards.IsInvulnerable;
        public Rect Bounds => new Rect(topLeft, view.Size);
        public Vector2 Center => topLeft + (Vector2)view.Size * 0.5f;
        public bool IsMoving => moveMode != MoveMode.None;

        protected Playfield Field { get; }
        protected ProgramWindowView View => view;
        protected bool IsCardActive => cards.IsActive;
        protected bool IsAttacking => state == ProgramState.Attacking;
        protected bool IsBroken => state == ProgramState.Broken;
        protected float Age => age;

        private Rect WeakSpot
        {
            get
            {
                RectInt close = view.CloseLocal;
                return new Rect(topLeft.x + close.x - WeakSpotPadding, topLeft.y + close.y - WeakSpotPadding, close.width + WeakSpotPadding * 2f, close.height + WeakSpotPadding * 2f);
            }
        }

        public void AddOverload(float amount)
        {
            if (IsDefeated || state == ProgramState.Opening || state == ProgramState.Broken || cards.IsActive || amount <= 0f)
            {
                return;
            }

            overload = Mathf.Min(OverloadLimit, overload + amount);
            banner.SetOverload(overload / OverloadLimit, false);
            if (overload >= OverloadLimit)
            {
                TriggerBreak();
            }
        }

        public void Tick(float deltaTime)
        {
            age += deltaTime;
            stateTime += deltaTime;
            hurtFlash -= deltaTime;
            chargeFlash -= deltaTime;
            shake -= deltaTime;
            closePress -= deltaTime;
            weakCallout -= deltaTime;
            invulnerableNotice -= deltaTime;
            banner.Follow(Field.World.Area);
            declaration.Tick(deltaTime);
            switch (state)
            {
                case ProgramState.Opening:
                    TickOpening();
                    break;
                case ProgramState.Card:
                    TickCard(deltaTime);
                    break;
                case ProgramState.Dying:
                    cards.Tick(deltaTime, Center);
                    TickDying(deltaTime);
                    break;
                default:
                    cards.Tick(deltaTime, Center);
                    TickMovement(deltaTime);
                    TickCycle(deltaTime);
                    break;
            }

            beams.Follow(Center);
            TickGhost(deltaTime);
            TickClient(deltaTime);
            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit)
            {
                return;
            }

            bool bypass = hit.Damage >= PlayCheats.OneHitDamage;
            if (!bypass && cards.IsInvulnerable)
            {
                ShowInvulnerable();
                return;
            }

            bool weak = WeakSpot.Contains(hit.Origin);
            int scaled = bypass ? hit.Damage : Mathf.Max(1, Mathf.RoundToInt(hit.Damage * DamageScale(weak)));
            int damage = cards.ClampDamage(health, scaled, bypass);
            if (damage <= 0)
            {
                return;
            }

            health = Mathf.Max(0, health - damage);
            Vector2 numberAt = new Vector2(Center.x, topLeft.y);
            Field.Numbers.Show(numberAt, damage, weak ? WeakNumber : IsBroken ? ExposedNumber : BodyEnemy.DamageNumberColor);
            hurtFlash = HurtFlashSeconds;
            shake = ShakeSeconds;
            banner.SetHealth(HealthRatio);
            if (weak)
            {
                MarkWeakSpot();
            }

            if (hit.Overload > 0f)
            {
                AddOverload(hit.Overload + (weak ? WeakSpotOverload : 0f));
            }

            if (health <= 0)
            {
                Defeat();
                return;
            }

            if (cards.IsActive)
            {
                if (cards.RecordDamage(damage, Center))
                {
                    FinishCard();
                }

                return;
            }

            if (cards.TryTrigger(HealthRatio, Center, true))
            {
                StartCard();
            }
        }

        public void Dispose()
        {
            beams.CancelAll();
            for (int i = 0; i < moves.Length; i++)
            {
                moves[i].Attack.Dispose();
            }

            cards.Dispose();
            banner.Destroy();
            declaration.Destroy();
            guardTag.Destroy();
            destination.Destroy();
            ghost.Destroy();
            view.Destroy();
        }

        public void DragTo(Vector2 center, float seconds)
        {
            moveMode = MoveMode.Drag;
            moveFrom = topLeft;
            moveTo = ClampTopLeft(center - (Vector2)view.Size * 0.5f);
            moveTime = 0f;
            moveSeconds = seconds;
            Field.Play(UiSound.Drag);
        }

        public void TeleportTo(Vector2 center, float warnSeconds)
        {
            beams.CancelAll();
            moveMode = MoveMode.Teleport;
            moveFrom = topLeft;
            moveTo = ClampTopLeft(center - (Vector2)view.Size * 0.5f);
            moveTime = 0f;
            moveSeconds = warnSeconds;
            Field.Rings.Burst(moveTo + (Vector2)view.Size * 0.5f, profile.Accent, 70f, 12f, warnSeconds);
        }

        public void SetStatus(string text)
        {
            view.SetStatus(text);
        }

        public void ShakeWindow(float seconds)
        {
            shake = Mathf.Max(shake, seconds);
        }

        public void FlashWindow(float seconds)
        {
            chargeFlash = Mathf.Max(chargeFlash, seconds);
        }

        public Vector2 PickSpot(float minDistance)
        {
            Rect area = Field.World.Area;
            Vector2 half = (Vector2)view.Size * 0.5f;
            Vector2 here = Center;
            Vector2 player = Field.Player.Body.Center;
            float minX = area.xMin + EdgeMargin + half.x;
            float maxX = Mathf.Max(minX, area.xMax - EdgeMargin - half.x);
            float minY = area.yMin + BannerClearance + half.y;
            float maxY = Mathf.Max(minY, Mathf.Min(area.yMax - EdgeMargin - half.y, area.yMin + area.height * 0.58f));
            Vector2 best = here;
            float bestScore = float.MinValue;
            for (int attempt = 0; attempt < SpotAttempts; attempt++)
            {
                Vector2 candidate = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
                float travel = (candidate - here).magnitude;
                float clearance = Mathf.Min(Mathf.Abs(candidate.x - player.x) - half.x, Mathf.Abs(candidate.y - player.y) - half.y);
                if (travel >= minDistance && clearance >= PlayerClearance)
                {
                    return candidate;
                }

                float score = Mathf.Min(travel, minDistance) + clearance;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }

            return best;
        }

        protected void SetMoves(params ProgramMove[] list)
        {
            moves = list;
            moveIndex = 0;
        }

        protected void SetCards(IBossCard[] list)
        {
            cards.SetCards(list);
        }

        protected void Say(string text, BossMood mood)
        {
            banner.Say(text, mood);
        }

        protected virtual void TickClient(float deltaTime)
        {
        }

        private void TickOpening()
        {
            destination.Show(topLeft, Blink(stateTime));
            if (stateTime < OpenSeconds)
            {
                return;
            }

            destination.Hide();
            view.SetVisible(true);
            Field.Rings.Burst(Center, profile.Accent, 16f, 120f, 0.4f);
            Field.Play(UiSound.WindowOpen);
            Field.Shake(2.5f, 0.2f);
            BeginTelegraph();
        }

        private void TickCycle(float deltaTime)
        {
            switch (state)
            {
                case ProgramState.Relocating:
                    if (!IsMoving)
                    {
                        BeginTelegraph();
                    }

                    break;
                case ProgramState.Telegraph:
                    if (stateTime >= TelegraphSeconds && !IsMoving)
                    {
                        Enter(ProgramState.Attacking);
                        moves[moveIndex].Attack.Begin(Bounds);
                    }

                    break;
                case ProgramState.Attacking:
                    if (moves[moveIndex].Attack.Tick(deltaTime, Bounds))
                    {
                        chargeFlash = 0f;
                        beams.CancelAll();
                        Enter(ProgramState.Resting);
                        view.SetStatus(profile.IdleStatus);
                        Say(ProgramBossTexts.RestBanner, BossMood.Calm);
                    }

                    break;
                case ProgramState.Resting:
                    if (stateTime >= RestSeconds)
                    {
                        moveIndex = (moveIndex + 1) % moves.Length;
                        Relocate();
                    }

                    break;
                case ProgramState.Broken:
                    banner.SetOverload(1f - stateTime / BreakSeconds, true);
                    if (stateTime >= BreakSeconds)
                    {
                        banner.SetOverload(0f, false);
                        view.SetTitle(ProgramTitleState.Active);
                        Enter(ProgramState.Resting);
                        view.SetStatus(profile.IdleStatus);
                    }

                    break;
            }
        }

        private void Relocate()
        {
            beams.CancelAll();
            Enter(ProgramState.Relocating);
            switch (moves[moveIndex].Relocation)
            {
                case ProgramRelocation.Drag:
                    DragTo(PickSpot(RelocateDistance), DragSeconds);
                    break;
                case ProgramRelocation.Teleport:
                    TeleportTo(PickSpot(RelocateDistance), TeleportWarnSeconds);
                    break;
            }
        }

        private void BeginTelegraph()
        {
            Enter(ProgramState.Telegraph);
            ProgramMove move = moves[moveIndex];
            view.SetStatus(move.Status);
            Say(move.Attack.Message, BossMood.Danger);
            declaration.Show(move.Pattern);
            Field.Rings.Burst(Center, profile.Accent, 110f, 18f, TelegraphSeconds);
            Field.Play(UiSound.Warning);
        }

        private void TickMovement(float deltaTime)
        {
            if (moveMode == MoveMode.None)
            {
                return;
            }

            moveTime += deltaTime;
            float t = Mathf.Clamp01(moveTime / moveSeconds);
            if (moveMode == MoveMode.Drag)
            {
                topLeft = Vector2.Lerp(moveFrom, moveTo, Mathf.SmoothStep(0f, 1f, t));
                if (t >= 1f)
                {
                    moveMode = MoveMode.None;
                    Field.Play(UiSound.Drop);
                }

                return;
            }

            destination.Show(moveTo, Blink(moveTime));
            if (t < 1f)
            {
                return;
            }

            beams.CancelAll();
            ghostAt = topLeft;
            ghostTimer = GhostSeconds;
            topLeft = moveTo;
            moveMode = MoveMode.None;
            destination.Hide();
            Field.Rings.Burst(Center, Color.white, 12f, 64f, 0.24f);
            Field.Play(UiSound.Minimize);
        }

        private void StopMovement()
        {
            moveMode = MoveMode.None;
            destination.Hide();
        }

        private void TickGhost(float deltaTime)
        {
            if (ghostTimer <= 0f)
            {
                return;
            }

            ghostTimer -= deltaTime;
            if (ghostTimer <= 0f)
            {
                ghost.Hide();
                return;
            }

            ghost.Show(ghostAt, Blink(ghostTimer));
        }

        private void TriggerBreak()
        {
            overload = 0f;
            CancelAttack();
            StopMovement();
            Enter(ProgramState.Broken);
            view.SetTitle(ProgramTitleState.Hung);
            view.SetStatus(ProgramBossTexts.HungStatus);
            Say(ProgramBossTexts.BreakBanner, BossMood.Exposed);
            declaration.Dismiss();
            banner.SetOverload(1f, true);
            Field.Numbers.Show(Center + new Vector2(0f, -14f), ProgramBossTexts.BreakCallout, BreakColor);
            Field.HitStop(0.11f);
            Field.SlowMo(0.35f, 0.22f);
            Field.Shake(4.2f, 0.35f);
            Field.Play(UiSound.Error);
        }

        private void StartCard()
        {
            CancelAttack();
            StopMovement();
            overload = 0f;
            banner.SetOverload(0f, false);
            Enter(ProgramState.Card);
            view.SetTitle(ProgramTitleState.Error);
            view.SetStatus(profile.IdleStatus);
            Say(cards.IsSurviveActive ? BossCardTexts.BannerSurviveText : BossCardTexts.BannerActiveText, BossMood.Danger);
        }

        private void TickCard(float deltaTime)
        {
            Rect area = Field.World.Area;
            Vector2 target = cards.DesiredCenter(area);
            if (cards.IsRunning)
            {
                float t = cards.CardElapsed;
                target += new Vector2(Mathf.Sin(t * 0.9f) * 22f, Mathf.Sin(t * 1.6f) * 5f);
            }

            Vector2 goal = ClampTopLeft(target - (Vector2)view.Size * 0.5f);
            float speed = cards.IsWindup ? CardGlideSpeed : CardDriftSpeed;
            topLeft = Vector2.MoveTowards(topLeft, goal, speed * deltaTime);
            BossCardOutcome outcome = cards.Tick(deltaTime, Center);
            if (outcome == BossCardOutcome.Cleared || outcome == BossCardOutcome.Survived || outcome == BossCardOutcome.TimedOut)
            {
                FinishCard();
            }
        }

        private void FinishCard()
        {
            view.SetTitle(ProgramTitleState.Active);
            Say(BossCardTexts.BannerClearedText, BossMood.Exposed);
            Enter(ProgramState.Resting);
        }

        private void CancelAttack()
        {
            chargeFlash = 0f;
            if (state == ProgramState.Attacking)
            {
                moves[moveIndex].Attack.Cancel();
            }

            beams.CancelAll();
        }

        private void Defeat()
        {
            CancelAttack();
            StopMovement();
            IsDefeated = true;
            Enter(ProgramState.Dying);
            cards.Abort();
            view.SetTitle(ProgramTitleState.Closed);
            view.SetStatus(ProgramBossTexts.CrashStatus);
            Say(profile.DefeatText, BossMood.Calm);
            declaration.Dismiss();
            banner.SetOverload(0f, false);
            Field.RequestDismissEnemies(this);
            Field.SpawnExpBits(Center, Bounty);
            Field.HitStop(0.2f);
            Field.SlowMo(0.25f, 0.3f);
            Field.Shake(5.5f, 0.8f);
            Field.Play(UiSound.Error);
        }

        private void TickDying(float deltaTime)
        {
            shake = ShakeSeconds;
            poofTimer -= deltaTime;
            if (poofTimer <= 0f && stateTime < CollapseAt)
            {
                poofTimer = PoofInterval;
                Rect box = Bounds;
                Field.Effects.Play(Field.Sprites.FxPoof, new Vector2(Random.Range(box.xMin, box.xMax), Random.Range(box.yMin, box.yMax)), 16f);
                Field.Play(UiSound.EnemyDie);
            }

            if (stateTime >= CollapseAt && stateTime - deltaTime < CollapseAt)
            {
                view.SetVisible(false);
                Field.Rings.Burst(Center, Color.white, 120f, 8f, 0.3f);
                Field.Play(UiSound.WindowClose);
            }

            if (stateTime >= DyingSeconds)
            {
                IsFinished = true;
            }
        }

        private void ShowInvulnerable()
        {
            if (invulnerableNotice > 0f)
            {
                return;
            }

            invulnerableNotice = InvulnerableNoticeSeconds;
            Field.Numbers.Show(new Vector2(Center.x, topLeft.y), BossCardTexts.InvulnerableCallout, InvulnerableColor);
            Field.Play(UiSound.Deny);
        }

        private void MarkWeakSpot()
        {
            closePress = ClosePressSeconds;
            if (weakCallout > 0f)
            {
                return;
            }

            weakCallout = WeakCalloutGap;
            Rect spot = WeakSpot;
            Field.Numbers.Show(new Vector2(spot.center.x, spot.yMin - 6f), ProgramBossTexts.WeakSpotCallout, WeakNumber);
            Field.Sparks.Burst(spot.center, Vector2.up, 8, 120f, Color.white, WeakNumber, 160f, 0.24f, 2);
        }

        private float DamageScale(bool weak)
        {
            float scale = cards.IsActive ? cards.DamageScale : IsBroken ? ExposedScale : 1f;
            return weak ? scale * WeakSpotScale : scale;
        }

        private Vector2 ClampTopLeft(Vector2 wanted)
        {
            Rect area = Field.World.Area;
            float maxX = Mathf.Max(area.xMin + EdgeMargin, area.xMax - view.Size.x - EdgeMargin);
            float maxY = Mathf.Max(area.yMin + EdgeMargin, area.yMax - view.Size.y - EdgeMargin);
            return new Vector2(Mathf.Clamp(wanted.x, area.xMin + EdgeMargin, maxX), Mathf.Clamp(wanted.y, area.yMin + EdgeMargin, maxY));
        }

        private void Enter(ProgramState next)
        {
            state = next;
            stateTime = 0f;
        }

        private static bool Blink(float time)
        {
            return Mathf.FloorToInt(time * BlinkRate) % 2 == 0;
        }

        private void Refresh()
        {
            Vector2 jitter = Vector2.zero;
            if (shake > 0f)
            {
                int beat = Mathf.FloorToInt(age * 40f);
                jitter = new Vector2(beat % 2 == 0 ? 1.5f : -1.5f, beat % 4 < 2 ? 1f : 0f);
            }

            view.Place(topLeft + jitter);
            Color tint = hurtFlash > 0f ? HurtTint : chargeFlash > 0f && Blink(age) ? chargeTint : Color.white;
            view.SetTint(tint);
            view.SetClosePressed(closePress > 0f);
            BossGuard shown = state == ProgramState.Broken ? BossGuard.Exposed : BossGuard.Normal;
            guardTag.Show(shown, new Vector2(Center.x, topLeft.y), age);
        }
    }
}
