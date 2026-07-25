using System.Collections.Generic;
using UnityEngine;

public class UISequencer : MonoBehaviour
{
    [SerializeField]
    public List<UICharacterSequencer> uICharacterSequencers;

    public void LoadFromLevelData(LevelData levelData)
    {
        
        for (int i = 0; i < levelData.characterNum; i++)
        {
            if(i >= uICharacterSequencers.Count)
            {
                break;
            }

            uICharacterSequencers[i].transform.parent.gameObject.SetActive(true);
            uICharacterSequencers[i].characterNum = i;
            uICharacterSequencers[i].characterNameText.text = levelData.startingGameLayout.characters[i].name;
            uICharacterSequencers[i].size = levelData.maxTurns;
            uICharacterSequencers[i].Init();
        }
    }
    
    public void Clear()
    {
        foreach (var uICharacterSequencer in uICharacterSequencers)
        {
            uICharacterSequencer.Clear();
            uICharacterSequencer.transform.parent.gameObject.SetActive(false);
        }
    }

    
}
