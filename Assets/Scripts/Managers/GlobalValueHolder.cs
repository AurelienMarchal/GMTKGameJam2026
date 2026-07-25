using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public struct ActionSprite
{
    public CharacterAction action;
    public Sprite spriteNormal;

    public Sprite spriteOutline;
}

public class GlobalValueHolder : MonoBehaviour
{
    [Range(1.0f, 10.0f)]
    public float animationSpeed;


    [SerializeField]
    private ActionSprite[] actionSprites;

    public Dictionary<CharacterAction, Sprite> characterActionSpritesNormal;

    public Dictionary<CharacterAction, Sprite> characterActionSpritesOutline;

    private void Awake()
    {
        characterActionSpritesNormal = new Dictionary<CharacterAction, Sprite>();

        foreach (var pair in actionSprites)
            characterActionSpritesNormal[pair.action] = pair.spriteNormal;

        characterActionSpritesOutline = new Dictionary<CharacterAction, Sprite>();

        foreach (var pair in actionSprites)
            characterActionSpritesOutline[pair.action] = pair.spriteOutline;
    }
}
