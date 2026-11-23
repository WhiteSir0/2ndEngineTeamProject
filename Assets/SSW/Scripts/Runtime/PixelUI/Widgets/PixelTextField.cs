using System;
using SSW.Core.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public struct PixelTextFieldOptions
    {
        public bool Password { get; set; }
        public int CharacterLimit { get; set; }
        public string Placeholder { get; set; }
        public bool ReadOnly { get; set; }
    }

    public sealed class PixelTextField : MonoBehaviour, IPixelFocusable
    {
        public const int PreferredHeight = 20;

        private const int BorderX = 3;
        private const int BorderY = 2;
        private const float CaretBlinkRate = 0.53f;
        private const char PasswordCharacter = '*';

        private IUiSoundPlayer sound;
        private PixelUiSprites sprites;
        private TMP_InputField input;
        private Image frame;
        private TextMeshProUGUI text;
        private Color textColor;
        private Color disabledColor;

        public event Action<string> Submitted;
        public event Action<string> ValueChanged;

        public TMP_InputField Input => input;
        public Selectable Selectable => input;
        public bool CapturesTyping => true;
        public bool IsTabStop => true;

        public string Text
        {
            get => input.text;
            set => input.SetTextWithoutNotify(value);
        }

        public bool Interactable
        {
            get => input.interactable;
            set
            {
                input.interactable = value;
                frame.sprite = value ? sprites.PanelSunken : sprites.PanelSunkenFace;
                text.color = value ? textColor : disabledColor;
            }
        }

        public static PixelTextField Create(PixelKit kit, Transform parent, RectInt box, string initialText, PixelTextFieldOptions options)
        {
            RectTransform rect = PixelNode.CreateInactive("TextField", parent);
            PixelNode.Place(rect, box);
            Image frameImage = PixelNode.AddImage(rect, kit.Sprites.PanelSunken, Color.white, true);

            RectTransform viewport = PixelNode.Create("Viewport", rect);
            PixelNode.Stretch(viewport, BorderX, BorderY, BorderX, BorderY);
            viewport.gameObject.AddComponent<RectMask2D>();

            TMP_FontAsset font = kit.Theme.Fonts.Regular;
            int size = PixelFonts.RegularSize;
            PixelFontMetrics metrics = PixelText.Metrics(font, size);
            int textTop = Mathf.Max(0, (box.height - BorderY * 2 - metrics.LineHeight) / 2);

            TextMeshProUGUI value = PixelText.Create("Text", viewport, font, size, kit.Palette.Text);
            PlaceInViewport(value.rectTransform, textTop, metrics);

            TextMeshProUGUI placeholder = null;
            if (!string.IsNullOrEmpty(options.Placeholder))
            {
                placeholder = PixelText.Create("Placeholder", viewport, font, size, kit.Palette.DisabledText);
                PlaceInViewport(placeholder.rectTransform, textTop, metrics);
                placeholder.text = options.Placeholder;
            }

            TMP_InputField field = rect.gameObject.AddComponent<TMP_InputField>();
            field.textViewport = viewport;
            field.textComponent = value;
            field.placeholder = placeholder;
            field.fontAsset = font;
            field.pointSize = size;
            field.transition = Selectable.Transition.None;
            field.targetGraphic = frameImage;
            field.navigation = new Navigation { mode = Navigation.Mode.Explicit };
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.contentType = options.Password ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard;
            field.asteriskChar = PasswordCharacter;
            field.characterLimit = Mathf.Max(0, options.CharacterLimit);
            field.richText = false;
            field.readOnly = options.ReadOnly;
            field.caretWidth = 1;
            field.customCaretColor = true;
            field.caretColor = kit.Palette.Text;
            field.caretBlinkRate = CaretBlinkRate;
            field.selectionColor = kit.Palette.TextFieldSelection;
            field.onFocusSelectAll = true;
            field.restoreOriginalTextOnEscape = true;
            field.SetTextWithoutNotify(initialText ?? string.Empty);

            PixelTextField textField = rect.gameObject.AddComponent<PixelTextField>();
            textField.sound = kit.Sound;
            textField.sprites = kit.Sprites;
            textField.input = field;
            textField.frame = frameImage;
            textField.text = value;
            textField.textColor = kit.Palette.Text;
            textField.disabledColor = kit.Palette.DisabledText;
            field.onValueChanged.AddListener(textField.HandleValueChanged);
            field.onSubmit.AddListener(textField.HandleSubmit);
            PixelCursorRegion.Attach(rect.gameObject, kit.Cursor, PixelCursorShape.Text);
            rect.gameObject.SetActive(true);
            return textField;
        }

        public bool HandleCommand(PixelKeyCommand command)
        {
            return command != PixelKeyCommand.Submit;
        }

        public void OnMnemonic()
        {
        }

        private static void PlaceInViewport(RectTransform rect, int top, PixelFontMetrics metrics)
        {
            PixelNode.Stretch(rect, 1, top, 1, 0);
            rect.anchoredPosition += new Vector2(0f, metrics.AscenderFraction);
        }

        private void HandleValueChanged(string value)
        {
            sound.Play(UiSound.KeyPress);
            ValueChanged?.Invoke(value);
        }

        private void HandleSubmit(string value)
        {
            Submitted?.Invoke(value);
        }
    }
}
