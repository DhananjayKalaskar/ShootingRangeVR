using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Object pool for targets - reuses instances to maintain 90 FPS when constantly spawning/destroying
// Grows dynamically if demand exceeds pre-warmed pool size
public class TargetPool : MonoBehaviour
{
    public static TargetPool Instance { get; private set; }

    [SerializeField] private TargetItem targetPrefab;
    [SerializeField] private int poolSize = 12;

    private readonly Queue<TargetItem> _pool = new Queue<TargetItem>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        PrewarmPool();
    }

    // Pre-create targets at startup and disable them so spawning never stalls with Instantiate calls
    private void PrewarmPool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            TargetItem t = Instantiate(targetPrefab, transform);
            t.gameObject.SetActive(false);
            _pool.Enqueue(t);
        }
    }

    // Pop a target from the pool, initialize it at an anchor position
    // If pool empty, grow by one (handles high spawn rates)
    public TargetItem SpawnTarget(Transform anchor, int points)
    {
        if (_pool.Count == 0)
        {
            TargetItem extra = Instantiate(targetPrefab, transform);
            extra.gameObject.SetActive(false);
            _pool.Enqueue(extra);
        }

        TargetItem item = _pool.Dequeue();
        item.Initialize(anchor, points, ReturnTarget);
        return item;
    }

    // Callback from target when it gets hit - queues it back and frees up its spawn anchor
    private void ReturnTarget(TargetItem item)
    {
        _pool.Enqueue(item);
        TargetSpawner.Instance?.ReleaseAnchor(item.SpawnAnchor);  // Mark anchor available for next spawn
    }
}
