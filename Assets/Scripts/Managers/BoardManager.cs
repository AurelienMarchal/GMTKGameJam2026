using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class BoardManager : MonoBehaviour
{


    [SerializeField]
    GameObject characterPrefab;

    [SerializeField]
    GameObject itemPrefab;

    [SerializeField]
    GameObject wallPrefab;

    List<GameObject> charactersGO;

    List<GameObject> itemsGO;

    List<GameObject> wallsGO;

    List<GameObject> goalsGO;

    public UnityEvent animationFinished = new UnityEvent();

    int boardSizeX;
    int boardSizeY;

    void Awake()
    {
        charactersGO = new List<GameObject>();
        itemsGO = new List<GameObject>();
        wallsGO = new List<GameObject>();
    }

    public void ForceFinishAnimation()
    {
        foreach (var characterGO in charactersGO)
        {
            var characterManager  = characterGO.GetComponent<CharacterManager>();
            characterManager.ForceFinishAnimation();
        }
    }

    public void GenerateBoard(LevelData levelData)
    {
        boardSizeX = levelData.boardSizeX;
        boardSizeY = levelData.boardSizeY;
        var gameLayout = levelData.startingGameLayout;
        for (int i = -1; i <= boardSizeX; i++)
        {
            for (int j = -1; j <= boardSizeY; j++)
            {
                if(i < 0 || i >= boardSizeX || j < 0 || j >= boardSizeY)
                {

                    var found = false;

                    foreach (var goal in levelData.goals)
                    {
                        if(i == goal.gridX && j == goal.gridY)
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found)
                    {
                        continue;
                    }

                    var wallInstance = Instantiate(
                        wallPrefab,
                        transform);

                    wallInstance.transform.localPosition = GetPositionFromGrid(i, j);

                    wallsGO.Add(wallInstance);
                }
            }
        }
        
        foreach (var character in gameLayout.characters)
        {
            var characterInstance = Instantiate(
                characterPrefab, 
                transform);
            charactersGO.Add(characterInstance);

            var characterManager = characterInstance.GetComponent<CharacterManager>();

            characterManager.SetCharacter(
                character, 
                    GetPositionFromGrid(
                        character.gridX, 
                        character.gridY 
                        ), 
                    false);

            characterManager.animationFinished.AddListener(() => animationFinished.Invoke());
        }
    }

    public void UpdateCharacter(Character character, int characterNum, bool playAnimation = true)
    {
            
        var newPos = GetPositionFromGrid(character.gridX, character.gridY);

        var characterManager = charactersGO[characterNum].GetComponent<CharacterManager>();

        characterManager.SetCharacter(character, newPos, playAnimation);
        
    }

    public Vector3 GetPositionFromGrid(int gridX, int gridY)
    {
        return new Vector3(boardSizeX/2 - gridX, boardSizeY/2 - gridY);
    }

    public void ClearBoard()
    {
        foreach (var wallGO in wallsGO)
        {
            Destroy(wallGO);
        }
        wallsGO.Clear();
        foreach (var characterGO in charactersGO)
        {
            Destroy(characterGO);
        }
        charactersGO.Clear();

        foreach (var itemGO in itemsGO)
        {
            Destroy(itemGO);
        }
        itemsGO.Clear();
    }
}
