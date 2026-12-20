using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Manages target spawn anchors and spawn timing during active rounds
// Ensures we never exceed maxActiveTargets and respects spawn intervals from GameConfig
public class TargetSpawner : MonoBehaviour
{
    public static TargetSpawner Instance { get; private set; }

    [SerializeField] private Transform[] spawnAnchors;  // Pre-placed anchor positions in the scene

    private readonly HashSet<Transform> _occupiedAnchors = new HashSet<Transform>();
    private float _spawnTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        // Only spawn during active gameplay
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        if (TargetPool.Instance == null || spawnAnchors.Length == 0) return;

        // Respect difficulty settings from GameConfig
        int maxTargets = GameManager.Instance.Config != null ? GameManager.Instance.Config.maxActiveTargets : 6;
        float interval = GameManager.Instance.Config != null ? GameManager.Instance.Config.spawnInterval : 1.2f;

        // Don't spawn if we already have max targets active
        if (_occupiedAnchors.Count >= maxTargets) return;

        // Throttle spawning to configured interval
        _spawnTimer += Time.deltaTime;
        if (_spawnTimer >= interval)
        {
            _spawnTimer = 0f;
            TrySpawnRandomTarget();
        }
    }

    // Pick a random unoccupied anchor and spawn a target there
    private void TrySpawnRandomTarget()
    {
        List<Transform> available = new List<Transform>();
        foreach (Transform anchor in spawnAnchors)
        {
            // Only use anchors that are both valid and not already occupied
            if (anchor != null && !_occupiedAnchors.Contains(anchor))
            {
                available.Add(anchor);
            }
        }

        if (available.Count == 0) return;  // All anchors occupied, can't spawn

        Transform chosen = available[Random.Range(0, available.Count)];
        _occupiedAnchors.Add(chosen);  // Mark as occupied until target is hit

        int pts = GameManager.Instance.Config != null ? GameManager.Instance.Config.pointsPerTarget : 10;
        TargetPool.Instance.SpawnTarget(chosen, pts);
    }

    // Called by TargetPool when a target is hit - frees up the anchor for reuse
    public void ReleaseAnchor(Transform anchor)
    {
        if (anchor != null)
        {
            _occupiedAnchors.Remove(anchor);
        }
    }
}
