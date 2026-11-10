using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject menu;
    [SerializeField] private Button play;
    [SerializeField] private Button settings;
    [SerializeField] private RemakeSettingsPanel settingsPanel;
    [SerializeField] private UnityEvent playRequested = new UnityEvent();

    private void OnEnable()
    {
        play.onClick.AddListener(RequestPlay);
        settings.onClick.AddListener(settingsPanel.Open);
        settingsPanel.Opened += Hide;
        settingsPanel.Closed += Show;
    }

    private void OnDisable()
    {
        play.onClick.RemoveListener(RequestPlay);
        settings.onClick.RemoveListener(settingsPanel.Open);
        settingsPanel.Opened -= Hide;
        settingsPanel.Closed -= Show;
    }

    private void RequestPlay()
    {
        playRequested.Invoke();
    }

    private void Hide()
    {
        menu.SetActive(false);
    }

    private void Show()
    {
        menu.SetActive(true);
    }
}
