using UnityEngine;

public enum CpuDifficulty
{
    Easy,
    Medium,
    Hard
}

public static class GameSettings
{
    public static int totalPlayerCount = 4;
    public static int humanPlayerCount = 2;
    public static bool fillRemainingWithCPU = true;
    public static string selectedLevelScene = "GameScene2";

    // --- CPU DIFFICULTY SETTING ---
    public static CpuDifficulty cpuDifficulty = CpuDifficulty.Medium; // Default Medium

    public static bool IsCPUPlayer(int playerIndex)
    {
        return playerIndex >= humanPlayerCount && fillRemainingWithCPU;
    }
}