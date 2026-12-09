using System;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public enum PixelPanel
    {
        Raised,
        Sunken,
        SunkenFace,
        ThinSunken,
        Window,
        Group,
        Tooltip,
        Menu,
        Taskbar
    }

    public sealed class PixelBuilder
    {
        private readonly PixelKit kit;
        private readonly RectTransform parent;
        private readonly PixelFocusScope scope;
        private readonly MnemonicSlot pendingLabelKey;

        public PixelBuilder(PixelKit kit, RectTransform parent, PixelFocusScope scope = null)
            : this(kit, parent, scope, new MnemonicSlot())
        {
        }

        private PixelBuilder(PixelKit kit, RectTransform parent, PixelFocusScope scope, MnemonicSlot pendingLabelKey)
        {
            this.kit = kit;
            this.parent = parent;
            this.scope = scope;
            this.pendingLabelKey = pendingLabelKey;
        }

        public PixelKit Kit => kit;
        public RectTransform Parent => parent;
        public PixelFocusScope Scope => scope;

        public PixelBuilder In(RectTransform child)
        {
            return new PixelBuilder(kit, child, scope, pendingLabelKey);
        }

        public RectTransform Node(RectInt box, string name = "Node")
        {
            RectTransform rect = PixelNode.Create(name, parent);
            PixelNode.Place(rect, box);
            return rect;
        }

        public PixelLabel Label(RectInt box, string text, PixelFontStyle font = PixelFontStyle.Regular, PixelTextAlign align = PixelTextAlign.Left, PixelTextVertical vertical = PixelTextVertical.Top)
        {
            return Label(box, text, kit.Text(font, align, vertical));
        }

        public PixelLabel Label(RectInt box, string text, PixelLabelStyle style, bool parseMnemonics = true)
        {
            PixelLabel label = PixelLabel.Create(parent, box, style, text, parseMnemonics);
            if (scope != null && label.Content.HasKey)
            {
                pendingLabelKey.Key = label.Content.Key;
            }

            return label;
        }

        public Image Image(RectInt box, Sprite sprite, bool raycastTarget = false)
        {
            return PixelNode.CreateImage("Image", parent, box, sprite, Color.white, raycastTarget);
        }

        public Image Icon(int x, int y, string iconName, PixelIconSize size = PixelIconSize.Large)
        {
            Sprite sprite = kit.Theme.Icon(iconName, size);
            int edge = size == PixelIconSize.Large ? 32 : 16;
            return PixelNode.CreateImage(iconName, parent, new RectInt(x, y, edge, edge), sprite, Color.white);
        }

        public Image Fill(RectInt box, Color color, bool raycastTarget = false)
        {
            return PixelNode.CreateImage("Fill", parent, box, null, color, raycastTarget);
        }

        public Image Tiled(RectInt box, Sprite sprite, Color color)
        {
            RectTransform rect = Node(box, "Tiled");
            return PixelNode.AddTiledImage(rect, sprite, color);
        }

        public Image Panel(RectInt box, PixelPanel panel, bool raycastTarget = false)
        {
            Image image = PixelNode.CreateImage(panel.ToString(), parent, box, PanelSprite(panel), Color.white, raycastTarget);
            image.type = UnityEngine.UI.Image.Type.Sliced;
            return image;
        }

        public Image Separator(int x, int y, int length, bool vertical = false)
        {
            RectInt box = vertical ? new RectInt(x, y, 2, length) : new RectInt(x, y, length, 2);
            Image image = PixelNode.CreateImage("Separator", parent, box, vertical ? kit.Sprites.SeparatorV : kit.Sprites.SeparatorH, Color.white);
            image.type = UnityEngine.UI.Image.Type.Simple;
            return image;
        }

        public PixelButton Button(RectInt box, string text, Action onClick, Sprite icon = null, PixelFontStyle font = PixelFontStyle.Regular)
        {
            return Button(box, text, onClick, PixelButtonOptions.Push(kit.Theme, icon, font));
        }

        public PixelButton Button(RectInt box, string text, Action onClick, PixelButtonOptions options)
        {
            PixelButton button = PixelButton.Create(kit, parent, box, text, options);
            if (onClick != null)
            {
                button.Clicked += onClick;
            }

            Register(button, button.Label.Content.Key);
            return button;
        }

        public PixelCheckbox Checkbox(RectInt box, string text, bool isOn, Action<bool> onChanged = null)
        {
            PixelCheckbox checkbox = PixelCheckbox.Create(kit, parent, box, text, isOn);
            if (onChanged != null)
            {
                checkbox.ValueChanged += onChanged;
            }

            Register(checkbox, checkbox.Label.Content.Key);
            return checkbox;
        }

        public PixelRadioGroup RadioGroup(Action<int> onChanged = null)
        {
            PixelRadioGroup group = new PixelRadioGroup(kit.Sound);
            if (onChanged != null)
            {
                group.SelectionChanged += onChanged;
            }

            return group;
        }

        public PixelRadioButton Radio(PixelRadioGroup group, RectInt box, string text)
        {
            PixelRadioButton radio = PixelRadioButton.Create(kit, group, parent, box, text);
            Register(radio, radio.Label.Content.Key);
            return radio;
        }

        public PixelSlider Slider(RectInt box, int min, int max, int value, Action<int> onChanged = null, int tickEvery = 1)
        {
            PixelSlider slider = PixelSlider.Create(kit, parent, box, min, max, value, tickEvery);
            if (onChanged != null)
            {
                slider.ValueChanged += onChanged;
            }

            Register(slider, '\0');
            return slider;
        }

        public PixelTextField TextField(RectInt box, string text = "", PixelTextFieldOptions options = default, Action<string> onSubmit = null)
        {
            PixelTextField field = PixelTextField.Create(kit, parent, box, text, options);
            if (onSubmit != null)
            {
                field.Submitted += onSubmit;
            }

            Register(field, '\0');
            return field;
        }

        public PixelTabControl Tabs(RectInt box, params string[] titles)
        {
            PixelTabControl tabs = PixelTabControl.Create(kit, parent, box, titles);
            Register(tabs, '\0');
            return tabs;
        }

        public PixelGroupBox GroupBox(RectInt box, string title)
        {
            return PixelGroupBox.Create(kit, parent, box, title);
        }

        public PixelProgressBar ProgressBar(RectInt box)
        {
            return PixelProgressBar.Create(kit, parent, box);
        }

        public PixelScrollText ScrollText(RectInt box, string text)
        {
            return PixelScrollText.Create(kit, parent, box, text);
        }

        public T WithTooltip<T>(T component, string text) where T : Component
        {
            kit.Tooltips.Attach(component.gameObject, text);
            return component;
        }

        public T WithCursor<T>(T component, PixelCursorShape shape) where T : Component
        {
            PixelCursorRegion.Attach(component.gameObject, kit.Cursor, shape);
            return component;
        }

        public void Focus(IPixelFocusable focusable)
        {
            scope.InitialFocus = focusable;
        }

        private void Register(IPixelFocusable focusable, char ownKey)
        {
            if (scope == null)
            {
                return;
            }

            scope.Add(focusable);
            if (ownKey != '\0')
            {
                scope.AddMnemonic(ownKey, focusable);
            }

            if (pendingLabelKey.Key != '\0')
            {
                scope.AddMnemonic(pendingLabelKey.Key, focusable);
                pendingLabelKey.Key = '\0';
            }
        }

        private Sprite PanelSprite(PixelPanel panel)
        {
            PixelUiSprites sprites = kit.Sprites;
            switch (panel)
            {
                case PixelPanel.Sunken:
                    return sprites.PanelSunken;
                case PixelPanel.SunkenFace:
                    return sprites.PanelSunkenFace;
                case PixelPanel.ThinSunken:
                    return sprites.PanelThinSunken;
                case PixelPanel.Window:
                    return sprites.WindowFrame;
                case PixelPanel.Group:
                    return sprites.GroupBox;
                case PixelPanel.Tooltip:
                    return sprites.TooltipFrame;
                case PixelPanel.Menu:
                    return sprites.MenuFrame;
                case PixelPanel.Taskbar:
                    return sprites.Taskbar;
                default:
                    return sprites.PanelRaised;
            }
        }

        private sealed class MnemonicSlot
        {
            public char Key;
        }
    }
}
