# Player Health System

A Unity (URP) health system with a HUD, built as a small practice project.

> **Note:** Logic build mein AI ki help li gayi hai.

## Features
- Three bars: **HP**, **EP** (energy) and **SP** (shield) with smooth fill animation.
- **Helmet and Vest** armor with 3 levels. Armor reduces damage and loses durability.
- Shield takes damage first and refills on a timer.
- EP slowly converts into HP when HP is low.
- Red screen flash on damage, floating "+HP" text, and an "Eliminated" panel on death.
- Pickups (Med Kit, EP item, Shield item) using trigger colliders.
- Debug buttons on screen: Fire, Upgrade/Degrade/Repair Armor, Enhealer, Med Kit, Reset.

## How it is organised
- `PlayerHealth` - all the health data and rules. It only raises events and knows nothing about the UI.
- `HealthUI` - listens to those events and updates bars, texts and effects.
- `HealthPickup` - gives HP / EP / shield on trigger.
- `HealthDebugButtons` - methods hooked to the UI Buttons (OnClick).

## Run it
1. Unity **6000.3.25f1** (Universal 3D / URP).
2. Open the project and then `Assets/Scenes/HealthScene.unity`.
3. Press Play and use the buttons on the right.