using System.Collections.Generic;
using UnityEngine;

public class PlayerCosmeticsLinker : MonoBehaviour
{
    public int playerIndex = 0; // 0 for PlayerA, 1 for PlayerB, etc.

    [Header("4 Glasses Objects")]
    public List<GameObject> glassesList;

    [Header("4 Mask Objects")]
    public List<GameObject> masksList;

    [Header("4 Hat Objects")]
    public List<GameObject> hatsList;

    void Start()
    {
        // Calls the public static method on WardrobeManager
        WardrobeManager.ApplyCosmeticsToPawn(gameObject, playerIndex);
    }
}