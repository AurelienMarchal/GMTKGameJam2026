using UnityEngine;


[CreateAssetMenu(fileName = "NewGameLayout", menuName = "Scriptable Objects/GameLayout")]
public class GameLayout : ScriptableObject
{
    
    public Character[] characters;

    public Item[] items;


    public GameLayout DeepClone()
    {
        var newGameLayout = ScriptableObject.CreateInstance<GameLayout>();
        newGameLayout.characters = new Character[characters.Length];

        for (int i = 0; i < characters.Length; i++)
        {
            newGameLayout.characters[i] = new Character(characters[i]);
        }

        return newGameLayout;
    }
}
