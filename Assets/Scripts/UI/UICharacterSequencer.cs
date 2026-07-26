using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UICharacterSequencer : MonoBehaviour
{
    public int size = 20;

    public int characterNum;

    [SerializeField]
    GameManager gameManager;

    [SerializeField]
    GameObject sequencerTilePrefab;

    [SerializeField]
    GameObject nightTilePrefab;

    GameObject nightTileInstance;

    [SerializeField]
    public TextMeshProUGUI characterNameText;
    
    CharacterAction[] editableCharacterActionSequence;

    Dictionary<int, int> editableCharacterActionSequenceGroupLenghtByIndex;

    public List<UISequencerTile> uISequencerTiles;


    void Awake()
    {
        uISequencerTiles = new List<UISequencerTile>();
        
        editableCharacterActionSequenceGroupLenghtByIndex = new Dictionary<int, int>();
        
    }


    void Update()
    {
        if(gameManager.gamePhase == GamePhase.Play)
        {
            if(gameManager.currentCaracterNum == characterNum && uISequencerTiles.Count > gameManager.currentTurn)
            {
                ResetTilesHightlight();
                uISequencerTiles[gameManager.currentTurn].hightlighted = true;
            }
            else
            {
                ResetTilesHightlight();
            }
        }
        else
        {
            ResetTilesHightlight();
        }
    }

    void ResetTilesHightlight()
    {
        foreach (var uISequencerTile in uISequencerTiles)
        {
            uISequencerTile.hightlighted = false;
        }
    }

    public void Init()
    {
        editableCharacterActionSequence = new CharacterAction[size];
        for (int i = 0; i < editableCharacterActionSequence.Length; i++)
        {
            editableCharacterActionSequence[i] = CharacterAction.None;
        }

        for (int i = 0; i < size; i++)
        {
            var tileInstance = Instantiate(sequencerTilePrefab, transform);

            var uiSequencerTile = tileInstance.GetComponent<UISequencerTile>();

            uiSequencerTile.characterNum = characterNum;

            var droppableZone = tileInstance.GetComponent<DroppableZone>();

            droppableZone.isAvailable = true;
            droppableZone.SlotType = SlotType.Sequencer;
            droppableZone.SlotIndex = i;
            droppableZone.characterNum = characterNum;

            uISequencerTiles.Add(uiSequencerTile);
        }

        nightTileInstance = Instantiate(nightTilePrefab, transform);
    }

    public void Clear()
    {
        foreach(var uiSequencerTile in uISequencerTiles)
        {
            Destroy(uiSequencerTile.gameObject);
            
        }
        uISequencerTiles.Clear();
        editableCharacterActionSequenceGroupLenghtByIndex.Clear();

        if(nightTileInstance != null)
        {
            Destroy(nightTileInstance);
        }
    }

    void UpdateAccordingToActionSequence()
    {
        
    }

    void UpdateAccordingToEditableCharacterActionSequence()
    {
        for (int i = 0; i < uISequencerTiles.Count; i++)
        {
            var uiSequencerTile = uISequencerTiles[i];
            if(i < editableCharacterActionSequence.Length)
            {
                uiSequencerTile.characterAction = editableCharacterActionSequence[i];
            }
        }
    }

    public bool CanAddEditableCharacterActions(int nb, int index)
    {
        if(index >= editableCharacterActionSequence.Length)
        {
            return false;
        }

        var maxIndex = Math.Min(index + nb, editableCharacterActionSequence.Length);

        for (int i = index; i < maxIndex; i++)
        {
            if(editableCharacterActionSequence[i] != CharacterAction.None)
            {
                return false;
            }
        }

        return true;
    }

    public void AddEditableCharacterActions(CharacterAction characterAction, int nb, int index)
    {
        var maxIndex = Math.Min(index + nb, editableCharacterActionSequence.Length);

        for (int i = index; i < maxIndex; i++)
        {
            editableCharacterActionSequence[i] = characterAction;
        }

        editableCharacterActionSequenceGroupLenghtByIndex[index] = nb;

        UpdateAccordingToEditableCharacterActionSequence();

    }

    public void RemoveCharacterActionsAtIndex(int index)
    {
        if (!editableCharacterActionSequenceGroupLenghtByIndex.ContainsKey(index))
        {
            return;
        }

        var nb = editableCharacterActionSequenceGroupLenghtByIndex[index];

        var maxIndex = Math.Min(index + nb, editableCharacterActionSequence.Length);

        for (int i = index; i < maxIndex; i++)
        {
            editableCharacterActionSequence[i] = CharacterAction.None;
        }

        editableCharacterActionSequenceGroupLenghtByIndex.Remove(index);

        UpdateAccordingToEditableCharacterActionSequence();
    }

    public CharacterActionSequence GetEditedCharacterActionSequence()
    {
        var characterActionSequences = new CharacterActionSequence
        {
            characterActions = new List<CharacterAction>(editableCharacterActionSequence)
        };
        return characterActionSequences;
    }


}
