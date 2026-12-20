using System;
using UnityEngine;

// Pooled target that handles hit detection, score awarding, and VFX/SFX
// Bullet.OnHit calls this via SendMessage to avoid tight coupling
public class TargetItem : MonoBehaviour
{
    [SerializeField] private int points = 10;
    [SerializeField] private ParticleSystem hitParticlesPrefab;
    [SerializeField] private AudioClip hitClip;

    private Action<TargetItem> _returnToPool;
    private Transform _spawnAnchor;
    private bool _isHit;

    public Transform SpawnAnchor => _spawnAnchor;

    // Called by TargetPool when spawning - sets position, rotation, and return callback
    public void Initialize(Transform anchor, int pointValue, Action<TargetItem> onReturn)
    {
        _spawnAnchor = anchor;
        points = pointValue;
        _returnToPool = onReturn;
        _isHit = false;

        // Position at spawn anchor
        transform.position = anchor.position;
        // Slight rotation tweak so target faces toward player
        transform.rotation = anchor.rotation * Quaternion.Euler(90f, 0f, 0f);
        gameObject.SetActive(true);
    }

    // Called automatically by Bullet.cs via SendMessage("OnHit", hitPoint) for loose coupling
    public void OnHit(Vector3 hitPoint)
    {
        // Guard against multiple hits in same frame (double-firing or ricochet)
        if (_isHit) return;
        _isHit = true;

        // Award points during active gameplay
        GameManager.Instance?.AddScore(points);
        AudioManager.Instance?.PlaySFX(hitClip);

        // Spawn temporary hit particle effect at impact point
        if (hitParticlesPrefab != null)
        {
            ParticleSystem fx = Instantiate(hitParticlesPrefab, hitPoint, Quaternion.identity);
            Destroy(fx.gameObject, fx.main.duration + 0.5f);
        }

        gameObject.SetActive(false);
        _returnToPool?.Invoke(this);  // Notify pool to recycle this target
    }
}
