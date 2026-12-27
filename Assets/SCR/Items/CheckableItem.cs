using UnityEngine;

public class CheckableItem : MonoBehaviour, ICheckable
{
    public ItemData data;

    public void TellAbout()
    {
        if (data == null) return;

        ItemDescriptionUI.Instance.Show(data);
    }
}
