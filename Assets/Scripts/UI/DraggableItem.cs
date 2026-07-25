using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class DraggableItem :
    MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{

    RectTransform rect;
    CanvasGroup canvasGroup;

    Transform originalParent;
    Vector2 originalPosition;

    Canvas dragCanvas;

    
    InventoryManager inventoryManager;

    [SerializeField]
    public CharacterAction characterAction;

    [SerializeField]
    public int nbOfAction;

    void Awake()
    {
        inventoryManager = FindFirstObjectByType<InventoryManager>();
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        dragCanvas = inventoryManager.DragCanvas;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalPosition = rect.anchoredPosition;

        var sourceZone = GetComponentInParent<DroppableZone>();

        transform.SetParent(dragCanvas.transform, true);
        transform.SetAsLastSibling();

        canvasGroup.blocksRaycasts = false;

        inventoryManager.BeginDrag(this, sourceZone);
    }

    public void OnDrag(PointerEventData eventData)
    {
        rect.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        inventoryManager.EndDrag();
    }

    public void ReturnToOriginalParent()
    {
        transform.SetParent(originalParent, false);
        rect.anchoredPosition = originalPosition;
    }
}