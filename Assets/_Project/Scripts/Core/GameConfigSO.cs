using UnityEngine;

// Holds all the tunable game parameters so designers can tweak without touching code
[CreateAssetMenu(fileName = "GameConfig", menuName = "VR Shooting Game/Game Config")]
public class GameConfigSO : ScriptableObject
{
    [Header("Round Settings")]
    public float roundDuration = 60f;              // How long each round lasts (seconds)
    public int pointsPerTarget = 10;              // Score awarded per target hit

    [Header("Spawner Settings")]
    public float spawnInterval = 1.2f;            // Spawn a new target every N seconds
    public int maxActiveTargets = 6;              // Max targets on screen at once to manage difficulty & performance
}
