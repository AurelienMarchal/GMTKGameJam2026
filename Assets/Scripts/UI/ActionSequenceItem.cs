using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class ActionSequenceItem : MonoBehaviour
{
    
    public int nb;

    public CharacterAction characterAction;
    
    [SerializeField]
    private Image characterActionImage;

    private GlobalValueHolder globalValueHolder;

    [SerializeField]
    TextMeshProUGUI nbText;

    void Awake()
    {
        globalValueHolder = FindFirstObjectByType<GlobalValueHolder>();
    }

    public void UpdateAccordingToCharacterAction()
    {
        if (globalValueHolder.characterActionSpritesNormal.TryGetValue(characterAction, out Sprite sprite))
        {
            characterActionImage.sprite = sprite;
            nbText.text = nb.ToString();
        }
        else
        {
            
        }

        
    }
    
}
