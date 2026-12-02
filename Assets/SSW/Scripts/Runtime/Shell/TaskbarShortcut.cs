using System;

namespace SSW.Shell
{
    public sealed class TaskbarShortcut
    {
        public TaskbarShortcut(string text, string icon, Action run, string tooltip)
        {
            Text = text;
            Icon = icon;
            Run = run;
            Tooltip = tooltip;
        }

        public string Text { get; }
        public string Icon { get; }
        public Action Run { get; }
        public string Tooltip { get; }
    }
}
