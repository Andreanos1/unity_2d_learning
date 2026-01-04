using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Game Data/Player Stats")]
public class PlayerStats : ScriptableObject
{
    public float moveSpeed = 5f;
    public int maxHealth = 100;
    public float acceleration = 4f;
}
