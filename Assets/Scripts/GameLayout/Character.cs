using System;
using UnityEngine;

[Serializable]
public class Character
{
    public int gridX;

    public int gridY;

    public Direction direction;

    public CharacterState characterState;

    public int goalX;

    public int goalY;

    public Character()
    {
        
    }

    public Character(Character character)
    {
        this.gridX = character.gridX;
        this.gridY = character.gridY;
        this.direction = character.direction;
        this.goalX = character.goalX;
        this.goalY = character.goalY;
        this.characterState = character.characterState;
    }
}

public enum CharacterState
{
    Idle, Walking, Blocked
}
