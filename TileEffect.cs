using UnityEngine;

public class TileEffect : MonoBehaviour
{
    public enum TileType
    {
        Normal,
        Reward,
        Penalty,
        MysteryBox // Dynamic runtime randomized tile
    }

    [Header("Tile Settings")]
    public TileType tileType = TileType.MysteryBox;

    [Header("Fixed Effect Settings (Used if TileType is Reward/Penalty)")]
    public int stepModifier = 0;
    public string notificationText = "";
}