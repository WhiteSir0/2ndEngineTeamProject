using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    public sealed class SpeechWord : IPlayActor, ISurfaceSource
    {
        private const int Height = 14;
        private const int Padding = 6;
        private const int MinWidth = 40;
        private const int TailLeft = 8;
        private const int TailWidth = 7;
        private const int TailHeight = 6;
        private const int ShadowCorner = 4;
        private const float HaloScale = 2.6f;
        private static readonly Color HaloColor = new Color32(0xFF, 0xC8, 0x60, 0xB3);

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly FxView halo;
        private readonly int width;
        private readonly float speed;
        private readonly float ceiling;
        private float left;
        private float top;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);

        public SpeechWord(Playfield field, string text, float centerX, float speed, float ceiling)
        {
            this.field = field;
            this.speed = speed;
            this.ceiling = ceiling;
            PixelTheme theme = field.Ui.Theme;
            PixelLabelStyle style = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle);
            width = Mathf.Max(MinWidth, PixelText.MeasureWidth(style.Font, style.PixelSize, text) + Padding * 2);
            Rect area = field.World.Area;
            left = Mathf.Clamp(centerX - width * 0.5f, area.xMin, area.xMax - width);
            top = field.World.FloorY - Height;
            root = PixelNode.Create("SpeechWord", field.ActorRoot);
            PixelNode.Place(root, 0, 0, width, Height);

            RectTransform shadowBottom = PixelNode.Create("ShadowBottom", root);
            PixelNode.Place(shadowBottom, ShadowCorner, Height, width - ShadowCorner - 3, 1);
            PixelNode.AddTiledImage(shadowBottom, theme.Ui.Dither50, Color.white);
            RectTransform shadowRight = PixelNode.Create("ShadowRight", root);
            PixelNode.Place(shadowRight, width, ShadowCorner, 1, Height - ShadowCorner - 3);
            PixelNode.AddTiledImage(shadowRight, theme.Ui.Dither50, Color.white);

            Image frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, width, Height), theme.Ui.BalloonFrame, Color.white);
            frame.type = Image.Type.Sliced;

            Image tail = PixelNode.CreateImage("Tail", root, new RectInt(TailLeft, Height - 1, TailWidth, TailHeight), field.Sprites.PrincipalWordTail, Color.white);
            tail.type = Image.Type.Simple;

            PixelLabel.Create(root, new RectInt(0, 0, width, Height), style, text, false);
            halo = field.Fx.Create(PixelFxShape.Halo, "SpeechWordHalo");
            halo.SetSize(width * HaloScale, Height * HaloScale);
            halo.SetColor(HaloColor);
            field.AddSurfaceSource(this);
            Refresh();
        }

        public bool IsFinished { get; private set; }

        public void Tick(float deltaTime)
        {
            float rise = speed * deltaTime;
            top -= rise;
            field.Carry(this, new Vector2(0f, -rise));
            if (top <= ceiling)
            {
                IsFinished = true;
                field.Effects.Play(field.Sprites.FxPoof, new Vector2(left + width * 0.5f, top + Height * 0.5f), 16f);
                return;
            }

            Refresh();
        }

        public void CollectSurfaces(List<Surface> into)
        {
            into.Add(new Surface(left, left + width, top, this));
        }

        public void Dispose()
        {
            field.RemoveSurfaceSource(this);
            halo.Destroy();
            Object.Destroy(root.gameObject);
        }

        private void Refresh()
        {
            halo.Place(new Vector2(left + width * 0.5f, top + Height * 0.5f));
            Vector2Int position = new Vector2Int(Mathf.RoundToInt(left), Mathf.RoundToInt(top));
            if (position == placed)
            {
                return;
            }

            placed = position;
            PixelNode.Move(root, position);
        }
    }
}
