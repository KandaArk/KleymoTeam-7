using UnityEngine;

public class Exit : MonoBehaviour
{
    public string targetLocation;
    public string requiredFlag;
    public string lockedMessage = "Çàïåğòî";

    private void OnMouseDown()
    {
        //ÏĞÎÂÅĞÊÀ ÁËÎÊÈĞÎÂÊÈ
        if (LockdownManager.Instance != null && LockdownManager.Instance.IsLockedDown)
        {
            Debug.Log($"[Exit] {LockdownManager.Instance.GetLockdownReason()}");
            return;
        }

        //ÏĞÎÂÅĞÊÀ ÔËÀÃÀ
        if (!string.IsNullOrEmpty(requiredFlag) && !GameState.Instance.HasFlag(requiredFlag))
        {
            Debug.Log(lockedMessage);
            return;
        }

        //ÏÅĞÅÕÎÄ
        if (LocRanMan.Instance != null)
            LocRanMan.Instance.GoTo(targetLocation);
        else if (LocationManager.Instance != null)
            LocationManager.Instance.GoTo(targetLocation);
    }
}