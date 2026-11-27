using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BranchBoardManager : MonoBehaviour
{
    [Header("Players Roster")]
    public List<Transform> allAvailablePlayers; // Assign PlayerA, PlayerB, PlayerC, PlayerD
    [HideInInspector] public List<Transform> activePlayers = new List<Transform>();

    public List<Transform> players => activePlayers; // Compatibility reference

    [Header("Initial Starting Path")]
    public List<Transform> mainStartPath;

    [Header("UI State & References")]
    public TMP_Text statusText;
    public GameObject branchChoiceContainer;

    [Header("End Page / Victory UI References")]
    public GameObject endPagePanel;
    public TMP_Text winnerText;
    public Camera victoryCamera;

    [Header("Final Game Over Panel References")]
    public GameObject gameOverPanel;        // Assign your Final Game Over Panel UI
    public TMP_Text gameOverTitleText;     // Text for "GAME OVER"
    public TMP_Text finalRankingsText;     // Text for showing 1st, 2nd, 3rd, 4th place

    private int currentPlayerIndex = 0;
    private int currentTileIndex = 0;

    // Independent path and index tracking per player
    private List<List<Transform>> playerPaths = new List<List<Transform>>();
    private int[] playerTileIndices;

    // History stack of physical tiles visited by each player (for exact 5-step bump rewind)
    private List<List<Transform>> playerTileHistory = new List<List<Transform>>();

    // Track finished players & rank tracking (1st, 2nd, 3rd...)
    private bool[] playerHasFinished;
    private int finishedCount = 0;

    // Ranking storage: rankOrder[0] = 1st place player index, rankOrder[1] = 2nd place, etc.
    private List<int> finishedRankOrder = new List<int>();

    private int remainingStepsToMove = 0;
    private BranchJunction currentJunction;

    void Start()
    {
        ConfigurePlayersFromSettings();
        InitializePlayers();

        if (endPagePanel != null) endPagePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryCamera != null) victoryCamera.gameObject.SetActive(false);

        StartTurn();
    }

    void ConfigurePlayersFromSettings()
    {
        activePlayers.Clear();

        int totalActiveCount = GameSettings.fillRemainingWithCPU  ? GameSettings.totalPlayerCount
            : GameSettings.humanPlayerCount;

        totalActiveCount = Mathf.Clamp(totalActiveCount, 2, allAvailablePlayers.Count);

        for (int i = 0; i < allAvailablePlayers.Count; i++)
        {
            if (i < totalActiveCount)
            {
                allAvailablePlayers[i].gameObject.SetActive(true);
                activePlayers.Add(allAvailablePlayers[i]);
            }
            else
            {
                allAvailablePlayers[i].gameObject.SetActive(false);
            }
        }
    }

    void InitializePlayers()
    {
        if (activePlayers == null || activePlayers.Count == 0) return;

        playerTileIndices = new int[activePlayers.Count];
        playerHasFinished = new bool[activePlayers.Count];
        playerPaths.Clear();
        playerTileHistory.Clear();
        finishedRankOrder.Clear();

        for (int i = 0; i < activePlayers.Count; i++)
        {
            playerTileIndices[i] = 0;
            playerHasFinished[i] = false;
            playerPaths.Add(mainStartPath);

            List<Transform> history = new List<Transform>();
            if (mainStartPath != null && mainStartPath.Count > 0)
            {
                history.Add(mainStartPath[0]);
            }
            playerTileHistory.Add(history);
        }

        if (mainStartPath != null && mainStartPath.Count > 0)
        {
            UpdateAllPlayerPositionsOnTileExplicit(mainStartPath[0]);
        }
    }

    public void OnTurnStarted()
    {
        StartTurn();
    }

    void StartTurn()
    {
        // 1. Skip finished players
        if (playerHasFinished[currentPlayerIndex])
        {
            AdvanceToNextTurn();
            return;
        }

        // 2. Stop game if all except 1 player finished
        if (finishedCount >= activePlayers.Count - 1)
        {
            if (statusText != null) statusText.gameObject.SetActive(false);
            TriggerGameOver();
            return;
        }

        if (statusText != null) statusText.gameObject.SetActive(true);

        UpdateCamera();
        UpdateUI();

        // 3. CHECK IF CURRENT TURN IS CONTROLLED BY CPU AI
        if (GameSettings.IsCPUPlayer(currentPlayerIndex))
        {
            StartCoroutine(ExecuteCPUTurn());
        }
        else
        {
            // Human player: Ask math question via MathQuestionUI
            int difficulty = GetCurrentTileDifficulty();

            if (MathQuestionUI.Instance != null)
            {
                MathQuestionUI.Instance.AskQuestion(difficulty, (stepsEarned) =>
                {
                    if (stepsEarned > 0)
                    {
                        StartCoroutine(MovePlayerAlongPath(stepsEarned));
                    }
                    else
                    {
                        if (statusText != null)
                            statusText.text = $"Player {currentPlayerIndex + 1} timed out \n 0 steps";
                        StartCoroutine(WaitAndNextTurn(1.5f));
                    }
                });
            }
        }
    }

    private IEnumerator ExecuteCPUTurn()
    {
        if (statusText != null)
        {
            statusText.text = $"Player {currentPlayerIndex + 1} (CPU - {GameSettings.cpuDifficulty}) thinking...";
        }

        yield return new WaitForSeconds(1.0f);

        int stepsEarned = 1;

        // Calculate step reward based on CPU Difficulty
        switch (GameSettings.cpuDifficulty)
        {
            case CpuDifficulty.Easy:
                // Easy AI: 1 to 2 steps (slower math solve)
                stepsEarned = Random.Range(1, 4);
                break;

            case CpuDifficulty.Medium:
                // Medium AI: 1 to 3 steps
                stepsEarned = Random.Range(3, 6);
                break;

            case CpuDifficulty.Hard:
                // Hard AI: 2 to 4 steps (fast math solve)
                stepsEarned = Random.Range(4, 8);
                break;
        }

        if (statusText != null)
        {
            statusText.text = $"Player {currentPlayerIndex + 1} (CPU) earned {stepsEarned} steps!";
        }

        yield return new WaitForSeconds(0.8f);

        StartCoroutine(MovePlayerAlongPath(stepsEarned));
    }

    private IEnumerator MovePlayerAlongPath(int totalSteps)
    {
        remainingStepsToMove = totalSteps;

        while (remainingStepsToMove > 0)
        {
            List<Transform> currentPath = playerPaths[currentPlayerIndex];
            int currentIdx = playerTileIndices[currentPlayerIndex];

            Transform oldTile = (currentIdx >= 0 && currentIdx < currentPath.Count) ? currentPath[currentIdx] : null;

            playerTileIndices[currentPlayerIndex]++;
            currentIdx = playerTileIndices[currentPlayerIndex];

            if (currentIdx >= currentPath.Count)
            {
                playerTileIndices[currentPlayerIndex] = currentPath.Count - 1;
                currentIdx = playerTileIndices[currentPlayerIndex];
                if (oldTile != null) UpdateAllPlayerPositionsOnTileExplicit(oldTile);
                UpdateAllPlayerPositionsOnTileExplicit(currentPath[currentIdx]);
                break;
            }

            Transform landedTile = currentPath[currentIdx];

            playerTileHistory[currentPlayerIndex].Add(landedTile);

            if (oldTile != null) UpdateAllPlayerPositionsOnTileExplicit(oldTile);
            UpdateAllPlayerPositionsOnTileExplicit(landedTile);

            if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();

            if (landedTile.CompareTag("VictoryTile"))
            {
                HandlePlayerReachedVictory();
                yield break;
            }

            remainingStepsToMove--;

            yield return new WaitForSeconds(0.35f);

            BranchJunction junction = landedTile.GetComponent<BranchJunction>();
            if (junction != null)
            {
                currentJunction = junction;

                if (GameSettings.IsCPUPlayer(currentPlayerIndex))
                {
                    // CPU automatically picks a valid branch direction
                    int cpuRouteChoice = SelectCPUBranchChoice(junction);
                    SelectBranchRoute(cpuRouteChoice);
                    yield break;
                }
                else
                {
                    junction.ShowChoiceArrows(true);

                    if (AudioManager.Instance != null) AudioManager.Instance.PlayRewardSound();
                    if (statusText != null) statusText.text = $"Player {currentPlayerIndex + 1}: Choose a Direction!";

                    yield break;
                }
            }
        }

        bool hadPenalty = CheckPlayerOverlapPenalty();

        if (hadPenalty)
        {
            yield return null;
            StartCoroutine(WaitAndNextTurn(3.0f));
        }
        else
        {
            AdvanceToNextTurn();
        }
    }

    private int SelectCPUBranchChoice(BranchJunction junction)
    {
        List<int> validRoutes = new List<int>();

        if (junction.easyBranchPath != null && junction.easyBranchPath.Count > 0) validRoutes.Add(0);
        if (junction.mediumBranchPath != null && junction.mediumBranchPath.Count > 0) validRoutes.Add(1);
        if (junction.hardBranchPathLeft != null && junction.hardBranchPathLeft.Count > 0) validRoutes.Add(2);
        if (junction.hardBranchPathRight != null && junction.hardBranchPathRight.Count > 0) validRoutes.Add(3);

        if (validRoutes.Count > 0)
        {
            return validRoutes[Random.Range(0, validRoutes.Count)];
        }

        return 0;
    }

    public BranchJunction GetCurrentJunction()
    {
        return currentJunction;
    }

    public void SelectBranchRoute(int routeType)
    {
        if (currentJunction != null)
        {
            List<Transform> selectedPath = null;

            if (routeType == 0 && currentJunction.easyBranchPath != null && currentJunction.easyBranchPath.Count > 0)
                selectedPath = currentJunction.easyBranchPath;
            else if (routeType == 1 && currentJunction.mediumBranchPath != null && currentJunction.mediumBranchPath.Count > 0)
                selectedPath = currentJunction.mediumBranchPath;
            else if (routeType == 2 && currentJunction.hardBranchPathLeft != null && currentJunction.hardBranchPathLeft.Count > 0)
                selectedPath = currentJunction.hardBranchPathLeft;
            else if (routeType == 3 && currentJunction.hardBranchPathRight != null && currentJunction.hardBranchPathRight.Count > 0)
                selectedPath = currentJunction.hardBranchPathRight;

            if (selectedPath == null || selectedPath.Count == 0)
            {
                Debug.LogError($"[BranchBoardManager] Selected route type {routeType} is empty or unassigned on {currentJunction.name}!");
                return;
            }

            currentJunction.ShowChoiceArrows(false);

            playerPaths[currentPlayerIndex] = selectedPath;
            playerTileIndices[currentPlayerIndex] = -1;

            currentJunction = null;

            if (remainingStepsToMove > 0)
            {
                StartCoroutine(MovePlayerAlongPath(remainingStepsToMove));
            }
            else
            {
                bool hadPenalty = CheckPlayerOverlapPenalty();
                if (hadPenalty)
                {
                    StartCoroutine(WaitAndNextTurn(3.0f));
                }
                else
                {
                    AdvanceToNextTurn();
                }
            }
        }
    }

    void HandlePlayerReachedVictory()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayVictorySound();

        playerHasFinished[currentPlayerIndex] = true;
        finishedCount++;
        finishedRankOrder.Add(currentPlayerIndex);

        string rankSuffix = GetRankSuffix(finishedCount);

        if (statusText != null) statusText.gameObject.SetActive(false);

        if (finishedCount >= activePlayers.Count - 1)
        {
            for (int i = 0; i < activePlayers.Count; i++)
            {
                if (!playerHasFinished[i])
                {
                    finishedRankOrder.Add(i);
                    playerHasFinished[i] = true;
                    break;
                }
            }

            TriggerGameOver();
            return;
        }

        if (winnerText != null)
        {
            winnerText.text = $" PLAYER {currentPlayerIndex + 1} FINISHED {rankSuffix}! ";
        }

        if (endPagePanel != null) endPagePanel.SetActive(true);
        if (victoryCamera != null) victoryCamera.gameObject.SetActive(true);
    }

    private void TriggerGameOver()
    {
        if (statusText != null) statusText.gameObject.SetActive(false);
        if (endPagePanel != null) endPagePanel.SetActive(false);

        if (gameOverTitleText != null)
        {
            gameOverTitleText.text = "GAME OVER";
        }

        if (finalRankingsText != null)
        {
            string rankingSummary = "FINAL RANKINGS\n\n";
            for (int i = 0; i < finishedRankOrder.Count; i++)
            {
                int playerIdx = finishedRankOrder[i];
                string rankName = GetRankSuffix(i + 1);
                rankingSummary += $"{rankName}:Player {playerIdx + 1}\n";
            }
            finalRankingsText.text = rankingSummary;
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (victoryCamera != null) victoryCamera.gameObject.SetActive(true);
    }

    public void ContinueGameAfterVictory()
    {
        if (endPagePanel != null) endPagePanel.SetActive(false);
        if (victoryCamera != null) victoryCamera.gameObject.SetActive(false);

        Time.timeScale = 1f;
        AdvanceToNextTurn();
    }

    // Button event for Restart Button (End Page / Pause Menu)
    public void RestartGame()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        Time.timeScale = 1f;

        // Show Interstitial Ad before transitioning
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitialAd();
        }

        LoadingManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Button event for Main Menu Button (End Page / Pause Menu)
    public void LoadMainMenu()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        Time.timeScale = 1f;

        // Show Interstitial Ad before returning to Main Menu
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitialAd();
        }

        LoadingManager.LoadScene("MainMenuScene");
    }

    private string GetRankSuffix(int rank)
    {
        switch (rank)
        {
            case 1: return "1ST PLACE";
            case 2: return "2ND PLACE";
            case 3: return "3RD PLACE";
            default: return $"{rank}TH PLACE";
        }
    }

    private bool CheckPlayerOverlapPenalty()
    {
        Transform activePlayerTile = GetPlayerCurrentTile(currentPlayerIndex);
        if (activePlayerTile == null) return false;

        bool penaltyTriggered = false;

        for (int i = 0; i < activePlayers.Count; i++)
        {
            if (i == currentPlayerIndex || playerHasFinished[i]) continue;

            Transform otherPlayerTile = GetPlayerCurrentTile(i);

            if (otherPlayerTile != null && otherPlayerTile == activePlayerTile)
            {
                penaltyTriggered = true;

                if (AudioManager.Instance != null) AudioManager.Instance.PlayPenaltySound();

                Transform oldBumpedTile = otherPlayerTile;

                List<Transform> history = playerTileHistory[i];
                int targetHistoryIndex = Mathf.Max(0, history.Count - 1 - 5);

                Transform targetTile = history[targetHistoryIndex];

                playerTileHistory[i] = history.GetRange(0, targetHistoryIndex + 1);

                SyncPlayerToTile(i, targetTile);

                UpdateAllPlayerPositionsOnTileExplicit(oldBumpedTile);
                UpdateAllPlayerPositionsOnTileExplicit(targetTile);

                if (statusText != null)
                {
                    statusText.text = $" Player {currentPlayerIndex + 1} bumped Player {i + 1} back 5 steps!";
                }
            }
        }

        return penaltyTriggered;
    }

    private Transform GetPlayerCurrentTile(int playerIdx)
    {
        if (playerIdx < 0 || playerIdx >= activePlayers.Count) return null;
        List<Transform> path = playerPaths[playerIdx];
        int idx = playerTileIndices[playerIdx];

        if (path != null && idx >= 0 && idx < path.Count)
        {
            return path[idx];
        }
        return null;
    }

    private void SyncPlayerToTile(int playerIdx, Transform targetTile)
    {
        if (targetTile == null) return;

        List<Transform> currentPath = playerPaths[playerIdx];
        if (currentPath != null && currentPath.Contains(targetTile))
        {
            playerTileIndices[playerIdx] = currentPath.IndexOf(targetTile);
            return;
        }

        if (mainStartPath != null && mainStartPath.Contains(targetTile))
        {
            playerPaths[playerIdx] = mainStartPath;
            playerTileIndices[playerIdx] = mainStartPath.IndexOf(targetTile);
            return;
        }

        BranchJunction[] allJunctions = FindObjectsByType<BranchJunction>(FindObjectsSortMode.None);
        foreach (var j in allJunctions)
        {
            if (j.easyBranchPath != null && j.easyBranchPath.Contains(targetTile))
            {
                playerPaths[playerIdx] = j.easyBranchPath;
                playerTileIndices[playerIdx] = j.easyBranchPath.IndexOf(targetTile);
                return;
            }
            if (j.mediumBranchPath != null && j.mediumBranchPath.Contains(targetTile))
            {
                playerPaths[playerIdx] = j.mediumBranchPath;
                playerTileIndices[playerIdx] = j.mediumBranchPath.IndexOf(targetTile);
                return;
            }
            if (j.hardBranchPathLeft != null && j.hardBranchPathLeft.Contains(targetTile))
            {
                playerPaths[playerIdx] = j.hardBranchPathLeft;
                playerTileIndices[playerIdx] = j.hardBranchPathLeft.IndexOf(targetTile);
                return;
            }
            if (j.hardBranchPathRight != null && j.hardBranchPathRight.Contains(targetTile))
            {
                playerPaths[playerIdx] = j.hardBranchPathRight;
                playerTileIndices[playerIdx] = j.hardBranchPathRight.IndexOf(targetTile);
                return;
            }
        }

        if (mainStartPath != null && mainStartPath.Count > 0)
        {
            playerPaths[playerIdx] = mainStartPath;
            playerTileIndices[playerIdx] = 0;
        }
    }

    int GetCurrentTileDifficulty()
    {
        if (activePlayers == null || activePlayers.Count <= currentPlayerIndex) return 0;

        List<Transform> currentPath = playerPaths[currentPlayerIndex];
        int currentIdx = playerTileIndices[currentPlayerIndex];

        if (currentPath == null || currentIdx < 0 || currentIdx >= currentPath.Count) return 0;

        Transform currentTile = currentPath[currentIdx];
        if (currentTile == null) return 0;

        TileDifficultyTag tag = currentTile.GetComponent<TileDifficultyTag>();
        if (tag != null) return (int)tag.difficulty;
        return 0;
    }

    private void UpdateAllPlayerPositionsOnTileExplicit(Transform targetTileTransform)
    {
        if (targetTileTransform == null || activePlayers == null || activePlayers.Count == 0) return;

        List<int> playersOnTile = new List<int>();
        for (int i = 0; i < activePlayers.Count; i++)
        {
            Transform pTile = GetPlayerCurrentTile(i);
            if (pTile == targetTileTransform)
            {
                playersOnTile.Add(i);
            }
        }

        int totalOnTile = playersOnTile.Count;
        float offsetRadius = 3f;
        float heightOffset = 1.8f;

        for (int i = 0; i < totalOnTile; i++)
        {
            int playerIdx = playersOnTile[i];
            if (activePlayers[playerIdx] == null) continue;

            if (totalOnTile == 1)
            {
                activePlayers[playerIdx].position = targetTileTransform.position + Vector3.up * heightOffset;
            }
            else
            {
                float angle = i * (360f / totalOnTile) * Mathf.Deg2Rad;
                Vector3 worldOffset = new Vector3(Mathf.Cos(angle) * offsetRadius, heightOffset, Mathf.Sin(angle) * offsetRadius);
                activePlayers[playerIdx].position = targetTileTransform.position + worldOffset;
            }
        }
    }

    void UpdateCamera()
    {
        if (activePlayers == null || activePlayers.Count == 0 || activePlayers[currentPlayerIndex] == null) return;

        Transform activePlayer = activePlayers[currentPlayerIndex];

        if (MobileTouchCameraController.Instance != null)
        {
            // Only trigger focus if the player has the camera focus setting enabled
            if (MobileTouchCameraController.Instance.autoRefocusOnTurn)
            {
                MobileTouchCameraController.Instance.FocusOnPlayer(activePlayer);
            }
        }
    }

    private IEnumerator WaitAndNextTurn(float delay)
    {
        yield return new WaitForSeconds(delay);
        AdvanceToNextTurn();
    }

    private void AdvanceToNextTurn()
    {
        currentPlayerIndex = (currentPlayerIndex + 1) % activePlayers.Count;
        currentTileIndex = playerTileIndices[currentPlayerIndex];
        StartTurn();
    }

    void UpdateUI()
    {
        if (statusText != null)
        {
            statusText.text = $"Player {currentPlayerIndex + 1}'s Turn";
        }
    }
}