using UnityEngine;

namespace SSW.Play
{
    internal sealed class TrackingLaser
    {
        private const float Length = 820f;
        private const float CoreThickness = 2f;
        private const float SparkInterval = 0.08f;
        private static readonly Color AimColor = new Color(1f, 0.25f, 0.25f, 0.6f);
        private static readonly Color BeamColor = new Color(1f, 0.2f, 0.2f, 1f);
        private static readonly Color CoreColor = new Color(1f, 0.92f, 0.8f, 1f);

        private readonly Playfield field;
        private readonly BeamView beam;
        private readonly BeamView core;
        private Vector2 aim = Vector2.left;
        private float sparkTimer;

        public TrackingLaser(Playfield field, string name)
        {
            this.field = field;
            beam = new BeamView(field.ActorRoot, name);
            core = new BeamView(field.ActorRoot, name + "Core");
        }

        public void Telegraph(Vector2 from, float time)
        {
            aim = (field.Player.Body.Center - from).normalized;
            core.Hide();
            beam.Show(from, from + aim * Length, 1f, Mathf.FloorToInt(time * 14f) % 2 == 0 ? AimColor : Color.clear);
        }

        public void Fire(Vector2 from, float degreesPerSecond, float thickness, int damage, float deltaTime)
        {
            VirusPlayer player = field.Player;
            aim = BeamMath.Rotate(aim, player.Body.Center - from, degreesPerSecond * deltaTime);
            float length = field.Infection.ClipBeam(from, aim, Length, deltaTime);
            Vector2 to = from + aim * length;
            beam.Show(from, to, thickness, BeamColor);
            core.Show(from, to, CoreThickness, CoreColor);
            if (!player.IsInvulnerable && BeamMath.SegmentHitsRect(from, to, player.Hurtbox, thickness * 0.5f))
            {
                player.TakeDamage(damage, from);
            }

            sparkTimer -= deltaTime;
            if (sparkTimer > 0f)
            {
                return;
            }

            sparkTimer = SparkInterval;
            if (length < Length)
            {
                field.Effects.Play(field.Sprites.FxHit, to, 24f);
                return;
            }

            float floor = field.World.FloorY;
            if (aim.y > 0.05f && from.y < floor)
            {
                field.Effects.Play(field.Sprites.FxHit, from + aim * ((floor - from.y) / aim.y) + new Vector2(0f, -3f), 24f);
            }
        }

        public void Hide()
        {
            beam.Hide();
            core.Hide();
        }

        public void Destroy()
        {
            beam.Destroy();
            core.Destroy();
        }
    }
}
