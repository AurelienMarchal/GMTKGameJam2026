using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


[Serializable]
public struct ActionSprite
{
    public CharacterAction action;
    public Sprite sprite;
}


public class UISequencerTile : MonoBehaviour
{

    [SerializeField]
    Image characterActionImage;

    [SerializeField]
    private ActionSprite[] actionSprites;

    private Dictionary<CharacterAction, Sprite> characterActionSprites;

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

    private void Awake()
    {
        characterActionSprites = new Dictionary<CharacterAction, Sprite>();

        foreach (var pair in actionSprites)
            characterActionSprites[pair.action] = pair.sprite;
    }

    void UpdateAccordingToCharacterAction()
    {
        if (characterActionSprites.TryGetValue(characterAction, out Sprite sprite))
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
