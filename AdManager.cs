using System;
using UnityEngine;
using GoogleMobileAds.Api;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance;

    // Official Google Test Interstitial Ad Unit ID for Android
    private string _interstitialAdUnitId = "ca-app-pub-7343242043743114/2297696473";

    private InterstitialAd _interstitialAd;

    private void Awake()
    {
        // Enforce Singleton Pattern safely across all scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // Initialize Google Mobile Ads SDK safely
        try
        {
            MobileAds.Initialize(initStatus =>
            {
                Debug.Log("[AdManager] Google Mobile Ads Initialized Successfully.");
                // Preload the first interstitial ad as soon as SDK initialization completes
                LoadInterstitialAd();
            });
        }
        catch (Exception ex)
        {
            Debug.LogError($"[AdManager] SDK Initialization failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Loads a new Interstitial Ad asynchronously into memory.
    /// </summary>
    public void LoadInterstitialAd()
    {
        // Clean up previous ad instance before loading a new one
        if (_interstitialAd != null)
        {
            _interstitialAd.Destroy();
            _interstitialAd = null;
        }

        Debug.Log("[AdManager] Loading new Interstitial Ad...");

        AdRequest adRequest = new AdRequest();

        InterstitialAd.Load(_interstitialAdUnitId, adRequest,
            (InterstitialAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogError($"[AdManager] Interstitial ad failed to load: {error?.GetMessage()}");
                    return;
                }

                Debug.Log("[AdManager] Interstitial ad loaded successfully.");
                _interstitialAd = ad;

                // Register event listeners to handle ad closure and preloading
                RegisterEventHandlers(_interstitialAd);
            });
    }

    /// <summary>
    /// Call this public method whenever a match ends, or when clicking Restart/Main Menu buttons.
    /// </summary>
    private float lastAdShowTime = -60f;
    public float adCooldownSeconds = 30f; // Minimum 30 seconds between ads

    public void ShowInterstitialAd()
    {
        // Check if enough time has passed since the last ad
        if (Time.realtimeSinceStartup - lastAdShowTime < adCooldownSeconds)
        {
            Debug.Log("[AdManager] Ad skipped due to cooldown protection.");
            return;
        }

        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            lastAdShowTime = Time.realtimeSinceStartup;
            _interstitialAd.Show();
        }
        else
        {
            LoadInterstitialAd();
        }
    }

    /// <summary>
    /// Event handlers to track ad state and automatically preload the next ad when current ad closes.
    /// </summary>
    private void RegisterEventHandlers(InterstitialAd ad)
    {
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("[AdManager] Ad closed. Preloading next ad...");

            // Reset delta time accumulator after returning from full-screen ad overlay
            Physics.SyncTransforms();

            // Preload next ad immediately
            LoadInterstitialAd();
        };

        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError($"[AdManager] Ad failed to show: {error.GetMessage()}");
            LoadInterstitialAd();
        };
    }

    private void OnDestroy()
    {
        if (_interstitialAd != null)
        {
            _interstitialAd.Destroy();
        }
    }
}