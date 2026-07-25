using UnityEngine;
using UnityEngine.EventSystems;

public class DroppableZone :
    MonoBehaviour,
    IDropHandler
{

    InventoryManager inventoryManager;

    void Awake()
    {
        inventoryManager = FindFirstObjectByType<InventoryManager>();
    }

    public int SlotIndex;

    public SlotType SlotType;

    public int characterNum = -1;

    public bool isAvailable = true;

    public void OnDrop(PointerEventData eventData)
    {
        inventoryManager.DropOn(this);
    }

    
}

public enum SlotType
{
    Sequencer, Inventory
}