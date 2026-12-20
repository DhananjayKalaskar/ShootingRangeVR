using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Weapon tuning data: ammo, fire rate, reload time, ballistics, and audio clips
// Keep these values on a ScriptableObject so designers can quickly iterate without code changes
[CreateAssetMenu(fileName = "WeaponData", menuName = "VR Shooting Game/Weapon Data")]
public class WeaponDataSO : ScriptableObject
{
    [Header("Ammo & Timing")]
    public int maxAmmo = 6;                // Magazine capacity
    public float fireCooldown = 0.25f;     // Minimum time between shots (40 RPM)
    public float reloadDuration = 1.5f;    // Time to reload, plays progress bar in diegetic UI

    [Header("Ballistics")]
    public float bulletSpeed = 35f;        // Initial velocity of spawned bullet
    public float bulletLifeTime = 2.5f;    // Auto-despawn if bullet never hits anything

    [Header("Audio")]
    public AudioClip gunshotClip;          // Fired when trigger pulled
    public AudioClip emptyClickClip;       // Fired when trying to shoot with no ammo
    public AudioClip reloadClip;           // Played during reload coroutine
}
