using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class CardTitle
    {
        private const int Right = 5;
        private const int LowBottom = 44;
        private const int RestTop = 96;
        private const int NameHeight = 14;
        private const int RuleTop = NameHeight + 1;
        private const int RuleHeight = 2;
        private const int RuleExtend = 36;
        private const int RuleSegments = 4;
        private const int TimerTop = RuleTop + RuleHeight + 1;
        private const int TimerHeight = 10;
        private const int Height = TimerTop + TimerHeight;
        private const float SlideSeconds = 0.28f;
        private const float RiseAt = 1.25f;
        private const float RiseSeconds = 0.35f;
        private const float FadeSeconds = 0.3f;
        private const int MoveSteps = 8;
        private const int FadeSteps = 4;

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly CanvasGroup group;
        private readonly PixelLabel name;
        private readonly PixelLabel timer;
        private readonly Image[] rule = new Image[RuleSegments];
        private TitleState state;
        private int width;
        private float time;
        private float fadeFrom;
        private Vector2Int shownAt;
        private int shownTenth;
        private int shownFadeStep;

        public CardTitle(Playfield field)
        {
            this.field = field;
            PixelTheme theme = field.Ui.Theme;
            root = PixelNode.Create("CardTitle", field.Ui.Layer(PixelLayer.Taskbar));
            group = root.gameObject.AddComponent<CanvasGroup>();
            for (int i = 0; i < RuleSegments; i++)
            {
                rule[i] = PixelNode.CreateImage("Rule", root, new RectInt(0, RuleTop, 0, RuleHeight), theme.Ui.White, Color.white);
            }

            name = CreateLabel(theme, PixelFontStyle.Bold, theme.Palette.Highlight);
            timer = CreateLabel(theme, PixelFontStyle.Small, theme.Palette.Light);
            root.gameObject.SetActive(false);
        }

        private enum TitleState
        {
            Hidden,
            Shown,
            Fading
        }

        public void Show(string text, Color accent, float seconds)
        {
            name.SetText(text);
            width = name.TextWidth + RuleExtend;
            PixelNode.Place(root, 0, 0, width, Height);
            PixelNode.Place(name.Box, 0, 0, width, NameHeight);
            PixelNode.Place(timer.Box, 0, TimerTop, width, TimerHeight);
            PlaceRule(accent);
            state = TitleState.Shown;
            time = 0f;
            shownAt = new Vector2Int(int.MinValue, int.MinValue);
            shownTenth = -1;
            shownFadeStep = 0;
            group.alpha = 1f;
            root.SetAsLastSibling();
            root.gameObject.SetActive(true);
            SetRemaining(seconds);
            name.Relayout();
            timer.Relayout();
            Apply();
        }

        public void SetRemaining(float seconds)
        {
            int tenth = BossCardTexts.TimerTenthIndex(seconds);
            if (tenth == shownTenth)
            {
                return;
            }

            shownTenth = tenth;
            timer.SetText(BossCardTexts.TimerText(tenth));
        }

        public void Tick(float deltaTime)
        {
            if (state == TitleState.Hidden)
            {
                return;
            }

            time += deltaTime;
            if (state == TitleState.Fading && time - fadeFrom >= FadeSeconds)
            {
                Hide();
                return;
            }

            Apply();
        }

        public void Finish()
        {
            if (state != TitleState.Shown)
            {
                return;
            }

            state = TitleState.Fading;
            fadeFrom = time;
        }

        public void Hide()
        {
            state = TitleState.Hidden;
            root.gameObject.SetActive(false);
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }

        private void Apply()
        {
            Rect area = field.World.Area;
            float slide = PixelEasing.Evaluate(PixelEase.OutCubic, PixelEasing.Quantize(Mathf.Clamp01(time / SlideSeconds), MoveSteps));
            float rise = PixelEasing.Evaluate(PixelEase.InOutCubic, PixelEasing.Quantize(Mathf.Clamp01((time - RiseAt) / RiseSeconds), MoveSteps));
            int restX = Mathf.RoundToInt(area.xMax) - Right - width;
            int lowY = Mathf.RoundToInt(area.yMax) - LowBottom - Height;
            int highY = Mathf.RoundToInt(area.yMin) + RestTop;
            Vector2Int at = new Vector2Int(restX + Mathf.RoundToInt((1f - slide) * (width + Right)), Mathf.RoundToInt(Mathf.Lerp(lowY, highY, rise)));
            if (at != shownAt)
            {
                shownAt = at;
                PixelNode.Move(root, at);
            }

            if (state != TitleState.Fading)
            {
                return;
            }

            float fade = PixelEasing.Quantize(Mathf.Clamp01((time - fadeFrom) / FadeSeconds), FadeSteps);
            int step = Mathf.RoundToInt(fade * FadeSteps);
            if (step != shownFadeStep)
            {
                shownFadeStep = step;
                group.alpha = 1f - fade;
            }
        }

        private void PlaceRule(Color accent)
        {
            int segment = width / RuleSegments;
            for (int i = 0; i < RuleSegments; i++)
            {
                int x = i * segment;
                int span = i == RuleSegments - 1 ? width - x : segment;
                PixelNode.Place(rule[i].rectTransform, x, RuleTop, span, RuleHeight);
                rule[i].color = new Color(accent.r, accent.g, accent.b, (i + 1) / (float)RuleSegments);
            }
        }

        private PixelLabel CreateLabel(PixelTheme theme, PixelFontStyle font, Color color)
        {
            PixelLabelStyle style = PixelLabelStyle.Of(theme, font, color, PixelTextAlign.Right, PixelTextVertical.Middle);
            style.ShadowColor = Color.black;
            PixelLabel label = PixelLabel.Create(root, new RectInt(0, 0, 0, 0), style, string.Empty, false);
            label.SetEmbossed(true);
            return label;
        }
    }
}
