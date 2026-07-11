using Spectre.Console;

namespace TicTacToe
{
    internal class Program
    {
        static bool player1Win = false;
        static bool player2Win = false;
        public static void Main(string[] _)
        {
            char[,] cells =
            {
                {'~', '~', '~'},
                {'~', '~', '~'},
                {'~', '~', '~'},
            };

            Console.WriteLine("Player 1 enter your name:");
            string player1Name = Console.ReadLine() ?? string.Empty;
            Console.WriteLine("Player 2 enter your name:");
            string player2Name = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrEmpty(player1Name))
                player1Name = "Player 1";

            if (string.IsNullOrEmpty(player2Name))
                player2Name = "Player 2";

            char player = (char)0x58; // 0x58 is the hexadecimal code for 'X'; 0x4F is the hexadecimal code for 'O'.

            Console.Clear();

            Grid(cells: cells);

            GameInit(cells: cells, player: player, playerName1: player1Name, playerName2: player2Name);

            Console.WriteLine("");

            if (player1Win == true)
            {
                var panel = new Panel($"[green]{player1Name} Wins![/]")
                    .BorderColor(Color.DarkGreen);
                AnsiConsole.Write(panel);
            }
            else if (player2Win == true)
            {
                var panel = new Panel($"[green]{player2Name} Wins![/]")
                    .BorderColor(Color.DarkGreen);
                AnsiConsole.Write(panel);
            }
            else
            {
                var panel = new Panel($"[magenta]It's a Tie![/]")
                    .BorderColor(Color.Purple);
                AnsiConsole.Write(panel);
            }
        }

        /// <summary>
        /// Draws the game grid and displays each cell.
        /// </summary>
        /// <param name="cells"></param>
        static void Grid(char[,] cells)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (j == 2)
                        Console.Write($" {cells[i, j]}");
                    else
                        Console.Write($" {cells[i, j]} |");
                }
                if (i == 2)
                    break;
                else
                    Console.WriteLine("\n-----------");
            }
        }

        /// <summary>
        /// Initializes the game.
        /// </summary>
        /// <param name="cells"></param>
        /// <param name="player"></param>
        /// <param name="playerName1"></param>
        /// <param name="playerName2"></param>
        static void GameInit(char[,] cells, char player, string playerName1, string playerName2)
        {
            int turn = 0;
            int cell_choice;

            do
            {
                if (player == (char)0x58)
                    AnsiConsole.MarkupLine($"\nIt's [red]{playerName1}[/] turn!\nEnter a number from 1-9 to choose a cell (1 being the top left and 9 the bottom right).");
                else
                    AnsiConsole.MarkupLine($"\nIt's [blue]{playerName2}[/] turn!\nEnter a number from 1-9 to choose a cell (1 being the top left and 9 the bottom right).");

                try
                {
                    cell_choice = Convert.ToInt32(Console.ReadLine());
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("You need only to enter a number from 1-9. Try Again!\n" + ex.Message);
                    continue;
                }

                switch(cell_choice)
                {
                    case 1:
                        if (cells[0, 0] == (char)0x58 || cells[0, 0] == (char)0x4F)
                        {
                            Console.WriteLine("This cell is already been chosen, pick another one.");
                            continue;
                        }
                        else
                        {
                            cells[0, 0] = player;
                        }
                    break;

                    case 2:
                        if (cells[0, 1] == (char)0x58 || cells[0, 1] == (char)0x4F)
                        {
                            Console.WriteLine("This cell is already been chosen, pick another one.");
                            continue;
                        }
                        else
                        {
                            cells[0, 1] = player;
                        }
                    break;

                    case 3:
                        if (cells[0, 2] == (char)0x58 || cells[0, 2] == (char)0x4F)
                        {
                            Console.WriteLine("This cell is already been chosen, pick another one.");
                            continue;
                        }
                        else
                        {
                            cells[0, 2] = player;
                        }
                    break;

                    case 4:
                        if (cells[1, 0] == (char)0x58 || cells[1, 0] == (char)0x4F)
                        {
                            Console.WriteLine("This cell is already been chosen, pick another one.");
                            continue;
                        }
                        else
                        {
                            cells[1, 0] = player;
                        }
                    break;

                    case 5:
                        if (cells[1, 1] == (char)0x58 || cells[1, 1] == (char)0x4F)
                        {
                            Console.WriteLine("This cell is already been chosen, pick another one.");
                            continue;
                        }
                        else
                        {
                            cells[1, 1] = player;
                        }
                    break;

                    case 6:
                        if (cells[1, 2] == (char)0x58 || cells[1, 2] == (char)0x4F)
                        {
                            Console.WriteLine("This cell is already been chosen, pick another one.");
                            continue;
                        }
                        else
                        {
                            cells[1, 2] = player;
                        }
                    break;

                    case 7:
                        if (cells[2, 0] == (char)0x58 || cells[2, 0] == (char)0x4F)
                        {
                            Console.WriteLine("This cell is already been chosen, pick another one.");
                            continue;
                        }
                        else
                        {
                            cells[2, 0] = player;
                        }
                    break;

                    case 8:
                        if (cells[2, 1] == (char)0x58 || cells[2, 1] == (char)0x4F)
                        {
                            Console.WriteLine("This cell is already been chosen, pick another one.");
                            continue;
                        }
                        else
                        {
                            cells[2, 1] = player;
                        }
                    break;

                    case 9:
                        if (cells[2, 2] == (char)0x58 || cells[2, 2] == (char)0x4F)
                        {
                            Console.WriteLine("This cell is already been chosen, pick another one.");
                            continue;
                        }
                        else
                        {
                            cells[2, 2] = player;
                        }
                    break;

                    default:
                        Console.WriteLine("Invalid input, try again by pressing a number from 1-9!");
                        Thread.Sleep(1000);
                        Console.Clear();
                    continue;
                }

                Console.Clear();

                Grid(cells);

                WinCondition(cells: cells);

                ++turn;

                if (player1Win == true || player2Win == true)
                    break;

                if (player == (char)0x58)
                    player = (char)0x4F;
                else
                    player = (char)0x58;

            } while (turn < 9); // We loop the game until either there is a winner or reach the ninth turn
        }

        /// <summary>
        /// Checks each turn for a winner.
        /// </summary>
        /// <param name="cells"></param>
        /// <returns></returns>
        static bool WinCondition(char[,] cells)
        {
            bool gameOn = true;

            if
            (
                cells[0, 0] == (char)0x58 && cells[0, 1] == (char)0x58 && cells[0, 2] == (char)0x58 ||
                cells[1, 0] == (char)0x58 && cells[1, 1] == (char)0x58 && cells[1, 2] == (char)0x58 ||
                cells[2, 0] == (char)0x58 && cells[2, 1] == (char)0x58 && cells[2, 2] == (char)0x58 ||
                cells[0, 0] == (char)0x58 && cells[1, 0] == (char)0x58 && cells[2, 0] == (char)0x58 ||
                cells[0, 1] == (char)0x58 && cells[1, 1] == (char)0x58 && cells[2, 1] == (char)0x58 ||
                cells[0, 2] == (char)0x58 && cells[1, 2] == (char)0x58 && cells[2, 2] == (char)0x58 ||
                cells[0, 0] == (char)0x58 && cells[1, 1] == (char)0x58 && cells[2, 2] == (char)0x58 ||
                cells[2, 0] == (char)0x58 && cells[1, 1] == (char)0x58 && cells[0, 2] == (char)0x58
            )
            {
                player1Win = true;
                return player1Win;
            }
            else if
            (
                cells[0, 0] == (char)0x4F && cells[0, 1] == (char)0x4F && cells[0, 2] == (char)0x4F ||
                cells[1, 0] == (char)0x4F && cells[1, 1] == (char)0x4F && cells[1, 2] == (char)0x4F ||
                cells[2, 0] == (char)0x4F && cells[2, 1] == (char)0x4F && cells[2, 2] == (char)0x4F ||
                cells[0, 0] == (char)0x4F && cells[1, 0] == (char)0x4F && cells[2, 0] == (char)0x4F ||
                cells[0, 1] == (char)0x4F && cells[1, 1] == (char)0x4F && cells[2, 1] == (char)0x4F ||
                cells[0, 2] == (char)0x4F && cells[1, 2] == (char)0x4F && cells[2, 2] == (char)0x4F ||
                cells[0, 0] == (char)0x4F && cells[1, 1] == (char)0x4F && cells[2, 2] == (char)0x4F ||
                cells[2, 0] == (char)0x4F && cells[1, 1] == (char)0x4F && cells[0, 2] == (char)0x4F
            )
            {
                player2Win = true;
                return player2Win;
            }
            else
            {
                return gameOn;
            }
        }
    }
}
