using System.Collections.Generic;
using UnityEngine;

public class DynamicMinimap : MonoBehaviour
{
    [Header("Targets to Track")]
    public List<Transform> players; // Assign PlayerA, PlayerB, PlayerC, PlayerD

    [Header("Minimap Height & Angle")]
    public float fixedCameraHeight = 50f; // Keeps top-down view above high walls/trees

    [Header("Zoom Settings")]
    public float minOrthographicSize = 15f; // Zoom-in limit (when players are close together)
    public float maxOrthographicSize = 45f; // Zoom-out limit (when players spread across the map)
    public float padding = 5f;              // Extra boundary margin around players
    public float smoothSpeed = 3f;          // Smooth camera transition speed

    private Camera minimapCam;

    void Start()
    {
        minimapCam = GetComponent<Camera>();

        // Ensure camera projection is Orthographic for top-down 2D minimap
        if (minimapCam != null)
        {
            minimapCam.orthographic = true;
        }
    }

    void LateUpdate()
    {
        if (players == null || players.Count == 0 || minimapCam == null) return;

        // 1. Calculate bounding box containing all active players
        Bounds playerBounds = GetPlayerBounds();

        // 2. Position camera directly above the calculated center point
        Vector3 targetPosition = new Vector3(playerBounds.center.x, fixedCameraHeight, playerBounds.center.z);
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothSpeed);

        // 3. Calculate required orthographic zoom based on max horizontal/vertical distance
        float greatestExtent = Mathf.Max(playerBounds.extents.x, playerBounds.extents.z);
        float targetSize = Mathf.Clamp(greatestExtent + padding, minOrthographicSize, maxOrthographicSize);

        // 4. Smoothly interpolate orthographic size
        minimapCam.orthographicSize = Mathf.Lerp(minimapCam.orthographicSize, targetSize, Time.deltaTime * smoothSpeed);
    }

    // Encapsulates all player positions into a single bounding box
    private Bounds GetPlayerBounds()
    {
        Bounds bounds = new Bounds();
        bool hasValidPlayer = false;

        for (int i = 0; i < players.Count; i++)
        {
            if (players[i] != null)
            {
                if (!hasValidPlayer)
                {
                    bounds = new Bounds(players[i].position, Vector3.zero);
                    hasValidPlayer = true;
                }
                else
                {
                    bounds.Encapsulate(players[i].position);
                }
            }
        }

        return bounds;
    }
}