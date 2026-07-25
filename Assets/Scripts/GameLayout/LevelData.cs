using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct CharacterActionAndDuration
{
    public CharacterAction characterAction;
    public int duration;
}

[Serializable]
public struct Goal
{
    public int gridX;
    public int gridY;
}

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    public int maxTurns = 10;
    public GameLayout startingGameLayout;

    public int boardSizeX;
    public int boardSizeY;

    public int characterNum;

    public List<CharacterActionAndDuration> characterActionAndDurations;

    public List<Goal> goals;
}
