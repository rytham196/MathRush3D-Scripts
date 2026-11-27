# MathRush3D-Scripts
Core C# gameplay, AI, and UI scripts for Math Rush 3D (Unity).


# Math Rush 3D — Core C# Architecture

**Math Rush 3D** is a 3D board and arithmetic mobile game developed in Unity (C#), currently in Google Play Closed Beta. 

This public repository showcases the core C# gameplay scripts, AI opponent logic, and UI systems I built for the project. *(Full Unity project assets and build configurations remain in a private repository).*

## Key Features & Scripts
* **Board & Turn Management (`BoardManager.cs`):** Handles tile progression, dice/movement logic, and game state transitions across scenes.
* **CPU AI Opponents (`CPUController.cs`):** Controls automated AI decision-making, turn delays, and arithmetic response simulation.
* **Speed Solve Sprint Mode (`SprintModeManager.cs`):** Manages timed arithmetic challenges, score multipliers, and dynamic difficulty.
* **UI & Audio Systems (`UIManager.cs`, `AudioManager.cs`):** Connects legacy Unity UI Text elements, scene transitions, and sound triggers.
* **Monetization (`AdManager.cs`):** Integrates Google AdMob interstitial ads cleanly between game sessions.

## Gameplay Preview
(https://youtu.be/7pjv0dLmNgU?si=tEr6QWeby_W5e_6J)

## Tech Stack
* **Engine:** Unity 3D
* **Language:** C#
* **Tools & Services:** Google Play Console, Google AdMob, Git/GitHub
