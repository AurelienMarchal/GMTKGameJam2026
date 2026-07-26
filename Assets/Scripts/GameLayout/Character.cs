using System;
using UnityEngine;

[Serializable]
public class Character
{
    public string name;
    public int gridX;

    public int gridY;

    public Direction direction;

    public CharacterState characterState;
    public Character()
    {
        
    }

    public Character(Character character)
    {
        this.name = character.name;
        this.gridX = character.gridX;
        this.gridY = character.gridY;
        this.direction = character.direction;
        this.characterState = character.characterState;
    }
}

public enum CharacterState
{
    Idle, Walking, Blocked, HasReachedGoal
}
