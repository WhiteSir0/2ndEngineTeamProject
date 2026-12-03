using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class ApprovalStamp
    {
        private const int Size = 44;
        private const float TrackSeconds = 0.85f;
        private const float LockSeconds = 0.35f;
        private const float DropSeconds = 0.12f;
        private const float HoldSeconds = 0.4f;
        private const float DropHeight = 140f;
        private const int Damage = 14;
        private const float MinimizeSeconds = 4f;
        private const int Splinters = 6;
        private const float SplinterSpeed = 105f;
        private const int SplinterDamage = 7;

        private readonly Playfield field;
        private readonly WindowBlackout blackout;
        private readonly RectTransform marker;
        private readonly RectTransform stamp;
        private Vector2 target;
        private float time;
        private StampPhase phase = StampPhase.Idle;

        public ApprovalStamp(Playfield field, WindowBlackout blackout)
        {
            this.field = field;
            this.blackout = blackout;
            Image markerImage = PixelNode.CreateImage("StampMarker", field.ActorRoot, new RectInt(0, 0, Size, Size), field.Sprites.PrincipalStampTarget, Color.white);
            markerImage.type = Image.Type.Simple;
            marker = markerImage.rectTransform;
            Image stampImage = PixelNode.CreateImage("Stamp", field.ActorRoot, new RectInt(0, 0, Size, Size), field.Sprites.PrincipalStamp, Color.white);
            stampImage.type = Image.Type.Simple;
            stamp = stampImage.rectTransform;
            Cancel();
        }

        private enum StampPhase
        {
            Idle,
            Track,
            Lock,
            Drop,
            Hold
        }

        public void Begin()
        {
            time = 0f;
            phase = StampPhase.Track;
            target = field.Player.Body.Feet;
            marker.gameObject.SetActive(true);
            field.Play(UiSound.Warning);
        }

        public bool Tick(float deltaTime)
        {
            time += deltaTime;
            switch (phase)
            {
                case StampPhase.Track:
                    target = field.Player.Body.Feet;
                    if (time >= TrackSeconds)
                    {
                        Next(StampPhase.Lock);
                    }

                    break;
                case StampPhase.Lock:
                    marker.gameObject.SetActive(Mathf.FloorToInt(time * 16f) % 2 == 0);
                    if (time >= LockSeconds)
                    {
                        marker.gameObject.SetActive(false);
                        stamp.gameObject.SetActive(true);
                        Next(StampPhase.Drop);
                    }

                    break;
                case StampPhase.Drop:
                    if (time >= DropSeconds)
                    {
                        Slam();
                        Next(StampPhase.Hold);
                    }

                    break;
                case StampPhase.Hold:
                    if (time >= HoldSeconds)
                    {
                        Cancel();
                        return true;
                    }

                    break;
            }

            Refresh();
            return false;
        }

        public void Cancel()
        {
            phase = StampPhase.Idle;
            marker.gameObject.SetActive(false);
            stamp.gameObject.SetActive(false);
        }

        public void Destroy()
        {
            Object.Destroy(marker.gameObject);
            Object.Destroy(stamp.gameObject);
        }

        private void Next(StampPhase next)
        {
            phase = next;
            time = 0f;
        }

        private Rect Area => new Rect(target.x - Size * 0.5f, target.y - Size, Size, Size);

        private void Slam()
        {
            field.Play(UiSound.Shockwave);
            field.Shake(3f, 0.25f);
            field.Effects.Play(field.Sprites.FxDust, target + new Vector2(-Size * 0.4f, -4f), 14f, -1);
            field.Effects.Play(field.Sprites.FxDust, target + new Vector2(Size * 0.4f, -4f), 14f);
            VirusPlayer player = field.Player;
            if (!player.IsInvulnerable && Area.Overlaps(player.Hurtbox))
            {
                player.TakeDamage(Damage, Area.center);
            }

            WindowPlatform platform = WindowUnder(target + new Vector2(0f, -2f));
            if (platform != null)
            {
                blackout.Minimize(platform, MinimizeSeconds);
            }

            Vector2 center = Area.center;
            for (int i = 0; i < Splinters; i++)
            {
                float angle = (200f + 140f * i / (Splinters - 1)) * Mathf.Deg2Rad;
                field.Spawn(new Bullet(field, center, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * SplinterSpeed, null, SplinterDamage, field.Sprites.FxCode));
            }
        }

        private WindowPlatform WindowUnder(Vector2 point)
        {
            Vector2Int pixel = Vector2Int.FloorToInt(point);
            foreach (WindowPlatform platform in field.Platforms)
            {
                if (platform.IsSolid && platform.Window.IsMovable && platform.Window.Bounds.Contains(pixel))
                {
                    return platform;
                }
            }

            return null;
        }

        private void Refresh()
        {
            Rect area = Area;
            Vector2Int topLeft = new Vector2Int(Mathf.RoundToInt(area.xMin), Mathf.RoundToInt(area.yMin));
            PixelNode.Move(marker, topLeft);
            float drop = phase == StampPhase.Drop ? (1f - Mathf.Clamp01(time / DropSeconds)) * DropHeight : 0f;
            PixelNode.Move(stamp, topLeft - new Vector2Int(0, Mathf.RoundToInt(drop)));
        }
    }
}
