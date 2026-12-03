using System;
using System.Collections;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Title.Boot
{
    internal sealed class BiosScreen : IDisposable
    {
        private const int Margin = 8;
        private const int LineHeight = 13;
        private const int TextWidth = 400;
        private const int MemoryBlocks = 64;
        private const int MemoryBlockKilobytes = 1024;
        private const int TickEvery = 4;
        private const string Dots = " ...";

        private static readonly string[] DetectLabels =
        {
            "Detecting IDE Primary Master",
            "Detecting IDE Primary Slave",
            "Detecting IDE Secondary Master",
            "Detecting IDE Secondary Slave"
        };

        private static readonly string[] DetectValues = { "VIRUS HDD 98MB", "None", "VCD-ROM 24X", "None" };
        private static readonly float[] DetectDelays = { 0.13f, 0.08f, 0.11f, 0.07f };

        private readonly PixelUi ui;
        private readonly SynthUiSoundPlayer sound;
        private readonly BootTiming timing;
        private readonly BootSkipInput skip;
        private readonly RectTransform root;
        private readonly Image cursor;
        private readonly Color gray;
        private readonly Color white;
        private PixelLabel setupLine;
        private UiSoundLoopHandle disk;
        private int memoryBucket;
        private int valueColumn;

        public BiosScreen(PixelUi ui, SynthUiSoundPlayer sound, Transform parent, BootTiming timing, BootSkipInput skip)
        {
            this.ui = ui;
            this.sound = sound;
            this.timing = timing;
            this.skip = skip;
            gray = ui.Theme.Palette.Face;
            white = ui.Theme.Palette.Highlight;
            root = PixelNode.Create("Bios", parent);
            PixelNode.Stretch(root, 0, 0, 0, 0);
            cursor = PixelNode.CreateImage("Cursor", root, new RectInt(0, 0, 6, 9), null, gray);
            cursor.enabled = false;
        }

        public IEnumerator Play()
        {
            CanvasGroup warmth = root.gameObject.AddComponent<CanvasGroup>();
            ui.Tweens.Fade(warmth, 0.55f, 1f, new PixelTweenSettings(timing.Of(0.6f)).WithSteps(3));
            BuildFrame();
            skip.SetupKeyPressed = DenySetup;
            StartCursorBlink();

            int row = Margin + 42;
            yield return timing.Wait(0.4f);
            WriteField(row, "Main Processor", ": VX486DX4 98MHz");
            row += LineHeight;

            yield return timing.Wait(0.25f);
            yield return CountMemory(row);
            row += LineHeight;

            yield return timing.Wait(0.2f);
            WriteField(row, "Asset Tag", ": TEACHER-PC-03");
            row += LineHeight * 2;

            yield return timing.Wait(0.3f);
            disk = sound.PlayLoop(UiSound.DiskSeek);
            sound.Prewarm(UiSound.Startup);
            for (int i = 0; i < DetectLabels.Length; i++)
            {
                yield return Detect(row, i);
                row += LineHeight;
            }

            sound.StopLoop(disk);
            disk = default;
            row += LineHeight;

            yield return timing.Wait(0.25f);
            PixelLabel ready = Write(Margin, row, "VIRUS READY.", ui.Theme.Palette.TerminalGreen, PixelFontStyle.Bold);
            sound.Play(UiSound.BiosBeep);
            PlaceCursorAfter(ready);
            yield return timing.Wait(0.3f);
            PixelLabel loading = Write(Margin + ready.TextWidth + 6, row + 2, "Loading UIOS 98 from C:\\ ...", gray, PixelFontStyle.Small);
            PlaceCursorAfter(loading);
            yield return timing.Wait(0.6f);
        }

        public void Dispose()
        {
            skip.SetupKeyPressed = null;
            sound.StopLoop(disk);
            disk = default;
            if (root != null)
            {
                ui.Tweens.CancelAll(root);
                ui.Tweens.CancelAll(cursor);
                Object.Destroy(root.gameObject);
            }
        }

        private void BuildFrame()
        {
            PixelLabel header = Write(Margin, Margin, "UIOS BIOS v4.98, Virus Edition", white, PixelFontStyle.Bold);
            PixelLabel copyright = Write(Margin, Margin + 18, "Copyright (C) 1998, Virus Labs, Inc.", gray, PixelFontStyle.Small);
            Image badge = PixelNode.CreateImage("Badge", root, new RectInt(0, 0, 96, 40), ui.Theme.Brand.BiosBadge, Color.white);
            PixelNode.PlaceTopRight(badge.rectTransform, Margin, Margin, 96, 40);

            setupLine = Write(Margin, 0, "Press DEL to enter SETUP", white, PixelFontStyle.Small);
            PixelNode.PlaceBottomLeft(setupLine.Box, Margin, Margin + 12, TextWidth, LineHeight);
            setupLine.Relayout();
            PixelLabel biosId = Write(Margin, 0, "11/23/98-VX486-UIOS98-VL-00", gray, PixelFontStyle.Tiny);
            PixelNode.PlaceBottomLeft(biosId.Box, Margin, Margin, TextWidth, 11);
            biosId.Relayout();

            int labelWidth = Mathf.Max(MeasureSmall("Main Processor"), Mathf.Max(MeasureSmall("Memory Testing"), MeasureSmall("Asset Tag")));
            int detectWidth = 0;
            foreach (string label in DetectLabels)
            {
                detectWidth = Mathf.Max(detectWidth, MeasureSmall(label + Dots));
            }

            valueColumn = Margin + Mathf.Max(labelWidth, detectWidth) + 8;
            PlaceCursorAfter(copyright);
            header.transform.SetAsLastSibling();
        }

        private IEnumerator CountMemory(int row)
        {
            Write(Margin, row, "Memory Testing", gray, PixelFontStyle.Small);
            PixelLabel value = Write(valueColumn, row, ": 65536K OK", white, PixelFontStyle.Small);
            value.Text.SetText(": {0}K", 0);
            memoryBucket = 0;
            PixelTweenHandle count = ui.Tweens.Pixels(0, MemoryBlocks, new PixelTweenSettings(timing.Of(1.0f)), blocks =>
            {
                value.Text.SetText(": {0}K", blocks * MemoryBlockKilobytes);
                int bucket = blocks / TickEvery;
                if (bucket != memoryBucket)
                {
                    memoryBucket = bucket;
                    sound.Play(UiSound.SliderTick);
                }
            }, null, value);
            yield return count.Wait();
            value.SetText(": 65536K OK");
            PlaceCursorAfter(value);
        }

        private IEnumerator Detect(int row, int index)
        {
            PixelLabel label = Write(Margin, row, DetectLabels[index] + Dots, gray, PixelFontStyle.Small);
            int dotWidth = MeasureSmall(".");
            int hidden = Dots.Length - 1;
            for (int shown = 0; shown <= hidden; shown++)
            {
                label.Text.maxVisibleCharacters = DetectLabels[index].Length + 1 + shown;
                cursor.rectTransform.anchoredPosition = new Vector2(Margin + label.TextWidth - (hidden - shown) * dotWidth + 1, -(row + 2));
                yield return timing.Wait(DetectDelays[index]);
            }

            PixelLabel value = Write(valueColumn, row, DetectValues[index], white, PixelFontStyle.Small);
            PlaceCursorAfter(value);
            yield return timing.Wait(0.1f);
        }

        private void WriteField(int row, string label, string value)
        {
            Write(Margin, row, label, gray, PixelFontStyle.Small);
            PlaceCursorAfter(Write(valueColumn, row, value, white, PixelFontStyle.Small));
        }

        private PixelLabel Write(int x, int y, string text, Color color, PixelFontStyle font)
        {
            return PixelLabel.Create(root, new RectInt(x, y, TextWidth, LineHeight), ui.Kit.Text(color, font), text, false);
        }

        private int MeasureSmall(string text)
        {
            return PixelText.MeasureWidth(ui.Theme.Fonts.Small, PixelFonts.SmallSize, text);
        }

        private void PlaceCursorAfter(PixelLabel label)
        {
            Vector2 position = label.Box.anchoredPosition;
            cursor.rectTransform.anchoredPosition = new Vector2(position.x + label.TextWidth + 1f, position.y - 2f);
        }

        private void StartCursorBlink()
        {
            cursor.enabled = true;
            ui.Tweens.Play(new PixelTweenSettings(1.06f).WithLoop(PixelTweenLoop.Restart), t => cursor.enabled = t < 0.5f, null, cursor);
        }

        private void DenySetup()
        {
            skip.SetupKeyPressed = null;
            setupLine.SetText("Entering SETUP ... ACCESS DENIED (VIRUS)");
            setupLine.SetColor(ui.Theme.Palette.HotPink);
            sound.Play(UiSound.BiosBeep);
        }
    }
}
