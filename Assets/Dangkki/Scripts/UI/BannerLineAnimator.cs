using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class BannerLineAnimator : MonoBehaviour
{
    [Serializable]
    public class Word
    {
        public Graphic graphic;
        public float hideDelay;
        public float showDelay;
    }

    [Serializable]
    public class Line
    {
        public Image image;
        public float drawDelay;
        public float drawDuration = 0.5f;
        public float eraseDelay;
        public float eraseDuration = 0.5f;
    }

    [Header("Targets")]
    public Word[] words;
    public Line[] lines;
    public Graphic[] sparks;

    [Header("Timing")]
    public float startHold = 1.8f;
    public float lineHold = 9f;
    public float endHold = 0.5f;
    public float wordFadeDuration = 0.25f;
    public float wordRiseDistance = 30f;
    public float wordRiseDuration = 0.45f;

    [Header("Erase highlight")]
    public Color eraseColor = new Color(0.85f, 0.85f, 0.85f, 1f);

    public bool playOnEnable = true;
    public bool unscaledTime;

    Sequence sequence;
    Vector2[] wordBasePos;
    float[] wordBaseAlpha;
    Color[] lineBaseColor;

    void Awake()
    {
        wordBasePos = new Vector2[words.Length];
        wordBaseAlpha = new float[words.Length];
        for (int i = 0; i < words.Length; i++)
        {
            wordBasePos[i] = words[i].graphic.rectTransform.anchoredPosition;
            wordBaseAlpha[i] = words[i].graphic.color.a;
        }

        lineBaseColor = new Color[lines.Length];
        for (int i = 0; i < lines.Length; i++)
            lineBaseColor[i] = lines[i].image.color;
    }

    void OnEnable()
    {
        if (playOnEnable) Play();
    }

    void OnDisable()
    {
        sequence?.Kill();
    }

    public void Play()
    {
        sequence?.Kill();
        ResetState();
        sequence = BuildSequence().SetLoops(-1).SetUpdate(unscaledTime).SetLink(gameObject);
    }

    void ResetState()
    {
        for (int i = 0; i < words.Length; i++)
        {
            words[i].graphic.rectTransform.anchoredPosition = wordBasePos[i];
            SetAlpha(words[i].graphic, wordBaseAlpha[i]);
        }

        for (int i = 0; i < lines.Length; i++)
        {
            lines[i].image.fillOrigin = (int)Image.OriginHorizontal.Left;
            lines[i].image.fillAmount = 0f;
            lines[i].image.color = lineBaseColor[i];
        }

        foreach (var s in sparks) SetAlpha(s, 0f);
    }

    Sequence BuildSequence()
    {
        var seq = DOTween.Sequence();

        float t = startHold;

        float drawEnd = t;
        for (int i = 0; i < words.Length; i++)
        {
            var w = words[i];
            seq.Insert(t + w.hideDelay, Fade(w.graphic, wordBaseAlpha[i], 0f, wordFadeDuration).SetEase(Ease.InQuad));
            drawEnd = Mathf.Max(drawEnd, t + w.hideDelay + wordFadeDuration);
        }

        foreach (var line in lines)
        {
            float at = t + line.drawDelay;
            seq.InsertCallback(at, () => line.image.fillOrigin = (int)Image.OriginHorizontal.Left);
            seq.Insert(at, Fill(line.image, 0f, 1f, line.drawDuration).SetEase(Ease.OutCubic));
            drawEnd = Mathf.Max(drawEnd, at + line.drawDuration);
        }

        for (int i = 0; i < sparks.Length; i++)
        {
            float at = t + 0.05f * i;
            seq.Insert(at, Fade(sparks[i], 0f, 1f, 0.08f));
            seq.Insert(at + 0.3f, Fade(sparks[i], 1f, 0f, 0.15f));
        }

        t = drawEnd + lineHold;

        float eraseEnd = t;
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            Color baseColor = lineBaseColor[i];
            float at = t + line.eraseDelay;
            seq.InsertCallback(at, () => line.image.fillOrigin = (int)Image.OriginHorizontal.Right);
            seq.Insert(at, Tint(line.image, baseColor, eraseColor, 0.1f));
            seq.Insert(at, Fill(line.image, 1f, 0f, line.eraseDuration).SetEase(Ease.InCubic));
            seq.InsertCallback(at + line.eraseDuration, () => line.image.color = baseColor);
            eraseEnd = Mathf.Max(eraseEnd, at + line.eraseDuration);
        }

        for (int i = 0; i < sparks.Length; i++)
        {
            float at = t + 0.1f + 0.07f * i;
            seq.Insert(at, Fade(sparks[i], 0f, 1f, 0.05f));
            seq.Insert(at + 0.25f, Fade(sparks[i], 1f, 0f, 0.1f));
        }

        t = eraseEnd;
        float showEnd = t;
        for (int i = 0; i < words.Length; i++)
        {
            var w = words[i];
            var rt = w.graphic.rectTransform;
            Vector2 basePos = wordBasePos[i];
            Vector2 from = basePos + Vector2.down * wordRiseDistance;
            float at = t + w.showDelay;

            seq.Insert(at, DOTween.To(() => from, v => rt.anchoredPosition = v, basePos, wordRiseDuration).SetEase(Ease.OutCubic));
            seq.Insert(at, Fade(w.graphic, 0f, wordBaseAlpha[i], wordRiseDuration * 0.6f));
            showEnd = Mathf.Max(showEnd, at + wordRiseDuration);
        }

        seq.InsertCallback(showEnd + endHold, () => { });
        return seq;
    }

    static Tween Fade(Graphic g, float from, float to, float duration)
    {
        return DOTween.To(() => from, a => SetAlpha(g, a), to, duration);
    }

    static Tween Fill(Image img, float from, float to, float duration)
    {
        return DOTween.To(() => from, v => img.fillAmount = v, to, duration);
    }

    static Tween Tint(Graphic g, Color from, Color to, float duration)
    {
        return DOTween.To(() => from, c => g.color = c, to, duration);
    }

    static void SetAlpha(Graphic g, float a)
    {
        var c = g.color;
        c.a = a;
        g.color = c;
    }
}
