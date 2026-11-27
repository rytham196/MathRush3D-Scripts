using UnityEngine;

public class ThreeDBranchArrow : MonoBehaviour
{
    [Header("Route Configuration")]
    [Tooltip("0 = Easy, 1 = Medium, 2 = Hard Route Left, 3 = Hard Route Right")]
    public int routeType = 0;

    [Header("Parent Junction Owner")]
    public BranchJunction parentJunction; // Assign the specific BranchJunction tile this arrow belongs to

    private void Start()
    {
        // Auto-find parent junction if not assigned in Inspector
        if (parentJunction == null)
        {
            parentJunction = GetComponentInParent<BranchJunction>();
        }
    }

    private void OnMouseDown()
    {
        BranchBoardManager manager = FindFirstObjectByType<BranchBoardManager>();
        if (manager != null)
        {
            // Only allow clicking this arrow if its parent junction is the ACTIVE junction!
            if (manager.GetCurrentJunction() == parentJunction)
            {
                manager.SelectBranchRoute(routeType);
            }
            else
            {
                Debug.LogWarning($"[ThreeDBranchArrow] Arrow clicked on {name}, but player is not standing at this junction!");
            }
        }
    }
}