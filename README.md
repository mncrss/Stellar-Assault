# 🚀 Stellar Assault

A cross-platform 2D arcade space shooter developed in **Unity 6 (C#)** for **PC (Windows)** and **Mobile (Android)**.  
Players pilot customizable starships through waves of dodging enemies, destructible asteroids, and fan-firing bosses, featuring local 2-player co-op on PC, adaptive UI layouts, and persistent JSON save/leaderboard systems.

---

## 🎮 Key Features

* **Cross-Platform Gameplay & Adaptive UI:** Automatically adapts camera orthographic size (`CameraFit`), canvas scaling (`CanvasScalerFit`), and UI layouts (`MenuAdaptiveLayout`, `PanelAdaptive`, `DeviceSwitch`) between Landscape (PC) and Portrait (Mobile) aspect ratios.
* **Custom Touch & Keyboard Controls:** 
  * **PC:** Supports single-player (`WASD` or `Arrow Keys` + `Space`) and **Local 2-Player Co-op** (`WASD + Space` for P1, `Arrows + Enter` for P2).
  * **Android:** Custom responsive `VirtualJoystick` and `FireButton` built with Unity's `EventSystems` interfaces.
* **Dynamic Enemy AI & Boss Fights:**
  * Standard enemies track player positions and fire aimed projectiles.
  * **Dodger enemies** use `Physics2D.BoxCastAll` raycasting to detect incoming player bullets and evade laterally.
  * **Boss encounters** trigger every 45 seconds, firing multi-projectile fan spreads while halting regular wave spawns.
* **Power-Ups & Fair RNG:** Features `Shield`, `Spread Shot`, and `Extra Life` power-ups distributed via a custom generic **`ShuffleBag<T>`** algorithm to prevent repetitive drops.
* **Ship Selection & Difficulty Modes:** Three selectable ships configured via **ScriptableObjects** (`ShipData`) with distinct speed and fire-rate stats, plus three difficulty levels (`Easy`, `Normal`, `Hard`).
* **Persistence (JSON & PlayerPrefs):**
  * **Checkpoint Save System:** Automatically saves game state (score, player lives, spawn intervals) every 20 seconds to `save.json`, allowing players to continue interrupted runs.
  * **Top 5 Leaderboard:** Stores and dynamically sorts high scores with timestamps in `leaderboard.json`.

---

## 🛠️ Technical Architecture & Patterns

* **Engine & Language:** Unity 6 (`6000.x`), C#
* **Design Patterns & C# Features:**
  * **Singleton Pattern:** Thread-safe scene-persistent `AudioManager` and gameplay `GameManager`.
  * **Observer Pattern (Delegates & Events):** Decoupled UI updates (`HUDController`) subscribed to `OnScoreChanged` and `OnLivesChanged` events.
  * **Inheritance & Polymorphism:** Abstract `PowerUp` base class extended by `ShieldPowerUp`, `SpreadShotPowerUp`, and `ExtraLifePowerUp`; `IDamageable` interface implemented across enemies, asteroids, and bosses.
  * **ScriptableObjects:** Data-driven ship configurations (`ShipData`) supporting separate Player 1 and Player 2 sprites.
  * **Coroutines & Extension Methods:** Asynchronous enemy firing routines, hit-invulnerability blinking, difficulty scaling, and custom `Vector2`/`Transform` utility extensions.

---

## 🕹️ Controls

| Platform | Action | Player 1 | Player 2 (Local Co-op) |
| :--- | :--- | :--- | :--- |
| **PC (Windows)** | Move | `W A S D` or `Arrow Keys` | `Arrow Keys` |
| **PC (Windows)** | Fire | `Space` | `Enter` |
| **PC (Windows)** | Pause | `Esc` | `Esc` |
| **Android** | Move / Fire | On-screen Virtual Joystick & Fire Button | — |

---

## 📦 Installation & How to Play

1. Go to the [**Releases**](../../releases) section of this repository.
2. **For Windows PC:** Download `BuildPC.zip`, extract all files into a folder, and run `Stellar Assault.exe`.
3. **For Android:** Download `StellarAssault.apk` onto your Android device and install it.

---

## 👤 Author

**Monica Russo**
