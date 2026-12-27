using UnityEngine;

public class PickableItem : MonoBehaviour, IPickable
{

    public void TryPickUp()
    {
        CheckableItem checkable = GetComponent<CheckableItem>();
        if (checkable == null) return;

        ItemData currentData = checkable.data;
        if (currentData == null) return;

        Inventory.Instance.Add(currentData);
        Destroy(gameObject);
    }
}