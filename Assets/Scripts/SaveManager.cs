using System.Collections.Generic;
using UnityEngine;
public class SaveManager : MonoBehaviour
{
    public static HashSet<string> collectedItems = new HashSet<string>();
    public static void MarkItemAsCollected(string id)
    {
        collectedItems.Add(id);
    }
    public static bool IsItemCollected(string id)
    {
        return collectedItems.Contains(id);
    }
}