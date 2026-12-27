using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class ClickHandler : MonoBehaviour
{
    private void Update()
    {
        if (Mouse.current == null) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (InventorySlot.DraggedItem == null) 
            {
                RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);
                if (hit.collider != null)
                {
                    if (hit.collider.TryGetComponent<EscapeTrigger>(out var escape))
                    {
                        escape.TryEscape();
                        return; 
                    }

                    if (hit.collider.TryGetComponent<ICheckable>(out var checkable))
                    {
                        checkable.TellAbout();
                    }
                }
            }
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);
            if (hit.collider == null) return;
            if (hit.collider.TryGetComponent<IPickable>(out var pickable))
            {
                pickable.TryPickUp();
                return;
            }

            if (hit.collider.TryGetComponent<IUsable>(out var usable))
            {
                if (Inventory.Instance.SelectedItem != null)
                {
                    usable.TryUse(Inventory.Instance.SelectedItem);
                }
            }
        }
    }
}