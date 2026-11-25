using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 고정 앱 항목. 마우스가 올라오면 부모의 StartMenuHoverCell에 알린다.
/// </summary>
public class StartMenuPinnedItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    StartMenuHoverCell hoverCell;
    RectTransform rect;

    void Awake()
    {
        rect = (RectTransform)transform;
        hoverCell = GetComponentInParent<StartMenuHoverCell>();
    }

    void OnDisable()
    {
        if (hoverCell) hoverCell.Exit(rect);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverCell) hoverCell.Enter(rect);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoverCell) hoverCell.Exit(rect);
    }
}
