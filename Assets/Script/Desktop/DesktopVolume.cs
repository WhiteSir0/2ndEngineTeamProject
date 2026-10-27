using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
[DefaultExecutionOrder(100)]
public sealed class DesktopVolume : MonoBehaviour
{
    private const string HiddenClass = "volume-popup-hidden";

    [SerializeField] private AudioMixer mixer;

    private UIDocument document;
    private VisualElement root;
    private VisualElement popup;
    private Button volumeButton;
    private Button closeButton;
    private Slider mainVolume;
    private Slider musicVolume;
    private Slider sfxVolume;
    private Label mainValue;
    private Label musicValue;
    private Label sfxValue;

    private void Awake()
    {
        document = GetComponent<UIDocument>();
    }

    private void OnEnable()
    {
        root = document.rootVisualElement;
        popup = root.Q("volumePopup");
        volumeButton = root.Q<Button>("volumeButton");
        closeButton = root.Q<Button>("volumeCloseButton");
        mainVolume = root.Q<Slider>("mainVolume");
        musicVolume = root.Q<Slider>("musicVolume");
        sfxVolume = root.Q<Slider>("sfxVolume");
        mainValue = root.Q<Label>("mainVolumeValue");
        musicValue = root.Q<Label>("musicVolumeValue");
        sfxValue = root.Q<Label>("sfxVolumeValue");

        popup.AddToClassList(HiddenClass);
        ReadVolume("MainVolume", mainVolume, mainValue);
        ReadVolume("MusicVolume", musicVolume, musicValue);
        ReadVolume("SfxVolume", sfxVolume, sfxValue);
        volumeButton.clicked += TogglePopup;
        closeButton.clicked += ClosePopup;
        mainVolume.RegisterValueChangedCallback(OnMainVolumeChanged);
        musicVolume.RegisterValueChangedCallback(OnMusicVolumeChanged);
        sfxVolume.RegisterValueChangedCallback(OnSfxVolumeChanged);
        root.RegisterCallback<PointerDownEvent>(OnPointerDown);
        root.RegisterCallback<KeyDownEvent>(OnKeyDown);
    }

    private void OnDisable()
    {
        volumeButton.clicked -= TogglePopup;
        closeButton.clicked -= ClosePopup;
        mainVolume.UnregisterValueChangedCallback(OnMainVolumeChanged);
        musicVolume.UnregisterValueChangedCallback(OnMusicVolumeChanged);
        sfxVolume.UnregisterValueChangedCallback(OnSfxVolumeChanged);
        root.UnregisterCallback<PointerDownEvent>(OnPointerDown);
        root.UnregisterCallback<KeyDownEvent>(OnKeyDown);
    }

    private void TogglePopup()
    {
        bool opening = popup.ClassListContains(HiddenClass);
        popup.EnableInClassList(HiddenClass, !opening);

        if (opening)
            mainVolume.Focus();
    }

    private void OnPointerDown(PointerDownEvent evt)
    {
        if (!popup.worldBound.Contains(evt.position) && !volumeButton.worldBound.Contains(evt.position))
            ClosePopup();
    }

    private void OnKeyDown(KeyDownEvent evt)
    {
        if (evt.keyCode != KeyCode.Escape || popup.ClassListContains(HiddenClass))
            return;

        ClosePopup();
        volumeButton.Focus();
        evt.StopPropagation();
    }

    private void ClosePopup()
    {
        popup.AddToClassList(HiddenClass);
    }

    private void ReadVolume(string parameter, Slider slider, Label valueLabel)
    {
        mixer.GetFloat(parameter, out float decibels);
        float value = decibels <= -80f ? 0f : Mathf.Pow(10f, decibels / 20f) * 100f;
        slider.SetValueWithoutNotify(value);
        valueLabel.text = Mathf.RoundToInt(value) + "%";
    }

    private void SetVolume(string parameter, Label valueLabel, float value)
    {
        float decibels = value <= 0f ? -80f : Mathf.Log10(value / 100f) * 20f;
        mixer.SetFloat(parameter, decibels);
        valueLabel.text = Mathf.RoundToInt(value) + "%";
    }

    private void OnMainVolumeChanged(ChangeEvent<float> evt)
    {
        SetVolume("MainVolume", mainValue, evt.newValue);
    }

    private void OnMusicVolumeChanged(ChangeEvent<float> evt)
    {
        SetVolume("MusicVolume", musicValue, evt.newValue);
    }

    private void OnSfxVolumeChanged(ChangeEvent<float> evt)
    {
        SetVolume("SfxVolume", sfxValue, evt.newValue);
    }
}
