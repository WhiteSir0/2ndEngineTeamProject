using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class Firewall : BodyEnemy
    {
        private const int MaxHealth = 52;
        private const int Reward = 4;
        private const float RestSeconds = 2.2f;
        private const float WarnSeconds = 0.5f;
        private const float BurstSeconds = 2.4f;
        private const float VolleyInterval = 0.28f;
        private const int WallBullets = 5;
        private const float WallSpreadDegrees = 105f;
        private const float SpinStepDegrees = 22f;
        private const float BulletSpeed = 78f;
        private const int BulletDamage = 7;
        private const float WarnRingFrom = 34f;
        private const float WarnRingTo = 8f;
        private const float LineWidth = 10f;
        private const int LineDamage = 11;
        private const float LineWarnSeconds = 0.45f;
        private const float LineChargeSeconds = 0.6f;
        private const float LineSustainSeconds = 1.3f;
        private const float LineFadeSeconds = 0.22f;
        private const float HalfGap = 42f;
        private const float GapEdgeMargin = 72f;
        private const float LineEdgeMargin = 20f;
        private const float LineSweepDistance = 96f;
        private const float MinSweepDistance = 40f;
        private static readonly Color WarnRingColor = new Color32(0xFF, 0x8A, 0x3D, 0xFF);

        private WallState state = WallState.Rest;
        private int leftLaser = LaserField.InvalidHandle;
        private int rightLaser = LaserField.InvalidHandle;
        private float restSeconds;
        private float spin;
        private float spinDirection = 1f;
        private float volleyTimer;
        private int volleyIndex;
        private int cycleIndex;
        private float gapX;
        private float lineStartY;
        private float lineEndY;

        public Firewall(Playfield field, Vector2 feet, float phase)
            : base(field, "Firewall", new Vector2(20f, 18f), feet, MaxHealth, -1, false)
        {
            float calmSeconds = RestSeconds - WarnSeconds;
            restSeconds = calmSeconds * 0.5f + Mathf.Repeat(phase, calmSeconds * 0.5f);
        }

        private enum WallState
        {
            Rest,
            Warn,
            Burst,
            LineCharge,
            LineSweep
        }

        public override int Bounty => Reward;

        protected override void Think(float deltaTime)
        {
            switch (state)
            {
                case WallState.Rest:
                    ThinkRest();
                    break;
                case WallState.Warn:
                    if (StateTime >= WarnSeconds)
                    {
                        volleyTimer = 0f;
                        Switch(WallState.Burst);
                        Field.Play(UiSound.Shoot);
                    }

                    break;
                case WallState.Burst:
                    Burst(deltaTime);
                    break;
                case WallState.LineCharge:
                    ThinkLineCharge();
                    break;
                case WallState.LineSweep:
                    ThinkLineSweep();
                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            return state == WallState.Rest ? Clock.Loop(sprites.WallIdle, 4f) : Clock.Loop(sprites.WallFire, 12f);
        }

        protected override void OnHurt(Hit hit)
        {
        }

        protected override void OnDefeated()
        {
            CancelLasers();
        }

        protected override void OnDispose()
        {
            CancelLasers();
        }

        private void ThinkRest()
        {
            FacePlayer();
            if (StateTime < restSeconds)
            {
                return;
            }

            if (cycleIndex++ % 2 == 1 && TryBeginLine())
            {
                return;
            }

            BeginWarn();
        }

        private void BeginWarn()
        {
            Switch(WallState.Warn);
            Field.Rings.Burst(Body.Center, WarnRingColor, WarnRingFrom, WarnRingTo, WarnSeconds);
            Field.Play(UiSound.Warning);
        }

        private bool TryBeginLine()
        {
            if (!EnemyLaserCap.TryClaim(Field, 2, EnemyLaserCap.SecondaryLimit, EnemyLaserCap.SecondaryStagger))
            {
                return false;
            }

            Rect area = Field.World.Area;
            gapX = Mathf.Clamp(Body.Center.x, area.xMin + GapEdgeMargin, area.xMax - GapEdgeMargin);
            lineStartY = Mathf.Clamp(Body.Center.y, area.yMin + LineEdgeMargin, area.yMax - LineEdgeMargin);
            float sweepDir = Player.Body.Center.y >= lineStartY ? 1f : -1f;
            lineEndY = Mathf.Clamp(lineStartY + sweepDir * LineSweepDistance, area.yMin + LineEdgeMargin, area.yMax - LineEdgeMargin);
            if (Mathf.Abs(lineEndY - lineStartY) < MinSweepDistance)
            {
                lineEndY = Mathf.Clamp(lineStartY - sweepDir * LineSweepDistance, area.yMin + LineEdgeMargin, area.yMax - LineEdgeMargin);
            }

            LaserShot template = LaserShot.Of(DanmakuTint.Orange, Vector2.zero, 0f, LineWidth)
                .Fixed()
                .Timed(LineWarnSeconds, LineChargeSeconds, LineSustainSeconds, LineFadeSeconds)
                .Hurting(LineDamage)
                .Marked();
            leftLaser = Field.Lasers.Charge(template.At(new Vector2(gapX - HalfGap, lineStartY)).Toward(180f));
            rightLaser = Field.Lasers.Charge(template.At(new Vector2(gapX + HalfGap, lineStartY)).Toward(0f));
            if (leftLaser == LaserField.InvalidHandle || rightLaser == LaserField.InvalidHandle)
            {
                CancelLasers();
                return false;
            }

            Switch(WallState.LineCharge);
            Field.Rings.Burst(Body.Center, WarnRingColor, WarnRingFrom, WarnRingTo, WarnSeconds);
            Field.Play(UiSound.Warning);
            return true;
        }

        private void ThinkLineCharge()
        {
            LaserField lasers = Field.Lasers;
            if (!lasers.IsAlive(leftLaser) && !lasers.IsAlive(rightLaser))
            {
                EnterRest();
                return;
            }

            if (lasers.IsFiring(leftLaser) || lasers.IsFiring(rightLaser))
            {
                Switch(WallState.LineSweep);
            }
        }

        private void ThinkLineSweep()
        {
            LaserField lasers = Field.Lasers;
            if (!lasers.IsFiring(leftLaser) && !lasers.IsFiring(rightLaser))
            {
                EnterRest();
                return;
            }

            float t = Mathf.Clamp01(StateTime / LineSustainSeconds);
            float y = Mathf.SmoothStep(lineStartY, lineEndY, t);
            lasers.Move(leftLaser, new Vector2(gapX - HalfGap, y));
            lasers.Move(rightLaser, new Vector2(gapX + HalfGap, y));
        }

        private void Burst(float deltaTime)
        {
            volleyTimer -= deltaTime;
            while (volleyTimer <= 0f)
            {
                FireVolley();
                volleyTimer += VolleyInterval;
            }

            if (StateTime >= BurstSeconds)
            {
                spinDirection = -spinDirection;
                EnterRest();
            }
        }

        private void FireVolley()
        {
            DanmakuField danmaku = Field.Danmaku;
            DanmakuTint tint = volleyIndex++ % 2 == 0 ? DanmakuTint.Orange : DanmakuTint.Red;
            int count = danmaku.Scaled(WallBullets);
            DanmakuShot baseShot = DanmakuShot.Of(DanmakuStyle.Orb, tint, Body.Center, spin, BulletSpeed).Hurting(BulletDamage);
            danmaku.Fan(baseShot, count, WallSpreadDegrees);
            danmaku.Fan(baseShot.Toward(spin + 180f), count, WallSpreadDegrees);
            spin = Mathf.Repeat(spin + spinDirection * SpinStepDegrees, 360f);
        }

        private void EnterRest()
        {
            restSeconds = RestSeconds - WarnSeconds;
            Switch(WallState.Rest);
        }

        private void Switch(WallState next)
        {
            state = next;
            Enter();
        }

        private void CancelLasers()
        {
            Field.Lasers.Cancel(leftLaser);
            Field.Lasers.Cancel(rightLaser);
            leftLaser = LaserField.InvalidHandle;
            rightLaser = LaserField.InvalidHandle;
        }
    }
}
