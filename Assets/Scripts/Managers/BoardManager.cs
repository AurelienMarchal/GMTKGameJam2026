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

    public void Start()
    {
        
    }

    public void ForceFinishAnimation()
    {
        foreach (var characterGO in charactersGO)
        {
            var characterManager  = characterGO.GetComponent<CharacterManager>();
            characterManager.ForceFinishAnimation();
        }
    }

    public void GenerateBoard(GameLayout gameLayout)
    {
        charactersGO = new List<GameObject>();
        wallsGO = new List<GameObject>();

        boardSizeX = gameLayout.boardSizeX;
        boardSizeY = gameLayout.boardSizeY;

        for (int i = -1; i <= boardSizeX; i++)
        {
            for (int j = -1; j <= boardSizeY; j++)
            {
                if(i < 0 || i >= boardSizeX || j < 0 || j >= boardSizeY)
                {

                    var found = false;
                    foreach (var character in gameLayout.characters)
                    {
                        if(i == character.goalX && j == character.goalY)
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
}
