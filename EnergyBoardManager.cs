using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnergyBoardManager : MonoBehaviour
{
    [Header("Players")]
    public List<Transform> allAvailablePlayers;
    [HideInInspector] public List<Transform> activePlayers = new List<Transform>();

    [Header("Path Setup")]
    public List<Transform> pathTiles;
    public Transform pathTilesParent;

    [Header("Cameras")]
    public Camera victoryCamera;
    public List<GameObject> playerCameras;

    [Header("Game Settings")]
    public int maxEnergyPerTurn = 5;
    public float stepMoveDelay = 0.35f;
    private int currentEnergy;
    private int currentPlayerIndex = 0;
    private int[] playerTileIndices;
    private int selectedMoveSteps = 1;
    private bool isTurnProcessing = false;

    [Header("UI References")]
    public TMP_Text statusText;
    public GameObject actionButtonsContainer;

    [Header("End Page UI References")]
    public GameObject endPagePanel;
    public TMP_Text winnerText;
    public Transform winnerDisplaySpot;

    [Header("Turn Visual Feedback")]
    public Transform turnIndicator;
    public GameObject pauseButton;

    void Awake()
    {
        if ((pathTiles == null || pathTiles.Count == 0) && pathTilesParent != null)
        {
            pathTiles = new List<Transform>();
            foreach (Transform tile in pathTilesParent)
            {
                pathTiles.Add(tile);
            }
        }
    }

    void Start()
    {
        ConfigurePlayersFromSettings();
        InitializePlayers();
        StartTurn();

        if (endPagePanel != null) endPagePanel.SetActive(false);
        if (victoryCamera != null) victoryCamera.gameObject.SetActive(false);
    }

    void ConfigurePlayersFromSettings()
    {
        activePlayers.Clear();
        int totalActiveCount = GameSettings.fillRemainingWithCPU
            ? GameSettings.totalPlayerCount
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
        for (int i = 0; i < activePlayers.Count; i++)
        {
            playerTileIndices[i] = 0;
        }

        UpdateAllPlayerPositionsOnTile(0);
    }

    void StartTurn()
    {
        currentEnergy = maxEnergyPerTurn;
        selectedMoveSteps = 1;

        UpdateTurnIndicator();
        UpdateCamera();
        UpdateUI();

        if (GameSettings.IsCPUPlayer(currentPlayerIndex))
        {
            isTurnProcessing = true;
            if (actionButtonsContainer != null) actionButtonsContainer.SetActive(false);
            StartCoroutine(ExecuteCPUTurn());
        }
        else
        {
            isTurnProcessing = false;
            if (actionButtonsContainer != null) actionButtonsContainer.SetActive(true);
        }
    }

    void UpdateTurnIndicator()
    {
        if (turnIndicator == null || activePlayers == null || activePlayers.Count == 0) return;

        Transform activePlayer = activePlayers[currentPlayerIndex];

        if (activePlayer != null)
        {
            turnIndicator.gameObject.SetActive(true);
            turnIndicator.position = activePlayer.position + Vector3.up * 0.1f;
            turnIndicator.SetParent(activePlayer);
        }
    }

    private IEnumerator ExecuteCPUTurn()
    {
        if (statusText != null)
        {
            statusText.text = $"Player {currentPlayerIndex + 1} (CPU) is thinking...";
        }

        yield return new WaitForSeconds(2.0f);
        selectedMoveSteps = Random.Range(1, currentEnergy + 1);
        UpdateUI();

        yield return new WaitForSeconds(1.5f);
        StartCoroutine(MovePlayerStepByStep(selectedMoveSteps));
    }

    void UpdateCamera()
    {
        if (activePlayers == null || activePlayers.Count == 0 || activePlayers[currentPlayerIndex] == null) return;

        Transform activePlayer = activePlayers[currentPlayerIndex];

        if (MobileTouchCameraController.Instance != null)
        {
            MobileTouchCameraController.Instance.FocusOnPlayer(activePlayer);
        }
        else if (Camera.main != null)
        {
            Vector3 cameraTargetPosition = activePlayer.position + new Vector3(0f, 10f, -10f);
            Camera.main.transform.position = cameraTargetPosition;
            Camera.main.transform.LookAt(activePlayer.position + Vector3.up * 0.5f);
        }
    }

    // Triggers Keypad Sound on "+" Button
    public void IncreaseSelectedSteps()
    {
        if (isTurnProcessing || GameSettings.IsCPUPlayer(currentPlayerIndex)) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayKeypadClickSound();

        if (selectedMoveSteps < currentEnergy)
        {
            selectedMoveSteps++;
            UpdateUI();
        }
    }

    // Triggers Keypad Sound on "-" Button
    public void DecreaseSelectedSteps()
    {
        if (isTurnProcessing || GameSettings.IsCPUPlayer(currentPlayerIndex)) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayKeypadClickSound();

        if (selectedMoveSteps > 1)
        {
            selectedMoveSteps--;
            UpdateUI();
        }
    }

    // Triggers Keypad Sound on "Confirm Move" Button
    public void ConfirmMove()
    {
        if (isTurnProcessing || GameSettings.IsCPUPlayer(currentPlayerIndex)) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayKeypadClickSound();

        if (actionButtonsContainer != null) actionButtonsContainer.SetActive(false);
        StartCoroutine(MovePlayerStepByStep(selectedMoveSteps));
    }

    private IEnumerator MovePlayerStepByStep(int totalSteps)
    {
        isTurnProcessing = true;

        if (pathTiles == null || pathTiles.Count == 0 || activePlayers == null || activePlayers.Count == 0) yield break;

        currentEnergy -= totalSteps;
        UpdateUI();

        for (int i = 0; i < totalSteps; i++)
        {
            int oldTileIndex = playerTileIndices[currentPlayerIndex];

            if (playerTileIndices[currentPlayerIndex] < pathTiles.Count - 1)
            {
                playerTileIndices[currentPlayerIndex]++;
            }
            else
            {
                break;
            }

            int newTileIndex = playerTileIndices[currentPlayerIndex];

            UpdateAllPlayerPositionsOnTile(oldTileIndex);
            UpdateAllPlayerPositionsOnTile(newTileIndex);
            UpdateTurnIndicator();

            // Step Walking Sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayClickSound();
            }

            yield return new WaitForSeconds(stepMoveDelay);

            if (newTileIndex >= pathTiles.Count - 1)
            {
                TriggerWinSequence();
                yield break;
            }
        }

        int landedTileIndex = playerTileIndices[currentPlayerIndex];
        Transform targetTile = pathTiles[landedTileIndex];

        DestroyBoxOnTile(targetTile);

        TileEffect tileEffect = targetTile.GetComponent<TileEffect>();
        if (tileEffect == null) tileEffect = targetTile.GetComponentInChildren<TileEffect>();

        if (tileEffect != null && tileEffect.tileType != TileEffect.TileType.Normal)
        {
            bool grantExtraTurn = false;

            if (tileEffect.tileType == TileEffect.TileType.MysteryBox)
            {
                grantExtraTurn = ProcessMysteryBoxOutcome();
            }
            else
            {
                ProcessFixedTileEffect(tileEffect);
            }

            if (playerTileIndices[currentPlayerIndex] >= pathTiles.Count - 1)
            {
                TriggerWinSequence();
                yield break;
            }

            StartCoroutine(WaitAndNextTurn(2f, grantExtraTurn));
        }
        else
        {
            StartCoroutine(WaitAndNextTurn(1f, false));
        }
    }

    private bool ProcessMysteryBoxOutcome()
    {
        bool grantExtraTurn = false;
        int outcome = Random.Range(0, 4);
        int previousTileIndex = playerTileIndices[currentPlayerIndex];

        switch (outcome)
        {
            case 0:
                if (AudioManager.Instance != null) AudioManager.Instance.PlayRewardSound();
                playerTileIndices[currentPlayerIndex] += 3;
                if (statusText != null) statusText.text = $"MYSTERY BOX JACKPOT!\nMoved forward 3 steps!";
                break;

            case 1:
                if (AudioManager.Instance != null) AudioManager.Instance.PlayRewardSound();
                grantExtraTurn = true;
                if (statusText != null) statusText.text = $"MYSTERY BOX BOOST!\nGranted an Extra Turn!";
                break;

            case 2:
                if (AudioManager.Instance != null) AudioManager.Instance.PlayPenaltySound();
                playerTileIndices[currentPlayerIndex] -= 2;
                if (statusText != null) statusText.text = $"MYSTERY BOX TRAP!\nPushed back 2 steps!";
                break;

            case 3:
                int leaderIdx = GetLeadingPlayerIndex();
                if (leaderIdx != currentPlayerIndex)
                {
                    if (AudioManager.Instance != null) AudioManager.Instance.PlayRewardSound();
                    int leadingTileIndex = playerTileIndices[leaderIdx];
                    playerTileIndices[currentPlayerIndex] = leadingTileIndex;
                    playerTileIndices[leaderIdx] = previousTileIndex;

                    UpdateAllPlayerPositionsOnTile(previousTileIndex);
                    UpdateAllPlayerPositionsOnTile(leadingTileIndex);

                    if (statusText != null) statusText.text = $"MYSTERY BOX SWAP!\nSwapped places with Player {leaderIdx + 1}!";
                    UpdateTurnIndicator();
                    return false;
                }
                else
                {
                    if (AudioManager.Instance != null) AudioManager.Instance.PlayRewardSound();
                    playerTileIndices[currentPlayerIndex] += 2;
                    if (statusText != null) statusText.text = $"MYSTERY BOX BOOST!\nLeader Bonus: Moved forward 2 steps!";
                }
                break;
        }

        playerTileIndices[currentPlayerIndex] = Mathf.Clamp(playerTileIndices[currentPlayerIndex], 0, pathTiles.Count - 1);
        int finalTileIndex = playerTileIndices[currentPlayerIndex];

        UpdateAllPlayerPositionsOnTile(previousTileIndex);
        UpdateAllPlayerPositionsOnTile(finalTileIndex);
        UpdateTurnIndicator();

        return grantExtraTurn;
    }

    private void ProcessFixedTileEffect(TileEffect tileEffect)
    {
        if (tileEffect.tileType == TileEffect.TileType.Reward)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayRewardSound();
        }
        else if (tileEffect.tileType == TileEffect.TileType.Penalty)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayPenaltySound();
        }

        int previousTileIndex = playerTileIndices[currentPlayerIndex];
        playerTileIndices[currentPlayerIndex] += tileEffect.stepModifier;
        playerTileIndices[currentPlayerIndex] = Mathf.Clamp(playerTileIndices[currentPlayerIndex], 0, pathTiles.Count - 1);

        int finalTileIndex = playerTileIndices[currentPlayerIndex];
        UpdateAllPlayerPositionsOnTile(previousTileIndex);
        UpdateAllPlayerPositionsOnTile(finalTileIndex);
        UpdateTurnIndicator();

        if (statusText != null) statusText.text = tileEffect.notificationText;
    }

    private int GetLeadingPlayerIndex()
    {
        int leaderIdx = 0;
        int highestTile = -1;

        for (int i = 0; i < playerTileIndices.Length; i++)
        {
            if (playerTileIndices[i] > highestTile)
            {
                highestTile = playerTileIndices[i];
                leaderIdx = i;
            }
        }
        return leaderIdx;
    }

    private void TriggerWinSequence()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayVictorySound();

        Transform winningPlayer = activePlayers[currentPlayerIndex];

        if (pauseButton != null) pauseButton.SetActive(false);
        if (turnIndicator != null) turnIndicator.gameObject.SetActive(false);
        if (actionButtonsContainer != null) actionButtonsContainer.SetActive(false);

        for (int i = 0; i < activePlayers.Count; i++)
        {
            if (i != currentPlayerIndex && activePlayers[i] != null)
            {
                activePlayers[i].gameObject.SetActive(false);
            }
        }

        if (winnerDisplaySpot != null && winningPlayer != null)
        {
            winningPlayer.position = winnerDisplaySpot.position;
            winningPlayer.rotation = winnerDisplaySpot.rotation;
        }

        if (playerCameras != null && playerCameras.Count > 0)
        {
            foreach (GameObject cam in playerCameras)
            {
                if (cam != null) Destroy(cam);
            }
        }

        if (victoryCamera != null) victoryCamera.gameObject.SetActive(true);
        if (endPagePanel != null) endPagePanel.SetActive(true);

        if (winnerText != null)
        {
            string playerLabel = GameSettings.IsCPUPlayer(currentPlayerIndex) ? $"PLAYER {currentPlayerIndex + 1} (CPU)" : $"PLAYER {currentPlayerIndex + 1}";
            winnerText.text = $" {playerLabel} WINS! ";
        }
    }

    // Example in PauseManager or EnergyBoardManager upon clicking Restart:
    public void RestartGame()
    {
        Time.timeScale = 1f;

        // Show Interstitial Ad
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitialAd();
        }

        LoadingManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OpenMainMenu()
    {
        Time.timeScale = 1f;

        // Show Interstitial Ad
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitialAd();
        }

        LoadingManager.LoadScene("MainMenuScene");
    }

    private IEnumerator WaitAndNextTurn(float delay, bool extraTurn = false)
    {
        yield return new WaitForSeconds(delay);

        if (extraTurn)
        {
            StartTurn();
        }
        else
        {
            AdvanceToNextTurn();
        }
    }

    private void AdvanceToNextTurn()
    {
        currentPlayerIndex = (currentPlayerIndex + 1) % activePlayers.Count;
        StartTurn();
    }

    private void UpdateAllPlayerPositionsOnTile(int tileIndex)
    {
        if (pathTiles == null || tileIndex < 0 || tileIndex >= pathTiles.Count) return;

        List<int> playersOnTile = new List<int>();
        for (int i = 0; i < activePlayers.Count; i++)
        {
            if (playerTileIndices[i] == tileIndex) playersOnTile.Add(i);
        }

        int totalOnTile = playersOnTile.Count;
        Transform tileTransform = pathTiles[tileIndex];
        if (tileTransform == null) return;

        float offsetRadius = 3f;
        float heightOffset = 1.8f;

        for (int i = 0; i < totalOnTile; i++)
        {
            int playerIdx = playersOnTile[i];
            if (activePlayers[playerIdx] == null) continue;

            if (totalOnTile == 1)
            {
                activePlayers[playerIdx].position = tileTransform.position + Vector3.up * heightOffset;
            }
            else
            {
                float angle = i * (360f / totalOnTile) * Mathf.Deg2Rad;
                Vector3 worldOffset = new Vector3(Mathf.Cos(angle) * offsetRadius, heightOffset, Mathf.Sin(angle) * offsetRadius);

                activePlayers[playerIdx].position = tileTransform.position + worldOffset;
            }
        }
    }

    private void DestroyBoxOnTile(Transform tile)
    {
        if (tile == null) return;
        RotateAndHover boxScript = tile.GetComponentInChildren<RotateAndHover>();
        if (boxScript != null) Destroy(boxScript.gameObject);
    }

    void UpdateUI()
    {
        if (statusText != null)
        {
            string playerLabel = GameSettings.IsCPUPlayer(currentPlayerIndex) ? $"Player {currentPlayerIndex + 1} (CPU)" : $"Player {currentPlayerIndex + 1}";
            statusText.text = $"{playerLabel}'s Turn\nEnergy Left: {currentEnergy}\nMoving Steps: {selectedMoveSteps}";
        }
    }
}