using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static Loot;
public class Inventory : MonoBehaviour
{
    public static Inventory Instance;
    Dictionary<ItemType, int> itemStacks = new Dictionary<ItemType, int>();
    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void AddItem(ItemType itemType)
    {
        if (itemStacks.ContainsKey(itemType))
        {
            itemStacks[itemType]++;
        }
        else
        {
            itemStacks.Add(itemType, 1);
        }
        Debug.Log(itemType.ToString() + " (" + itemStacks[itemType] +")");
    }
}