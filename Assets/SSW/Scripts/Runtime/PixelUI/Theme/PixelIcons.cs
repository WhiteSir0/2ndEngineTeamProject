using System;
using System.Collections.Generic;
using UnityEngine;

namespace SSW.PixelUI
{
    public enum PixelIconSize
    {
        Small,
        Large
    }

    [Serializable]
    public sealed class PixelIconEntry
    {
        [SerializeField] private string name;
        [SerializeField] private Sprite small;
        [SerializeField] private Sprite large;

        public string Name => name;
        public Sprite Small => small;
        public Sprite Large => large;

        public Sprite Get(PixelIconSize size)
        {
            return size == PixelIconSize.Large ? large : small;
        }
    }

    public static class PixelIcons
    {
        public const string Computer = "computer";
        public const string RecycleEmpty = "recycle_empty";
        public const string RecycleFull = "recycle_full";
        public const string Notepad = "notepad";
        public const string Folder = "folder";
        public const string FolderOpen = "folder_open";
        public const string Network = "network";
        public const string Settings = "settings";
        public const string Display = "display";
        public const string Sound = "sound";
        public const string Joystick = "joystick";
        public const string NewGame = "newgame";
        public const string Continue = "continue";
        public const string Erase = "erase";
        public const string Shutdown = "shutdown";
        public const string DriveHdd = "drive_hdd";
        public const string DriveFloppy = "drive_floppy";
        public const string DriveCd = "drive_cd";
        public const string Keys = "keys";
        public const string Help = "help";
        public const string User = "user";
        public const string Virus = "virus";
        public const string TraySpeaker = "tray_speaker";
        public const string TraySpeakerMuted = "tray_speaker_muted";
        public const string TrayNetwork = "tray_network";
        public const string Shockwave = "shockwave";
        public const string Overclock = "overclock";

        public const string IconsFolder = "Icons";
        public const string BrandFolder = "Brand";

        public static readonly IReadOnlyList<string> Standard = new[]
        {
            Computer, RecycleEmpty, RecycleFull, Notepad, Folder, FolderOpen, Network, Settings, Display, Sound,
            Joystick, NewGame, Continue, Erase, Shutdown, DriveHdd, DriveFloppy, DriveCd, Keys, Help, User,
            Shockwave, Overclock
        };

        public static readonly IReadOnlyList<string> BrandIcons = new[] { Virus };

        public static readonly IReadOnlyList<string> SmallOnly = new[] { TraySpeaker, TraySpeakerMuted, TrayNetwork };

        public static string SmallFileName(string name)
        {
            return "icon16_" + name + ".png";
        }

        public static string LargeFileName(string name)
        {
            return "icon32_" + name + ".png";
        }
    }
}
