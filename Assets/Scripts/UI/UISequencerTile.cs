using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;





public class UISequencerTile : MonoBehaviour
{

    public int characterNum;

    [SerializeField]
    Image characterActionImage;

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
    }

    
    void UpdateAccordingToCharacterAction()
    {
        if (globalValueHolder.characterActionSprites.TryGetValue(characterAction, out Sprite sprite))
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
