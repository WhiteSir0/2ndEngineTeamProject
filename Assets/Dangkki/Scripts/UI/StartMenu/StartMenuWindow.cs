using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// START 메뉴 창을 켜고 끄는 연출.
/// 켜질 때: 가로선이 그어진 뒤 위아래로 펼쳐지고, 내용이 차례로 나타난다.
/// 꺼질 때: 내용이 사라지고 가로선으로 접힌 뒤 선이 사라진다.
/// </summary>
public class StartMenuWindow : MonoBehaviour
{
    [Header("Window")]
    public RectTransform window;
    public CanvasGroup windowGroup;
    public CanvasGroup shadowGroup;
    public CanvasGroup outerMarksGroup;
    public CanvasGroup geometryGroup;
    public CanvasGroup[] sections;

    [Header("Controls")]
    public Button startButton;
    public CanvasGroup startActiveCell;
    public Button dismissButton;

    [Header("Behaviour")]
    public bool openOnStart = true;
    public bool closeOnEscape = true;

    [Header("Timing")]
    public float lineDuration = 0.16f;
    public float expandDuration = 0.28f;
    public float sectionDuration = 0.22f;
    public float sectionStagger = 0.045f;
    public float sectionSlide = 14f;
    public float closeDuration = 0.14f;
    public float lineThickness = 2f;

    public bool IsOpen { get; private set; }

    Sequence seq;
    RectTransform[] sectionRects;
    Vector2[] sectionHome;

    float LineScale => lineThickness / Mathf.Max(1f, window.rect.height);

    void Awake()
    {
        sectionRects = new RectTransform[sections.Length];
        sectionHome = new Vector2[sections.Length];
        for (int i = 0; i < sections.Length; i++)
        {
            sectionRects[i] = (RectTransform)sections[i].transform;
            sectionHome[i] = sectionRects[i].anchoredPosition;
        }

        startButton.onClick.AddListener(Toggle);
        dismissButton.onClick.AddListener(Close);
        SetClosedInstant();
    }

    void Start()
    {
        if (openOnStart) Open();
    }

    void OnDestroy()
    {
        seq?.Kill();
        if (startButton) startButton.onClick.RemoveListener(Toggle);
        if (dismissButton) dismissButton.onClick.RemoveListener(Close);
    }

    void Update()
    {
        if (IsOpen && closeOnEscape && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;
        seq?.Kill();

        dismissButton.gameObject.SetActive(true);
        windowGroup.blocksRaycasts = true;
        windowGroup.interactable = true;

        // 완전히 닫힌 상태에서 시작할 때만 선 두께로 맞춘다 (닫히는 도중이면 그 지점에서 이어감)
        if (window.localScale.x < 0.01f)
            window.localScale = new Vector3(0f, LineScale, 1f);

        for (int i = 0; i < sections.Length; i++)
        {
            if (sections[i].alpha < 0.01f)
                sectionRects[i].anchoredPosition = sectionHome[i] + Vector2.down * sectionSlide;
        }

        seq = DOTween.Sequence().SetLink(gameObject);
        seq.Append(Fade(windowGroup, 1f, 0.04f));
        seq.Join(Fade(startActiveCell, 1f, 0.1f));
        seq.Join(window.DOScaleX(1f, lineDuration).SetEase(Ease.OutCubic));
        seq.Append(window.DOScaleY(1f, expandDuration).SetEase(Ease.OutExpo));
        seq.Join(Fade(shadowGroup, 1f, expandDuration));
        seq.Join(Fade(geometryGroup, 1f, expandDuration).SetEase(Ease.InQuad));

        float t = lineDuration + expandDuration * 0.45f;
        for (int i = 0; i < sections.Length; i++)
        {
            float at = t + i * sectionStagger;
            seq.Insert(at, Fade(sections[i], 1f, sectionDuration));
            seq.Insert(at, Move(sectionRects[i], sectionHome[i], sectionDuration).SetEase(Ease.OutCubic));
        }

        // 바깥 표식은 깜빡이며 켜진다
        seq.Insert(t, Fade(outerMarksGroup, 1f, 0.04f));
        seq.Insert(t + 0.04f, Fade(outerMarksGroup, 0.25f, 0.04f));
        seq.Insert(t + 0.08f, Fade(outerMarksGroup, 1f, 0.1f));
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        seq?.Kill();

        dismissButton.gameObject.SetActive(false);
        windowGroup.blocksRaycasts = false;
        windowGroup.interactable = false;

        seq = DOTween.Sequence().SetLink(gameObject);
        float contentOut = closeDuration * 0.6f;
        seq.Append(Fade(outerMarksGroup, 0f, contentOut));
        seq.Join(Fade(geometryGroup, 0f, contentOut));
        for (int i = 0; i < sections.Length; i++)
            seq.Join(Fade(sections[i], 0f, contentOut));

        seq.Append(window.DOScaleY(LineScale, closeDuration).SetEase(Ease.InCubic));
        seq.Join(Fade(shadowGroup, 0f, closeDuration));
        seq.Append(window.DOScaleX(0f, closeDuration * 0.8f).SetEase(Ease.InCubic));
        seq.Join(Fade(startActiveCell, 0f, closeDuration * 0.8f));
        seq.Append(Fade(windowGroup, 0f, 0.02f));
    }

    void SetClosedInstant()
    {
        IsOpen = false;
        window.localScale = new Vector3(0f, LineScale, 1f);
        windowGroup.alpha = 0f;
        windowGroup.blocksRaycasts = false;
        windowGroup.interactable = false;
        shadowGroup.alpha = 0f;
        outerMarksGroup.alpha = 0f;
        geometryGroup.alpha = 0f;
        startActiveCell.alpha = 0f;
        for (int i = 0; i < sections.Length; i++) sections[i].alpha = 0f;
        dismissButton.gameObject.SetActive(false);
    }

    static Tween Fade(CanvasGroup group, float to, float duration)
    {
        return DOTween.To(() => group.alpha, v => group.alpha = v, to, duration);
    }

    static Tween Move(RectTransform rect, Vector2 to, float duration)
    {
        return DOTween.To(() => rect.anchoredPosition, v => rect.anchoredPosition = v, to, duration);
    }
}
