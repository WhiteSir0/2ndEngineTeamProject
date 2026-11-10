using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(Toggle))]
public class NeonToggle : MonoBehaviour
{
    public Image track;
    public RectTransform knob;
    public TMP_Text stateLabel;

    public Color onColor = new Color(0.07f, 0.96f, 0f);
    public Color offColor = new Color(0.55f, 0.55f, 0.55f);
    public float knobOnX = 82f;
    public float knobOffX = 6f;
    public float duration = 0.25f;

    public Toggle Toggle { get; private set; }

    void Awake()
    {
        Toggle = GetComponent<Toggle>();
        Toggle.onValueChanged.AddListener(_ => Refresh(false));
        Refresh(true);
    }

    public void SetIsOnWithoutNotify(bool value)
    {
        Toggle.SetIsOnWithoutNotify(value);
        Refresh(false);
    }

    void Refresh(bool instant)
    {
        bool on = Toggle.isOn;
        if (stateLabel != null) stateLabel.text = on ? "ON" : "OFF";

        knob.DOKill();
        track.DOKill();
        if (instant)
        {
            knob.anchoredPosition = new Vector2(on ? knobOnX : knobOffX, knob.anchoredPosition.y);
            track.color = on ? onColor : offColor;
            return;
        }

        knob.DOAnchorPosX(on ? knobOnX : knobOffX, duration).SetEase(Ease.OutBack).SetUpdate(true);
        track.DOColor(on ? onColor : offColor, duration).SetUpdate(true);
    }
}
