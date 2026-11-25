using UnityEngine;
using DG.Tweening;

/// <summary>
/// 고정 앱 목록에서 마우스가 올라간 항목으로 강조 셀을 옮긴다.
/// 셀과 항목은 같은 부모, 같은 앵커/크기를 쓴다고 가정한다.
/// </summary>
public class StartMenuHoverCell : MonoBehaviour
{
    public RectTransform cell;
    public CanvasGroup cellGroup;
    public float moveDuration = 0.12f;
    public float fadeDuration = 0.1f;

    RectTransform current;
    Tween moveTween;
    Tween fadeTween;

    void Awake()
    {
        cellGroup.alpha = 0f;
    }

    void OnDestroy()
    {
        moveTween?.Kill();
        fadeTween?.Kill();
    }

    public void Enter(RectTransform item)
    {
        bool wasHidden = current == null && cellGroup.alpha < 0.01f;
        current = item;

        moveTween?.Kill();
        if (wasHidden)
            cell.anchoredPosition = item.anchoredPosition;
        else
            moveTween = DOTween.To(() => cell.anchoredPosition, v => cell.anchoredPosition = v, item.anchoredPosition, moveDuration)
                .SetEase(Ease.OutCubic).SetLink(gameObject);

        FadeTo(1f);
    }

    public void Exit(RectTransform item)
    {
        if (current != item) return;
        current = null;
        FadeTo(0f);
    }

    void FadeTo(float alpha)
    {
        fadeTween?.Kill();
        fadeTween = DOTween.To(() => cellGroup.alpha, v => cellGroup.alpha = v, alpha, fadeDuration).SetLink(gameObject);
    }
}
