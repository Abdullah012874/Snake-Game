# SnakeGame 🐍

[![C#](https://img.shields.io/badge/Language-C%23-blue.svg)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![.NET Version](https://img.shields.io/badge/.NET-8.0--windows-purple.svg)](https://dotnet.microsoft.com/download)
[![UI Framework](https://img.shields.io/badge/UI-Windows%20Forms-orange.svg)](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)
[![Platform](https://img.shields.io/badge/Platform-Windows-blueviolet.svg)](https://www.microsoft.com/windows)

A modern, highly polished **Snake Game** built in **C# using Windows Forms** on the latest **.NET 8.0 SDK**. This game features a clean dark theme, smooth graphics, multiple difficulty levels, flexible grid sizes, dynamic speed scaling, and high-fidelity sound systems.

---

## ✨ Features

### 🎮 Gameplay & Mechanics
*   **Classic Controls:** Responsive, low-latency snake movement and fluid keyboard responses.
*   **Dynamic Speed Scaling:** The game speeds up dynamically as your score progresses (every **30 points**), keeping the gameplay challenging.
*   **Tailored Difficulty:** Choose from three predefined levels (**Easy**, **Medium**, **Hard**) to match your skill level.
*   **Customizable Grid Sizes:** Adapt the play area to your liking:
    *   **Small** (15x15)
    *   **Medium** (20x20)
    *   **Large** (25x25)
*   **High Score Tracking:** Dedicated high score tracking that persists across game runs during the current application session.

### 🎨 Visual & UI Design
*   **Premium Dark Theme:** Styled using a harmonious cyberpunk/pastel-influenced color palette (inspired by Catppuccin Mocha).
*   **Anti-Aliased Render:** Smooth graphics utilizing drawing quality overrides in GDI+ (`SmoothingMode.AntiAlias`).
*   **Gradient Snake Body:** Visually distinctive head colored with light sky-blue (`#89B4FA`), fading into a smooth, dynamic gradient body.
*   **Polished Panels:** Centered settings panel, instructions board, and customized button styles with elegant hover states.

### 🔊 Interactive Audio System
*   **Menu Theme:** Seamless looping theme song playing on the main menu.
*   **Eat Sound FX:** Instantly preloaded sound bite triggered when eating food to provide tactile, responsive feedback.
*   **Game Over FX:** Epic dramatic sound when the snake hits a wall or itself.
*   **Audio Toggle:** Sound can be switched **ON / OFF** globally from the Settings menu.

---

## 🎯 Controls & Navigation

### In-Game Controls
| Key / Input | Action |
| :---: | :--- |
| **`↑` / `↓` / `←` / `→`** | Change Snake Direction (Up, Down, Left, Right) |
| **`P`** | Pause / Resume the game |
| **`SPACEBAR`** | Restart the game immediately after a Game Over |
| **`ESC`** | Gracefully return to the main menu at any time |

### Menu Navigation
*   **Mouse Clicks:** Intuitive button-based navigation for all options.
*   **Dynamic Hover Styles:** High contrast text and color updates when buttons are focused.

---

## 📁 Project Structure

The project has a clean, streamlined architecture:

```text
sGame/
├── Form1.cs              # Core source containing application entry and all forms/game loops
├── sGame.csproj          # Modern .NET 8.0 SDK project configuration
├── sGame.csproj.user     # User-specific Visual Studio configurations
├── sGame.sln             # Visual Studio solution file
├── eatfood.wav           # Sfx triggered on eating food
├── gameover.wav          # Sfx triggered on collision death
└── mgs.wav               # Looping main menu background theme
```

---

## ⚙️ Setup & Installation

### Prerequisites
*   **Operating System:** Windows 10 / 11
*   **SDK:** [.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) or higher
*   **IDE:** [Visual Studio 2022](https://visualstudio.microsoft.com/vs/) with the **.NET Desktop Development** workload installed

### Step-by-Step Installation

1.  **Clone or Download the Project:**
    ```bash
    git clone https://github.com/your-username/sGame.git
    cd sGame
    ```

2.  **Open in Visual Studio:**
    *   Double-click the `sGame.sln` file to launch it in Visual Studio 2022.

3.  **Configure Sound Files:**
    > [!IMPORTANT]
    > By default, the game hardcodes absolute audio file paths pointing to a Desktop directory (e.g. `C:\Users\Abdullah Tanveer\Desktop\sGame\...`).
    > 
    > To ensure sounds play flawlessly on your local machine, open [Form1.cs](file:///d:/Assignments%20and%20Ppts/Semester%205/APT/sGame/Form1.cs) and update the following constructor/loader paths:
    > - **Menu Theme** (Line 414): Point to your local copy of `mgs.wav`.
    > - **Eat Sound** (Line 429): Point to your local copy of `eatfood.wav`.
    > - **Game Over Sound** (Line 433): Point to your local copy of `gameover.wav`.
    > 
    > *Alternatively, you can toggle sound to **OFF** in the in-game Settings panel to run without custom audio files.*

4.  **Build and Run:**
    *   Select **Debug** or **Release** configuration.
    *   Press `F5` or click the **Start** button in Visual Studio.

---

## 🔧 Technical Details & Code Design

### Game Loop & Movement
The game utilizes a `System.Windows.Forms.Timer` tick system. Every tick:
1.  **MoveSnake():** Prepends a new head coordinate based on `currentDirection` and removes the last segment of the tail (unless food was eaten, in which case the tail grows and a new food point is spawned).
2.  **CheckCollisions():** Assesses boundary and self-intersection.
3.  **Invalidate():** Triggers the `GameBoard_Paint` repaint routine.

### Smooth Rendering (GDI+)
In `GameBoard_Paint`:
```csharp
g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
```
This flag gives the snake segments and circle food assets soft, clean, anti-aliased borders rather than jagged retro lines.

### Speed Scaling Formula
```csharp
if (score % scorePerSpeedUp == 0 && gameTimer.Interval > minGameSpeed)
{
    gameTimer.Interval -= speedIncreaseStep;
}
```
*   `scorePerSpeedUp` is set to **30 points**.
*   Each milestone speeds up the timer tick interval by **20ms**, capping at a super-fast **50ms** tick rate for intense veteran play!

---

## 👏 Credits & Acknowledgments

*   **Lead Developers:** Abdullah Tanveer & Fasih Ur Rehman
*   **Technology Framework:** Built on Windows Forms with .NET 8.0
*   **Inspiration:** The nostalgic classic Nokia Snake game.

Enjoy the game! May your snake grow long and your high scores reach brand new heights! 🎮
