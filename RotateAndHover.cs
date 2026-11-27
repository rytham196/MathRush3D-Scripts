using UnityEngine;

public class RotateAndHover : MonoBehaviour
{
    public float rotationSpeed = 50f;
    public float hoverSpeed = 5f;
    public float hoverHeight = 0.2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        // Rotate continuously around the Y axis
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.World);

        // Gentle up-and-down hovering motion
        float newY = startPosition.y + Mathf.Sin(Time.time * hoverSpeed) * hoverHeight;
        transform.localPosition = new Vector3(startPosition.x, newY, startPosition.z);
    }
}