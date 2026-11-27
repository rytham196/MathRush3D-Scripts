using UnityEngine;

public class ArrowHighlightEffect : MonoBehaviour
{
    [Header("Hover / Bounce Settings")]
    public bool enableBounce = true;
    public float bounceSpeed = 3f;
    public float bounceHeight = 0.25f;

    [Header("Pulsing Scale Settings")]
    public bool enablePulse = true;
    public float pulseSpeed = 4f;
    public float pulseAmount = 0.15f;

    [Header("Material Glow / Color Effect")]
    public bool enableGlow = true;
    public Color normalColor = Color.white;
    public Color hoverColor = Color.yellow;

    private Vector3 startLocalPosition;
    private Vector3 startLocalScale;
    private Renderer arrowRenderer;
    private Material arrowMaterial;

    void Awake()
    {
        startLocalPosition = transform.localPosition;
        startLocalScale = transform.localScale;

        arrowRenderer = GetComponent<Renderer>();
        if (arrowRenderer != null)
        {
            // Creates an instance of the material so it doesn't modify project assets permanently
            arrowMaterial = arrowRenderer.material;
            if (arrowMaterial.HasProperty("_Color"))
            {
                normalColor = arrowMaterial.color;
            }
        }
    }

    void OnEnable()
    {
        // Reset scale and position when arrows are activated at a junction
        transform.localPosition = startLocalPosition;
        transform.localScale = startLocalScale;

        if (arrowMaterial != null && arrowMaterial.HasProperty("_Color"))
        {
            arrowMaterial.color = normalColor;
        }
    }

    void Update()
    {
        // 1. Up-and-Down Floating Bounce
        if (enableBounce)
        {
            float newY = startLocalPosition.y + Mathf.Sin(Time.time * bounceSpeed) * bounceHeight;
            transform.localPosition = new Vector3(startLocalPosition.x, newY, startLocalPosition.z);
        }

        // 2. Pulsing Scale Effect
        if (enablePulse)
        {
            float scaleFactor = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            transform.localScale = startLocalScale * scaleFactor;
        }
    }

    // 3. Mouse Hover Glow Effect
    void OnMouseEnter()
    {
        if (enableGlow && arrowMaterial != null && arrowMaterial.HasProperty("_Color"))
        {
            arrowMaterial.color = hoverColor;
        }

        // Slightly increase scale on hover
        transform.localScale = startLocalScale * (1f + pulseAmount * 2f);
    }

    void OnMouseExit()
    {
        if (enableGlow && arrowMaterial != null && arrowMaterial.HasProperty("_Color"))
        {
            arrowMaterial.color = normalColor;
        }

        transform.localScale = startLocalScale;
    }
}