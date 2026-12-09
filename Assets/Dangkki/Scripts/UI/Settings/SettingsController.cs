using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using DG.Tweening;

public class SettingsController : MonoBehaviour
{
    const string MasterKey = "Settings.MasterVolume";
    const string BgmKey = "Settings.BgmVolume";
    const string SfxKey = "Settings.SfxVolume";
    const string WidthKey = "Settings.Width";
    const string HeightKey = "Settings.Height";
    const string FullscreenKey = "Settings.Fullscreen";

    [Header("Audio")]
    public AudioMixer mixer;
    public string masterParameter = "MainVolume";
    public string bgmParameter = "MusicVolume";
    public string sfxParameter = "SfxVolume";

    [Header("Volume")]
    public Slider masterSlider;
    public Slider bgmSlider;
    public Slider sfxSlider;
    public TMP_Text masterValue;
    public TMP_Text bgmValue;
    public TMP_Text sfxValue;

    [Header("Display")]
    public ResolutionSelector resolution;
    public NeonToggle fullscreen;

    [Header("Buttons")]
    public Button applyButton;
    public Button resetButton;
    public Button closeButton;
    public SettingsPanel panel;
    public Graphic applyFlash;

    void Start()
    {
        Bind(masterSlider, masterValue, masterParameter, MasterKey);
        Bind(bgmSlider, bgmValue, bgmParameter, BgmKey);
        Bind(sfxSlider, sfxValue, sfxParameter, SfxKey);

        var size = new Vector2Int(PlayerPrefs.GetInt(WidthKey, Screen.width), PlayerPrefs.GetInt(HeightKey, Screen.height));
        resolution.Select(size);
        fullscreen.SetIsOnWithoutNotify(PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1);

        applyButton.onClick.AddListener(ApplyDisplay);
        resetButton.onClick.AddListener(ResetToDefault);
        if (closeButton != null && panel != null) closeButton.onClick.AddListener(panel.Close);
    }

    void Bind(Slider slider, TMP_Text valueText, string parameter, string key)
    {
        slider.minValue = 0;
        slider.maxValue = 100;
        slider.wholeNumbers = true;
        slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(key, 100f));
        SetVolume(parameter, valueText, slider.value);

        slider.onValueChanged.AddListener(v =>
        {
            SetVolume(parameter, valueText, v);
            PlayerPrefs.SetFloat(key, v);
        });
    }

    void SetVolume(string parameter, TMP_Text valueText, float value)
    {
        float decibels = value <= 0f ? -80f : Mathf.Log10(value / 100f) * 20f;
        if (mixer != null) mixer.SetFloat(parameter, decibels);
        valueText.text = Mathf.RoundToInt(value).ToString();
    }

    public void ApplyDisplay()
    {
        var size = resolution.Current;
        bool full = fullscreen.Toggle.isOn;
        Screen.SetResolution(size.x, size.y, full ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);

        PlayerPrefs.SetInt(WidthKey, size.x);
        PlayerPrefs.SetInt(HeightKey, size.y);
        PlayerPrefs.SetInt(FullscreenKey, full ? 1 : 0);
        PlayerPrefs.Save();

        if (applyFlash != null)
        {
            applyFlash.DOKill();
            applyFlash.color = new Color(1f, 1f, 1f, 0.8f);
            applyFlash.DOFade(0f, 0.4f).SetUpdate(true);
        }
    }

    public void ResetToDefault()
    {
        masterSlider.value = 100;
        bgmSlider.value = 100;
        sfxSlider.value = 100;
        resolution.Select(new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height));
        fullscreen.Toggle.isOn = true;
    }
}
