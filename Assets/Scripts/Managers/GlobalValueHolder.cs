using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public struct ActionSprite
{
    public CharacterAction action;
    public Sprite sprite;
}

public class GlobalValueHolder : MonoBehaviour
{
    [Range(1.0f, 10.0f)]
    public float animationSpeed;


    [SerializeField]
    private ActionSprite[] actionSprites;

    public Dictionary<CharacterAction, Sprite> characterActionSprites;

    private void Awake()
    {
        characterActionSprites = new Dictionary<CharacterAction, Sprite>();

        foreach (var pair in actionSprites)
            characterActionSprites[pair.action] = pair.sprite;
    }
}
