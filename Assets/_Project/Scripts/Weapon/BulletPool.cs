using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Object pool for bullets - reuses instances instead of Instantiate/Destroy to maintain 90 FPS target
// Pre-warms pool at startup and grows dynamically if needed during heavy fire
public class BulletPool : MonoBehaviour
{
    public static BulletPool Instance { get; private set; }

    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private int poolSize = 15;

    private readonly Queue<Bullet> _pool = new Queue<Bullet>();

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

    // Pre-create bullets and disable them so first shots don't stall with Instantiate calls
    private void PrewarmPool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            Bullet b = Instantiate(bulletPrefab, transform);
            b.gameObject.SetActive(false);
            _pool.Enqueue(b);
        }
    }

    // Pop a bullet from the pool, initialize it, and return ready to use
    // If pool is empty, grow it by one (handles rapid firing bursts)
    public Bullet SpawnBullet(Vector3 position, Vector3 direction, float speed, float lifeTime)
    {
        if (_pool.Count == 0)
        {
            Bullet extra = Instantiate(bulletPrefab, transform);
            extra.gameObject.SetActive(false);
            _pool.Enqueue(extra);
        }

        Bullet bullet = _pool.Dequeue();
        bullet.Initialize(position, direction, speed, lifeTime, ReturnBullet);
        return bullet;
    }

    // Callback from bullet when it expires - queues it back for reuse
    private void ReturnBullet(Bullet bullet)
    {
        _pool.Enqueue(bullet);
    }
}
