# TicTacToe

A classic Tic-Tac-Toe terminal game built with C# and .NET, featuring two-player gameplay.

## Features

- 🎮 Two-player gameplay
- ✅ Win condition detection (rows, columns, diagonals) and Tie detection.
- 💾 Player name customization

## Prerequisites

- NET 10.0 or later

## Installation

1. Clone the repository:
```bash
git clone https://github.com/yourusername/TicTacToe.git
cd TicTacToe
```

2. Restore dependencies:
```bash
dotnet restore
```

## Usage

Run the game:
```bash
dotnet run
```

### How to Play

1. Enter player names when prompted (or press Enter for default names)
2. Players take turns selecting a cell by entering a number from 1-9:
   ```
   1 | 2 | 3
   ---------
   4 | 5 | 6
   ---------
   7 | 8 | 9
   ```
3. First player to get three marks in a row (horizontally, vertically, or diagonally) wins
4. If all cells are filled with no winner, the game is a tie

## Building

```bash
dotnet build
```

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Author

Created as a terminal game project using C# and .NET.
