using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
[DefaultExecutionOrder(100)]
public sealed class DesktopClock : MonoBehaviour
{
    private UIDocument document;
    private Label clock;
    private IVisualElementScheduledItem clockUpdate;
    private long displayedMinute;

    private void Awake()
    {
        document = GetComponent<UIDocument>();
    }

    private void OnEnable()
    {
        clock = document.rootVisualElement.Q<Label>("clock");
        displayedMinute = -1;
        RefreshTime();
        clockUpdate = clock.schedule.Execute(RefreshTime).Every(1000);
    }

    private void OnDisable()
    {
        clockUpdate.Pause();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && isActiveAndEnabled)
            RefreshTime();
    }

    private void RefreshTime()
    {
        DateTime now = DateTime.Now;
        long minute = now.Ticks / TimeSpan.TicksPerMinute;

        if (minute == displayedMinute)
            return;

        displayedMinute = minute;
        clock.text = now.ToString("hh:mm tt\nyyyy.MM.dd", CultureInfo.InvariantCulture);
    }
}
