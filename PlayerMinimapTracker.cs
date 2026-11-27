using UnityEngine;

public class PlayerMinimapTracker : MonoBehaviour
{
    [Header("Target to Follow")]
    public Transform targetPlayer;

    [Header("Minimap View Settings")]
    public float heightAbovePlayer = 20f;
    public float orthographicSize = 16f; // Adjust in Inspector to see 2-3 tiles around player
    public float smoothSpeed = 8f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        ApplyCameraSettings();
    }

    void LateUpdate()
    {
        if (targetPlayer == null) return;

        // Force camera orthographic size every frame so Inspector changes take effect instantly
        if (cam != null)
        {
            if (!cam.orthographic) cam.orthographic = true;
            cam.orthographicSize = orthographicSize;
        }

        // Position camera directly overhead of target player
        Vector3 targetPos = new Vector3(targetPlayer.position.x, targetPlayer.position.y + heightAbovePlayer, targetPlayer.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * smoothSpeed);

        // Lock direct top-down angle
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    private void ApplyCameraSettings()
    {
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = orthographicSize;
        }
    }

    public void SetTarget(Transform player)
    {
        targetPlayer = player;
    }
}