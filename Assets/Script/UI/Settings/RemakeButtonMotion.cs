using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class RemakeButtonMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private Button button;
    private bool pressed;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!button.IsInteractable() || eventData.button != PointerEventData.InputButton.Left)
            return;
        pressed = true;
        transform.DOKill();
        transform.DOScale(0.93f, 0.12f).SetEase(Ease.OutQuad).SetUpdate(true);
    }

    public void OnPointerUp(PointerEventData eventData) => Release();
    public void OnPointerExit(PointerEventData eventData) => Release();

    private void Release()
    {
        if (!pressed)
            return;
        pressed = false;
        transform.DOKill();
        transform.DOScale(1f, 0.24f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
        pressed = false;
    }
}
