using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    // Pooled projectile that tracks lifetime and returns itself when expired or on impact
    // Uses callback to avoid tight coupling with BulletPool
    
    private Rigidbody _rb;
    private float _lifeTimer;
    private Action<Bullet> _returnToPool;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Called by BulletPool.SpawnBullet - sets position, direction, speed, and callback
    public void Initialize(Vector3 position, Vector3 direction, float speed, float lifeTime, Action<Bullet> onReturn)
    {
        transform.position = position;
        transform.rotation = Quaternion.LookRotation(direction);
        _lifeTimer = lifeTime;
        _returnToPool = onReturn;

        // Apply physics impulse
        _rb.velocity = direction.normalized * speed;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        // Auto-despawn when lifetime expires (prevents bullets floating forever if they miss)
        _lifeTimer -= Time.deltaTime;
        if (_lifeTimer <= 0f)
        {
            Return();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Target hit handling via SendMessage - loose coupling so bullet doesn't need TargetItem reference
        if (collision.gameObject.CompareTag("Target"))
        {
            collision.gameObject.SendMessage("OnHit", collision.contacts[0].point, SendMessageOptions.DontRequireReceiver);
        }
        Return();
    }

    // Reset state and return to pool for reuse (object pooling keeps us at 90 FPS without Instantiate/Destroy thrashing)
    private void Return()
    {
        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        gameObject.SetActive(false);
        _returnToPool?.Invoke(this);
    }
}
