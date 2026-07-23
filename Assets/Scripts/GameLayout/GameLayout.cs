using UnityEngine;


[CreateAssetMenu(fileName = "NewGameLayout", menuName = "Scriptable Objects/GameLayout")]
public class GameLayout : ScriptableObject
{
    public int boardSizeX;
    public int boardSizeY;

    public Character[] characters;

    public Item[] items;


    public GameLayout DeepClone()
    {
        var newGameLayout = ScriptableObject.CreateInstance<GameLayout>();
        newGameLayout.boardSizeX = boardSizeX;
        newGameLayout.boardSizeY = boardSizeY;
        newGameLayout.characters = new Character[characters.Length];

        for (int i = 0; i < characters.Length; i++)
        {
            newGameLayout.characters[i] = new Character(characters[i]);
        }

        return newGameLayout;
    }
}
