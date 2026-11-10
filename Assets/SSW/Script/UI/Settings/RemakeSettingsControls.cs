using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public sealed class RemakeSettingsControls : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider[] volumes;
    [SerializeField] private TMP_Text[] values;
    [SerializeField] private Button previousResolution;
    [SerializeField] private Button nextResolution;
    [SerializeField] private TMP_Text resolutionLabel;
    [SerializeField] private TMP_Text aspectLabel;
    [SerializeField] private Toggle fullscreen;
    [SerializeField] private RectTransform knob;
    [SerializeField] private TMP_Text fullscreenLabel;
    [SerializeField] private Button apply;
    [SerializeField] private Button reset;
    [SerializeField] private Button close;
    [SerializeField] private TMP_Text status;
    public event System.Action CloseRequested;
    private static readonly string[] VolumeKeys = { "Settings.MasterVolume", "Settings.BgmVolume", "Settings.SfxVolume" };
    private static readonly string[] Parameters = { "MainVolume", "MusicVolume", "SfxVolume" };
    private readonly List<Vector2Int> resolutions = new List<Vector2Int>();
    private readonly float[] savedVolumes = new float[3];
    private Vector2Int savedResolution;
    private bool savedFullscreen;
    private int resolutionIndex;
    private bool loaded;
    private Vector2 resolutionPosition;

    private void Awake()
    {
        resolutionPosition = resolutionLabel.rectTransform.anchoredPosition;
        foreach (Resolution resolution in Screen.resolutions)
            AddResolution(new Vector2Int(resolution.width, resolution.height));
        AddResolution(new Vector2Int(Screen.width, Screen.height));
        AddResolution(new Vector2Int(1280, 720));
        AddResolution(new Vector2Int(1600, 900));
        AddResolution(new Vector2Int(1920, 1080));
        resolutions.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
        volumes[0].onValueChanged.AddListener(OnMainVolume);
        volumes[1].onValueChanged.AddListener(OnMusicVolume);
        volumes[2].onValueChanged.AddListener(OnSfxVolume);
        fullscreen.onValueChanged.AddListener(OnFullscreen);
        previousResolution.onClick.AddListener(PreviousResolution);
        nextResolution.onClick.AddListener(NextResolution);
        apply.onClick.AddListener(Apply);
        reset.onClick.AddListener(ResetValues);
        close.onClick.AddListener(RequestClose);
    }

    public void Load()
    {
        for (int i = 0; i < volumes.Length; i++)
        {
            savedVolumes[i] = Mathf.Clamp(PlayerPrefs.GetFloat(VolumeKeys[i], 100f), 0f, 100f);
            volumes[i].SetValueWithoutNotify(savedVolumes[i]);
            UpdateVolume(i, savedVolumes[i]);
        }
        savedResolution = new Vector2Int(PlayerPrefs.GetInt("Settings.Width", Screen.width), PlayerPrefs.GetInt("Settings.Height", Screen.height));
        savedFullscreen = PlayerPrefs.GetInt("Settings.Fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        SelectResolution(savedResolution);
        savedResolution = resolutions[resolutionIndex];
        fullscreen.SetIsOnWithoutNotify(savedFullscreen);
        RefreshFullscreen(true);
        loaded = true;
        RefreshStatus();
    }

    public void Discard()
    {
        if (!loaded)
            return;
        for (int i = 0; i < savedVolumes.Length; i++)
            SetMixerVolume(i, savedVolumes[i]);
    }

    private void AddResolution(Vector2Int size)
    {
        if (size.x >= 960 && size.y >= 540 && !resolutions.Contains(size))
            resolutions.Add(size);
    }

    private void SelectResolution(Vector2Int size)
    {
        int closest = 0;
        long distance = long.MaxValue;
        for (int i = 0; i < resolutions.Count; i++)
        {
            long next = System.Math.Abs((long)resolutions[i].x - size.x) + System.Math.Abs((long)resolutions[i].y - size.y);
            if (next < distance)
            {
                closest = i;
                distance = next;
            }
        }
        resolutionIndex = closest;
        RefreshResolution();
    }

    private void PreviousResolution()
    {
        resolutionIndex--;
        RefreshResolution(-1);
        RefreshStatus();
    }

    private void NextResolution()
    {
        resolutionIndex++;
        RefreshResolution(1);
        RefreshStatus();
    }

    private void RefreshResolution(int direction = 0)
    {
        Vector2Int size = resolutions[resolutionIndex];
        resolutionLabel.text = size.x + " x " + size.y;
        int a = size.x;
        int b = size.y;
        while (b != 0)
        {
            int remainder = a % b;
            a = b;
            b = remainder;
        }
        aspectLabel.text = size.x / a + ":" + size.y / a;
        previousResolution.interactable = resolutionIndex > 0;
        nextResolution.interactable = resolutionIndex < resolutions.Count - 1;
        resolutionLabel.rectTransform.DOKill();
        resolutionLabel.DOKill();
        resolutionLabel.rectTransform.anchoredPosition = resolutionPosition;
        resolutionLabel.alpha = 1f;
        if (direction != 0)
        {
            resolutionLabel.rectTransform.anchoredPosition += Vector2.right * 40f * direction;
            resolutionLabel.alpha = 0f;
            resolutionLabel.rectTransform.DOAnchorPos(resolutionPosition, 0.25f).SetEase(Ease.OutCubic).SetUpdate(true);
            resolutionLabel.DOFade(1f, 0.2f).SetUpdate(true);
        }
    }

    private void OnMainVolume(float value) { UpdateVolume(0, value); RefreshStatus(); }
    private void OnMusicVolume(float value) { UpdateVolume(1, value); RefreshStatus(); }
    private void OnSfxVolume(float value) { UpdateVolume(2, value); RefreshStatus(); }
    private void OnFullscreen(bool value) { RefreshFullscreen(); RefreshStatus(); }

    private void UpdateVolume(int index, float value)
    {
        values[index].text = Mathf.RoundToInt(value) + "%";
        SetMixerVolume(index, value);
    }

    private void SetMixerVolume(int index, float value)
    {
        mixer.SetFloat(Parameters[index], value <= 0f ? -80f : Mathf.Log10(value / 100f) * 20f);
    }

    private void RefreshFullscreen(bool instant = false)
    {
        fullscreenLabel.text = fullscreen.isOn ? "켜짐" : "꺼짐";
        float x = fullscreen.isOn ? 82f : 6f;
        Color color = fullscreen.isOn ? new Color(0.12f, 0.94f, 0.02f) : new Color(0.52f, 0.54f, 0.52f);
        knob.DOKill();
        fullscreen.targetGraphic.DOKill();
        if (instant)
        {
            knob.anchoredPosition = new Vector2(x, -4f);
            fullscreen.targetGraphic.color = color;
        }
        else
        {
            knob.DOAnchorPosX(x, 0.25f).SetEase(Ease.OutBack).SetUpdate(true);
            fullscreen.targetGraphic.DOColor(color, 0.25f).SetUpdate(true);
        }
    }

    private void RefreshStatus()
    {
        bool changed = savedFullscreen != fullscreen.isOn || savedResolution != resolutions[resolutionIndex];
        for (int i = 0; i < savedVolumes.Length; i++)
            changed |= !Mathf.Approximately(savedVolumes[i], volumes[i].value);
        apply.interactable = changed;
        apply.image.color = changed ? new Color(0.12f, 0.94f, 0.02f) : new Color(0.65f, 0.68f, 0.63f);
        status.text = changed ? "저장하지 않은 변경 사항" : "변경 사항 없음";
    }

    private void Apply()
    {
        for (int i = 0; i < volumes.Length; i++)
        {
            savedVolumes[i] = volumes[i].value;
            PlayerPrefs.SetFloat(VolumeKeys[i], savedVolumes[i]);
        }
        savedResolution = resolutions[resolutionIndex];
        savedFullscreen = fullscreen.isOn;
        PlayerPrefs.SetInt("Settings.Width", savedResolution.x);
        PlayerPrefs.SetInt("Settings.Height", savedResolution.y);
        PlayerPrefs.SetInt("Settings.Fullscreen", savedFullscreen ? 1 : 0);
        PlayerPrefs.Save();
#if !UNITY_EDITOR
        Screen.SetResolution(savedResolution.x, savedResolution.y, savedFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
#endif
        RefreshStatus();
    }

    private void ResetValues()
    {
        for (int i = 0; i < volumes.Length; i++)
        {
            volumes[i].SetValueWithoutNotify(100f);
            UpdateVolume(i, 100f);
        }
        SelectResolution(new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height));
        fullscreen.SetIsOnWithoutNotify(true);
        RefreshFullscreen();
        RefreshStatus();
    }

    private void RequestClose()
    {
        CloseRequested?.Invoke();
    }

    private void OnDisable()
    {
        resolutionLabel.rectTransform.DOKill();
        resolutionLabel.DOKill();
        knob.DOKill();
        fullscreen.targetGraphic.DOKill();
    }

    private void OnDestroy()
    {
        volumes[0].onValueChanged.RemoveListener(OnMainVolume);
        volumes[1].onValueChanged.RemoveListener(OnMusicVolume);
        volumes[2].onValueChanged.RemoveListener(OnSfxVolume);
        fullscreen.onValueChanged.RemoveListener(OnFullscreen);
        previousResolution.onClick.RemoveListener(PreviousResolution);
        nextResolution.onClick.RemoveListener(NextResolution);
        apply.onClick.RemoveListener(Apply);
        reset.onClick.RemoveListener(ResetValues);
        close.onClick.RemoveListener(RequestClose);
    }
}
