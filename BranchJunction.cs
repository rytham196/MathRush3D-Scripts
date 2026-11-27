using System.Collections.Generic;
using UnityEngine;

public class BranchJunction : MonoBehaviour
{

    [Header("Parent Connection")]
    public List<Transform> parentPath; // The path that leads into this junction
    public int parentTileIndex;        // The tile index on parentPath where this junction resides

    [Header("Branching Options")]
    public List<Transform> easyBranchPath;   // Easy route tiles (2-digit easy)
    public List<Transform> mediumBranchPath; // Medium route tiles (2-digit medium)
    public List<Transform> hardBranchPathLeft;  // First Hard route (3-Digit)
    public List<Transform> hardBranchPathRight; // Second Hard route (3-Digit)

    [Header("UI Arrows Parent")]
    public GameObject arrowContainerUI;     // Floating UI arrows or 3D world buttons

    void Start()
    {
        if (arrowContainerUI != null)
            arrowContainerUI.SetActive(false);
    }

    public void ShowChoiceArrows(bool show)
    {
        if (arrowContainerUI != null)
            arrowContainerUI.SetActive(show);
    }
}