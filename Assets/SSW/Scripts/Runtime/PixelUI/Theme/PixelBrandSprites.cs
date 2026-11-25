using System;
using System.Collections.Generic;
using UnityEngine;

namespace SSW.PixelUI
{
    [Serializable]
    public sealed class PixelBrandSprites
    {
        [SerializeField, PixelAsset("Brand/logo_large.png")] private Sprite logoLarge;
        [SerializeField, PixelAsset("Brand/logo_emblem.png")] private Sprite logoEmblem;
        [SerializeField, PixelAsset("Brand/logo_wordmark.png")] private Sprite logoWordmark;
        [SerializeField, PixelAsset("Brand/start_logo.png")] private Sprite startLogo;
        [SerializeField, PixelAsset("Brand/startmenu_banner_bg.png")] private Sprite startMenuBannerBackground;
        [SerializeField, PixelAsset("Brand/startmenu_banner_text.png")] private Sprite startMenuBannerText;
        [SerializeField, PixelAsset("Brand/splash_bg.png")] private Sprite splashBackground;
        [SerializeField, PixelAsset("Brand/splash_bar.png")] private Sprite splashBar;
        [SerializeField, PixelAsset("Brand/bios_badge.png")] private Sprite biosBadge;
        [SerializeField, PixelAsset("Brand/wallpaper_tile.png")] private Sprite wallpaperTile;
        [SerializeField, PixelAsset("Brand/crt_scanline.png")] private Sprite crtScanline;
        [SerializeField, PixelAsset("Brand/crt_vignette.png")] private Sprite crtVignette;
        [SerializeField, PixelAsset("Brand/noise_{0:00}.png", Count = 4)] private Sprite[] noise = new Sprite[0];
        [SerializeField, PixelAsset("Brand/shutdown_safe.png", Optional = true)] private Sprite shutdownSafe;

        public Sprite LogoLarge => logoLarge;
        public Sprite LogoEmblem => logoEmblem;
        public Sprite LogoWordmark => logoWordmark;
        public Sprite StartLogo => startLogo;
        public Sprite StartMenuBannerBackground => startMenuBannerBackground;
        public Sprite StartMenuBannerText => startMenuBannerText;
        public Sprite SplashBackground => splashBackground;
        public Sprite SplashBar => splashBar;
        public Sprite BiosBadge => biosBadge;
        public Sprite WallpaperTile => wallpaperTile;
        public Sprite CrtScanline => crtScanline;
        public Sprite CrtVignette => crtVignette;
        public IReadOnlyList<Sprite> Noise => noise;
        public Sprite ShutdownSafe => shutdownSafe;
    }
}
