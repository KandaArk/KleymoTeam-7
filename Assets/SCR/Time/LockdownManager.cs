using UnityEngine;

public class LockdownManager : MonoBehaviour
{
    public static LockdownManager Instance { get; private set; }

    [Header("Ночной режим (запрет выхода)")]
    [SerializeField] private int lockdownStartHour = 22;
    [SerializeField] private int lockdownEndHour = 6;

    [Header("Ручная блокировка (от ивентов/расписания)")]
    public bool IsManualLockdown { get; private set; } = false;
    public string ManualLockdownReason { get; private set; } = "";

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    //Проверяет, заблокирован ли выход в данный момент.
    public bool IsLockedDown
    {
        get
        {
            if (IsManualLockdown) return true;

            if (TimeManager.Instance != null)
            {
                int hour = TimeManager.Instance.CurrentHour;
                //Если час >= 22 ИЛИ час < 6
                if (hour >= lockdownStartHour || hour < lockdownEndHour)
                    return true;
            }
            return false;
        }
    }

    public string GetLockdownReason()
    {
        if (IsManualLockdown) return ManualLockdownReason;
        return "Отбой. Выход из камеры запрещен.";
    }

    //Включает или выключает ручную блокировку например, за нарушение режима.
    public void SetManualLockdown(bool state, string reason = "")
    {
        IsManualLockdown = state;
        ManualLockdownReason = reason;
        Debug.Log($"[Lockdown] Ручная блокировка: {(state ? "ВКЛ" : "ВЫКЛ")}. Причина: {reason}");
    }
}