using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class AdminBoss : IEnemy, IStunImmune
    {
        private const int Width = 150;
        private const int Height = 78;
        private const float AppearSeconds = 0.6f;
        private const float IdleSeconds = 1.4f;
        private const float TelegraphSeconds = 0.5f;
        private const float VolleyInterval = 0.9f;
        private const int VolleyCount = 3;
        private const int FanSize = 5;
        private const float FanDegrees = 15f;
        private const float BulletSpeed = 125f;
        private const float SummonSeconds = 1.5f;
        private const int MaxAdds = 4;
        private const float StrikeWarnSeconds = 0.9f;
        private const float StrikeSeconds = 0.35f;
        private const float StrikeWidth = 14f;
        private const int StrikeDamage = 12;
        private const int StrikeColumns = 4;
        private const float StrikeSpacing = 62f;
        private const float OverheatSeconds = 4.5f;
        private const float OverheatGap = 24f;
        private const float HoverTop = 24f;
        private const float MoveSpeed = 90f;
        private const float SwayWidth = 120f;
        private const float RageRatio = 0.4f;
        private const float RageScale = 0.75f;
        private const float FinalPhaseRatio = 0.5f;
        private const float DyingSeconds = 1.1f;
        private static readonly Color WarnColor = new Color(1f, 0.3f, 0.3f, 0.7f);
        private static readonly Color StrikeColor = new Color(0.45f, 0.75f, 1f, 1f);
        private static readonly Color HitColor = new Color(1f, 0.6f, 0.6f, 1f);

        private readonly Playfield field;
        private readonly EnemySpawner spawner;
        private readonly IReadOnlyList<WaveSpawnKind> adds;
        private readonly int maxHealth;
        private readonly RectTransform root;
        private readonly Image eye;
        private readonly Image frame;
        private readonly PixelLabel status;
        private readonly PixelProgressBar bar;
        private readonly BeamView[] beams = new BeamView[StrikeColumns];
        private readonly float[] columns = new float[StrikeColumns];
        private readonly List<IBossAttack> attacks = new List<IBossAttack>(3);
        private readonly IBossAttack blueScreen;
        private IBossAttack current;
        private int attackIndex;
        private bool signaturePending;
        private Vector2 topLeft;
        private float playerGround;
        private float age;
        private float stateTime;
        private float timer;
        private float hitFlash;
        private int health;
        private int volleys;
        private int summoned;
        private bool struck;
        private BossState state = BossState.Appearing;

        public AdminBoss(Playfield field, EnemySpawner spawner, string title, int maxHealth, IReadOnlyList<WaveSpawnKind> adds, IReadOnlyList<BossSignature> signatures, bool finalPhase)
        {
            foreach (BossSignature signature in signatures)
            {
                attacks.Add(BossAttacks.Create(signature, field));
            }

            blueScreen = finalPhase ? new BlueScreenAttack(field) : null;
            this.field = field;
            this.spawner = spawner;
            this.adds = adds;
            this.maxHealth = maxHealth;
            health = maxHealth;
            playerGround = field.Player.Body.Feet.y;
            Rect area = field.World.Area;
            topLeft = new Vector2((area.width - Width) * 0.5f, HoverTop);
            PixelTheme theme = field.Ui.Theme;
            root = PixelNode.Create("AdminBoss", field.ActorRoot);
            PixelNode.Place(root, Mathf.RoundToInt(topLeft.x), Mathf.RoundToInt(topLeft.y), Width, Height);
            frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, Width, Height), theme.Ui.WindowFrame, Color.white);
            frame.type = Image.Type.Sliced;
            PixelNode.CreateImage("Title", root, new RectInt(3, 3, Width - 6, 14), field.Sprites.TitlebarError, Color.white);
            PixelNode.CreateImage("Icon", root, new RectInt(4, 2, 16, 16), theme.Icon(PixelIcons.Boss, PixelIconSize.Small), Color.white);
            PixelLabel.Create(root, new RectInt(22, 3, Width - 26, 14), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, Color.white, PixelTextAlign.Left, PixelTextVertical.Middle), title, false);
            eye = PixelNode.CreateImage("Eye", root, new RectInt(8, 22, 32, 32), field.Sprites.BossEye[0], Color.white);
            status = PixelLabel.Create(root, new RectInt(46, 22, Width - 52, 30), PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text), string.Empty, false);
            PixelBuilder builder = field.Ui.Build(root);
            bar = builder.ProgressBar(new RectInt(6, Height - 20, Width - 12, 14));
            bar.SetValue(1f);
            for (int i = 0; i < beams.Length; i++)
            {
                beams[i] = new BeamView(field.ActorRoot, "BossStrike");
            }

            root.localScale = new Vector3(1f, 0f, 1f);
            field.Play(UiSound.Error);
        }

        private enum BossState
        {
            Appearing,
            Idle,
            Barrage,
            Summon,
            Special,
            StrikeWarn,
            Strike,
            Overheat,
            Dying
        }

        public bool IsFinished { get; private set; }
        public bool IsDefeated { get; private set; }
        public Rect Hurtbox => new Rect(topLeft.x, topLeft.y, Width, Height);
        public bool CanBeHit => !IsDefeated && state != BossState.Appearing;
        public float HealthRatio => health / (float)maxHealth;
        public int Bounty => 12;
        private float Pace => HealthRatio <= RageRatio ? RageScale : 1f;

        public void Tick(float deltaTime)
        {
            age += deltaTime;
            stateTime += deltaTime;
            timer -= deltaTime;
            hitFlash -= deltaTime;
            PlatformBody player = field.Player.Body;
            if (player.Grounded)
            {
                playerGround = player.Feet.y;
            }

            switch (state)
            {
                case BossState.Appearing:
                    root.localScale = new Vector3(1f, Mathf.Clamp01(Mathf.Floor(age / AppearSeconds * 6f) / 6f), 1f);
                    if (age >= AppearSeconds)
                    {
                        root.localScale = Vector3.one;
                        Enter(BossState.Idle, "침입자 감지.\n관리자 권한 실행 중...");
                    }

                    break;
                case BossState.Idle:
                    Hover(deltaTime, HoverTop);
                    if (stateTime >= IdleSeconds * Pace)
                    {
                        volleys = 0;
                        timer = TelegraphSeconds;
                        Enter(BossState.Barrage, "바이러스 검역 중...\n탄막 전개");
                    }

                    break;
                case BossState.Barrage:
                    Hover(deltaTime, HoverTop);
                    if (timer <= 0f)
                    {
                        FireFan();
                    }

                    break;
                case BossState.Summon:
                    Hover(deltaTime, HoverTop);
                    if (stateTime >= SummonSeconds * Pace)
                    {
                        BeginSpecial();
                    }

                    break;
                case BossState.Special:
                    Hover(deltaTime, HoverTop);
                    if (current.Tick(deltaTime, Hurtbox))
                    {
                        current = null;
                        if (signaturePending)
                        {
                            BeginSignature();
                        }
                        else
                        {
                            BeginStrike();
                        }
                    }

                    break;
                case BossState.StrikeWarn:
                    Hover(deltaTime, HoverTop);
                    ShowColumns(1f, Mathf.FloorToInt(stateTime * 12f) % 2 == 0 ? WarnColor : Color.clear);
                    if (stateTime >= StrikeWarnSeconds * Pace)
                    {
                        struck = false;
                        Enter(BossState.Strike, "정밀 검사 실행!");
                        field.Play(UiSound.Shockwave);
                        field.Shake(4f, 0.35f);
                    }

                    break;
                case BossState.Strike:
                    ShowColumns(StrikeWidth, StrikeColor);
                    HurtInColumns();
                    if (stateTime >= StrikeSeconds)
                    {
                        HideColumns();
                        Enter(BossState.Overheat, "과열! 냉각 중...\n지금 공격하십시오.");
                        field.Play(UiSound.Static);
                    }

                    break;
                case BossState.Overheat:
                    Hover(deltaTime, Mathf.Max(HoverTop, playerGround - OverheatGap - Height - PlayerTuning.BodyHeight));
                    if (stateTime >= OverheatSeconds)
                    {
                        Enter(BossState.Idle, "냉각 완료.\n감시를 재개합니다.");
                    }

                    break;
                case BossState.Dying:
                    if (timer <= 0f)
                    {
                        timer = 0.18f;
                        Rect area = Hurtbox;
                        field.Effects.Play(field.Sprites.FxPoof, new Vector2(Random.Range(area.xMin, area.xMax), Random.Range(area.yMin, area.yMax)), 16f);
                        field.Play(UiSound.EnemyDie);
                    }

                    if (stateTime >= DyingSeconds)
                    {
                        IsFinished = true;
                    }

                    break;
            }

            Refresh();
        }

        public void TakeHit(Hit hit)
        {
            if (!CanBeHit)
            {
                return;
            }

            health = Mathf.Max(0, health - hit.Damage);
            field.Numbers.Show(new Vector2(Hurtbox.center.x, topLeft.y + Height), hit.Damage, BodyEnemy.DamageNumberColor);
            hitFlash = 0.12f;
            bar.SetValue(HealthRatio);
            if (health > 0)
            {
                return;
            }

            IsDefeated = true;
            current?.Cancel();
            current = null;
            HideColumns();
            field.RequestDismissEnemies(this);
            field.HitStop(0.2f);
            field.Shake(5f, 0.8f);
            timer = 0f;
            Enter(BossState.Dying, "치명적인 오류.\n시스템을 종료합니다...");
        }

        public void Dispose()
        {
            foreach (BeamView beam in beams)
            {
                beam.Destroy();
            }

            foreach (IBossAttack attack in attacks)
            {
                attack.Dispose();
            }

            blueScreen?.Dispose();
            Object.Destroy(root.gameObject);
        }

        private void Enter(BossState next, string message)
        {
            state = next;
            stateTime = 0f;
            status.SetText(message);
        }

        private void FireFan()
        {
            Vector2 muzzle = new Vector2(topLeft.x + Width * 0.5f, topLeft.y + Height + 2f);
            Vector2 aim = (field.Player.Body.Center - muzzle).normalized;
            float start = -(FanSize - 1) * 0.5f * FanDegrees;
            for (int i = 0; i < FanSize; i++)
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, start + i * FanDegrees) * aim;
                field.Spawn(new Bullet(field, muzzle, direction * BulletSpeed));
            }

            field.Play(UiSound.Shoot);
            volleys++;
            timer = VolleyInterval * Pace;
            if (volleys < VolleyCount)
            {
                return;
            }

            SummonAdds();
            Enter(BossState.Summon, "보안 프로세스 호출 중...");
        }

        private void SummonAdds()
        {
            if (adds.Count == 0)
            {
                return;
            }

            int alive = field.CountEnemiesAlive() - 1;
            for (int i = 0; i < 2 && alive < MaxAdds; i++)
            {
                spawner.Spawn(adds[summoned % adds.Count], summoned, 2);
                summoned++;
                alive++;
            }

            field.Play(UiSound.Alarm);
        }

        private void BeginSpecial()
        {
            if (blueScreen != null && HealthRatio <= FinalPhaseRatio)
            {
                signaturePending = true;
                current = blueScreen;
                current.Begin(Hurtbox);
                Enter(BossState.Special, current.Message);
                return;
            }

            BeginSignature();
        }

        private void BeginSignature()
        {
            signaturePending = false;
            if (attacks.Count == 0)
            {
                BeginStrike();
                return;
            }

            current = attacks[attackIndex % attacks.Count];
            attackIndex++;
            current.Begin(Hurtbox);
            Enter(BossState.Special, current.Message);
        }

        private void BeginStrike()
        {
            Rect area = field.World.Area;
            float playerX = field.Player.Body.Center.x;
            for (int i = 0; i < columns.Length; i++)
            {
                float offset = (i - (columns.Length - 1) * 0.5f) * StrikeSpacing + Random.Range(-10f, 10f);
                columns[i] = Mathf.Clamp(playerX + offset, area.xMin + StrikeWidth, area.xMax - StrikeWidth);
            }

            Enter(BossState.StrikeWarn, "정밀 검사 조준 중...\n붉은 선을 피하십시오.");
            field.Play(UiSound.Alarm);
        }

        private void ShowColumns(float thickness, Color color)
        {
            Rect area = field.World.Area;
            for (int i = 0; i < beams.Length; i++)
            {
                beams[i].Show(new Vector2(columns[i], area.yMin), new Vector2(columns[i], area.yMax), thickness, color);
            }
        }

        private void HideColumns()
        {
            foreach (BeamView beam in beams)
            {
                beam.Hide();
            }
        }

        private void HurtInColumns()
        {
            VirusPlayer player = field.Player;
            if (struck || player.IsInvulnerable)
            {
                return;
            }

            Rect box = player.Hurtbox;
            foreach (float x in columns)
            {
                if (box.xMax >= x - StrikeWidth * 0.5f && box.xMin <= x + StrikeWidth * 0.5f)
                {
                    struck = true;
                    player.TakeDamage(StrikeDamage, new Vector2(x, box.center.y));
                    return;
                }
            }
        }

        private void Hover(float deltaTime, float targetTop)
        {
            Rect area = field.World.Area;
            float centerX = (area.width - Width) * 0.5f + Mathf.Sin(age * 0.5f) * Mathf.Min(SwayWidth, (area.width - Width) * 0.5f - 4f);
            topLeft.x = Mathf.MoveTowards(topLeft.x, centerX, MoveSpeed * deltaTime);
            topLeft.y = Mathf.MoveTowards(topLeft.y, targetTop, MoveSpeed * deltaTime);
        }

        private void Refresh()
        {
            PixelNode.Move(root, new Vector2Int(Mathf.RoundToInt(topLeft.x), Mathf.RoundToInt(topLeft.y)));
            IReadOnlyList<Sprite> frames = field.Sprites.BossEye;
            int index = state == BossState.Overheat || state == BossState.Dying ? 2 : (state == BossState.Barrage || state == BossState.Special || state == BossState.StrikeWarn || state == BossState.Strike ? 1 : 0);
            eye.sprite = frames[Mathf.Min(index, frames.Count - 1)];
            frame.color = hitFlash > 0f ? HitColor : Color.white;
        }
    }
}
