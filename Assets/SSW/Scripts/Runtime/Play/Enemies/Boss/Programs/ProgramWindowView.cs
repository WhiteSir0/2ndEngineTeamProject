using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal enum ProgramTitleState
    {
        Active,
        Error,
        Hung,
        Closed
    }

    internal readonly struct ProgramWindowSpec
    {
        public ProgramWindowSpec(string title, string icon, int width, int clientHeight, string[] menu, bool hasMinMax)
        {
            Title = title;
            Icon = icon;
            Width = width;
            ClientHeight = clientHeight;
            Menu = menu;
            HasMinMax = hasMinMax;
        }

        public string Title { get; }
        public string Icon { get; }
        public int Width { get; }
        public int ClientHeight { get; }
        public string[] Menu { get; }
        public bool HasMinMax { get; }
        public bool HasMenu => Menu.Length > 0;
    }

    internal sealed class ProgramWindowView
    {
        public const int MenuHeight = 18;
        private const int Inset = OsWindowMetrics.TitleInset;
        private const int TitleHeight = OsWindowMetrics.TitleHeight;
        private const int ClientLeft = OsWindowMetrics.ClientInset;
        private const int ClientTop = OsWindowMetrics.ClientTop;
        private const int ButtonWidth = OsWindowMetrics.TitleButtonWidth;
        private const int ButtonHeight = OsWindowMetrics.TitleButtonHeight;
        private const int MenuPadding = 6;
        private const int SeparatorHeight = 2;
        private const int StatusHeight = 16;
        private const int StatusGap = 2;

        private readonly RectTransform root;
        private readonly Image frame;
        private readonly Image titleBar;
        private readonly Image closeButton;
        private readonly PixelLabel titleLabel;
        private readonly PixelLabel statusLabel;
        private readonly Sprite activeBar;
        private readonly Sprite inactiveBar;
        private readonly Sprite errorBar;
        private readonly Sprite closeNormal;
        private readonly Sprite closePressed;
        private readonly Color activeText;
        private readonly Color inactiveText;
        private readonly string title;
        private readonly string hungTitle;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);
        private ProgramTitleState shownState = ProgramTitleState.Active;
        private string shownStatus = string.Empty;
        private Color shownTint = Color.white;
        private bool shownPressed;

        public ProgramWindowView(Playfield field, ProgramWindowSpec spec)
        {
            PixelTheme theme = field.Ui.Theme;
            PixelUiSprites ui = theme.Ui;
            title = spec.Title;
            hungTitle = spec.Title + Mal.hungsuffix;
            activeBar = ui.TitlebarActive;
            inactiveBar = ui.TitlebarInactive;
            errorBar = field.Sprites.TitlebarError;
            closeNormal = ui.TitleClose;
            closePressed = ui.TitleClosePressed;
            activeText = theme.Palette.Highlight;
            inactiveText = theme.Palette.InactiveTitleText;
            int menuSpace = spec.HasMenu ? MenuHeight + SeparatorHeight : 0;
            Size = new Vector2Int(spec.Width, ClientTop + menuSpace + spec.ClientHeight + StatusGap + StatusHeight + ClientLeft);

            root = PixelNode.Create("ProgramWindow", field.ActorRoot);
            PixelNode.Place(root, 0, 0, Size.x, Size.y);
            frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, Size.x, Size.y), ui.WindowFrame, Color.white);
            frame.type = Image.Type.Sliced;
            titleBar = PixelNode.CreateImage("Title", root, new RectInt(Inset, Inset, Size.x - Inset * 2, TitleHeight), activeBar, Color.white);
            titleBar.type = Image.Type.Simple;
            int iconY = Inset + (TitleHeight - OsWindowMetrics.TitleIconSize) / 2;
            PixelNode.CreateImage("Icon", root, new RectInt(Inset + 2, iconY, OsWindowMetrics.TitleIconSize, OsWindowMetrics.TitleIconSize), theme.Icon(spec.Icon, PixelIconSize.Small), Color.white);

            int buttonY = Inset + OsWindowMetrics.TitleButtonTop;
            int closeX = Size.x - Inset - OsWindowMetrics.TitleButtonRight - ButtonWidth;
            closeButton = PixelNode.CreateImage("Close", root, new RectInt(closeX, buttonY, ButtonWidth, ButtonHeight), closeNormal, Color.white);
            int textRight = closeX;
            if (spec.HasMinMax)
            {
                int maxX = closeX - OsWindowMetrics.TitleButtonGap - ButtonWidth;
                PixelNode.CreateImage("Max", root, new RectInt(maxX, buttonY, ButtonWidth, ButtonHeight), ui.TitleMax, Color.white);
                PixelNode.CreateImage("Min", root, new RectInt(maxX - ButtonWidth, buttonY, ButtonWidth, ButtonHeight), ui.TitleMin, Color.white);
                textRight = maxX - ButtonWidth;
            }

            CloseLocal = new RectInt(closeX, buttonY, ButtonWidth, ButtonHeight);
            int textX = Inset + 2 + OsWindowMetrics.TitleIconSize + OsWindowMetrics.TitleTextGap;
            PixelLabelStyle titleStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Bold, activeText, PixelTextAlign.Left, PixelTextVertical.Middle);
            titleLabel = PixelLabel.Create(root, new RectInt(textX, Inset, textRight - textX - 2, TitleHeight), titleStyle, title, false);

            int contentWidth = Size.x - ClientLeft * 2;
            if (spec.HasMenu)
            {
                BuildMenu(theme, spec.Menu);
                PixelBuilder chrome = field.Ui.Build(root);
                chrome.Separator(ClientLeft, ClientTop + MenuHeight, contentWidth);
            }

            Client = PixelNode.Create("Client", root);
            ClientOffset = new Vector2Int(ClientLeft, ClientTop + menuSpace);
            PixelNode.Place(Client, ClientOffset.x, ClientOffset.y, contentWidth, spec.ClientHeight);
            ClientSize = new Vector2Int(contentWidth, spec.ClientHeight);
            Builder = field.Ui.Build(Client);

            int statusY = Size.y - ClientLeft - StatusHeight;
            Image statusPane = PixelNode.CreateImage("StatusPane", root, new RectInt(ClientLeft, statusY, contentWidth, StatusHeight), ui.PanelThinSunken, Color.white);
            statusPane.type = Image.Type.Sliced;
            PixelLabelStyle statusStyle = PixelLabelStyle.Of(theme, PixelFontStyle.Small, theme.Palette.Text, PixelTextAlign.Left, PixelTextVertical.Middle);
            statusLabel = PixelLabel.Create(root, new RectInt(ClientLeft + 4, statusY, contentWidth - 8, StatusHeight), statusStyle, string.Empty, false);
        }

        public Vector2Int Size { get; }
        public Vector2Int ClientOffset { get; }
        public Vector2Int ClientSize { get; }
        public RectInt CloseLocal { get; }
        public RectTransform Client { get; }
        public PixelBuilder Builder { get; }

        public void Place(Vector2 topLeft)
        {
            Vector2Int position = new Vector2Int(Mathf.RoundToInt(topLeft.x), Mathf.RoundToInt(topLeft.y));
            if (position == placed)
            {
                return;
            }

            placed = position;
            PixelNode.Move(root, position);
        }

        public void SetTitle(ProgramTitleState state)
        {
            if (state == shownState)
            {
                return;
            }

            shownState = state;
            titleBar.sprite = state == ProgramTitleState.Active ? activeBar : state == ProgramTitleState.Error ? errorBar : inactiveBar;
            bool active = state == ProgramTitleState.Active || state == ProgramTitleState.Error;
            titleLabel.SetColor(active ? activeText : inactiveText);
            titleLabel.SetText(state == ProgramTitleState.Hung ? hungTitle : title);
        }

        public void SetStatus(string text)
        {
            if (text == shownStatus)
            {
                return;
            }

            shownStatus = text;
            statusLabel.SetText(text);
        }

        public void SetTint(Color tint)
        {
            if (tint == shownTint)
            {
                return;
            }

            shownTint = tint;
            frame.color = tint;
            titleBar.color = tint;
        }

        public void SetClosePressed(bool pressed)
        {
            if (pressed == shownPressed)
            {
                return;
            }

            shownPressed = pressed;
            closeButton.sprite = pressed ? closePressed : closeNormal;
        }

        public void SetUnfold(float amount)
        {
            root.localScale = new Vector3(1f, amount, 1f);
        }

        public void SetVisible(bool visible)
        {
            root.gameObject.SetActive(visible);
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }

        private void BuildMenu(PixelTheme theme, string[] entries)
        {
            PixelLabelStyle style = PixelLabelStyle.Of(theme, PixelFontStyle.Regular, theme.Palette.Text, PixelTextAlign.Center, PixelTextVertical.Middle);
            int x = ClientLeft;
            for (int i = 0; i < entries.Length; i++)
            {
                string plain = Mnemonic.Parse(entries[i]).Plain;
                int width = PixelText.MeasureWidth(style.Font, style.PixelSize, plain) + MenuPadding * 2;
                PixelLabel.Create(root, new RectInt(x, ClientTop, width, MenuHeight), style, entries[i]);
                x += width;
            }
        }
    }
}
