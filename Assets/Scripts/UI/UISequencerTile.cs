using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;





public class UISequencerTile : MonoBehaviour
{

    public int characterNum;

    [SerializeField]
    Image characterActionImage;

    [SerializeField]
    Image backgroundImage;

    [SerializeField]
    Sprite backgroundSpriteNormal;

    [SerializeField]
    Sprite backgroundSpriteHightlight;

    [SerializeField]
    GameObject hightlightGameObject;

    private bool _hightlighted;
    public bool hightlighted
    {
        get
        {
            return _hightlighted;
        }
        set
        {
            _hightlighted = value;
            hightlightGameObject.SetActive(hightlighted);
            backgroundImage.sprite = value ? backgroundSpriteHightlight : backgroundSpriteNormal;
            
        }
    }

    private GlobalValueHolder globalValueHolder;
    

    private CharacterAction _characterAction;
    public CharacterAction characterAction
    {
        get
        {
            return _characterAction;
        }
        set
        {
            _characterAction = value;
            UpdateAccordingToCharacterAction();
        }
    }


    void Awake()
    {
        globalValueHolder = FindFirstObjectByType<GlobalValueHolder>();
        hightlightGameObject.SetActive(false);
    }

    
    void UpdateAccordingToCharacterAction()
    {
        if (globalValueHolder.characterActionSpritesNormal.TryGetValue(characterAction, out Sprite sprite))
        {
            characterActionImage.sprite = sprite;
            characterActionImage.gameObject.SetActive(true);
        }
        else
        {
            characterActionImage.gameObject.SetActive(false);
        }

        
    }
    
}
