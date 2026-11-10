using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class UIPressScale : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public float pressedScale = 0.93f;
    public float duration = 0.12f;

    Vector3 baseScale;
    bool pressed;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void OnDisable()
    {
        transform.DOKill();
        transform.localScale = baseScale;
        pressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pressed = true;
        transform.DOKill();
        transform.DOScale(baseScale * pressedScale, duration).SetEase(Ease.OutQuad);
    }

    public void OnPointerUp(PointerEventData eventData) => Release();

    public void OnPointerExit(PointerEventData eventData) => Release();

    void Release()
    {
        if (!pressed) return;
        pressed = false;
        transform.DOKill();
        transform.DOScale(baseScale, duration * 2f).SetEase(Ease.OutBack);
    }
}
