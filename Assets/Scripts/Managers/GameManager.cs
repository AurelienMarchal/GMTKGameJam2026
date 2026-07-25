using System.Collections.Generic;
using UnityEngine;

public enum GamePhase
{
    Play, Build
}


public class GameManager : MonoBehaviour
{
    public GamePhase gamePhase = GamePhase.Build;

    [SerializeField]
    BoardManager boardManager;

    [SerializeField]
    UISequencer uISequencer;

    [SerializeField]
    GameLayout startingLayout;

    List<GameLayout> gameLayouts;

    [SerializeField]
    List<CharacterActionSequence> characterActionSequencesToExecute;
    

    public int currentTurn = 0;

    public int currentCaracterNum = 0;

    GameLayout currentGameLayout; 

    bool waitingForAnimation = false;

    public bool stopped
    {
        get;
        private set;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTurn = 0;
        currentCaracterNum = 0;
        gameLayouts = new List<GameLayout>();
        boardManager.GenerateBoard(startingLayout);
        boardManager.animationFinished.AddListener(() => waitingForAnimation = false);
        currentGameLayout = startingLayout.DeepClone();
        gameLayouts.Add(currentGameLayout);
        waitingForAnimation = false;
        stopped = true;
        gamePhase = GamePhase.Build;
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
            for (int i = 0; i < currentGameLayout.characters.Length; i++)
            {
                var uICharacterSequencer = uISequencer.uICharacterSequencers[i];

                characterActionSequencesToExecute.Add(uICharacterSequencer.GetEditedCharacterActionSequence());
            }
        }
    }

    public void Reset()
    {
        if(gamePhase != GamePhase.Play)
        {
            return;
        }

        stopped = true;
        gameLayouts = new List<GameLayout>();
        
        currentGameLayout = startingLayout.DeepClone();
        gameLayouts.Add(currentGameLayout);
        waitingForAnimation = false;
        currentTurn = 0;
        currentCaracterNum = -1;

        for (int i = 0; i < currentGameLayout.characters.Length; i++)
        {
            boardManager.UpdateCharacter(currentGameLayout.characters[i], i, false);
        }

        gamePhase = GamePhase.Build;

    }

    public void Step(bool playAnimation = true)
    {
        if (waitingForAnimation)
        {
            return;
        }

        if(gamePhase == GamePhase.Build)
        {
            gamePhase = GamePhase.Play;
            
        }

        currentCaracterNum++;

        if(currentCaracterNum >= currentGameLayout.characters.Length)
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

        gameLayouts.Add(newGameLayout);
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
                newGridX --;
                character.direction = Direction.East;
                newCharacterState = CharacterState.Walking;
                break;
            case CharacterAction.GoWest:
                newGridX ++;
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

    bool CheckForCollision(GameLayout gameLayout, int gridX, int gridY, int characterNum)
    {   

        for (int i = 0; i < gameLayout.characters.Length; i++)
        {
            if(i == characterNum)
            {
                continue;
            }

            var otherCharacter = gameLayout.characters[i];

            if(gridX == otherCharacter.gridX && gridY == otherCharacter.gridY)
            {
                return true;
            }
        }

        foreach (var character in gameLayout.characters)
        {
            if(gridX == character.goalX && gridY == character.goalY)
            {
                return false;
            }
        }

        
        if(gridX >= gameLayout.boardSizeX || gridX < 0 || gridY >= gameLayout.boardSizeY || gridY < 0)
        {
            return true;
        }






        return false;


    }
}
