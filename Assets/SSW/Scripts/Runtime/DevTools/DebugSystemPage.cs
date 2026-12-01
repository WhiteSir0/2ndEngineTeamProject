using SSW.PixelUI;
using UnityEngine;

namespace SSW.DevTools
{
    internal sealed class DebugSystemPage
    {
        private const int SpeedMax = 16;
        private const float StepScale = 0.25f;
        private const int NormalStep = 4;
        private const int NormalTop = 28;
        private const int NormalWidth = 96;
        private const int ViewTop = 56;
        private const int SecondColumn = 140;
        private const int NoteTop = 106;
        private const int NoteHeight = 26;
        private const int LockWidth = 130;

        private readonly DebugSliderRow speed;

        public DebugSystemPage(DebugTools tools, PixelBuilder page, Vector2Int size)
        {
            speed = DebugControls.SliderRow(page, 0, size.x, DebugTexts.GameSpeed, 0, SpeedMax, Mathf.RoundToInt(DebugSession.GameSpeed / StepScale), Describe, step => tools.SetGameSpeed(step * StepScale));
            page.Button(new RectInt(0, NormalTop, NormalWidth, DebugControls.ButtonHeight), DebugTexts.NormalSpeed, () => speed.Select(NormalStep));

            int contentWidth = DebugControls.ContentWidth(size.x);
            PixelGroupBox view = page.GroupBox(new RectInt(0, ViewTop, size.x, DebugControls.GroupChrome + DebugControls.CheckboxHeight), DebugTexts.ViewGroup);
            PixelBuilder rows = page.In(view.Content);
            rows.Checkbox(new RectInt(0, 0, SecondColumn - DebugControls.Gap, DebugControls.CheckboxHeight), DebugTexts.ShowHitboxes, DebugSession.ShowHitboxes, value => DebugSession.ShowHitboxes = value);
            rows.Checkbox(new RectInt(SecondColumn, 0, contentWidth - SecondColumn, DebugControls.CheckboxHeight), DebugTexts.ShowFps, DebugSession.ShowFps, value =>
            {
                DebugSession.ShowFps = value;
                tools.CheatsChanged();
            });

            page.Label(new RectInt(0, NoteTop, size.x, NoteHeight), DebugTexts.SessionNote, PixelFontStyle.Small);
            page.Button(new RectInt(0, size.y - DebugControls.ButtonHeight, LockWidth, DebugControls.ButtonHeight), DebugTexts.LockDebug, tools.Lock);
        }

        public void Refresh()
        {
            speed.Sync(Mathf.RoundToInt(DebugSession.GameSpeed / StepScale));
        }

        private static string Describe(int step)
        {
            return step == 0 ? DebugTexts.Stopped : DebugTexts.Scale(step * StepScale);
        }
    }
}
