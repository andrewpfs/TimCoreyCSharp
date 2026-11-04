using System.Data;
using BattleshipLiteLibrary;
using BattleshipLiteLibrary.Models;

namespace BattleShipLite
{
    class Program
    {
        public static void Main(string[] args)
        {
            WelcomeMessage();
            PlayerInfoModel activePlayer = CreatePlayer("Player 1");
            PlayerInfoModel opponent = CreatePlayer("Player 2");
            PlayerInfoModel winner = null;

            do
            {
                DisplayShotGrid(activePlayer);
                RecordPlayerShot(activePlayer, opponent);
                bool doesGameContinue = GameLogic.PlayerStillActive(opponent);

                if (doesGameContinue == true)
                {
                    // swap using temp variable
                    // PlayerInfoModel tempHolder = opponent;
                    // opponent = activePlayer;
                    // activePlayer = tempHolder;
                    
                    //tuple swapping 
                    (activePlayer, opponent) = (opponent, activePlayer);

                }
                else
                {
                    winner = activePlayer;
                }
                
            } while (winner == null);

            IdentifyWinner(winner);

            Console.ReadLine();
        }

        private static void IdentifyWinner(PlayerInfoModel winner)
        {
            Console.WriteLine($"Congratulations to  {winner.UserName} for winning! ");
            Console.WriteLine($" {winner.UserName} took {GameLogic.GetShotCount(winner)} shots." );
        }

        private static void RecordPlayerShot(PlayerInfoModel activePlayer, PlayerInfoModel opponent)
        {
            bool isValidShot = false;
            string row = "";
            int column = 0;

            do
            {
                string shot = AskForShot();
                try
                {
                    (row, column) = GameLogic.SplitShotIntoRowAndColumn(shot);
                    isValidShot = GameLogic.ValidateShot(activePlayer, row, column);

                }
                catch (Exception ex)
                {
                    // Console.WriteLine("Error: ", ex.Message);
                    isValidShot = false;
                }
                

                if (isValidShot == false)
                {
                    Console.WriteLine("Invalid Shot Location. Please try again");
                }
            } while (isValidShot == false);

            //asks for shot
            //determine what row / column it isin
            bool isAHit = GameLogic.IdentifyShotResult(opponent, row, column);
            // determein if its valid shot
            // go back to the beginning if not valid shot
            
            //determine shot results
            //record results
            GameLogic.MarkShotResult(activePlayer, row, column, isAHit);

            DisplayShotResults(row, column, isAHit);
        }

        private static void DisplayShotResults(string row, int column, bool isAHit)
        {
            if (isAHit)
            {
                Console.WriteLine($"{row} {column} is a hit!");
            }
            else
            {
                Console.WriteLine($"{row} {column} is a miss.");
            }

            Console.WriteLine();
        }

        private static string AskForShot()
        {
            Console.WriteLine("\n\nPlease enter your shot selection: ");
            return Console.ReadLine();
        }

        private static void DisplayShotGrid(PlayerInfoModel activePlayer)
        {
            Console.WriteLine($"{activePlayer.UserName}'s turn");
            string currentRow = activePlayer.ShotGrid[0].SpotLetter;

            foreach (var gridSpot in activePlayer.ShotGrid)
            {
                if (gridSpot.SpotLetter != currentRow)
                {
                    Console.WriteLine();
                    currentRow = gridSpot.SpotLetter;
                }
                
                
                if (gridSpot.Status == GridSpotStatus.Empty)
                {
                    Console.Write($" {gridSpot.SpotLetter}{gridSpot.SpotNumber}");
                }
                else if (gridSpot.Status == GridSpotStatus.Hit)
                {
                    Console.Write(" X ");
                }
                else if (gridSpot.Status == GridSpotStatus.Miss)
                {
                    Console.Write(" O  ");
                }
                else
                {
                    Console.WriteLine(" ? ");
                }
            }
        }

        private static void WelcomeMessage()
        {
            Console.WriteLine("Welcome to Battleship Lite");
            Console.WriteLine("Written by Andrew Ha");
            Console.WriteLine();
        }

        private static PlayerInfoModel CreatePlayer(string playerTitle)
        {
            Console.WriteLine("Hello {0}" , playerTitle);
            PlayerInfoModel output = new PlayerInfoModel();
            //ask user for name load up shot grid ask where user wants their 5 ship plaements
            //clear screen
            output.UserName = AskForUsersName();
            GameLogic.InitializeGrid(output);
            
            PlaceShips(output);
            
            Console.Clear();
            return output;
        }

        private static string AskForUsersName()
        {
            Console.Write("What is your name? ");
            string output = Console.ReadLine();

            return output;
        }

        private static void PlaceShips(PlayerInfoModel model)
        {
            do
            {
                Console.WriteLine("Where do you want to place your ship number {0}", model.ShipLocations.Count + 1);
                string location = Console.ReadLine();

                bool isValidLocation = false;
                try
                {
                    isValidLocation = GameLogic.PlaceShip(model, location);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error :",ex.Message);
                }
                if (!isValidLocation)
                {
                    Console.WriteLine("That was not a valid location. Please try again");
                }

            } while (model.ShipLocations.Count < 5);
        }
    }
}