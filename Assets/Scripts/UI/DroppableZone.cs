using UnityEngine;
using UnityEngine.EventSystems;

public class DroppableZone : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        var item = eventData.pointerDrag
            ?.GetComponent<DraggableItem>();

        if (item == null)
            return;

        // Ask inventory model if move is valid
        bool accepted = true;

        if (accepted)
        {
            item.transform.SetParent(transform);
            item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        }
        else
        {
            item.ReturnToOrigin();
        }
    }
}