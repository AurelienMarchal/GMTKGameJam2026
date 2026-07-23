using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TwoSpriteButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    [SerializeField] private Image image;
    [SerializeField] private Sprite spriteNormal;
    [SerializeField] private Sprite spritePressed;

    private void Awake()
    {
        image.sprite = spriteNormal;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        image.sprite = spritePressed;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        image.sprite = spriteNormal;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        image.sprite = spriteNormal;
    }
}
