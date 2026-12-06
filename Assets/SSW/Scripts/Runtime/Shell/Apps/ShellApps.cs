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
            OpenNotepad(Mal.readmetxt, Mal.readme, from);
        }

        public void OpenMyComputer(RectInt from)
        {
            OpenOnce(Mal.mypc, () => FolderWindow.Open(ui, sprites, cascade, Mal.mypc, PixelIcons.Computer, new[]
            {
                new FolderEntry(PixelIcons.DriveFloppy, Mal.floppya, _ => SpinDrive("A:")),
                new FolderEntry(PixelIcons.DriveHdd, Mal.virusc, _ => ShowBox(Mal.virusc, Mal.cdenied, MessageBoxIcon.Warning)),
                new FolderEntry(PixelIcons.DriveCd, Mal.cdromd, _ => SpinDrive("D:")),
                new FolderEntry(PixelIcons.Settings, Mal.ctrlpanel, zoom => options.SettingsRequested(zoom))
            }, null, from));
        }

        public void OpenDocuments(RectInt from)
        {
            OpenOnce(Mal.mydocs, () => FolderWindow.Open(ui, sprites, cascade, Mal.mydocs, PixelIcons.Folder, new[]
            {
                new FolderEntry(PixelIcons.Notepad, Mal.realfinal, zoom => OpenNotepad(Mal.realfinal, Mal.homework, zoom)),
                new FolderEntry(PixelIcons.Notepad, Mal.lunchtxt, zoom => OpenNotepad(Mal.lunchtxt, Mal.lunchmenu, zoom))
            }, null, from));
        }

        public void OpenRecycleBin(RectInt from)
        {
            OpenOnce(Mal.trashcan, () => FolderWindow.Open(ui, sprites, cascade, Mal.trashcan, PixelIcons.RecycleEmpty, Array.Empty<FolderEntry>(), new[]
            {
                PopupMenuItem.Command(Mal.emptytrash, null, null, false)
            }, from));
        }

        public void OpenNetwork(RectInt from)
        {
            if (options.TryOpenSchoolNetwork?.Invoke() != true)
            {
                OpenOnce(Mal.nethood, () => NetworkConnectWindow.Open(ui, cascade, from));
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
                ShowBox(drive, string.Format(Mal.notready, drive), MessageBoxIcon.Error);
            });
        }

        private void ShowBox(string title, string text, MessageBoxIcon icon)
        {
            ui.MessageBoxes.Show(title, text, icon, MessageBoxButtons.Ok);
        }
    }
}
