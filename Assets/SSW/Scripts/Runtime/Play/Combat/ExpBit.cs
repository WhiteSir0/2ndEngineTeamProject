using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class ExpBit : IPlayActor
    {
        private const float PopSeconds = 0.24f;
        private const float MagnetSpeed = 340f;
        private const float CollectDistance = 12f;
        private const float LifeSeconds = 8f;
        private const int Size = 5;
        private const float HaloDiameter = 18f;
        private const float HaloAlpha = 0.55f;
        private static readonly Color ZeroColor = new Color32(0x48, 0xF0, 0xA0, 0xFF);
        private static readonly Color OneColor = new Color32(0x50, 0xD8, 0xFF, 0xFF);

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly Image fill;
        private readonly FxView halo;
        private readonly Color bitColor;
        private readonly int value;
        private Vector2 position;
        private Vector2 velocity;
        private float age;
        private bool collected;

        public ExpBit(Playfield field, Vector2 origin, Vector2 burstVelocity, int value, bool isOne)
        {
            this.field = field;
            this.value = value;
            bitColor = isOne ? OneColor : ZeroColor;
            position = origin;
            velocity = burstVelocity;
            root = PixelNode.Create("ExpBit", field.ActorRoot);
            PixelNode.Place(root, 0, 0, Size, Size);
            PixelNode.CreateImage("Border", root, new RectInt(0, 0, Size, Size), null, Color.black);
            fill = PixelNode.CreateImage("Core", root, new RectInt(1, 1, Size - 2, Size - 2), null, bitColor);
            halo = field.Fx.Create(PixelFxShape.Halo, "ExpGlow");
            halo.SetSize(HaloDiameter);
            halo.SetColor(new Color(bitColor.r, bitColor.g, bitColor.b, HaloAlpha));
            Place();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            age += deltaTime;
            VirusPlayer player = field.Player;
            if (age < PopSeconds)
            {
                position += velocity * deltaTime;
                velocity *= Mathf.Max(0f, 1f - 5f * deltaTime);
            }
            else
            {
                Vector2 toPlayer = player.Body.Center - position;
                float distance = toPlayer.magnitude;
                if (distance <= CollectDistance || age >= LifeSeconds)
                {
                    Collect();
                    return;
                }

                float speed = MagnetSpeed + (age - PopSeconds) * 280f;
                position += toPlayer / distance * (speed * deltaTime);
            }

            Rect area = field.World.Area;
            position.x = Mathf.Clamp(position.x, area.xMin + 2f, area.xMax - 2f);
            position.y = Mathf.Clamp(position.y, area.yMin + 2f, area.yMax - 2f);
            fill.color = Mathf.FloorToInt(age * 16f) % 2 == 0 ? bitColor : Color.white;
            Place();
        }

        public void CollectNow()
        {
            if (!collected)
            {
                collected = true;
                IsFinished = true;
                field.GrantExp(value);
            }
        }

        public void Dispose()
        {
            Object.Destroy(root.gameObject);
            halo.Destroy();
        }

        private void Collect()
        {
            if (collected)
            {
                return;
            }

            collected = true;
            IsFinished = true;
            field.GrantExp(value);
            field.Play(UiSound.Hover);
        }

        private void Place()
        {
            PixelNode.Move(root, new Vector2Int(Mathf.RoundToInt(position.x - Size * 0.5f), Mathf.RoundToInt(position.y - Size * 0.5f)));
            halo.Place(position);
        }
    }
}
