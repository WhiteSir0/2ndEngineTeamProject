using System;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.UserSelect
{
    internal sealed class UserSelectBackdrop : IDisposable
    {
        private const int GradientSteps = 16;
        private const int LogoLeft = 12;
        private const int LogoGap = 5;
        private const int BrandWidth = 96;
        private static readonly Color32 FieldBase = new Color32(0x00, 0x3C, 0x3C, 0xFF);
        private static readonly Color32 FieldDither = new Color32(0x00, 0x56, 0x56, 0xFF);
        private static readonly Color32 BandShadow = new Color32(0x00, 0x00, 0x40, 0xFF);

        private readonly RectTransform root;
        private readonly RectTransform[] bandSteps = new RectTransform[GradientSteps];

        public UserSelectBackdrop(PixelUi ui, UserSelectSprites sprites)
        {
            root = PixelNode.Create("UserSelectBackdrop", ui.Layer(PixelLayer.Background));
            PixelNode.Stretch(root, 0, 0, 0, 0);
            PixelNode.CreateStretchedImage("Field", root, null, FieldBase);
            RectTransform dither = PixelNode.Create("Dither", root);
            PixelNode.Stretch(dither, 0, 0, 0, 0);
            PixelNode.AddTiledImage(dither, sprites.Checker, FieldDither);

            RectTransform band = PixelNode.Create("Band", root);
            PixelNode.StretchTop(band, 0, 0, 0, UserSelectLayout.BandHeight);
            PixelPalette palette = ui.Theme.Palette;
            for (int i = 0; i < GradientSteps; i++)
            {
                Color color = Color.Lerp(palette.Navy, palette.TitleBlue, i / (float)(GradientSteps - 1));
                bandSteps[i] = PixelNode.CreateImage("Step" + i, band, new RectInt(0, 0, 0, UserSelectLayout.BandHeight), null, color).rectTransform;
            }

            RectTransform shade = PixelNode.Create("BandShadow", band);
            PixelNode.StretchBottom(shade, 0, 0, 0, 1);
            PixelNode.AddImage(shade, null, BandShadow);
            BuildBrand(ui, band);

            RectTransform separator = PixelNode.Create("Separator", root);
            PixelNode.StretchTop(separator, 0, UserSelectLayout.BandHeight, 0, UserSelectLayout.SeparatorHeight);
            Image etched = PixelNode.AddImage(separator, ui.Theme.Ui.SeparatorH, Color.white);
            etched.type = Image.Type.Simple;
        }

        public void Layout(Vector2Int screen)
        {
            for (int i = 0; i < GradientSteps; i++)
            {
                int left = screen.x * i / GradientSteps;
                int right = screen.x * (i + 1) / GradientSteps;
                PixelNode.Place(bandSteps[i], left, 0, right - left, UserSelectLayout.BandHeight);
            }
        }

        public void Dispose()
        {
            if (root != null)
            {
                Object.Destroy(root.gameObject);
            }
        }

        private static void BuildBrand(PixelUi ui, RectTransform band)
        {
            Sprite logo = ui.Theme.Brand.StartLogo;
            Vector2Int logoSize = PixelNode.NativeSize(logo);
            int logoTop = (UserSelectLayout.BandHeight - logoSize.y) / 2;
            PixelNode.CreateImage("Logo", band, new RectInt(LogoLeft, logoTop, logoSize.x, logoSize.y), logo, Color.white);
            PixelLabelStyle style = ui.Kit.Text(ui.Theme.Palette.Highlight, PixelFontStyle.Bold, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelLabel.Create(band, new RectInt(LogoLeft + logoSize.x + LogoGap, 0, BrandWidth, UserSelectLayout.BandHeight), style, UserSelectTexts.Brand, false);
        }
    }
}
