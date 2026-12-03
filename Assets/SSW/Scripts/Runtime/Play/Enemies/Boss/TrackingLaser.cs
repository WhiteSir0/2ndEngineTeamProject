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
        private static readonly Color ReflectColor = new Color32(0x40, 0xF0, 0xFF, 0xFF);

        private readonly Playfield field;
        private readonly BeamView beam;
        private readonly BeamView core;
        private readonly BeamView reflectBeam;
        private Vector2 aim = Vector2.left;
        private float sparkTimer;

        public TrackingLaser(Playfield field, string name)
        {
            this.field = field;
            beam = new BeamView(field.ActorRoot, name);
            core = new BeamView(field.ActorRoot, name + "Core");
            reflectBeam = new BeamView(field.ActorRoot, name + "Reflect");
        }

        public void Telegraph(Vector2 from, float time)
        {
            aim = (field.Player.Body.Center - from).normalized;
            core.Hide();
            reflectBeam.Hide();
            beam.Show(from, from + aim * Length, 1f, Mathf.FloorToInt(time * 14f) % 2 == 0 ? AimColor : Color.clear);
        }

        public bool Fire(Vector2 from, float degreesPerSecond, float thickness, int damage, float deltaTime)
        {
            VirusPlayer player = field.Player;
            aim = BeamMath.Rotate(aim, player.Body.Center - from, degreesPerSecond * deltaTime);
            bool blocked = field.Infection.TryBlockBeam(from, aim, Length, deltaTime, out float length, out Vector2 hitPoint, out bool mirrored);
            Vector2 to = blocked ? hitPoint : from + aim * length;
            beam.Show(from, to, thickness, BeamColor);
            core.Show(from, to, CoreThickness, CoreColor);
            if (mirrored)
            {
                reflectBeam.Show(to, from, thickness + 1f, ReflectColor);
            }
            else
            {
                reflectBeam.Hide();
            }

            player.TryGrazeSegment(from, to, thickness * 0.5f);
            if (!player.IsInvulnerable && BeamMath.SegmentHitsRect(from, to, player.Hurtbox, thickness * 0.5f))
            {
                player.TakeDamage(damage, from);
            }

            sparkTimer -= deltaTime;
            if (sparkTimer <= 0f)
            {
                sparkTimer = SparkInterval;
                if (blocked)
                {
                    field.Effects.Play(field.Sprites.FxHit, to, 24f);
                    if (mirrored)
                    {
                        field.Effects.Play(field.Sprites.FxHit, from, 24f);
                    }
                }
            }

            return mirrored;
        }

        public void Hide()
        {
            beam.Hide();
            core.Hide();
            reflectBeam.Hide();
        }

        public void Destroy()
        {
            beam.Destroy();
            core.Destroy();
            reflectBeam.Destroy();
        }
    }
}
