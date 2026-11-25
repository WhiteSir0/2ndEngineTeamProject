using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class ClubSite : IEnemy
    {
        private const int Width = 124;
        private const int Height = 62;
        private const int MaxHealth = 50;
        private const float AppearSeconds = 0.4f;
        private const float IdleSeconds = 4f;
        private const float QuizSeconds = 1.6f;
        private const float OpenSeconds = 5f;
        private const float ThrowInterval = 0.3f;
        private const float AfterThrowSeconds = 2f;
        private const int ThrowCount = 3;
        private const float ShotSpeed = 140f;
        private const float CorrectChance = 0.3f;
        private const float HoverAbovePlayer = 66f;
        private const float MinTop = 22f;
        private const float DriftSpeed = 16f;
        private const float SwayWidth = 26f;
        private static readonly Color OpenColor = new Color32(0x7C, 0xFF, 0x6B, 0xFF);

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly PixelLabel headline;
        private readonly PixelLabel detail;
        private readonly Image screen;
        private readonly Color screenColor;
        private readonly float phase;
        private Vector2 anchor;
        private Vector2 topLeft;
        private float playerGround;
        private float age;
        private float stateTime;
        private float throwTimer;
        private float shake;
        private int health;
        private int secret;
        private int guess;
        private int thrown;
        private SiteState state = SiteState.Appearing;

        public ClubSite(Playfield field, Vector2 anchorTopLeft, float phase)
        {
            this.field = field;
            this.phase = phase;
            health = field.Threat.Health(MaxHealth);
            anchor = anchorTopLeft;
            topLeft = anchorTopLeft;
            playerGround = field.Player.Body.Feet.y;
            PixelTheme theme = field.Ui.Theme;
            screenColor = theme.Palette.Highlight;
            root = PixelNode.Create("ClubSite", field.ActorRoot);
            PixelNode.Place(root, Mathf.RoundToInt(topLeft.x), Mathf.RoundToInt(topLeft.y), Width, Height);
            Image frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, Width, Height), theme.Ui.WindowFrame, Color.white);
            frame.type = Image.Type.Sliced;
            PixelNode.CreateImage("Title", root, new RectInt(3, 3, Width - 6, 14), theme.Ui.TitlebarActive, Color.white);
            PixelNode.CreateImage("Icon", root, new RectInt(4, 2, 16, 16), theme.Icon(PixelIcons.Network, PixelIconSize.Small), Color.white);
            PixelLabel.Create(root, new RectInt(22, 3, Width - 26, 14), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, Color.white, PixelTextAlign.Left, PixelTextVertical.Middle), "동아리 관리", false);
            screen = PixelNode.CreateImage("Screen", root, new RectInt(5, 20, Width - 10, Height - 25), null, screenColor);
            headline = PixelLabel.Create(root, new RectInt(8, 22, Width - 16, 16), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, theme.Palette.Navy, PixelTextAlign.Center, PixelTextVertical.Middle), string.Empty, false);
            detail = PixelLabel.Create(root, new RectInt(8, 38, Width - 16, 18), PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle), string.Empty, false);
            root.localScale = new Vector3(1f, 0f, 1f);
            ShowIdle();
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
                    if (stateTime >= IdleSeconds)
                    {
                        BeginQuiz();
                    }

                    break;
                case SiteState.Quiz:
                    Hover(deltaTime);
                    detail.SetText("내 숫자: " + Random.Range(1, 101));
                    if (stateTime >= QuizSeconds)
                    {
                        Reveal();
                    }

                    break;
                case SiteState.Open:
                    if (stateTime >= OpenSeconds)
                    {
                        ShowIdle();
                        Enter(SiteState.Idle);
                    }

                    break;
                case SiteState.Throw:
                    Hover(deltaTime);
                    throwTimer -= deltaTime;
                    if (throwTimer <= 0f)
                    {
                        ThrowOne();
                    }

                    break;
                case SiteState.Rest:
                    if (stateTime >= AfterThrowSeconds)
                    {
                        ShowIdle();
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

            int damage = state == SiteState.Open ? hit.Damage * 2 : hit.Damage;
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

        private void ShowIdle()
        {
            screen.color = screenColor;
            headline.SetText("부원 명단 조회 중");
            detail.SetText("잠시만 기다려 주십시오.");
        }

        private void BeginQuiz()
        {
            secret = Random.Range(1, 101);
            headline.SetText("1~100 숫자 맞히기");
            Enter(SiteState.Quiz);
            field.Play(UiSound.Notify);
        }

        private void Reveal()
        {
            bool correct = Random.value < CorrectChance;
            guess = correct ? secret : (secret + Random.Range(1, 100) - 1) % 100 + 1;
            detail.SetText("내 숫자 " + guess + " · 정답 " + secret);
            if (correct)
            {
                headline.SetText("정답! 서버 무방비");
                screen.color = OpenColor;
                field.Play(UiSound.Victory);
                Enter(SiteState.Open);
                return;
            }

            headline.SetText("오답! 접근 차단");
            field.Play(UiSound.Error);
            thrown = 0;
            throwTimer = ThrowInterval;
            Enter(SiteState.Throw);
        }

        private void ThrowOne()
        {
            Vector2 from = new Vector2(topLeft.x + Width * 0.5f, topLeft.y + Height + 4f);
            Vector2 aim = (field.Player.Body.Center - from).normalized;
            field.Spawn(new NumberShot(field, from, aim * ShotSpeed, Random.Range(1, 101)));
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
            PlatformBody player = field.Player.Body;
            if (player.Grounded)
            {
                playerGround = player.Feet.y;
            }

            float targetX = Mathf.Clamp(player.Center.x - Width * 0.5f, 4f, field.World.Area.width - Width - 4f);
            anchor.x = Mathf.MoveTowards(anchor.x, targetX, DriftSpeed * deltaTime);
            anchor.y = Mathf.MoveTowards(anchor.y, Mathf.Max(MinTop, playerGround - HoverAbovePlayer - Height), 30f * deltaTime);
            topLeft = new Vector2(Mathf.Clamp(anchor.x + Mathf.Sin(age * 0.6f + phase) * SwayWidth, 2f, field.World.Area.width - Width - 2f), anchor.y + Mathf.Sin(age * 1.3f + phase) * 4f);
        }
    }
}
