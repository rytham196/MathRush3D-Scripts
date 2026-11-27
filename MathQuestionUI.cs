using System.Collections;
using TMPro;
using UnityEngine;

public class MathQuestionUI : MonoBehaviour
{
    public static MathQuestionUI Instance;

    [Header("UI References")]
    public GameObject mathPanel;
    public TMP_Text questionText;
    public TMP_Text answerDisplayText;
    public TMP_Text timerText;

    [Header("Settings")]
    public float timeLimitSeconds = 10f;

    private int num1;
    private int num2;
    private int correctAnswer;
    private string currentInput = "";

    private float timerRemaining;
    private bool isAnswering = false;

    private System.Action<int> onQuestionCompleted;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (mathPanel != null) mathPanel.SetActive(false);
    }

    private void Update()
    {
        if (isAnswering)
        {
            timerRemaining -= Time.deltaTime;
            if (timerText != null)
                timerText.text = $"Time: {Mathf.CeilToInt(timerRemaining)}s";

            if (timerRemaining <= 0f)
            {
                // Timeout: 0 steps earned
                isAnswering = false;
                if (mathPanel != null) mathPanel.SetActive(false);
                onQuestionCompleted?.Invoke(0);
            }
        }
    }

    public void AskQuestion(int difficulty, System.Action<int> callback)
    {
        onQuestionCompleted = callback;
        currentInput = "";
        if (answerDisplayText != null) answerDisplayText.text = "";

        GenerateQuestion(difficulty);

        timerRemaining = timeLimitSeconds;
        isAnswering = true;

        if (mathPanel != null) mathPanel.SetActive(true);
    }

    void GenerateQuestion(int difficulty)
    {
        // 0 = Easy, 1 = Medium, 2 = Hard
        if (difficulty == 0)
        {
            num1 = Random.Range(20, 100);
            num2 = Random.Range(20, 100);
        }
        else if (difficulty == 1)
        {
            num1 = Random.Range(20, 100);
            num2 = Random.Range(100, 1000);
        }
        else
        {
            num1 = Random.Range(500, 1000);
            num2 = Random.Range(500, 1000);
        }

        correctAnswer = num1 + num2;

        if (questionText != null)
            questionText.text = $"{num1} + {num2} = ?";
    }

    // Call from Keypad Buttons (0-9)
    public void OnNumberButtonPressed(int digit)
    {
        if (!isAnswering) return;

        // Triggers dedicated keypad sound (DM-CGS-44)
        if (AudioManager.Instance != null) AudioManager.Instance.PlayKeypadClickSound();

        if (currentInput.Length < 4)
        {
            currentInput += digit.ToString();
            if (answerDisplayText != null) answerDisplayText.text = currentInput;

            CheckAnswerAuto();
        }
    }

    // Call from Keypad Backspace Button
    public void OnBackspacePressed()
    {
        if (!isAnswering) return;

        // Triggers dedicated keypad sound (DM-CGS-44)
        if (AudioManager.Instance != null) AudioManager.Instance.PlayKeypadClickSound();

        if (currentInput.Length > 0)
        {
            currentInput = currentInput.Substring(0, currentInput.Length - 1);
            if (answerDisplayText != null) answerDisplayText.text = currentInput;
        }
    }

    void CheckAnswerAuto()
    {
        if (int.TryParse(currentInput, out int val))
        {
            if (val == correctAnswer)
            {
                isAnswering = false;
                int stepsEarned = Mathf.CeilToInt(timerRemaining);

                if (mathPanel != null) mathPanel.SetActive(false);

                onQuestionCompleted?.Invoke(stepsEarned);
            }
        }
    }

    public void OnPauseGame()
    {
        if (mathPanel != null && isAnswering) mathPanel.SetActive(false);
    }

    public void OnResumeGame()
    {
        if (mathPanel != null && isAnswering) mathPanel.SetActive(true);
    }
}