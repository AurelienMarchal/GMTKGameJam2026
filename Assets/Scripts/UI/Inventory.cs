using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{

    [SerializeField]
    GameObject actionSequenceItemPrefab;
    
    [SerializeField]
    List<GameObject> inventoryAreas;
    
    public void GenenerateFromLevelData(LevelData levelData)
    {
        var count = 0;
        foreach (var actionAndDuration in levelData.characterActionAndDurations)
        {
            if(count >= inventoryAreas.Count)
            {
                break;
            }

            var inventoryArea = inventoryAreas[count];

            var instance = Instantiate(actionSequenceItemPrefab, inventoryArea.transform);
            var draggableItem = instance.GetComponent<DraggableItem>();
            var actionSequenceItem = instance.GetComponent<ActionSequenceItem>();

            draggableItem.characterAction = actionAndDuration.characterAction;
            draggableItem.nbOfAction = actionAndDuration.duration;

            actionSequenceItem.characterAction = actionAndDuration.characterAction;
            actionSequenceItem.nb = actionAndDuration.duration;
            actionSequenceItem.UpdateAccordingToCharacterAction();

            count ++;
        }
    }

    public void Clear()
    {
        foreach (var inventoryArea in inventoryAreas)
        {
            for (int i = 0; i < inventoryArea.transform.childCount; i++)
            {
                Destroy(inventoryArea.transform.GetChild(i).gameObject);
            }
        }
    }
}
