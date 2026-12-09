using System;
using System.Collections.Generic;
using SSW.Core.Settings;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.Shell
{
    public sealed class ShellOptions
    {
        public string UserName;
        public SettingsService Settings;
        public Func<IReadOnlyList<PopupMenuItem>> StartMenuItems;
        public Action VirusLaunched;
        public Func<bool> TryOpenSchoolNetwork;
        public Action<RectInt> SettingsRequested;
        public Action ShutdownRequested;
        public Func<string, bool> RunCommand;
        public TaskbarShortcut Shortcut;
    }
}
