using System;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.DevTools
{
    internal sealed class DebugConsole
    {
        private static readonly Vector2Int Client = new Vector2Int(320, 256);
        private static readonly Vector2Int Position = new Vector2Int(8, 22);
        private const int Margin = 6;
        private const int ButtonWidth = 72;
        private const int PlayerTab = 0;
        private const int EnemyTab = 1;
        private const int ProgressTab = 2;
        private const int TravelTab = 3;
        private const int SystemTab = 4;

        private readonly OsWindow window;
        private readonly DebugPlayerPage player;
        private readonly DebugEnemyPage enemies;
        private readonly DebugProgressPage progress;
        private readonly DebugSystemPage system;

        public DebugConsole(DebugTools tools, Action closed)
        {
            PixelUi ui = tools.Ui;
            window = ui.Windows.Create(new OsWindowSpec
            {
                Title = DebugTexts.ConsoleTitle,
                Icon = ui.Theme.Icon(PixelIcons.Computer, PixelIconSize.Small),
                ClientSize = Client,
                Position = Position,
                Buttons = TitleBarButtons.Close
            });

            PixelBuilder builder = ui.Build(window);
            RectInt tabsBox = new RectInt(Margin, Margin, Client.x - Margin * 2, Client.y - Margin * 3 - DebugControls.ButtonHeight);
            PixelTabControl tabs = builder.Tabs(tabsBox, DebugTexts.Tabs);
            Vector2Int pageSize = new Vector2Int(tabsBox.width - PixelTabControl.PageInset * 2, tabsBox.height - PixelTabControl.PageTop - PixelTabControl.PageInset * 2);
            player = new DebugPlayerPage(tools, builder.In(tabs.GetPage(PlayerTab)), pageSize);
            enemies = new DebugEnemyPage(tools, builder.In(tabs.GetPage(EnemyTab)), pageSize);
            progress = new DebugProgressPage(tools, builder.In(tabs.GetPage(ProgressTab)), pageSize);
            DebugTravelPage.Build(tools, builder.In(tabs.GetPage(TravelTab)), pageSize);
            system = new DebugSystemPage(tools, builder.In(tabs.GetPage(SystemTab)), pageSize);

            int buttonTop = Client.y - Margin - DebugControls.ButtonHeight;
            builder.Label(new RectInt(Margin, buttonTop, Client.x - Margin * 3 - ButtonWidth, DebugControls.ButtonHeight), string.Format(DebugTexts.FooterFormat, tools.Scene.Name), PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Small, ui.Theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle), false);
            PixelButton close = builder.Button(new RectInt(Client.x - Margin - ButtonWidth, buttonTop, ButtonWidth, DebugControls.ButtonHeight), DebugTexts.Close, window.Close);
            window.CancelButton = close;
            tabs.SelectTab(Mathf.Clamp(DebugSession.LastTab, 0, tabs.PageCount - 1), false);
            tabs.SelectionChanged += index => DebugSession.LastTab = index;
            builder.Focus(tabs);
            window.Closed += _ => closed();
            ui.Windows.Show(window);
        }

        public void Refresh()
        {
            player.Refresh();
            enemies.Refresh();
            system.Refresh();
        }

        public void RefreshSaved()
        {
            progress.ShowLevels();
        }

        public void Attract()
        {
            window.Activate();
            window.FlashTitle();
        }

        public void Close()
        {
            if (window != null && !window.IsClosing)
            {
                window.Close();
            }
        }
    }
}
