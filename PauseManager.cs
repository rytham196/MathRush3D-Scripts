using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("UI Panel References")]
    public GameObject pauseMenuPanel;

    [Header("Scene Settings")]
    public string mainMenuSceneName = "MainMenuScene";

    private bool isPaused = false;

    void Start()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();

        isPaused = true;
        Time.timeScale = 0f; // Freezes Time.deltaTime automatically across all scripts

        if (MathQuestionUI.Instance != null)
        {
            MathQuestionUI.Instance.OnPauseGame();
        }

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();

        isPaused = false;
        Time.timeScale = 1f; // Unfreezes Time.deltaTime

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);

        if (MathQuestionUI.Instance != null)
        {
            MathQuestionUI.Instance.OnResumeGame();
        }
    }

    // Returns to Main Menu cleanly via Loading Screen
    // Returns to Main Menu cleanly via Loading Screen
    public void OpenMainMenu()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        Time.timeScale = 1f;

        // Show Interstitial Ad when exiting to Main Menu from Pause
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitialAd();
        }

        LoadingManager.LoadScene(mainMenuSceneName);
    }

    // Restarts current game scene via Loading Screen
    // Example in PauseManager or EnergyBoardManager upon clicking Restart:
    public void RestartGame()
    {
        Time.timeScale = 1f;

        // Show test interstitial ad before transitioning scene
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitialAd();
        }

        LoadingManager.LoadScene(SceneManager.GetActiveScene().name);
    }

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