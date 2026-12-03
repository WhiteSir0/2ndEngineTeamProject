using System;
using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.UserSelect
{
    internal sealed class UserSelectSprites : IDisposable
    {
        public const int OutlineFrameCount = 4;
        private const int OutlineTile = 4;
        private const int OutlineStripe = 2;

        private readonly Texture2D checkerTexture;
        private readonly Texture2D outlineTexture;
        private readonly Sprite[] outlineFrames = new Sprite[OutlineFrameCount];

        public UserSelectSprites(Color32 outlineLight, Color32 outlineDark)
        {
            Color32 on = new Color32(255, 255, 255, 255);
            Color32 off = new Color32(255, 255, 255, 0);
            checkerTexture = CreateTexture("UserSelectChecker", 2, 2, new[] { on, off, off, on });
            Checker = CreateSprite(checkerTexture, new Rect(0f, 0f, 2f, 2f), "UserSelectChecker");

            outlineTexture = CreateTexture("UserSelectOutline", OutlineTile * OutlineFrameCount, OutlineTile, OutlinePixels(outlineLight, outlineDark));
            for (int frame = 0; frame < OutlineFrameCount; frame++)
            {
                Rect area = new Rect(frame * OutlineTile, 0f, OutlineTile, OutlineTile);
                outlineFrames[frame] = CreateSprite(outlineTexture, area, "UserSelectOutline" + frame);
            }
        }

        public Sprite Checker { get; }
        public IReadOnlyList<Sprite> OutlineFrames => outlineFrames;

        public void Dispose()
        {
            foreach (Sprite frame in outlineFrames)
            {
                Object.Destroy(frame);
            }

            Object.Destroy(Checker);
            Object.Destroy(outlineTexture);
            Object.Destroy(checkerTexture);
        }

        private static Color32[] OutlinePixels(Color32 light, Color32 dark)
        {
            int width = OutlineTile * OutlineFrameCount;
            Color32[] pixels = new Color32[width * OutlineTile];
            for (int frame = 0; frame < OutlineFrameCount; frame++)
            {
                for (int y = 0; y < OutlineTile; y++)
                {
                    for (int x = 0; x < OutlineTile; x++)
                    {
                        bool lit = (x + y + frame) % OutlineTile < OutlineStripe;
                        pixels[y * width + frame * OutlineTile + x] = lit ? light : dark;
                    }
                }
            }

            return pixels;
        }

        private static Texture2D CreateTexture(string name, int width, int height, Color32[] pixels)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static Sprite CreateSprite(Texture2D texture, Rect area, string name)
        {
            Sprite sprite = Sprite.Create(texture, area, Vector2.zero, PixelScreen.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = name;
            return sprite;
        }
    }
}
