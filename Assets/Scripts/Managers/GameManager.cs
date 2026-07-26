using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public enum GamePhase
{
    Play, Build, Victory
}


public class GameManager : MonoBehaviour
{
    public GamePhase gamePhase = GamePhase.Build;

    [SerializeField]
    LevelCompleteMenu  levelCompleteMenu;

    [SerializeField]    
    LevelData levelData;

    [SerializeField]
    BoardManager boardManager;

    [SerializeField]
    UISequencer uISequencer;

    [SerializeField]
    Inventory inventory;

    [SerializeField]
    Button restartLevelButton;

    List<CharacterActionSequence> characterActionSequencesToExecute;
    
    GameLayout currentGameLayout;

    public int currentTurn = 0;

    public int currentCaracterNum = 0;

    bool waitingForAnimation = false;

    public bool stopped
    {
        get;
        private set;
    }

    void Awake()
    {
        characterActionSequencesToExecute = new List<CharacterActionSequence>();
        boardManager.animationFinished.AddListener(() => waitingForAnimation = false);
        restartLevelButton.onClick.AddListener(() => LoadLevel());
    }

    void Start()
    {
        LoadLevel();
    }

    // Update is called once per frame
    void Update()
    {
        if(gamePhase == GamePhase.Play)
        {
            if (waitingForAnimation)
            {
                return;
            }

            if (stopped)
            {
                return;
            }

            Step();
        }
        else if (gamePhase == GamePhase.Build)
        {
            
        }
        else if(gamePhase == GamePhase.Victory)
        {
            
        }
        
    }


    void LoadLevel()
    {
        currentTurn = -1;
        currentCaracterNum = 4;
        waitingForAnimation = false;
        stopped = true;
        gamePhase = GamePhase.Build;
        boardManager.ClearBoard();
        boardManager.GenerateBoard(levelData);
        currentGameLayout = levelData.startingGameLayout.DeepClone();
        inventory.Clear();
        inventory.GenenerateFromLevelData(levelData);
        uISequencer.Clear();
        uISequencer.LoadFromLevelData(levelData);
        levelCompleteMenu.gameObject.SetActive(false);
    }

    public void Stop()
    {
        if(gamePhase != GamePhase.Play)
        {
            return;
        }
        stopped = true;
        boardManager.ForceFinishAnimation();
    }

    public void Play()
    {
        stopped = false;
        if(gamePhase != GamePhase.Play)
        {
            gamePhase = GamePhase.Play;
            characterActionSequencesToExecute.Clear();
            for (int i = 0; i < levelData.characterNum; i++)
            {
                var uICharacterSequencer = uISequencer.uICharacterSequencers[i];

                characterActionSequencesToExecute.Add(uICharacterSequencer.GetEditedCharacterActionSequence());
            }
        }
    }

    public void Reset()
    {
        if(gamePhase == GamePhase.Build)
        {
            return;
        }

        stopped = true;
        
        waitingForAnimation = false;
        currentTurn = -1;
        currentCaracterNum = 4;

        currentGameLayout = levelData.startingGameLayout.DeepClone();

        for (int i = 0; i < levelData.characterNum; i++)
        {
            boardManager.UpdateCharacter(levelData.startingGameLayout.characters[i], i, false);
        }

        boardManager.nbOfCharacterInHouse = 0;

        gamePhase = GamePhase.Build;

    }

    public void Step(bool playAnimation = true)
    {
        if (waitingForAnimation)
        {
            if (playAnimation)
            {
                return;
            }
            else
            {
                boardManager.ForceFinishAnimation();
                return;
            }
        }

        if(gamePhase == GamePhase.Build)
        {
            gamePhase = GamePhase.Play;
        }

        if(gamePhase == GamePhase.Victory)
        {
            stopped = true;
            return;
        }

        if(currentCaracterNum >= 0 && currentCaracterNum < levelData.characterNum)
        {
            var character = currentGameLayout.characters[currentCaracterNum];

            var goal = CheckForGoal(character);

            if (goal && character.characterState != CharacterState.HasReachedGoal)
            {
                character.characterState = CharacterState.HasReachedGoal;
                character.direction = Direction.South;
                boardManager.TeleportCharacterToHouse(character, currentCaracterNum);
            }
        }

        var victory = CheckForVictory();

        if (victory)
        {
            gamePhase = GamePhase.Victory;
            levelCompleteMenu.gameObject.SetActive(true);
            return;
        }

        currentCaracterNum++;

        if(currentCaracterNum >= levelData.characterNum)
        {
            currentCaracterNum = 0;
            currentTurn ++;
        }

        var currentCharacterActionSequence = characterActionSequencesToExecute[currentCaracterNum];

        if(currentTurn >= currentCharacterActionSequence.characterActions.Count)
        {
            return;
        }

        var newCharacterAction = currentCharacterActionSequence.characterActions[currentTurn];

        Debug.Log($"currentTurn : {currentTurn}, currentCaracterNum : {currentCaracterNum}, newCharacterAction : {newCharacterAction}");

        var newGameLayout = ExecuteCharacterAction(currentGameLayout, newCharacterAction, currentCaracterNum);

        if(newGameLayout == null)
        {
            return;
        }

        boardManager.UpdateCharacter(newGameLayout.characters[currentCaracterNum], currentCaracterNum, playAnimation);

        waitingForAnimation = playAnimation;

        currentGameLayout = newGameLayout;
        
    }

    GameLayout ExecuteCharacterAction(GameLayout gameLayout, CharacterAction characterAction, int characterNum)
    {
        if (gameLayout.characters.Length <= characterNum)
        {
            return null;
        }

        var gameLayoutCopy = gameLayout.DeepClone();

        var character = gameLayoutCopy.characters[characterNum];

        if(character.characterState == CharacterState.HasReachedGoal)
        {
            return null;
        }

        var newGridX = character.gridX;
        var newGridY = character.gridY;

        var newCharacterState = CharacterState.Idle;
        
        switch (characterAction)
        {
            case CharacterAction.GoNorth:
                newGridY --;
                character.direction = Direction.North;
                newCharacterState = CharacterState.Walking;
                break;
            case CharacterAction.GoEast:
                newGridX ++;
                character.direction = Direction.East;
                newCharacterState = CharacterState.Walking;
                break;
            case CharacterAction.GoWest:
                newGridX --;
                character.direction = Direction.West;
                newCharacterState = CharacterState.Walking;
                break;
            case CharacterAction.GoSouth:
                newGridY ++;
                character.direction = Direction.South;
                newCharacterState = CharacterState.Walking;
                break;
            default:
                break;
        }

        var result = CheckForCollision(gameLayoutCopy, newGridX, newGridY, characterNum);

        if (!result)
        {
            character.gridX = newGridX;
            character.gridY = newGridY;
        }
        else
        {
            newCharacterState = CharacterState.Blocked;
        }

        

        character.characterState = newCharacterState;


        return gameLayoutCopy;
    }

    bool CheckForGoal(Character character)
    {
        foreach (var goal in levelData.goals)
        {
            if(character.gridX == goal.gridX && character.gridY == goal.gridY)
            {
                return true;
            }
        }

        return false;
    }

    bool CheckForVictory()
    {
        foreach (var character in currentGameLayout.characters)
        {
            if(character.characterState != CharacterState.HasReachedGoal)
            {
                return false;
            }
        }

        return true;
    }

    bool CheckForCollision(GameLayout gameLayout, int gridX, int gridY, int characterNum)
    {   
        for (int i = 0; i < gameLayout.characters.Length; i++)
        {
            if(i == characterNum)
            {
                continue;
            }

            var otherCharacter = gameLayout.characters[i];

            if(otherCharacter.characterState == CharacterState.HasReachedGoal)
            {
                continue;
            }

            if(gridX == otherCharacter.gridX && gridY == otherCharacter.gridY)
            {
                return true;
            }
        }

        foreach (var goal in levelData.goals)
        {
            if(gridX == goal.gridX && gridY == goal.gridY)
            {
                return false;
            }
        }

        
        if(gridX >= levelData.boardSizeX || gridX < 0 || gridY >= levelData.boardSizeY || gridY < 0)
        {
            return true;
        }

        return false;


    }
}
