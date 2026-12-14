# C# Snake

A classic Snake game written in C# with .NET Windows Forms. Steer the snake around the board, eat apples to grow, and try to beat your best score. Your top 10 scores are saved between sessions.

![Start screen](screenshots/start-screen.png)

## Features

- **Classic Snake gameplay** on a 30 × 20 grid
- **Wrap-around edges:** leave one side of the board and you come back on the opposite side
- **Score and high score** shown in the header while you play
- **Pause** at any time during a game
- **Top 10 high scores** saved to a JSON file and kept between sessions
- **High score screen** you can open from the start, pause or game over screen

## Screenshots

| Gameplay | High scores |
| --- | --- |
| ![Gameplay](screenshots/gameplay.png) | ![High scores](screenshots/highscores.png) |

## Controls

| Key | Action |
| --- | --- |
| `W` `A` `S` `D` / Arrow keys | Move the snake |
| `Enter` | Start the game |
| `P` | Pause / resume |
| `H` | Show high scores (from the start, pause or game over screen) |
| `Esc` | Close the high score screen |
| `Space` | Restart after game over |

## Rules

- Each apple you eat adds **1 point** and makes the snake one cell longer.
- The game ends when the snake runs into **itself**. Walls don't kill you, because the board wraps around.
- When the game ends, your score is added to the high score list if it's good enough to make the top 10.

## Getting started

### Requirements

- Windows
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026 (optional)

### Run it

```bash
git clone https://github.com/Gugamgh/basic-snake-game.git
cd basic-snake-game
dotnet run --project BasicSnakeGame
```

Or open `BasicSnakeGame.slnx` in Visual Studio and press **F5**.

## Project structure

```
BasicSnakeGame/
├── BasicSnakeGame.slnx
└── BasicSnakeGame/
    ├── Program.cs               # entry point
    ├── SnakeGame.cs             # game loop, input handling and drawing
    ├── SnakeGame.Designer.cs    # WinForms designer code
    └── SaveData.cs              # loading and saving high scores
```

## How it works

- **Game loop:** a `System.Windows.Forms.Timer` ticks every 120 ms. Each tick moves the snake one cell (`Step()`) and redraws the form (`Invalidate()`).
- **Snake:** stored as a `List<Point>`, where `snake[0]` is the head. Each move inserts a new head. The tail is removed unless the snake just ate an apple, which is how it grows.
- **Drawing:** everything is drawn by hand in `OnPaint` with `Graphics`. The form is double-buffered so the screen doesn't flicker. Text screens use a shared `DrawCenteredLines` helper that centers a list of `(text, font, brush)` lines.
- **High scores:** `SaveData` is serialized with `System.Text.Json` to `HighScores.json`. A new score is inserted into the sorted list, and the lowest score falls off the end.

The save file looks like this:

```json
{
  "highscores": [39, 6, 0, 0, 0, 0, 0, 0, 0, 0]
}
```

It's created next to the executable (for example `bin/Debug/net10.0-windows/HighScores.json`) the first time a score is saved. Delete it to reset your high scores.
