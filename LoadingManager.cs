using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    // Global static variable storing the target scene name across scenes
    public static string targetSceneName = "MainMenuScene";

    [Header("UI References")]
    public Image progressBarFill;
    public TMP_Text progressText;

    [Header("Settings")]
    public float minLoadingTime = 1.0f; // Minimum time screen displays to prevent rapid flickering

    private void Start()
    {
        // Automatically begin asynchronous scene loading on scene launch
        StartCoroutine(LoadTargetSceneAsync());
    }

    /// <summary>
    /// Call this static method from any menu or pause button to load a new scene with a loading screen.
    /// Example: LoadingManager.LoadScene("GameScene2");
    /// </summary>
    public static void LoadScene(string sceneName)
    {
        targetSceneName = sceneName;
        Time.timeScale = 1f; // Ensure time scale is unfrozen before scene switch
        SceneManager.LoadScene("LoadingScene");
    }

    private IEnumerator LoadTargetSceneAsync()
    {
        float timer = 0f;

        // Start background async operation
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(targetSceneName);

        // Prevent the new scene from activating until we finish UI transitions
        asyncLoad.allowSceneActivation = false;

        while (!asyncLoad.isDone)
        {
            timer += Time.unscaledDeltaTime;

            // Unity's async progress caps at 0.9 when ready to activate
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);

            // Update Progress Bar & Text
            if (progressBarFill != null)
            {
                progressBarFill.fillAmount = progress;
            }

            if (progressText != null)
            {
                progressText.text = $"Loading... {Mathf.RoundToInt(progress * 100f)}%";
            }

            // Once loading is complete and minimum time has passed, activate the new scene
            if (asyncLoad.progress >= 0.9f && timer >= minLoadingTime)
            {
                if (progressText != null) progressText.text = "Loading... 100%";
                if (progressBarFill != null) progressBarFill.fillAmount = 1f;

                yield return new WaitForSecondsRealtime(0.2f);
                asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}