using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class TwinLaserAttack : IBossAttack
    {
        private const float ChargeSeconds = 1f;
        private const float FireSeconds = 1.8f;
        private const float TrackDegreesPerSecond = 38f;
        private const float Length = 820f;
        private const float Thickness = 4f;
        private const float EyeInset = 14f;
        private const int Damage = 11;
        private static readonly Color AimColor = new Color(1f, 0.3f, 0.3f, 0.5f);
        private static readonly Color BeamColor = new Color(1f, 0.2f, 0.2f, 1f);

        private readonly Playfield field;
        private readonly BeamView[] beams = new BeamView[2];
        private readonly Vector2[] aims = new Vector2[2];
        private float time;

        public TwinLaserAttack(Playfield field)
        {
            this.field = field;
            beams[0] = new BeamView(field.ActorRoot, "TwinLaserLeft");
            beams[1] = new BeamView(field.ActorRoot, "TwinLaserRight");
        }

        public string Message => "서버 방화벽 가동.\n두 줄기 레이저가 쫓아옵니다!";

        public void Begin(Rect boss)
        {
            time = 0f;
            field.Play(UiSound.Alarm);
        }

        public bool Tick(float deltaTime, Rect boss)
        {
            time += deltaTime;
            VirusPlayer player = field.Player;
            bool firing = time >= ChargeSeconds;
            for (int i = 0; i < beams.Length; i++)
            {
                Vector2 eye = new Vector2(i == 0 ? boss.xMin + EyeInset : boss.xMax - EyeInset, boss.yMax);
                Vector2 toPlayer = player.Body.Center - eye;
                Vector2 lead = toPlayer + new Vector2(i == 0 ? -46f : 46f, 0f);
                aims[i] = firing ? BeamMath.Rotate(aims[i], toPlayer, TrackDegreesPerSecond * deltaTime) : lead.normalized;
                Vector2 end = eye + aims[i] * Length;
                if (!firing)
                {
                    beams[i].Show(eye, end, 1f, Mathf.FloorToInt(time * 14f) % 2 == 0 ? AimColor : Color.clear);
                    continue;
                }

                beams[i].Show(eye, end, Thickness, BeamColor);
                if (!player.IsInvulnerable && BeamMath.SegmentHitsRect(eye, end, player.Hurtbox, Thickness * 0.5f))
                {
                    player.TakeDamage(Damage, eye);
                }
            }

            if (firing && time - deltaTime < ChargeSeconds)
            {
                field.Play(UiSound.Shockwave);
            }

            if (time < ChargeSeconds + FireSeconds)
            {
                return false;
            }

            Cancel();
            return true;
        }

        public void Cancel()
        {
            foreach (BeamView beam in beams)
            {
                beam.Hide();
            }
        }

        public void Dispose()
        {
            foreach (BeamView beam in beams)
            {
                beam.Destroy();
            }
        }
    }
}
