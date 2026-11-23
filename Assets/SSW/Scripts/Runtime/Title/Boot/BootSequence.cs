using System;
using System.Collections;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.Title.Boot
{
    public sealed class BootSequence : IDisposable
    {
        private readonly PixelUi ui;
        private readonly SynthUiSoundPlayer sound;
        private RectTransform surface;
        private BootSkipInput skip;
        private CrtBeam beam;
        private BiosScreen bios;
        private SplashScreen splash;
        private LogonScreen logon;

        public BootSequence(PixelUi ui, SynthUiSoundPlayer sound, MonoBehaviour host)
        {
            this.ui = ui;
            this.sound = sound;
        }

        public IEnumerator Run(bool quickBoot, Action<string> loggedOn)
        {
            BootTiming timing = BootTiming.For(quickBoot);
            surface = PixelNode.Create("Boot", ui.Layer(PixelLayer.Overlay));
            PixelNode.Stretch(surface, 0, 0, 0, 0);
            PixelNode.CreateStretchedImage("Black", surface, null, Color.black);
            skip = new BootSkipInput(ui.Keys, surface);
            BootCursor.Hide(ui);
            ui.Transition.Clear();
            sound.Prewarm(UiSound.CrtOn);
            sound.Prewarm(UiSound.BiosBeep);
            sound.Prewarm(UiSound.DiskSeek);

            beam = new CrtBeam(ui, surface);
            yield return skip.Skippable(PowerOn(timing));
            beam.Dispose();
            beam = null;

            bios = new BiosScreen(ui, sound, surface, timing, skip);
            yield return skip.Skippable(bios.Play());
            bios.Dispose();
            bios = null;
            yield return timing.Wait(0.25f);

            splash = new SplashScreen(ui, sound, surface, timing);
            yield return skip.Skippable(splash.Play());
            yield return ui.Transition.FadeOutRoutine(timing.Of(0.45f), Color.black);
            splash.Dispose();
            splash = null;
            ReleaseSurface();

            BootCursor.Show(ui);
            logon = new LogonScreen(ui, sound, timing);
            yield return logon.Play();
            string userName = logon.ResolveUserName();
            yield return logon.LogOn();
            logon.Dispose();
            logon = null;
            loggedOn(userName);
        }

        public void Dispose()
        {
            beam?.Dispose();
            bios?.Dispose();
            splash?.Dispose();
            logon?.Dispose();
            beam = null;
            bios = null;
            splash = null;
            logon = null;
            ReleaseSurface();
            BootCursor.Show(ui);
        }

        private IEnumerator PowerOn(BootTiming timing)
        {
            yield return timing.Wait(0.3f);
            yield return beam.PowerOn(sound, timing);
        }

        private void ReleaseSurface()
        {
            skip?.Dispose();
            skip = null;
            if (surface != null)
            {
                Object.Destroy(surface.gameObject);
            }

            surface = null;
        }
    }

    internal static class BootCursor
    {
        public static void Hide(PixelUi ui)
        {
            ui.Layer(PixelLayer.Cursor).localScale = Vector3.zero;
        }

        public static void Show(PixelUi ui)
        {
            RectTransform layer = ui.Layer(PixelLayer.Cursor);
            if (layer != null)
            {
                layer.localScale = Vector3.one;
            }
        }
    }
}
