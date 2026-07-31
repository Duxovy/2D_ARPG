using UnityEngine;
public class Loot : MonoBehaviour, IInteractable
{
    public ItemType itemType;
    public string UniqueID;
    void Start()
    {
        if(SaveManager.IsItemCollected(UniqueID))
        {
            Destroy(gameObject);
        }
    }
    public enum ItemType
    {
        alcohol,
        chemical,
        fabric,
        glassBottle,
        metalScrap,
        organicMaterial,
        plastic,
        adrenaline,
        bandage,
        caltrops,
        firstAidKit,
        lockpick,
        molotov,
        nailBomb,
        painkiller
    }
    public void Interact(GameObject interactor)
    {
        Inventory playerInventory = interactor.GetComponent<Inventory>();
        if (playerInventory != null)
        {
            playerInventory.AddItem(itemType);
            SaveManager.MarkItemAsCollected(UniqueID);
            Destroy(gameObject);
        }
    }
}