using UnityEngine;

namespace SSW.Play
{
    internal sealed class EnemyBeam
    {
        private const float Length = 1200f;
        private const float GuideThickness = 1f;
        private const float CoreThickness = 2f;
        private const float SparkInterval = 0.08f;
        private const float SparkFramesPerSecond = 24f;
        private const float ReflectTickSeconds = 0.16f;
        private const float ReflectDamageScale = 1.1f;
        private static readonly Color CoreColor = new Color(1f, 0.92f, 0.8f, 1f);
        private static readonly Color ReflectColor = new Color32(0x40, 0xF0, 0xFF, 0xFF);

        private readonly Playfield field;
        private readonly BeamView beam;
        private readonly BeamView core;
        private readonly BeamView reflect;
        private float sparkTimer;
        private float reflectTimer;
        private bool mirrored;

        public EnemyBeam(Playfield field, string name)
        {
            this.field = field;
            beam = new BeamView(field.Fx, name);
            core = new BeamView(field.Fx, name + "Core");
            reflect = new BeamView(field.Fx, name + "Reflect");
        }

        public void Guide(Vector2 from, Vector2 direction, Color color)
        {
            core.Hide();
            reflect.Hide();
            beam.Show(from, from + direction * Length, GuideThickness, color);
        }

        public bool Fire(Vector2 from, Vector2 direction, float thickness, Color color, float deltaTime)
        {
            bool blocked = field.Infection.TryBlockBeam(from, direction, Length, deltaTime, out float length, out _, out mirrored);
            Vector2 to = from + direction * length;
            beam.Show(from, to, thickness, color);
            core.Show(from, to, CoreThickness, CoreColor);
            ShowReflection(from, to, thickness);
            SparkAtBlock(blocked, from, to, deltaTime);
            return TouchesPlayer(from, to, thickness * 0.5f);
        }

        public void ReflectInto(IHittable owner, Vector2 origin, float deltaTime)
        {
            reflectTimer -= deltaTime;
            if (!mirrored || reflectTimer > 0f)
            {
                return;
            }

            reflectTimer = ReflectTickSeconds;
            owner.TakeHit(new Hit(field.Player.Stats.Scaled(ReflectDamageScale), origin, Vector2.zero, 0f, true));
        }

        public void Hide()
        {
            mirrored = false;
            beam.Hide();
            core.Hide();
            reflect.Hide();
        }

        public void Destroy()
        {
            beam.Destroy();
            core.Destroy();
            reflect.Destroy();
        }

        private void ShowReflection(Vector2 from, Vector2 to, float thickness)
        {
            if (mirrored)
            {
                reflect.Show(to, from, thickness + 1f, ReflectColor);
            }
            else
            {
                reflect.Hide();
            }
        }

        private void SparkAtBlock(bool blocked, Vector2 from, Vector2 to, float deltaTime)
        {
            sparkTimer -= deltaTime;
            if (!blocked || sparkTimer > 0f)
            {
                return;
            }

            sparkTimer = SparkInterval;
            field.Effects.Play(field.Sprites.FxHit, to, SparkFramesPerSecond);
            if (mirrored)
            {
                field.Effects.Play(field.Sprites.FxHit, from, SparkFramesPerSecond);
            }
        }

        private bool TouchesPlayer(Vector2 from, Vector2 to, float halfThickness)
        {
            VirusPlayer player = field.Player;
            player.TryGrazeSegment(from, to, halfThickness);
            return !player.IsInvulnerable && BeamMath.SegmentHitsRect(from, to, player.Hurtbox, halfThickness);
        }
    }
}
