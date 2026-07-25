using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TwoSpriteButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    [SerializeField] public Image image;

    [SerializeField] public Button button;
    [SerializeField] public Sprite spriteNormal;
    [SerializeField] public Sprite spritePressed;

    private bool _desactivated;
    public bool desactivated
    {
        get
        {
            return _desactivated;
        }
        set
        {
            _desactivated = value;
            image.sprite = value ? spritePressed : spriteNormal;
            button.interactable = !desactivated;
        }
    }

    public bool pressed = false;

    private void Awake()
    {
        image.sprite = spriteNormal;
        pressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (desactivated)
        {
            return;
        }
        image.sprite = spritePressed;
        pressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (desactivated)
        {
            return;
        }
        image.sprite = spriteNormal;
        pressed = false;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (desactivated)
        {
            return;
        }
        image.sprite = spriteNormal;
        pressed = false;
    }
}
