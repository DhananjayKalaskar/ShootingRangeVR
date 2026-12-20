# VR Shooting Game (OpenXR & Unity XRI)

A stylized VR shooting range developed in **Unity 2022.3 (URP)** using **OpenXR**, **XR Interaction Toolkit (XRI)**, and the **XR Device Simulator**. Built as an SDE-1 Unity Developer assignment.

## Features
- **Main Menu Scene:** Start, Settings (Music & SFX volume sliders saved via `PlayerPrefs`), High Score display, Reset High Score, and Exit.
- **Gameplay Scene:** 60-second round timer, table with interactable gun, randomly spawned pooled targets at near/mid/far distances, live Score/High Score, FPS counter, and Results panel (Restart / Main Menu).
- **Weapon & Diegetic UI:** 6-round capacity, fire cooldown, manual reload required when empty, and a world-space UI directly on the gun showing ammo count, reload progress bar, and weapon status.
- **Architecture & Optimization:** Object Pooling (`BulletPool`, `TargetPool`), C# Events (`GameManager`, `GunController`), ScriptableObjects (`GameConfigSO`, `WeaponDataSO`), and AES-256 encrypted High Score persistence (`SaveSystem.cs`).

## Controls (VR Controller vs. XRI Simulator)
| Action | VR Controller | XRI Simulator (Desktop) |
| :--- | :--- | :--- |
| Switch HMD / Hands | Head / Hands | `Tab` |
| Equip / Drop Gun | Grip Hold | `G` |
| Fire Bullet | Trigger | Left Mouse Click |
| Manual Reload | Primary Button (A / X) | `R` |

## Deliverables
- **Demo Video:** *(paste your YouTube/Drive link here)*
- **Windows Build (`.exe`):** *(paste your GitHub Release / Drive link here)*

## How to Run Locally
1. Clone this repository.
2. Open the project in **Unity 2022.3 LTS**.
3. Open `Assets/_Project/Scenes/MainMenu.unity` and press **Play** (the XR Device Simulator starts automatically).
EOF
