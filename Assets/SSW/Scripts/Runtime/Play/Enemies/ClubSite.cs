using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class ClubSite : IEnemy
    {
        public const int Width = ClubSiteView.Width;
        private const int Height = ClubSiteView.Height;
        private const int MaxHealth = 50;
        private const float AppearSeconds = 0.4f;
        private const float IdleSeconds = 2.2f;
        private const float QuizSeconds = 1.3f;
        private const float FirstReelStop = 0.9f;
        private const float LeverSeconds = 0.25f;
        private const float SpinInterval = 0.06f;
        private const float SlowLampSeconds = 0.4f;
        private const float FastLampSeconds = 0.08f;
        private const float FlashLampSeconds = 0.15f;
        private const float OpenSeconds = 5f;
        private const float ThrowInterval = 0.3f;
        private const float AfterThrowSeconds = 2f;
        private const int ThrowCount = 3;
        private const float ShotSpeed = 140f;
        private const int StarFanCount = 5;
        private const float StarFanSpread = 56f;
        private const float StarSpeed = 82f;
        private const float CorrectChance = 0.3f;
        private const float HoverAbovePlayer = 66f;
        private const float MinTop = 22f;
        private const float DriftSpeed = 16f;
        private const float SwayWidth = 26f;

        private readonly Playfield field;
        private readonly ClubSiteView view;
        private readonly RectTransform root;
        private readonly float phase;
        private Vector2 anchor;
        private Vector2 topLeft;
        private float age;
        private float stateTime;
        private float throwTimer;
        private float shake;
        private int health;
        private int secret;
        private int guess;
        private int thrown;
        private bool correct;
        private bool firstReelStopped;
        private float spinTimer;
        private SiteLamps lampPattern;
        private int lampStep = -1;
        private SiteState state = SiteState.Appearing;

        public ClubSite(Playfield field, Vector2 anchorTopLeft, float phase)
        {
            this.field = field;
            this.phase = phase;
            health = field.Threat.Health(MaxHealth);
            anchor = anchorTopLeft;
            topLeft = anchorTopLeft;
            view = new ClubSiteView(field.Ui.Theme, field.ActorRoot);
            root = view.Root;
            PixelNode.Move(root, new Vector2Int(Mathf.RoundToInt(topLeft.x), Mathf.RoundToInt(topLeft.y)));
            root.localScale = new Vector3(1f, 0f, 1f);
            field.Play(UiSound.WindowOpen);
        }

        private enum SiteState
        {
            Appearing,
            Idle,
            Quiz,
            Open,
            Throw,
            Rest
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => new Rect(topLeft.x, topLeft.y, Width, Height);
        public bool CanBeHit => !IsDefeated && state != SiteState.Appearing;
        public int Bounty => 4;

        public void Tick(float deltaTime)
        {
            age += deltaTime;
            stateTime += deltaTime;
            shake = Mathf.Max(0f, shake - deltaTime);
            switch (state)
            {
                case SiteState.Appearing:
                    root.localScale = new Vector3(1f, Mathf.Clamp01(Mathf.Floor(age / AppearSeconds * 6f) / 6f), 1f);
                    if (age >= AppearSeconds)
                    {
                        root.localScale = Vector3.one;
                        Enter(SiteState.Idle);
                    }

                    break;
                case SiteState.Idle:
                    Hover(deltaTime);
                    Light(SiteLamps.Alternate, SlowLampSeconds);
                    if (stateTime >= IdleSeconds)
                    {
                        BeginQuiz();
                    }

                    break;
                case SiteState.Quiz:
                    Hover(deltaTime);
                    Light(SiteLamps.Chase, FastLampSeconds);
                    Spin(deltaTime);
                    if (stateTime >= QuizSeconds)
                    {
                        Reveal();
                    }

                    break;
                case SiteState.Open:
                    Light(SiteLamps.Flash, FlashLampSeconds);
                    if (stateTime >= OpenSeconds)
                    {
                        view.ShowIdle();
                        Enter(SiteState.Idle);
                    }

                    break;
                case SiteState.Throw:
                    Hover(deltaTime);
                    Light(SiteLamps.Alarm, FlashLampSeconds);
                    throwTimer -= deltaTime;
                    if (throwTimer <= 0f)
                    {
                        ThrowOne();
                    }

                    break;
                case SiteState.Rest:
                    Light(SiteLamps.Alarm, SlowLampSeconds);
                    if (stateTime >= AfterThrowSeconds)
                    {
                        view.ShowIdle();
                        Enter(SiteState.Idle);
                    }

                    break;
            }

            float jitter = shake > 0f ? (Mathf.FloorToInt(shake * 40f) % 2 == 0 ? 2f : -2f) : 0f;
            PixelNode.Move(root, new Vector2Int(Mathf.RoundToInt(topLeft.x + jitter), Mathf.RoundToInt(topLeft.y)));
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit)
            {
                return;
            }

            int damage = state == SiteState.Open || hit.IsCounter ? hit.Damage * 2 : hit.Damage;
            health -= damage;
            field.Numbers.Show(new Vector2(Hurtbox.center.x, topLeft.y + Height), damage, BodyEnemy.DamageNumberColor);
            shake = 0.2f;
            if (health > 0)
            {
                return;
            }

            IsDefeated = true;
            IsFinished = true;
            Rect area = Hurtbox;
            field.Effects.Play(field.Sprites.FxPoof, area.center, 14f);
            field.Effects.Play(field.Sprites.FxPoof, area.center + new Vector2(-30f, 6f), 16f);
            field.Effects.Play(field.Sprites.FxPoof, area.center + new Vector2(30f, -4f), 16f);
            field.Play(UiSound.EnemyDie);
            field.SpawnExpBits(area.center, Bounty);
        }

        public void Dispose()
        {
            Object.Destroy(root.gameObject);
        }

        private void Enter(SiteState next)
        {
            state = next;
            stateTime = 0f;
        }

        private void BeginQuiz()
        {
            secret = Random.Range(1, 101);
            correct = Random.value < CorrectChance;
            guess = correct ? secret : (secret + Random.Range(1, 100) - 1) % 100 + 1;
            firstReelStopped = false;
            spinTimer = 0f;
            view.ShowIdle();
            Enter(SiteState.Quiz);
            field.Play(UiSound.Toggle);
        }

        private void Spin(float deltaTime)
        {
            view.SetLever(stateTime < LeverSeconds);
            if (!firstReelStopped && stateTime >= FirstReelStop)
            {
                firstReelStopped = true;
                view.ShowNumber(0, guess);
                field.Play(UiSound.Click);
            }

            spinTimer -= deltaTime;
            if (spinTimer > 0f)
            {
                return;
            }

            spinTimer = SpinInterval;
            if (!firstReelStopped)
            {
                view.ShowNumber(0, Random.Range(1, 101));
            }

            view.ShowNumber(1, Random.Range(1, 101));
        }

        private void Light(SiteLamps pattern, float stepSeconds)
        {
            int step = Mathf.FloorToInt(age / stepSeconds);
            if (pattern == lampPattern && step == lampStep)
            {
                return;
            }

            lampPattern = pattern;
            lampStep = step;
            view.SetLamps(pattern, step);
        }

        private void Reveal()
        {
            view.SetLever(false);
            view.ShowNumber(0, guess);
            view.ShowNumber(1, secret);
            view.ShowResult(correct);
            if (correct)
            {
                field.Play(UiSound.Victory);
                Enter(SiteState.Open);
                return;
            }

            field.Play(UiSound.Error);
            thrown = 0;
            throwTimer = ThrowInterval;
            Enter(SiteState.Throw);
        }

        private void ThrowOne()
        {
            Vector2 from = new Vector2(topLeft.x + ClubSiteView.TrayCenterX, topLeft.y + Height + 4f);
            Vector2 aim = (field.Player.Body.Center - from).normalized;
            field.Spawn(new NumberShot(field, from, aim * ShotSpeed, Random.Range(1, 101)));
            DanmakuField danmaku = field.Danmaku;
            float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
            danmaku.Fan(DanmakuShot.Of(DanmakuStyle.Star, DanmakuTint.Yellow, from, angle, StarSpeed), danmaku.Scaled(StarFanCount), StarFanSpread);
            field.Play(UiSound.Shoot);
            thrown++;
            throwTimer = ThrowInterval;
            if (thrown >= ThrowCount)
            {
                Enter(SiteState.Rest);
            }
        }

        private void Hover(float deltaTime)
        {
            Rect area = field.World.Area;
            Vector2 player = field.Player.Body.Center;
            float targetX = Mathf.Clamp(player.x - Width * 0.5f, area.xMin + 8f, area.xMax - Width - 8f);
            float targetY = Mathf.Clamp(player.y - HoverAbovePlayer - Height * 0.5f, MinTop, area.yMax - Height - 32f);
            anchor.x = Mathf.MoveTowards(anchor.x, targetX, DriftSpeed * deltaTime);
            anchor.y = Mathf.MoveTowards(anchor.y, targetY, 30f * deltaTime);
            topLeft = new Vector2(Mathf.Clamp(anchor.x + Mathf.Sin(age * 0.6f + phase) * SwayWidth, area.xMin + 4f, area.xMax - Width - 4f), anchor.y + Mathf.Sin(age * 1.3f + phase) * 5f);
        }
    }
}
