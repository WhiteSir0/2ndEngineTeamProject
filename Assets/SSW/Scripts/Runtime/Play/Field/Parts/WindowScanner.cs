using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class WindowScanner : IPlayActor, IHoldable, IWindowPart
    {
        private const int BeamWidth = 4;
        private const float SweepSpeed = 46f;
        private const float RestSeconds = 1.6f;
        private const float WarnSeconds = 0.6f;
        private const int Damage = 9;
        private static readonly Color BeamColor = new Color(1f, 0.25f, 0.25f, 0.9f);
        private static readonly Color WarnColor = new Color(1f, 0.25f, 0.25f, 0.35f);

        private readonly Playfield field;
        private readonly RectTransform beam;
        private readonly Image image;
        private readonly int clientWidth;
        private readonly int clientHeight;
        private float x;
        private float rest = RestSeconds;
        private int direction = 1;

        public WindowScanner(Playfield field, WindowPlatform platform)
        {
            this.field = field;
            Platform = platform;
            Vector2Int size = platform.ClientRect.size;
            clientWidth = size.x;
            clientHeight = size.y;
            beam = PixelNode.Create("ScanBeam", platform.Window.Client);
            image = PixelNode.AddImage(beam, null, WarnColor);
            image.raycastTarget = false;
            Refresh();
        }

        public WindowPlatform Platform { get; }
        public bool IsFinished => false;
        public object Carrier => Platform;
        private bool IsSweeping => rest <= 0f;

        public void Tick(float deltaTime)
        {
            if (!IsSweeping)
            {
                rest -= deltaTime;
                if (IsSweeping)
                {
                    field.Play(UiSound.Alarm);
                }
            }
            else
            {
                x += direction * SweepSpeed * deltaTime;
                if (x <= 0f || x >= clientWidth - BeamWidth)
                {
                    x = Mathf.Clamp(x, 0f, clientWidth - BeamWidth);
                    direction = -direction;
                    rest = RestSeconds;
                }

                HurtPlayer();
            }

            Refresh();
        }

        public void Hold()
        {
        }

        public void Dispose()
        {
        }

        private void HurtPlayer()
        {
            VirusPlayer player = field.Player;
            Vector2Int origin = Platform.ClientOrigin;
            Rect area = new Rect(origin.x + x, origin.y, BeamWidth, clientHeight);
            if (!player.IsInvulnerable && area.Overlaps(player.Hurtbox))
            {
                player.TakeDamage(Damage, area.center);
            }
        }

        private void Refresh()
        {
            bool warning = !IsSweeping && rest <= WarnSeconds;
            image.enabled = IsSweeping || (warning && Mathf.FloorToInt(rest * 14f) % 2 == 0);
            image.color = IsSweeping ? BeamColor : WarnColor;
            PixelNode.Place(beam, Mathf.RoundToInt(x), 0, BeamWidth, clientHeight);
        }
    }
}
