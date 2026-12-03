using System;
using SSW.PixelUI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.Shell
{
    internal sealed class ShellSprites : IDisposable
    {
        private readonly Texture2D checkerTexture;

        public ShellSprites()
        {
            checkerTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                name = "ShellChecker",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat
            };
            Color32 on = new Color32(255, 255, 255, 255);
            Color32 off = new Color32(255, 255, 255, 0);
            checkerTexture.SetPixels32(new[] { on, off, off, on });
            checkerTexture.Apply(false, true);
            Checker = Sprite.Create(checkerTexture, new Rect(0f, 0f, 2f, 2f), Vector2.zero, PixelScreen.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            Checker.name = "ShellChecker";
        }

        public Sprite Checker { get; }

        public void Dispose()
        {
            Object.Destroy(Checker);
            Object.Destroy(checkerTexture);
        }
    }
}
