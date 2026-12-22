using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActivityUI : MonoBehaviour
{
    [Header("UI Элементы")]
    [SerializeField] private TextMeshProUGUI activityText;
    [SerializeField] private string freeTimeText = "Отдых";

    private void Start()
    {
        if (TimeManager.Instance == null) return;

        //Подписываемся на время
        TimeManager.Instance.OnTimeChanged += UpdateUI;

        // Подписываемся на расписание
        if (DailySchedule.Instance == null)
            Debug.LogWarning("DailySchedule не найден в сцене!");
        else
            DailySchedule.Instance.OnActivityChanged += UpdateUIFromSchedule;

        //ервичное обновление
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
        //Формат времени
        string timeStr = $"{hour:00}:00";

        //Проверяем, есть ли текущая активность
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
        //Триггерится, когда меняется час и пересчитывается расписание
        if (TimeManager.Instance != null)
            UpdateUI(TimeManager.Instance.CurrentHour, TimeManager.Instance.CurrentDay);
    }
}