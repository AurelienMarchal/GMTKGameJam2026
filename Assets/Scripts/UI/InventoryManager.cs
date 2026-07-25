using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [SerializeField]
    UISequencer uISequencer;

    public Canvas DragCanvas;

    DraggableItem currentItem;

    DroppableZone sourceZone;

    public void BeginDrag(DraggableItem item, DroppableZone sourceZone)
    {
        currentItem = item;
        this.sourceZone = sourceZone;

        if(sourceZone.SlotType == SlotType.Sequencer)
        {
            uISequencer.uICharacterSequencers[sourceZone.characterNum].RemoveCharacterActionsAtIndex(sourceZone.SlotIndex);
        }
    }

    public void DropOn(DroppableZone destination)
    {
        if (currentItem == null)
            return;

        bool accepted = MoveItem(sourceZone, destination);


        if (!accepted)
        {
            currentItem.ReturnToOriginalParent();
            if(sourceZone.SlotType == SlotType.Sequencer)
            {
                uISequencer.uICharacterSequencers[sourceZone.characterNum].AddEditableCharacterActions(
                    currentItem.characterAction, currentItem.nbOfAction, sourceZone.SlotIndex);
            }
            return;
        }
        else
        {
            sourceZone.isAvailable = true;
            destination.isAvailable = false;
        }

        currentItem.transform.SetParent(destination.transform, false);

        currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

    public void EndDrag()
    {
        if (currentItem == null)
            return;

        // Didn't hit a drop zone
        if (currentItem.transform.parent == DragCanvas.transform)
        {
            currentItem.ReturnToOriginalParent();
            
            if(sourceZone.SlotType == SlotType.Sequencer)
            {
                uISequencer.uICharacterSequencers[sourceZone.characterNum].AddEditableCharacterActions(
                    currentItem.characterAction, currentItem.nbOfAction, sourceZone.SlotIndex);
            }
        }

        currentItem = null;
        sourceZone = null;
    }

    bool MoveItem(DroppableZone from, DroppableZone to)
    {
        if(to.SlotType == SlotType.Sequencer)
        {
            var uICharacterSequencer = uISequencer.uICharacterSequencers[to.characterNum];

            var canAdd = uICharacterSequencer.CanAddEditableCharacterActions(currentItem.nbOfAction, to.SlotIndex);
            if (canAdd)
            {
                uICharacterSequencer.AddEditableCharacterActions(currentItem.characterAction, currentItem.nbOfAction, to.SlotIndex);
                return true;
            }
            else
            {
                return false;
            }
        }
        else if (to.SlotType == SlotType.Inventory)
        {
            return to.isAvailable;
        }

        return true;
    }
}