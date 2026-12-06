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
                Title = string.Format(Mal.notepadtitle, fileName),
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
                new MenuBarEntry(Mal.menufile, () => new[]
                {
                    PopupMenuItem.Command(Mal.menunew, null, null, false),
                    PopupMenuItem.Command(Mal.menuopenfile, null, null, false),
                    PopupMenuItem.Command(Mal.menusave, () => ui.MessageBoxes.Show(window.Title, string.Format(Mal.readonlyfile, fileName), MessageBoxIcon.Warning, MessageBoxButtons.Ok)),
                    PopupMenuItem.Separator(),
                    PopupMenuItem.Command(Mal.menuexit, window.Close)
                }),
                new MenuBarEntry(Mal.menuedit, () => new[]
                {
                    PopupMenuItem.Command(Mal.oopsundo, null, null, false),
                    PopupMenuItem.Separator(),
                    PopupMenuItem.Command(Mal.snip, null, null, false),
                    PopupMenuItem.Command(Mal.copycat, null, null, false),
                    PopupMenuItem.Command(Mal.pastaa, null, null, false),
                    PopupMenuItem.Separator(),
                    PopupMenuItem.Command(Mal.grabeverything, null, null, false)
                }),
                new MenuBarEntry(Mal.menusearch, () => new[]
                {
                    PopupMenuItem.Command(Mal.lookfor, null, null, false)
                }),
                new MenuBarEntry(Mal.menuhelp, () => new[]
                {
                    PopupMenuItem.Command(Mal.aboutnotepad, () => ui.MessageBoxes.Show(Mal.notepadinfo, Mal.notepadabout, MessageBoxIcon.Info, MessageBoxButtons.Ok))
                }));
            ui.Build(window).ScrollText(new RectInt(0, WindowMenuBar.Height, ClientSize.x, ClientSize.y - WindowMenuBar.Height), body);
        }
    }
}
