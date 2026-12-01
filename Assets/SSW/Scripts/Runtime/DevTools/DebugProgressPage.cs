using SSW.PixelUI;
using UnityEngine;

namespace SSW.DevTools
{
    internal sealed class DebugProgressPage
    {
        private const int LevelsWidth = 140;
        private const int SmallButtonWidth = 36;
        private const int WideButtonWidth = 44;
        private const int SceneGroupTop = 28;
        private const int GroupGap = 4;
        private const int NoteHeight = 16;
        private const int CaptureNextWidth = 112;
        private const int CaptureAllWidth = 76;
        private const int FewLevels = 1;
        private const int ManyLevels = 10;

        private readonly DebugTools tools;
        private readonly PixelLabel levels;

        public DebugProgressPage(DebugTools tools, PixelBuilder page, Vector2Int size)
        {
            this.tools = tools;
            levels = page.Label(new RectInt(0, 0, LevelsWidth, DebugControls.ButtonHeight), string.Empty, PixelFontStyle.Regular, PixelTextAlign.Left, PixelTextVertical.Middle);
            int x = size.x - WideButtonWidth;
            page.Button(new RectInt(x, 0, WideButtonWidth, DebugControls.ButtonHeight), "+" + ManyLevels, () => AddLevels(ManyLevels));
            x -= SmallButtonWidth + DebugControls.Gap;
            page.Button(new RectInt(x, 0, SmallButtonWidth, DebugControls.ButtonHeight), "+" + FewLevels, () => AddLevels(FewLevels));
            x -= SmallButtonWidth + DebugControls.Gap;
            page.Button(new RectInt(x, 0, SmallButtonWidth, DebugControls.ButtonHeight), "-" + FewLevels, () => AddLevels(-FewLevels));

            int contentWidth = DebugControls.ContentWidth(size.x);
            DebugScene scene = tools.Scene;
            int commandsHeight = scene.Commands.Count > 0 ? DebugControls.GridHeight(scene.Commands.Count) : NoteHeight;
            int sceneGroupHeight = DebugControls.GroupChrome + commandsHeight;
            PixelGroupBox sceneGroup = page.GroupBox(new RectInt(0, SceneGroupTop, size.x, sceneGroupHeight), DebugTexts.SceneGroup);
            PixelBuilder sceneRows = page.In(sceneGroup.Content);
            if (scene.Commands.Count > 0)
            {
                DebugControls.CommandGrid(sceneRows, contentWidth, scene.Commands, tools);
            }
            else
            {
                sceneRows.Label(new RectInt(0, 0, contentWidth, NoteHeight), DebugTexts.NoCommands, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            }

            int captureTop = SceneGroupTop + sceneGroupHeight + GroupGap;
            PixelGroupBox captureGroup = page.GroupBox(new RectInt(0, captureTop, size.x, DebugControls.GroupChrome + DebugControls.ButtonHeight), DebugTexts.CaptureGroup);
            PixelBuilder captureRows = page.In(captureGroup.Content);
            captureRows.Button(new RectInt(0, 0, CaptureNextWidth, DebugControls.ButtonHeight), DebugTexts.CaptureNext, CaptureNext);
            int allX = CaptureNextWidth + DebugControls.Gap;
            captureRows.Button(new RectInt(allX, 0, CaptureAllWidth, DebugControls.ButtonHeight), DebugTexts.CaptureAll, () => tools.EditSave(DebugSaveEdits.CaptureAll, true));
            int forgetX = allX + CaptureAllWidth + DebugControls.Gap;
            captureRows.Button(new RectInt(forgetX, 0, contentWidth - forgetX, DebugControls.ButtonHeight), DebugTexts.ForgetCaptures, AskForget);
            ShowLevels();
        }

        public void ShowLevels()
        {
            levels.SetText(string.Format(DebugTexts.LevelsFormat, tools.SavedLevels()));
        }

        private void AddLevels(int amount)
        {
            if (tools.EditSave(data => DebugSaveEdits.AddLevels(data, amount), false))
            {
                ShowLevels();
            }
        }

        private void CaptureNext()
        {
            bool captured = false;
            if (tools.EditSave(data => captured = DebugSaveEdits.CaptureNextComputer(data), true) && !captured)
            {
                tools.Ui.MessageBoxes.Show(DebugTexts.ConsoleTitle, DebugTexts.AllCaptured, MessageBoxIcon.Info, MessageBoxButtons.Ok);
            }
        }

        private void AskForget()
        {
            tools.Ui.MessageBoxes.Show(DebugTexts.ConsoleTitle, DebugTexts.ForgetQuestion, MessageBoxIcon.Warning, MessageBoxButtons.YesNo, result =>
            {
                if (result == MessageBoxResult.Yes)
                {
                    tools.EditSave(DebugSaveEdits.ForgetCaptures, true);
                }
            }, 1);
        }
    }
}
