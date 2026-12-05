using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Play
{
    public sealed class Vaccine : BodyEnemy
    {
        private const float BodyWidth = 16f;
        private const float BodyHeight = 18f;
        private const int MaxHealth = 46;
        private const int VaccineBounty = 3;
        private const float HoverSpeed = 55f;
        private const float ExposedSpeed = 22f;
        private const float ExposedBrake = 900f;
        private const float DashTriggerRange = 200f;
        private const float DashCooldown = 3.2f;
        private const float InitialDashCooldown = 1.2f;
        private const float TelegraphSeconds = 0.45f;
        private const float DashSeconds = 0.35f;
        private const float DashSpeed = 330f;
        private const int DashDamage = 12;
        private const float ExposedSeconds = 1.2f;
        private const float ExposedDamageScale = 1.5f;
        private const int ShieldBreakDamage = 100;
        private const float BlockTextCooldown = 0.25f;
        private const float ShieldOffsetX = 8f;
        private const float HoverBobHeight = 2f;
        private const float TelegraphFlashRate = 18f;
        private const float TelegraphGlowDiameter = 30f;
        private const float WalkFps = 8f;
        private const float ExposedWalkFps = 4f;
        private const float DashFps = 14f;
        private const float NormalKnockback = 55f;
        private const float ExposedKnockback = 95f;
        private const string BlockText = "차단!";
        private const string TelegraphText = "치료 개시!";
        private static readonly Color ShieldColor = new Color32(0x78, 0xE8, 0xFF, 0xFF);
        private static readonly Color TelegraphTextColor = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        private static readonly Color TelegraphTint = new Color32(0xD8, 0xF8, 0xFF, 0xFF);
        private static readonly Color TelegraphGlowBright = new Color(1f, 1f, 1f, 0.9f);
        private static readonly Color TelegraphGlowDim = new Color(0.85f, 0.96f, 1f, 0.3f);
        private static readonly Color ExposedTint = new Color32(0xFF, 0xB8, 0xA8, 0xFF);

        private readonly FxView telegraphGlow;
        private VaccineState state = VaccineState.Hover;
        private Vector2 dashDir = Vector2.right;
        private float dashCooldown = InitialDashCooldown;
        private float blockTextCooldown;
        private bool dashLanded;

        public Vaccine(Playfield field, Vector2 feet, int facing)
            : base(field, "Vaccine", new Vector2(BodyWidth, BodyHeight), feet, MaxHealth, facing)
        {
            telegraphGlow = field.Fx.Create(PixelFxShape.Halo, "VaccineTelegraph");
            telegraphGlow.SetSize(TelegraphGlowDiameter);
            telegraphGlow.SetVisible(false);
        }

        private enum VaccineState
        {
            Hover,
            Telegraph,
            Dash,
            Exposed
        }

        public override int Bounty => VaccineBounty;

        protected override Vector2 ViewAnchor => state == VaccineState.Hover
            ? Body.Feet + new Vector2(0f, -HoverBobHeight - Mathf.Round(Mathf.Sin(Clock.Time * 3.5f)))
            : Body.Feet;

        protected override int DamageTaken(Hit hit)
        {
            if (state != VaccineState.Exposed || hit.Damage <= 0 || hit.Damage >= PlayCheats.OneHitDamage)
            {
                return hit.Damage;
            }

            return Mathf.Max(hit.Damage + 1, Mathf.RoundToInt(hit.Damage * ExposedDamageScale));
        }

        protected override bool TryBlock(Hit hit)
        {
            if (state == VaccineState.Exposed || hit.IsCounter || hit.Damage >= ShieldBreakDamage)
            {
                return false;
            }

            Vector2 toOrigin = hit.Origin - Body.Center;
            if (Vector2.Dot(toOrigin, new Vector2(Facing, 0f)) <= 0f)
            {
                return false;
            }

            if (blockTextCooldown <= 0f)
            {
                blockTextCooldown = BlockTextCooldown;
                Field.Numbers.Show(new Vector2(Body.Center.x, Body.Top), BlockText, ShieldColor);
            }

            Vector2 shieldPoint = Body.Center + new Vector2(Facing * ShieldOffsetX, 0f);
            Field.Sparks.Burst(shieldPoint, new Vector2(Facing, 0f), 5, 130f, Color.white, ShieldColor, 60f, 0.16f, 2);
            Field.Play(UiSound.Deny);
            return true;
        }

        protected override void Think(float deltaTime)
        {
            dashCooldown = Mathf.Max(0f, dashCooldown - deltaTime);
            blockTextCooldown = Mathf.Max(0f, blockTextCooldown - deltaTime);
            switch (state)
            {
                case VaccineState.Hover:
                    ThinkHover();
                    break;
                case VaccineState.Telegraph:
                    ThinkTelegraph();
                    break;
                case VaccineState.Dash:
                    ThinkDash();
                    break;
                case VaccineState.Exposed:
                    ThinkExposed(deltaTime);
                    break;
            }
        }

        protected override Sprite Frame()
        {
            PlaySprites sprites = Field.Sprites;
            switch (state)
            {
                case VaccineState.Telegraph:
                    return sprites.VaccineDash[0];
                case VaccineState.Dash:
                    return Clock.Loop(sprites.VaccineDash, DashFps);
                case VaccineState.Exposed:
                    return Clock.Loop(sprites.VaccineWalk, ExposedWalkFps);
                default:
                    return Clock.Loop(sprites.VaccineWalk, WalkFps);
            }
        }

        protected override void OnHurt(Hit hit)
        {
            if (state == VaccineState.Dash)
            {
                return;
            }

            Knock2D(hit, state == VaccineState.Exposed ? ExposedKnockback : NormalKnockback);
        }

        protected override void OnDefeated()
        {
            telegraphGlow.SetVisible(false);
        }

        protected override void OnDispose()
        {
            telegraphGlow.Destroy();
        }

        private void ThinkHover()
        {
            Tint = Color.white;
            MoveTowardPlayer(HoverSpeed);
            if (dashCooldown <= 0f && ToPlayer.sqrMagnitude <= DashTriggerRange * DashTriggerRange)
            {
                BeginTelegraph();
            }
        }

        private void BeginTelegraph()
        {
            state = VaccineState.Telegraph;
            Enter();
            Stop();
            FacePlayer();
            telegraphGlow.Place(Body.Center);
            telegraphGlow.SetColor(TelegraphGlowBright);
            telegraphGlow.SetVisible(true);
            Field.Numbers.Show(new Vector2(Body.Center.x, Body.Top), TelegraphText, TelegraphTextColor);
            Field.Rings.Burst(Body.Center, Color.white, 30f, 8f, TelegraphSeconds);
            Field.Play(UiSound.Warning);
        }

        private void ThinkTelegraph()
        {
            Stop();
            FacePlayer();
            bool bright = Mathf.FloorToInt(StateTime * TelegraphFlashRate) % 2 == 0;
            Tint = bright ? Color.white : TelegraphTint;
            telegraphGlow.Place(Body.Center);
            telegraphGlow.SetColor(bright ? TelegraphGlowBright : TelegraphGlowDim);
            if (StateTime >= TelegraphSeconds)
            {
                BeginDash();
            }
        }

        private void BeginDash()
        {
            Vector2 to = ToPlayer;
            dashDir = to.sqrMagnitude > 0.01f ? to.normalized : new Vector2(Facing, 0f);
            if (Mathf.Abs(dashDir.x) > 0.05f)
            {
                Facing = dashDir.x > 0f ? 1 : -1;
            }

            dashLanded = false;
            Tint = Color.white;
            telegraphGlow.SetVisible(false);
            state = VaccineState.Dash;
            Enter();
            Field.Play(UiSound.Dash);
        }

        private void ThinkDash()
        {
            Body.Velocity = dashDir * DashSpeed;
            VirusPlayer player = Player;
            player.TryGraze(Body.Bounds);
            if (!dashLanded && !player.IsInvulnerable && Body.Bounds.Overlaps(player.Hurtbox))
            {
                dashLanded = true;
                player.TakeDamage(DashDamage, Body.Center);
            }

            if (StateTime >= DashSeconds || Body.HitWall)
            {
                if (Body.HitWall)
                {
                    Field.Effects.Play(Field.Sprites.FxDust, Body.Center, 16f);
                }

                Tint = ExposedTint;
                state = VaccineState.Exposed;
                Enter();
            }
        }

        private void ThinkExposed(float deltaTime)
        {
            Vector2 to = ToPlayer;
            FacePlayer();
            Vector2 desired = to.sqrMagnitude > 4f ? to.normalized * ExposedSpeed : Vector2.zero;
            Body.Velocity = Vector2.MoveTowards(Body.Velocity, desired, ExposedBrake * deltaTime);
            Tint = ExposedTint;
            if (StateTime >= ExposedSeconds)
            {
                dashCooldown = DashCooldown;
                Tint = Color.white;
                state = VaccineState.Hover;
                Enter();
            }
        }
    }
}
