using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableItem :
    MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    RectTransform rect;
    Canvas canvas;
    CanvasGroup canvasGroup;

    Transform originalParent;
    Vector2 originalPosition;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        //canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalPosition = rect.anchoredPosition;

        // Put on top of everything while dragging
        transform.SetParent(canvas.transform);

        //canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        //canvasGroup.blocksRaycasts = true;
    }

    public void ReturnToOrigin()
    {
        transform.SetParent(originalParent);
        rect.anchoredPosition = originalPosition;
    }
}