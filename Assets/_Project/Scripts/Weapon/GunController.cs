using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRGrabInteractable))]
public class GunController : MonoBehaviour
{
    [Header("Data & References")]
    [SerializeField] private WeaponDataSO weaponData;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private ParticleSystem muzzleFlash;

    [Header("Reload Input (Primary Button / A or X)")]
    [SerializeField] private InputActionReference reloadAction;

    public int CurrentAmmo { get; private set; }
    public int MaxAmmo => weaponData != null ? weaponData.maxAmmo : 6;
    public bool IsReloading { get; private set; }
    public bool IsEquipped { get; private set; }

    public event Action<int, int> OnAmmoChanged;          // current, max
    public event Action<float> OnReloadProgressChanged;   // 0 to 1
    public event Action<string> OnStatusChanged;          // READY / EMPTY / RELOADING

    private XRGrabInteractable _grabInteractable;
    private float _nextFireTime;

    private void Awake()
    {
        _grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        _grabInteractable.selectEntered.AddListener(OnGrabbed);
        _grabInteractable.selectExited.AddListener(OnDropped);
        _grabInteractable.activated.AddListener(OnTriggerPressed);

        if (reloadAction != null && reloadAction.action != null)
        {
            reloadAction.action.Enable();
            reloadAction.action.performed += OnReloadInput;
        }
    }

    private void OnDisable()
    {
        _grabInteractable.selectEntered.RemoveListener(OnGrabbed);
        _grabInteractable.selectExited.RemoveListener(OnDropped);
        _grabInteractable.activated.RemoveListener(OnTriggerPressed);

        if (reloadAction != null && reloadAction.action != null)
        {
            reloadAction.action.performed -= OnReloadInput;
        }
    }

    private void Start()
    {
        CurrentAmmo = MaxAmmo;
        NotifyUI("READY");
    }

    private void Update()
    {
        // Convenient keyboard fallback for XRI Simulator testing (Press R to reload)
        if (IsEquipped && !IsReloading && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            TryStartReload();
        }
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        IsEquipped = true;
        NotifyUI(CurrentAmmo > 0 ? "READY" : "EMPTY - RELOAD");
    }

    private void OnDropped(SelectExitEventArgs args)
    {
        IsEquipped = false;
    }

    private void OnTriggerPressed(ActivateEventArgs args)
    {
        TryFire();
    }

    private void OnReloadInput(InputAction.CallbackContext ctx)
    {
        if (IsEquipped)
        {
            TryStartReload();
        }
    }

    public void TryFire()
    {
        if (!IsEquipped || IsReloading) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;
        if (Time.time < _nextFireTime) return;

        if (CurrentAmmo <= 0)
        {
            AudioManager.Instance?.PlaySFX(weaponData?.emptyClickClip);
            NotifyUI("EMPTY - RELOAD");
            return;
        }

        _nextFireTime = Time.time + (weaponData != null ? weaponData.fireCooldown : 0.25f);
        CurrentAmmo--;

        if (BulletPool.Instance != null && muzzlePoint != null)
        {
            float speed = weaponData != null ? weaponData.bulletSpeed : 35f;
            float life = weaponData != null ? weaponData.bulletLifeTime : 2.5f;
            BulletPool.Instance.SpawnBullet(muzzlePoint.position, muzzlePoint.forward, speed, life);
        }

        if (muzzleFlash != null) muzzleFlash.Play();
        AudioManager.Instance?.PlaySFX(weaponData?.gunshotClip);

        NotifyUI(CurrentAmmo > 0 ? "READY" : "EMPTY - RELOAD");
    }

    public void TryStartReload()
    {
        if (IsReloading || CurrentAmmo >= MaxAmmo) return;
        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        IsReloading = true;
        float duration = weaponData != null ? weaponData.reloadDuration : 1.5f;
        float elapsed = 0f;

        AudioManager.Instance?.PlaySFX(weaponData?.reloadClip);
        OnStatusChanged?.Invoke("RELOADING...");

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            OnReloadProgressChanged?.Invoke(Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        CurrentAmmo = MaxAmmo;
        IsReloading = false;
        OnReloadProgressChanged?.Invoke(0f);
        NotifyUI("READY");
    }

    private void NotifyUI(string status)
    {
        OnAmmoChanged?.Invoke(CurrentAmmo, MaxAmmo);
        OnStatusChanged?.Invoke(status);
    }
}
