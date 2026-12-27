using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActivityUI : MonoBehaviour
{
    [Header("UI Ёлементы")]
    [SerializeField] private TextMeshProUGUI activityText;
    [SerializeField] private string freeTimeText = "ќтдых";

    private void Start()
    {
        if (TimeManager.Instance == null) return;

        TimeManager.Instance.OnTimeChanged += UpdateUI;

        if (DailySchedule.Instance == null)
            Debug.LogWarning("DailySchedule не найден в сцене!");
        else
            DailySchedule.Instance.OnActivityChanged += UpdateUIFromSchedule;

        UpdateUI(TimeManager.Instance.CurrentHour, TimeManager.Instance.CurrentDay);
    }

    private void OnDestroy()
    {
        if (TimeManager.Instance != null)
            TimeManager.Instance.OnTimeChanged -= UpdateUI;

        if (DailySchedule.Instance != null)
            DailySchedule.Instance.OnActivityChanged -= UpdateUIFromSchedule;
    }

    private void UpdateUI(int hour, int day)
    {
        string timeStr = $"{hour:00}:00";

        if (DailySchedule.Instance != null && DailySchedule.Instance.CurrentActivity != null)
        {
            activityText.text = $"[{timeStr}] {DailySchedule.Instance.CurrentActivity.displayName}";
        }
        else
        {
            activityText.text = $"[{timeStr}] {freeTimeText}";
        }

    }

    private void UpdateUIFromSchedule(DailySchedule.ScheduleItem item)
    {
        if (TimeManager.Instance != null)
            UpdateUI(TimeManager.Instance.CurrentHour, TimeManager.Instance.CurrentDay);
    }
}