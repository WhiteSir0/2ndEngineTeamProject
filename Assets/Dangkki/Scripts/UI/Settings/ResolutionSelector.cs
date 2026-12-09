using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ResolutionSelector : MonoBehaviour
{
    public Button prevButton;
    public Button nextButton;
    public TMP_Text label;
    public TMP_Text aspectLabel;
    public float slideDistance = 40f;

    public event Action<Vector2Int> Changed;

    readonly List<Vector2Int> options = new List<Vector2Int>();
    int index;
    Vector2 labelBasePos;

    public Vector2Int Current => options[index];

    void Awake()
    {
        labelBasePos = label.rectTransform.anchoredPosition;

        foreach (var r in Screen.resolutions)
        {
            var size = new Vector2Int(r.width, r.height);
            if (!options.Contains(size)) options.Add(size);
        }
        if (options.Count == 0) options.Add(new Vector2Int(Screen.width, Screen.height));
        options.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
        index = options.Count - 1;

        prevButton.onClick.AddListener(() => Step(-1));
        nextButton.onClick.AddListener(() => Step(1));
        Refresh(0);
    }

    public void Select(Vector2Int size)
    {
        int best = 0;
        long bestDiff = long.MaxValue;
        for (int i = 0; i < options.Count; i++)
        {
            long diff = Math.Abs((long)options[i].x * options[i].y - (long)size.x * size.y)
                        + Math.Abs(options[i].x - size.x);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                best = i;
            }
        }
        index = best;
        Refresh(0);
    }

    void Step(int dir)
    {
        index = (index + dir + options.Count) % options.Count;
        Refresh(dir);
        Changed?.Invoke(Current);
    }

    void Refresh(int dir)
    {
        var size = Current;
        label.text = $"{size.x} x {size.y}";
        if (aspectLabel != null) aspectLabel.text = "// " + Aspect(size);
        if (dir == 0) return;

        var rt = label.rectTransform;
        rt.DOKill();
        label.DOKill();
        Vector2 from = labelBasePos + Vector2.right * slideDistance * dir;
        rt.anchoredPosition = from;
        label.alpha = 0f;
        rt.DOAnchorPos(labelBasePos, 0.25f).SetEase(Ease.OutCubic).SetUpdate(true);
        label.DOFade(1f, 0.2f).SetUpdate(true);
    }

    static string Aspect(Vector2Int size)
    {
        int a = size.x, b = size.y;
        while (b != 0) (a, b) = (b, a % b);
        int w = size.x / a, h = size.y / a;
        if (w == 8 && h == 5) return "16:10";
        if (w == 64 && h == 27 || w == 43 && h == 18) return "21:9";
        return $"{w}:{h}";
    }
}
