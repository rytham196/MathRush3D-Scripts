using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WardrobeManager : MonoBehaviour
{
    public static WardrobeManager Instance;

    [Header("UI Panels & Containers")]
    public GameObject wardrobePanel;
    public GameObject playerSelectorContainer;
    public GameObject customizationCategoriesContainer;

    [Header("UI Pay & Lock Elements")]
    public GameObject buyPackButton;
    public GameObject purchaseSuccessBadge;
    public GameObject lockWarningOverlay;

    [Header("Player Pawns in Main Menu")]
    public List<GameObject> mainMenuPlayerPawns;

    private int currentSelectedPlayerIndex = 0;

    private int tempGlassesIdx = -1;
    private int tempMaskIdx = -1;
    private int tempHatIdx = -1;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdatePurchaseUIState();
    }

    public void OpenWardrobePanel()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        if (wardrobePanel != null) wardrobePanel.SetActive(true);

        if (playerSelectorContainer != null) playerSelectorContainer.SetActive(true);
        if (customizationCategoriesContainer != null) customizationCategoriesContainer.SetActive(false);

        currentSelectedPlayerIndex = 0;
        UpdatePlayerSelectionUI();
        UpdatePurchaseUIState();
    }

    public void CloseWardrobePanel()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();

        bool ownsPack = PlayerPrefs.GetInt("HasUnlockedSkins", 0) == 1;
        if (!ownsPack)
        {
            ApplyCosmeticsToPawn(mainMenuPlayerPawns[currentSelectedPlayerIndex], currentSelectedPlayerIndex);
        }

        if (wardrobePanel != null) wardrobePanel.SetActive(false);
    }

    // Called from Left Arrow Button (<)
    public void OnPreviousPlayerClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        currentSelectedPlayerIndex--;
        if (currentSelectedPlayerIndex < 0) currentSelectedPlayerIndex = mainMenuPlayerPawns.Count - 1;

        UpdatePlayerSelectionUI();
    }

    // Called from Right Arrow Button (>)
    public void OnNextPlayerClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        currentSelectedPlayerIndex = (currentSelectedPlayerIndex + 1) % mainMenuPlayerPawns.Count;

        UpdatePlayerSelectionUI();
    }

    private void UpdatePlayerSelectionUI()
    {
        for (int i = 0; i < mainMenuPlayerPawns.Count; i++)
        {
            if (mainMenuPlayerPawns[i] != null)
            {
                mainMenuPlayerPawns[i].SetActive(i == currentSelectedPlayerIndex);
            }
        }
    }

    // Called from "SELECT & CUSTOMIZE" Button
    public void OnConfirmPlayerSelected()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();

        if (playerSelectorContainer != null) playerSelectorContainer.SetActive(false);
        if (customizationCategoriesContainer != null) customizationCategoriesContainer.SetActive(true);

        LoadTemporaryPreviewState(currentSelectedPlayerIndex);
    }

    private void LoadTemporaryPreviewState(int playerIdx)
    {
        tempGlassesIdx = PlayerPrefs.GetInt($"Player_{playerIdx}_Glasses", -1);
        tempMaskIdx = PlayerPrefs.GetInt($"Player_{playerIdx}_Mask", -1);
        tempHatIdx = PlayerPrefs.GetInt($"Player_{playerIdx}_Hat", -1);

        ApplyPreviewToModel();
    }

    public void PreviewGlasses(int glassesIndex)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        tempGlassesIdx = (tempGlassesIdx == glassesIndex) ? -1 : glassesIndex;
        ApplyPreviewToModel();
        CheckPurchaseStatusNotice();
    }

    public void PreviewMask(int maskIndex)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        tempMaskIdx = (tempMaskIdx == maskIndex) ? -1 : maskIndex;
        ApplyPreviewToModel();
        CheckPurchaseStatusNotice();
    }

    public void PreviewHat(int hatIndex)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        tempHatIdx = (tempHatIdx == hatIndex) ? -1 : hatIndex;
        ApplyPreviewToModel();
        CheckPurchaseStatusNotice();
    }

    private void ApplyPreviewToModel()
    {
        GameObject currentPawn = mainMenuPlayerPawns[currentSelectedPlayerIndex];
        if (currentPawn == null) return;

        PlayerCosmeticsLinker linker = currentPawn.GetComponent<PlayerCosmeticsLinker>();
        if (linker == null) return;

        for (int i = 0; i < linker.glassesList.Count; i++)
            if (linker.glassesList[i] != null) linker.glassesList[i].SetActive(i == tempGlassesIdx);

        for (int i = 0; i < linker.masksList.Count; i++)
            if (linker.masksList[i] != null) linker.masksList[i].SetActive(i == tempMaskIdx);

        for (int i = 0; i < linker.hatsList.Count; i++)
            if (linker.hatsList[i] != null) linker.hatsList[i].SetActive(i == tempHatIdx);

        bool ownsPack = PlayerPrefs.GetInt("HasUnlockedSkins", 0) == 1;
        if (ownsPack)
        {
            PlayerPrefs.SetInt($"Player_{currentSelectedPlayerIndex}_Glasses", tempGlassesIdx);
            PlayerPrefs.SetInt($"Player_{currentSelectedPlayerIndex}_Mask", tempMaskIdx);
            PlayerPrefs.SetInt($"Player_{currentSelectedPlayerIndex}_Hat", tempHatIdx);
            PlayerPrefs.Save();
        }
    }

    private void CheckPurchaseStatusNotice()
    {
        bool ownsPack = PlayerPrefs.GetInt("HasUnlockedSkins", 0) == 1;
        if (!ownsPack && lockWarningOverlay != null)
        {
            lockWarningOverlay.SetActive(true);
        }
    }

    public static void ApplyCosmeticsToPawn(GameObject pawnObject, int playerIdx)
    {
        if (pawnObject == null) return;

        PlayerCosmeticsLinker linker = pawnObject.GetComponent<PlayerCosmeticsLinker>();
        if (linker == null) return;

        int glassesIdx = PlayerPrefs.GetInt($"Player_{playerIdx}_Glasses", -1);
        int maskIdx = PlayerPrefs.GetInt($"Player_{playerIdx}_Mask", -1);
        int hatIdx = PlayerPrefs.GetInt($"Player_{playerIdx}_Hat", -1);

        for (int i = 0; i < linker.glassesList.Count; i++)
        {
            if (linker.glassesList[i] != null)
                linker.glassesList[i].SetActive(i == glassesIdx);
        }

        for (int i = 0; i < linker.masksList.Count; i++)
        {
            if (linker.masksList[i] != null)
                linker.masksList[i].SetActive(i == maskIdx);
        }

        for (int i = 0; i < linker.hatsList.Count; i++)
        {
            if (linker.hatsList[i] != null)
                linker.hatsList[i].SetActive(i == hatIdx);
        }
    }

    public void OnPaymentSuccessful()
    {
        PlayerPrefs.SetInt("HasUnlockedSkins", 1);
        PlayerPrefs.SetInt("HasPurchasedNoAds", 1);
        PlayerPrefs.Save();

        ApplyPreviewToModel();
        UpdatePurchaseUIState();

        if (lockWarningOverlay != null) lockWarningOverlay.SetActive(false);
    }

    public void UpdatePurchaseUIState()
    {
        bool ownsPack = PlayerPrefs.GetInt("HasUnlockedSkins", 0) == 1;

        if (buyPackButton != null) buyPackButton.SetActive(!ownsPack);
        if (purchaseSuccessBadge != null) purchaseSuccessBadge.SetActive(ownsPack);
    }
}