using SSW.Core.Scenes;
using SSW.PixelUI;
using SSW.UserSelect;
using UnityEngine;

namespace SSW.DevTools
{
    internal static class DebugTravelPage
    {
        private const int RadioPitch = 18;
        private const int RadioHeight = 16;
        private const int GoTop = 40;
        private const int GoWidth = 96;
        private const int SceneGroupTop = 94;
        private const int NoteTop = 150;
        private const int NoteHeight = 13;

        public static void Build(DebugTools tools, PixelBuilder page, Vector2Int size)
        {
            int contentWidth = DebugControls.ContentWidth(size.x);
            int column = contentWidth / TeacherComputers.Count;
            PixelGroupBox nodeGroup = page.GroupBox(new RectInt(0, 0, size.x, DebugControls.GroupChrome + GoTop + DebugControls.ButtonHeight), DebugTexts.NodeGroup);
            PixelBuilder nodeRows = page.In(nodeGroup.Content);
            int computer = 0;
            int node = 0;
            PixelRadioGroup computers = nodeRows.RadioGroup(index => computer = index);
            for (int i = 0; i < TeacherComputers.Count; i++)
            {
                nodeRows.Radio(computers, new RectInt(i * column, 0, column - DebugControls.Gap, RadioHeight), TeacherComputers.All[i].Name);
            }

            PixelRadioGroup nodes = nodeRows.RadioGroup(index => node = index);
            for (int i = 0; i < DebugTexts.NodeNames.Length; i++)
            {
                nodeRows.Radio(nodes, new RectInt(i * column, RadioPitch, column - DebugControls.Gap, RadioHeight), DebugTexts.NodeNames[i]);
            }

            computers.Select(0, false);
            nodes.Select(0, false);
            nodeRows.Button(new RectInt(0, GoTop, GoWidth, DebugControls.ButtonHeight), DebugTexts.GoNode, () =>
            {
                TeacherComputer target = TeacherComputers.All[computer];
                if (tools.EditSave(data => DebugSaveEdits.PrepareStage(data, target, node), false))
                {
                    tools.Travel(SceneNames.Stage);
                }
            });

            PixelGroupBox sceneGroup = page.GroupBox(new RectInt(0, SceneGroupTop, size.x, DebugControls.GroupChrome + DebugControls.ButtonHeight), DebugTexts.SceneJumpGroup);
            PixelBuilder sceneRows = page.In(sceneGroup.Content);
            int buttonWidth = (contentWidth - DebugControls.Gap * 2) / 3;
            sceneRows.Button(new RectInt(0, 0, buttonWidth, DebugControls.ButtonHeight), DebugTexts.GoTitle, () => tools.Travel(SceneNames.Title));
            sceneRows.Button(new RectInt(buttonWidth + DebugControls.Gap, 0, buttonWidth, DebugControls.ButtonHeight), DebugTexts.GoNetwork, () => tools.Travel(SceneNames.UserSelect));
            sceneRows.Button(new RectInt((buttonWidth + DebugControls.Gap) * 2, 0, buttonWidth, DebugControls.ButtonHeight), DebugTexts.GoTutorial, () => tools.Travel(SceneNames.Tutorial));
            page.Label(new RectInt(0, NoteTop, size.x, NoteHeight), DebugTexts.NodeNote, PixelFontStyle.Small);
        }
    }
}
