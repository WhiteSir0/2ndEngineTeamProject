using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Shell
{
    internal sealed class ShellApps : IDisposable
    {
        private const float DriveSpinSeconds = 1.1f;

        private readonly PixelUi ui;
        private readonly ShellSprites sprites;
        private readonly ShellOptions options;
        private readonly Dictionary<string, OsWindow> open = new Dictionary<string, OsWindow>(8);
        private readonly WindowCascade cascade;

        public ShellApps(PixelUi ui, ShellSprites sprites, ShellOptions options)
        {
            this.ui = ui;
            this.sprites = sprites;
            this.options = options;
            cascade = new WindowCascade(ui.Windows);
        }

        public void OpenReadme(RectInt from)
        {
            OpenNotepad(ShellTexts.Readme, ShellTexts.ReadmeBody, from);
        }

        public void OpenMyComputer(RectInt from)
        {
            OpenOnce(ShellTexts.MyComputer, () => FolderWindow.Open(ui, sprites, cascade, ShellTexts.MyComputer, PixelIcons.Computer, new[]
            {
                new FolderEntry(PixelIcons.DriveFloppy, ShellTexts.FloppyDrive, _ => SpinDrive("A:")),
                new FolderEntry(PixelIcons.DriveHdd, ShellTexts.VirusDrive, _ => ShowBox(ShellTexts.VirusDrive, ShellTexts.VirusDriveDenied, MessageBoxIcon.Warning)),
                new FolderEntry(PixelIcons.DriveCd, ShellTexts.CdDrive, _ => SpinDrive("D:")),
                new FolderEntry(PixelIcons.Settings, ShellTexts.ControlPanel, zoom => options.SettingsRequested(zoom))
            }, null, from));
        }

        public void OpenDocuments(RectInt from)
        {
            OpenOnce(ShellTexts.MyDocuments, () => FolderWindow.Open(ui, sprites, cascade, ShellTexts.MyDocuments, PixelIcons.Folder, new[]
            {
                new FolderEntry(PixelIcons.Notepad, ShellTexts.HomeworkFile, zoom => OpenNotepad(ShellTexts.HomeworkFile, ShellTexts.HomeworkBody, zoom)),
                new FolderEntry(PixelIcons.Notepad, ShellTexts.LunchFile, zoom => OpenNotepad(ShellTexts.LunchFile, ShellTexts.LunchBody, zoom))
            }, null, from));
        }

        public void OpenRecycleBin(RectInt from)
        {
            OpenOnce(ShellTexts.RecycleBin, () => FolderWindow.Open(ui, sprites, cascade, ShellTexts.RecycleBin, PixelIcons.RecycleEmpty, Array.Empty<FolderEntry>(), new[]
            {
                PopupMenuItem.Command(ShellTexts.MenuEmptyBin, null, null, false)
            }, from));
        }

        public void OpenNetwork(RectInt from)
        {
            if (options.TryOpenSchoolNetwork?.Invoke() != true)
            {
                OpenOnce(ShellTexts.Network, () => NetworkConnectWindow.Open(ui, cascade, from));
            }
        }

        public void Dispose()
        {
            open.Clear();
        }

        private void OpenNotepad(string fileName, string body, RectInt from)
        {
            OpenOnce(fileName, () => NotepadWindow.Open(ui, cascade, fileName, body, from));
        }

        private void OpenOnce(string key, Func<OsWindow> create)
        {
            if (open.TryGetValue(key, out OsWindow existing) && existing != null && !existing.IsClosing)
            {
                existing.Activate();
                return;
            }

            OsWindow window = create();
            open[key] = window;
            window.Closed += closed =>
            {
                if (open.TryGetValue(key, out OsWindow tracked) && tracked == closed)
                {
                    open.Remove(key);
                }
            };
        }

        private void SpinDrive(string drive)
        {
            PixelCursorRequest busy = ui.Cursor.Push(PixelCursorShape.Busy);
            ui.Sound.Play(UiSound.DiskSeek);
            ui.Tweens.Delay(DriveSpinSeconds, () =>
            {
                busy.Release();
                ShowBox(drive, string.Format(ShellTexts.DriveNotReadyFormat, drive), MessageBoxIcon.Error);
            });
        }

        private void ShowBox(string title, string text, MessageBoxIcon icon)
        {
            ui.MessageBoxes.Show(title, text, icon, MessageBoxButtons.Ok);
        }
    }
}
