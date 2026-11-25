using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class WindowSpring : IPlayActor, IHoldable, IWindowPart
    {
        public const int Width = 22;
        private const int RestHeight = 6;
        private const int PressedHeight = 3;
        private const float LaunchSpeed = 440f;
        private const float RecoverSeconds = 0.25f;
        private static readonly Color PadColor = new Color32(0xE0, 0x28, 0x28, 0xFF);
        private static readonly Color CoilColor = new Color32(0x80, 0x80, 0x80, 0xFF);

        private readonly Playfield field;
        private readonly RectTransform pad;
        private readonly RectTransform coil;
        private readonly int ledge;
        private readonly int left;
        private float pressed;

        public WindowSpring(Playfield field, WindowPlatform platform, int ledge, int left)
        {
            this.field = field;
            this.ledge = ledge;
            this.left = left;
            Platform = platform;
            Transform client = platform.Window.Client;
            coil = PixelNode.Create("SpringCoil", client);
            Image coilImage = PixelNode.AddImage(coil, null, CoilColor);
            coilImage.raycastTarget = false;
            pad = PixelNode.Create("SpringPad", client);
            Image padImage = PixelNode.AddImage(pad, null, PadColor);
            padImage.raycastTarget = false;
            Refresh();
        }

        public WindowPlatform Platform { get; }
        public bool IsFinished => false;
        public object Carrier => Platform;

        public void Tick(float deltaTime)
        {
            pressed -= deltaTime;
            PlatformBody body = field.Player.Body;
            if (body.Grounded && body.Carrier == Platform && pressed <= 0f)
            {
                Vector2Int origin = Platform.ClientOrigin;
                float padLeft = origin.x + left;
                float surface = origin.y + Platform.Ledges[ledge].y;
                if (Mathf.Abs(body.Feet.y - surface) <= 1.5f && body.Feet.x >= padLeft && body.Feet.x <= padLeft + Width)
                {
                    body.Detach();
                    body.Velocity = new Vector2(body.Velocity.x, -LaunchSpeed);
                    pressed = RecoverSeconds;
                    field.Play(UiSound.Jump);
                    field.Effects.Play(field.Sprites.FxDust, body.Feet + new Vector2(0f, -4f), 16f);
                }
            }

            Refresh();
        }

        public void Hold()
        {
        }

        public void Dispose()
        {
        }

        private void Refresh()
        {
            int height = pressed > 0f ? PressedHeight : RestHeight;
            int top = Platform.Ledges[ledge].y - height;
            PixelNode.Place(pad, left, top, Width, 2);
            PixelNode.Place(coil, left + 4, top + 2, Width - 8, height - 2);
        }
    }
}
