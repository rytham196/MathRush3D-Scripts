using UnityEngine;

public enum TileDifficulty
{
    Easy = 0,   // 2-digit easy arithmetic
    Medium = 1, // 2-digit medium arithmetic
    Hard = 2    // 3-digit hard arithmetic
}

public class TileDifficultyTag : MonoBehaviour
{
    [Header("Difficulty Setting")]
    public TileDifficulty difficulty = TileDifficulty.Easy;
}