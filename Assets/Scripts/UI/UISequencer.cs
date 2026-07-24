using System.Collections.Generic;
using UnityEngine;

public class UISequencer : MonoBehaviour
{
    public int size = 20;

    [SerializeField]
    GameObject sequencerTilePrefab;

    [SerializeField]
    public CharacterActionSequence startingActionSequence;

    public List<UISequencerTile> uISequencerTiles;

    void Awake()
    {
        Init();
        Reset();
    }

    void Init()
    {
        uISequencerTiles = new List<UISequencerTile>();

        for (int i = 0; i < size; i++)
        {
            var tileInstance = Instantiate(sequencerTilePrefab, transform);

            var uiSequencerTile = tileInstance.GetComponent<UISequencerTile>();

            uISequencerTiles.Add(uiSequencerTile);
        }
    }

    void Reset()
    {
        for (int i = 0; i < uISequencerTiles.Count; i++)
        {
            var uiSequencerTile = uISequencerTiles[i];
            if(i < startingActionSequence.characterActions.Count)
            {
                uiSequencerTile.characterAction = startingActionSequence.characterActions[i];
            }
        }
    }

    void UpdateAccordingToActionSequence()
    {
        
    }


}
