using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Diegetic (in-world) UI panel mounted on gun showing ammo count, reload status, and reload progress bar
// Subscribes to GunController events to stay in sync without hard coupling
public class GunDiegeticUI : MonoBehaviour
{
    [SerializeField] private GunController gunController;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Image reloadProgressBar;

    private void OnEnable()
    {
        if (gunController == null) return;
        // Subscribe to gun events so UI updates automatically
        gunController.OnAmmoChanged += UpdateAmmo;
        gunController.OnStatusChanged += UpdateStatus;
        gunController.OnReloadProgressChanged += UpdateReloadBar;
    }

    private void OnDisable()
    {
        if (gunController == null) return;
        gunController.OnAmmoChanged -= UpdateAmmo;
        gunController.OnStatusChanged -= UpdateStatus;
        gunController.OnReloadProgressChanged -= UpdateReloadBar;
    }

    // Update ammo display - red text when empty to warn player
    private void UpdateAmmo(int current, int max)
    {
        if (ammoText == null) return;
        ammoText.text = $"{current} / {max}";
        ammoText.color = current == 0 ? Color.red : Color.white;
    }

    // Update status text (READY, RELOADING, EMPTY)
    private void UpdateStatus(string status)
    {
        if (statusText != null)
            statusText.text = status;
    }

    // Update reload progress bar fill amount (0 = empty, 1 = full)
    private void UpdateReloadBar(float progress)
    {
        if (reloadProgressBar != null)
            reloadProgressBar.fillAmount = progress;
    }
}
