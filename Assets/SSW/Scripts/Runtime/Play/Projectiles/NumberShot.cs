using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class NumberShot : IPlayActor, IParryable
    {
        private const float LifeSeconds = 4f;
        private const int Damage = 7;
        private const int Width = 20;
        private const int Height = 12;
        private const float HaloScale = 2.7f;
        private static readonly Color HaloColor = new Color32(0xFF, 0x6A, 0x38, 0xB3);

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly FxView halo;
        private readonly Vector2 velocity;
        private Vector2 center;
        private float age;

        public NumberShot(Playfield field, Vector2 center, Vector2 velocity, int number)
        {
            this.field = field;
            this.center = center;
            this.velocity = velocity;
            PixelTheme theme = field.Ui.Theme;
            root = PixelNode.Create("NumberShot", field.ActorRoot);
            PixelNode.Place(root, 0, 0, Width, Height);
            Image back = PixelNode.AddImage(root, null, theme.Palette.Navy);
            back.raycastTarget = false;
            PixelLabel.Create(root, new RectInt(0, 0, Width, Height), PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Highlight, PixelTextAlign.Center, PixelTextVertical.Middle), number.ToString(), false);
            halo = field.Fx.Create(PixelFxShape.Halo, "NumberShotHalo");
            halo.SetSize(Width * HaloScale, Height * HaloScale);
            halo.SetColor(HaloColor);
            Refresh();
        }

        public bool IsFinished { get; private set; }
        public Vector2 Center => center;
        public Vector2 Velocity => velocity;
        public bool CanParry => !IsFinished;
        public bool IsEncore => false;
        public Rect Bounds => new Rect(center.x - Width * 0.5f, center.y - Height * 0.5f, Width, Height);

        public void Consume()
        {
            Burst();
        }

        public void Tick(float deltaTime)
        {
            age += deltaTime;
            center += velocity * deltaTime;
            if (field.Infection.TryAbsorb(center, velocity))
            {
                IsFinished = true;
                return;
            }

            Rect box = Bounds;
            VirusPlayer player = field.Player;
            player.TryGraze(box);
            if (box.Overlaps(player.Hurtbox) && !player.IsInvulnerable)
            {
                player.TakeDamage(Damage, center);
                Burst();
                return;
            }

            if (age >= LifeSeconds || !field.World.Area.Contains(center))
            {
                Burst();
                return;
            }

            Refresh();
        }

        public void Dispose()
        {
            halo.Destroy();
            Object.Destroy(root.gameObject);
        }

        private void Burst()
        {
            field.Effects.Play(field.Sprites.FxHit, center, 24f);
            IsFinished = true;
        }

        private void Refresh()
        {
            PixelNode.Move(root, new Vector2Int(Mathf.RoundToInt(center.x - Width * 0.5f), Mathf.RoundToInt(center.y - Height * 0.5f)));
            halo.Place(center);
        }
    }
}
