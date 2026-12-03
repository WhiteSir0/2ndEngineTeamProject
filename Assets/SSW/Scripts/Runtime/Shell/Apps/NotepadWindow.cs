using SSW.PixelUI;
using UnityEngine;

namespace SSW.Shell
{
    internal static class NotepadWindow
    {
        private static readonly Vector2Int ClientSize = new Vector2Int(300, 196);

        public static OsWindow Open(PixelUi ui, WindowCascade cascade, string fileName, string body, RectInt zoomFrom)
        {
            OsWindowSpec spec = new OsWindowSpec
            {
                Title = string.Format(ShellTexts.NotepadTitleFormat, fileName),
                Icon = ui.Theme.Icon(PixelIcons.Notepad, PixelIconSize.Small),
                ClientSize = ClientSize,
                Position = cascade.Next(ClientSize),
                Buttons = TitleBarButtons.Minimize | TitleBarButtons.Close
            };
            return ui.Windows.Open(spec, window => Build(ui, window, fileName, body), zoomFrom);
        }

        private static void Build(PixelUi ui, OsWindow window, string fileName, string body)
        {
            WindowMenuBar.Build(ui, window,
                new MenuBarEntry(ShellTexts.MenuFile, () => new[]
                {
                    PopupMenuItem.Command(ShellTexts.MenuNew, null, null, false),
                    PopupMenuItem.Command(ShellTexts.MenuOpenFile, null, null, false),
                    PopupMenuItem.Command(ShellTexts.MenuSave, () => ui.MessageBoxes.Show(window.Title, string.Format(ShellTexts.ReadOnlyFormat, fileName), MessageBoxIcon.Warning, MessageBoxButtons.Ok)),
                    PopupMenuItem.Separator(),
                    PopupMenuItem.Command(ShellTexts.MenuExit, window.Close)
                }),
                new MenuBarEntry(ShellTexts.MenuEdit, () => new[]
                {
                    PopupMenuItem.Command(ShellTexts.MenuUndo, null, null, false),
                    PopupMenuItem.Separator(),
                    PopupMenuItem.Command(ShellTexts.MenuCut, null, null, false),
                    PopupMenuItem.Command(ShellTexts.MenuCopy, null, null, false),
                    PopupMenuItem.Command(ShellTexts.MenuPaste, null, null, false),
                    PopupMenuItem.Separator(),
                    PopupMenuItem.Command(ShellTexts.MenuSelectAll, null, null, false)
                }),
                new MenuBarEntry(ShellTexts.MenuSearch, () => new[]
                {
                    PopupMenuItem.Command(ShellTexts.MenuFind, null, null, false)
                }),
                new MenuBarEntry(ShellTexts.MenuHelp, () => new[]
                {
                    PopupMenuItem.Command(ShellTexts.MenuAboutNotepad, () => ui.MessageBoxes.Show(ShellTexts.NotepadAboutTitle, ShellTexts.NotepadAbout, MessageBoxIcon.Info, MessageBoxButtons.Ok))
                }));
            ui.Build(window).ScrollText(new RectInt(0, WindowMenuBar.Height, ClientSize.x, ClientSize.y - WindowMenuBar.Height), body);
        }
    }
}
