# 🐦 Flappy Bird Clone - Unity 2D

A polished and professional 2D Flappy Bird clone built with Unity and C#. This project features clean, refactored code, smooth animations, and essential game mechanics.

![Flappy Bird Gameplay](Animation%201/0.png) <!-- Note: Replace with actual GIF or screenshot if available -->

## 🚀 Features
- **Smooth Mechanics:** Responsive bird controls with physics-based jumping.
- **Procedural Obstacles:** Dynamic pipe spawning with adjustable gaps and heights.
- **Score System:** Real-time scoring as the player navigates through obstacles.
- **Game Over Loop:** Instant restart and UI handling upon collision.
- **Clean Code:** Refactored C# scripts following Unity best practices.

## 📁 Project Structure
The project is organized into clear directories:
- **`Scripts/`**: Contains all C# game logic.
- **`Animation 1/`**: Sprite animations and assets.
- **`Prefabs/`**: Reusable game objects (e.g., Pipes).

## 📜 Scripts Overview

| Script Name | Responsibility |
| :--- | :--- |
| **`BirdController.cs`** | Handles player input, bird flight physics, and jump animations. |
| **`PipeSpawner.cs`** | Manages the generation of obstacles with randomized heights and gaps. |
| **`PipeMovement.cs`** | Controls the constant leftward movement of the pipes. |
| **`ScoreManager.cs`** | Tracks the player's score and updates the UI text. |
| **`GameOverHandler.cs`** | Triggers game over state and displays the UI upon collision. |
| **`SceneLoader.cs`** | Handles scene transitions, such as starting the game from the menu. |

## 🛠️ How to Play
1. **Clone the Repo:**
   ```bash
   git clone https://github.com/yourusername/FlappyBirdUnity.git
   ```
2. **Open in Unity:** Use Unity Hub to open the project folder.
3. **Run:** Press the **Play** button in the Unity Editor.
4. **Controls:** Press **Space** or **Left-Click** to jump.

## 📝 Refactoring & Improvements
The project has been recently refactored to improve readability and maintainability:
- Renamed scripts and classes to follow **PascalCase** naming conventions.
- Switched to **SerializeField** for private variables to maintain encapsulation.
- Optimized performance by removing unused code and improving logic efficiency.
- Improved formatting and added descriptive comments for better collaboration.

---
*Created for portfolio demonstration. Developed with ❤️ in Unity.*
