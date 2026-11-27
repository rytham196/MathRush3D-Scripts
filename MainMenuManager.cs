using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Controls")]
    public TMP_Dropdown playerCountDropdown;   // Total Players Dropdown (2, 3, 4)
    public TMP_Dropdown humanCountDropdown;    // Human Players Dropdown (1, 2, 3, 4)
    public Toggle fillCpuToggle;               // CPU Toggle

    [Header("UI Sub-Panels")]
    public GameObject speedSolvePanel;         // Sub-panel for Speed Solve Sprint

    [Header("CPU Settings")]
    public TMP_Dropdown cpuDifficultyDropdown; // Options: "Easy", "Medium", "Hard"

    void Start()
    {
        // 1. Initialize Toggle State
        if (fillCpuToggle != null)
        {
            fillCpuToggle.isOn = GameSettings.fillRemainingWithCPU;
        }

        // 2. Read Total Players from Dropdown Index (0 = 2 Players, 1 = 3 Players, 2 = 4 Players)
        if (playerCountDropdown != null)
        {
            GameSettings.totalPlayerCount = playerCountDropdown.value + 2;
        }

        // 3. Read Human Players from Dropdown Index (0 = 1 Human, 1 = 2 Humans, etc.)
        if (humanCountDropdown != null)
        {
            GameSettings.humanPlayerCount = humanCountDropdown.value + 1;
        }

        // 4. Populate dynamic options without overriding user selection
        RefreshHumanDropdownOptions();

        if (cpuDifficultyDropdown != null)
        {
            cpuDifficultyDropdown.value = (int)GameSettings.cpuDifficulty;
        }
    }

    public void OnCpuDifficultyChanged(int index)
    {
        GameSettings.cpuDifficulty = (CpuDifficulty)index;
    }

    // Call from Total Players Dropdown -> On Value Changed (Int32)
    public void OnTotalPlayersChanged(int index)
    {
        // Index 0 = 2 Players, Index 1 = 3 Players, Index 2 = 4 Players
        GameSettings.totalPlayerCount = index + 2;

        if (GameSettings.humanPlayerCount > GameSettings.totalPlayerCount)
        {
            GameSettings.humanPlayerCount = GameSettings.totalPlayerCount;
        }

        RefreshHumanDropdownOptions();
    }

    // Call from Human Players Dropdown -> On Value Changed (Int32)
    public void OnHumanPlayersChanged(int index)
    {
        // Index 0 = 1 Human, Index 1 = 2 Humans, Index 2 = 3 Humans, Index 3 = 4 Humans
        GameSettings.humanPlayerCount = index + 1;
    }

    // Rebuilds human dropdown options list based on Total Players
    public void RefreshHumanDropdownOptions()
    {
        if (humanCountDropdown == null) return;

        humanCountDropdown.ClearOptions();
        List<string> options = new List<string>();

        for (int i = 1; i <= GameSettings.totalPlayerCount; i++)
        {
            options.Add($"{i} Human{(i > 1 ? "s" : "")}");
        }

        humanCountDropdown.AddOptions(options);

        // Clamp dropdown value index within safe range
        int selectedIndex = Mathf.Clamp(GameSettings.humanPlayerCount - 1, 0, options.Count - 1);
        humanCountDropdown.value = selectedIndex;
        humanCountDropdown.RefreshShownValue();
    }

    // Call from CPU Toggle -> On Value Changed (Boolean)
    public void OnCpuToggleChanged(bool fillWithCpu)
    {
        GameSettings.fillRemainingWithCPU = fillWithCpu;
    }

    // Mode Buttons
    public void SelectClassicMode()
    {
        GameSettings.selectedLevelScene = "GameScene1";
        PlayGame();
    }

    public void OpenSpeedSolvePanel()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        if (speedSolvePanel != null) speedSolvePanel.SetActive(true);
    }

    public void CloseSpeedSolvePanel()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        if (speedSolvePanel != null) speedSolvePanel.SetActive(false);
    }

    public void SelectSpeedSolveScene2()
    {
        GameSettings.selectedLevelScene = "GameScene2";
        PlayGame();
    }

    public void SelectSpeedSolveScene3()
    {
        GameSettings.selectedLevelScene = "GameScene3";
        PlayGame();
    }

    // Call from Scene 3 Card / Button inside SpeedSolvePanel
    public void SelectSpeedSolveScene4()
    {
        GameSettings.selectedLevelScene = "GameScene4"; // Must match your exact scene file name
        PlayGame();
    }

    // Call from START GAME Button
    public void PlayGame()
    {
        // Force final sync from UI state
        if (playerCountDropdown != null) GameSettings.totalPlayerCount = playerCountDropdown.value + 2;
        if (humanCountDropdown != null) GameSettings.humanPlayerCount = humanCountDropdown.value + 1;
        if (fillCpuToggle != null) GameSettings.fillRemainingWithCPU = fillCpuToggle.isOn;

        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();

        // Replaces direct SceneManager call with smooth Async Loading Screen!
        LoadingManager.LoadScene(GameSettings.selectedLevelScene);
    }
    // Call from EXIT Button -> On Click ()
    public void ExitGame()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClickSound();
        }

        Debug.Log("Exiting Application...");
        Application.Quit();
    }
}