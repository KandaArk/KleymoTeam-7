using UnityEngine;

public class Bed : MonoBehaviour
{
    private void OnMouseDown()
    {
        TrySleep();
    }

    public void TrySleep()
    {
        if (SleepManager.Instance == null)
        {
            Debug.LogError("SleepManager не найден на сцене!");
            return;
        }

        if (SleepManager.Instance.IsSleeping)
        {
            Debug.Log("Игрок уже спит.");
            return;
        }

        SleepManager.Instance.GoToBed();
    }
}