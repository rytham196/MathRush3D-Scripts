using System.Collections.Generic;
using UnityEngine;

public class WallFade : MonoBehaviour
{
    [Header("Target Players")]
    public List<Transform> players; // Assign PlayerA, PlayerB, PlayerC, PlayerD

    [Header("Settings")]
    public LayerMask wallLayer;     // Layer assigned to Walls AND Trees
    public float transparentAlpha = 0.2f;
    public float fadeSpeed = 8f;

    private List<Renderer> currentFadedRenderers = new List<Renderer>();
    private Dictionary<Renderer, Color[]> originalColors = new Dictionary<Renderer, Color[]>();

    void LateUpdate()
    {
        if (players == null || players.Count == 0) return;

        List<Renderer> newlyHitRenderers = new List<Renderer>();

        foreach (Transform player in players)
        {
            if (player == null) continue;

            Vector3 direction = player.position - transform.position;
            float distance = direction.magnitude;

            // Debug ray line in Scene view
            Debug.DrawRay(transform.position, direction, Color.yellow);

            // Cast raycast to find blocking colliders
            RaycastHit[] hits = Physics.RaycastAll(transform.position, direction.normalized, distance, wallLayer);

            foreach (RaycastHit hit in hits)
            {
                // Grab ALL child renderers under the tree/wall object (handles LOD groups & sub-meshes)
                Renderer[] parentRenderers = hit.collider.GetComponentsInChildren<Renderer>();

                foreach (Renderer rend in parentRenderers)
                {
                    if (rend == null) continue;

                    newlyHitRenderers.Add(rend);

                    // Cache original material colors if first time hitting
                    if (!originalColors.ContainsKey(rend))
                    {
                        Color[] colors = new Color[rend.materials.Length];
                        for (int m = 0; m < rend.materials.Length; m++)
                        {
                            colors[m] = rend.materials[m].HasProperty("_BaseColor") ?
                                        rend.materials[m].GetColor("_BaseColor") :
                                        rend.materials[m].color;
                        }
                        originalColors[rend] = colors;
                    }

                    // Apply transparency across all material slots on this renderer
                    for (int m = 0; m < rend.materials.Length; m++)
                    {
                        Material mat = rend.materials[m];
                        SetMaterialTransparent(mat);

                        Color targetColor = originalColors[rend][m];
                        targetColor.a = transparentAlpha;

                        Color currentColor = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : mat.color;
                        Color newColor = Color.Lerp(currentColor, targetColor, Time.deltaTime * fadeSpeed);

                        if (mat.HasProperty("_BaseColor"))
                            mat.SetColor("_BaseColor", newColor);
                        else
                            mat.color = newColor;
                    }
                }
            }
        }

        // Restore renderers that are no longer blocking players
        for (int i = currentFadedRenderers.Count - 1; i >= 0; i--)
        {
            Renderer rend = currentFadedRenderers[i];
            if (!newlyHitRenderers.Contains(rend) && rend != null && originalColors.ContainsKey(rend))
            {
                bool fullyRestored = true;

                for (int m = 0; m < rend.materials.Length; m++)
                {
                    Material mat = rend.materials[m];
                    Color targetColor = originalColors[rend][m];

                    Color currentColor = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : mat.color;
                    Color newColor = Color.Lerp(currentColor, targetColor, Time.deltaTime * fadeSpeed);

                    if (mat.HasProperty("_BaseColor"))
                        mat.SetColor("_BaseColor", newColor);
                    else
                        mat.color = newColor;

                    if (Mathf.Abs(currentColor.a - targetColor.a) > 0.05f)
                    {
                        fullyRestored = false;
                    }
                }

                if (fullyRestored)
                {
                    currentFadedRenderers.RemoveAt(i);
                }
            }
        }

        currentFadedRenderers = newlyHitRenderers;
    }

    private void SetMaterialTransparent(Material mat)
    {
        mat.SetFloat("_Surface", 1); // 1 = Transparent in URP
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
    }
}