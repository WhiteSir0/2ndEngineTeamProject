using System;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Play
{
    internal sealed class ApprovalStamp
    {
        private const int Size = 44;
        private const float TrackSeconds = 0.72f;
        private const float LockSeconds = 0.34f;
        private const float DropSeconds = 0.12f;
        private const float HoldSeconds = 0.34f;
        private const float DropHeight = 140f;
        private const int Damage = 14;
        private const float MinimizeSeconds = 3.5f;
        private const int Splinters = 18;
        private const float SplinterSpeed = 88f;
        private const int SplinterDamage = 6;
        private const string BouncedText = "결재 반려!";
        private static readonly Color BouncedColor = new Color32(0x60, 0xF8, 0xFF, 0xFF);

        private readonly Playfield field;
        private readonly WindowBlackout blackout;
        private readonly Action onBounced;
        private readonly RectTransform marker;
        private readonly RectTransform stamp;
        private Vector2 target;
        private float time;
        private StampPhase phase = StampPhase.Idle;

        public ApprovalStamp(Playfield field, WindowBlackout blackout, Action onBounced = null)
        {
            this.field = field;
            this.blackout = blackout;
            this.onBounced = onBounced;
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
            target = field.Player.Body.Center;
            marker.gameObject.SetActive(true);
            field.Play(UiSound.Warning);
        }

        public bool Tick(float deltaTime)
        {
            time += deltaTime;
            switch (phase)
            {
                case StampPhase.Track:
                    target = field.Player.Body.Center;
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

        private Rect Area => new Rect(target.x - Size * 0.5f, target.y - Size * 0.5f, Size, Size);

        private void Slam()
        {
            field.Play(UiSound.Shockwave);
            field.Shake(3.2f, 0.22f);
            field.Effects.Play(field.Sprites.FxDust, target + new Vector2(-Size * 0.35f, 0f), 14f, -1);
            field.Effects.Play(field.Sprites.FxDust, target + new Vector2(Size * 0.35f, 0f), 14f);

            WindowPlatform shield = WindowUnder(target);
            if (shield != null && (shield.IsActiveShield || field.Infection.IsInfected(shield)))
            {
                shield.Window.Shake();
                field.HitStop(0.08f);
                field.Play(UiSound.Install);
                field.Combo.Add(4);
                field.Numbers.Show(target + new Vector2(0f, -12f), BouncedText, BouncedColor);
                onBounced?.Invoke();
                return;
            }

            VirusPlayer player = field.Player;
            player.TryGraze(Area);
            if (!player.IsInvulnerable && Area.Overlaps(player.Hurtbox))
            {
                player.TakeDamage(Damage, Area.center);
            }

            if (shield != null)
            {
                blackout.Minimize(shield, MinimizeSeconds);
            }

            Vector2 center = Area.center;
            DanmakuField danmaku = field.Danmaku;
            DanmakuShot arrows = DanmakuShot.Of(DanmakuStyle.Arrow, DanmakuTint.Red, center, 0f, SplinterSpeed).Hurting(SplinterDamage);
            DanmakuShot bigs = DanmakuShot.Of(DanmakuStyle.Big, DanmakuTint.Yellow, center, 13f, 54f).Accelerating(-14f, 38f).Hurting(7);
            danmaku.Ring(in arrows, danmaku.Scaled(Splinters));
            danmaku.Ring(in bigs, danmaku.Scaled(12));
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
