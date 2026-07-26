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
    Transform[] houseSlotTransforms;

    public int nbOfCharacterInHouse = 0;

    List<GameObject> charactersGO;

    List<GameObject> itemsGO;

    List<GameObject> goalsGO;

    public UnityEvent animationFinished = new UnityEvent();

    int boardSizeX;
    int boardSizeY;

    void Awake()
    {
        charactersGO = new List<GameObject>();
        itemsGO = new List<GameObject>();
        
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
        nbOfCharacterInHouse = 0;
        
        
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

    public void TeleportCharacterToHouse(Character character, int characterNum)
    {
        var characterManager = charactersGO[characterNum].GetComponent<CharacterManager>();
        characterManager.SetCharacter(character, Vector3.zero, false);
        characterManager.transform.position = houseSlotTransforms[nbOfCharacterInHouse].position;
        nbOfCharacterInHouse ++;
    }

    public Vector3 GetPositionFromGrid(int gridX, int gridY)
    {
        return new Vector3(gridX, -gridY);
    }

    public void ClearBoard()
    {
        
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
