using UnityEngine;

public static class GameProgress
{
    public static void ResetAll()
    {
        DialogueFlags.ResetAll();
        PlayerStats.Reset();
        Debug.Log("[GameProgress] Прогресс сброшен.");
    }
}