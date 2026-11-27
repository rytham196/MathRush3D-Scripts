using UnityEngine;

public class RulesManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject rulesPanel; // Drag your RulesPanel here in the Inspector

    void Start()
    {
        // Ensure the Rules panel stays hidden when the Main Menu loads
        if (rulesPanel != null)
        {
            rulesPanel.SetActive(false);
        }
    }

    // Assign to the "Rules / Info" Button -> On Click ()
    public void OpenRulesPanel()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClickSound();
        }

        if (rulesPanel != null)
        {
            rulesPanel.SetActive(true);
        }
    }

    // Assign to the "Back" Button inside RulesPanel -> On Click ()
    public void CloseRulesPanel()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClickSound();
        }

        if (rulesPanel != null)
        {
            rulesPanel.SetActive(false);
        }
    }
}