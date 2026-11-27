using UnityEngine;

public class MobileTouchCameraController : MonoBehaviour
{
    public static MobileTouchCameraController Instance;

    [Header("Target Tracking")]
    public Transform activePlayerTarget;
    public bool isFollowingPlayer = true;

    [Header("Auto-Refocus Settings")]
    public bool autoRefocusOnTurn = false; // Enables/disables auto-refocusing when a new turn starts

    [Header("Camera Height Controls")]
    public float currentHeight = 18f;         // Elevation independent of pitch angle
    public float minHeight = 4f;              // Lowest elevation limit
    public float maxHeight = 60f;             // Highest elevation limit
    public float heightSensitivity = 0.08f;

    [Header("Camera Pitch & Downward Angle")]
    public float currentPitch = 45f;          // Downward tilt angle independent of height
    public float minPitch = 15f;              // Flat view limit
    public float maxPitch = 80f;              // Overhead view limit
    public float pitchSensitivity = 0.15f;

    [Header("Distance & Orbit Settings")]
    public float followDistance = 14f;        // Base distance from target
    public float minDistance = 6f;            // Zoom in limit
    public float maxDistance = 45f;           // Zoom out limit

    [Header("Gesture Sensitivities")]
    public float panSensitivity = 0.03f;
    public float zoomSensitivity = 0.05f;
    public float rotateSensitivity = 0.15f;

    [Header("Camera Clamping Limits (Board Space)")]
    public float minX = -40f;
    public float maxX = 40f;
    public float minZ = -40f;
    public float maxZ = 40f;

    [Header("Terrain Protection Settings")]
    public Terrain targetTerrain;              // Drag your scene Terrain here (optional auto-finds)
    public float minGroundClearance = 2.5f;   // Minimum distance camera must stay ABOVE terrain surface
    public LayerMask groundLayer;              // Set to Terrain / Ground layer

    [Header("Smoothing")]
    public float smoothSpeed = 10f;

    private float currentYaw = 0f;
    private float currentDistance = 14f;
    private Vector3 currentLookAtPosition;

    void Awake()
    {
        if (Instance == null) Instance = this;

        // Auto-find Terrain in scene if not manually assigned
        if (targetTerrain == null)
        {
            targetTerrain = Terrain.activeTerrain;
        }
    }

    void Start()
    {
        // Capture initial Transform values set by your Editor alignment
        Vector3 angles = transform.eulerAngles;
        currentPitch = angles.x;
        currentYaw = angles.y;

        // Calculate height relative to world height
        currentHeight = transform.position.y;

        // Compute starting distance dynamically without forcing a snap
        if (activePlayerTarget != null)
        {
            currentLookAtPosition = activePlayerTarget.position;
            Vector3 offset = transform.position - currentLookAtPosition;
            currentDistance = Mathf.Clamp(offset.magnitude, minDistance, maxDistance);
        }
        else
        {
            currentLookAtPosition = transform.position + transform.forward * followDistance;
            currentDistance = followDistance;
        }

        // Default to NOT following automatically on launch so initial view is preserved
        isFollowingPlayer = autoRefocusOnTurn;
    }

    void LateUpdate()
    {
        HandleTouchInput();
        HandleMouseInput(); // Supported for Unity Editor testing

        // Smoothly follow active player target if player is not manually dragging AND following is enabled
        if (isFollowingPlayer && activePlayerTarget != null)
        {
            currentLookAtPosition = Vector3.Lerp(currentLookAtPosition, activePlayerTarget.position, Time.deltaTime * smoothSpeed);
        }

        // Clamp board area bounds (X & Z)
        currentLookAtPosition.x = Mathf.Clamp(currentLookAtPosition.x, minX, maxX);
        currentLookAtPosition.z = Mathf.Clamp(currentLookAtPosition.z, minZ, maxZ);

        // Calculate pitch angle and height position independently
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
        Vector3 desiredPosition = currentLookAtPosition - (rotation * Vector3.forward * currentDistance);

        // Directly apply separate height offset
        desiredPosition.y = currentLookAtPosition.y + currentHeight;

        // --- TERRAIN COLLISION & GROUND PROTECTION ---
        desiredPosition = ClampAboveTerrain(desiredPosition);

        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * smoothSpeed);
    }

    /// <summary>
    /// Prevents the camera from clipping inside or going below mountain terrain slopes.
    /// </summary>
    private Vector3 ClampAboveTerrain(Vector3 targetPos)
    {
        float terrainHeightAtPos = 0f;

        // 1. Get height using Unity Terrain API if assigned
        if (targetTerrain != null)
        {
            terrainHeightAtPos = targetTerrain.SampleHeight(targetPos) + targetTerrain.transform.position.y;
        }
        // 2. Fallback Physics Raycast down to detect ground mesh
        else
        {
            RaycastHit hit;
            if (Physics.Raycast(targetPos + Vector3.up * 100f, Vector3.down, out hit, 200f, groundLayer))
            {
                terrainHeightAtPos = hit.point.y;
            }
        }

        // Clamp camera Y position so it never drops below (terrain height + minGroundClearance)
        float minimumAllowedY = terrainHeightAtPos + minGroundClearance;
        if (targetPos.y < minimumAllowedY)
        {
            targetPos.y = minimumAllowedY;
        }

        return targetPos;
    }

    private void HandleTouchInput()
    {
        // 1. Single Touch: Pan smoothly across board space
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                isFollowingPlayer = false;

                Vector2 delta = touch.deltaPosition;

                Vector3 camForward = transform.forward;
                camForward.y = 0;
                camForward.Normalize();

                Vector3 camRight = transform.right;
                camRight.y = 0;
                camRight.Normalize();

                Vector3 moveDelta = (-camRight * delta.x - camForward * delta.y) * panSensitivity * (currentDistance / 10f);
                currentLookAtPosition += moveDelta;
            }
        }
        // 2. Two Touches: Handles Zoom, Orbit (Yaw), Height Elevation, and Pitch Tilt
        else if (Input.touchCount == 2)
        {
            isFollowingPlayer = false;

            Touch touchZero = Input.GetTouch(0);
            Touch touchOne = Input.GetTouch(1);

            Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
            Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

            float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;
            float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

            // A. Pinch-to-Zoom (Distance from target)
            if (Mathf.Abs(deltaMagnitudeDiff) > 2.0f)
            {
                currentDistance += deltaMagnitudeDiff * zoomSensitivity;
                currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
            }

            // B. Two-Finger Horizontal Orbit (Yaw Rotation)
            Vector2 prevDir = touchZeroPrevPos - touchOnePrevPos;
            Vector2 currentDir = touchZero.position - touchOne.position;
            float angleDelta = Vector2.SignedAngle(prevDir, currentDir);

            if (Mathf.Abs(angleDelta) > 0.8f && Mathf.Abs(deltaMagnitudeDiff) < 4.0f)
            {
                currentYaw += angleDelta * rotateSensitivity;
            }

            // C. Two-Finger Vertical Parallel Drag: Adjusts Camera Height directly
            float averageYDelta = (touchZero.deltaPosition.y + touchOne.deltaPosition.y) * 0.5f;

            // If both fingers move vertically in parallel without pinching/rotating, adjust Height
            if (Mathf.Abs(averageYDelta) > 1.5f && Mathf.Abs(deltaMagnitudeDiff) < 2.5f && Mathf.Abs(angleDelta) < 1.0f)
            {
                currentHeight -= averageYDelta * heightSensitivity * 10f;
                currentHeight = Mathf.Clamp(currentHeight, minHeight, maxHeight);
            }
        }
        // 3. Fallback: 3-Finger Drag (Works if device OS permits 3-finger gestures)
        else if (Input.touchCount == 3)
        {
            isFollowingPlayer = false;

            float averageYDelta = (Input.GetTouch(0).deltaPosition.y + Input.GetTouch(1).deltaPosition.y + Input.GetTouch(2).deltaPosition.y) / 3f;
            currentHeight -= averageYDelta * heightSensitivity * 10f;
            currentHeight = Mathf.Clamp(currentHeight, minHeight, maxHeight);
        }
    }

    private void HandleMouseInput()
    {
        // Right-Click Drag: Pitch Angle & Orbit Yaw
        if (Input.GetMouseButton(1) && !Input.GetKey(KeyCode.LeftShift))
        {
            isFollowingPlayer = false;
            currentYaw += Input.GetAxis("Mouse X") * 2f;
            currentPitch -= Input.GetAxis("Mouse Y") * 2f;
            currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);
        }

        // Shift + Right-Click Drag: Camera Elevation / Height
        if (Input.GetMouseButton(1) && Input.GetKey(KeyCode.LeftShift))
        {
            isFollowingPlayer = false;
            currentHeight -= Input.GetAxis("Mouse Y") * 5f;
            currentHeight = Mathf.Clamp(currentHeight, minHeight, maxHeight);
        }

        // Left-Click Drag: Pan camera across board space
        if (Input.GetMouseButton(0) && !Input.GetMouseButton(1))
        {
            if (Mathf.Abs(Input.GetAxis("Mouse X")) > 0.1f || Mathf.Abs(Input.GetAxis("Mouse Y")) > 0.1f)
            {
                isFollowingPlayer = false;

                Vector3 camForward = transform.forward;
                camForward.y = 0;
                camForward.Normalize();

                Vector3 camRight = transform.right;
                camRight.y = 0;
                camRight.Normalize();

                Vector3 moveDelta = (-camRight * Input.GetAxis("Mouse X") - camForward * Input.GetAxis("Mouse Y")) * panSensitivity * 10f;
                currentLookAtPosition += moveDelta;
            }
        }

        // Mouse Wheel: Zoom Distance
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            isFollowingPlayer = false;
            currentDistance -= scroll * 10f;
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        }
    }

    public void FocusOnPlayer(Transform playerTransform)
    {
        activePlayerTarget = playerTransform;

        if (autoRefocusOnTurn)
        {
            if (playerTransform != null)
            {
                currentLookAtPosition = playerTransform.position;
            }
            isFollowingPlayer = true;
        }
    }

    public void SetAutoRefocus(bool isEnabled)
    {
        autoRefocusOnTurn = isEnabled;
        if (!isEnabled)
        {
            isFollowingPlayer = false;
        }
    }

    public void RecenterCamera()
    {
        if (activePlayerTarget != null)
        {
            currentLookAtPosition = activePlayerTarget.position;
            isFollowingPlayer = true;
        }
    }

    public bool IsPlayerTouchingCamera()
    {
        return Input.touchCount > 0 || Input.GetMouseButton(0) || Input.GetMouseButton(1);
    }
}