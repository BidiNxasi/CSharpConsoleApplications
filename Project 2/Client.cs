using System.Numerics;

namespace Project_2
{
    internal class Client
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            string[][] content = FileManagement.Read("BasketballPlayers.csv");
            List<Player> players = ExtractData(content);
            DisplayRawData(players);
            PerformCalculations(players);
            Tuple<int, int, int, int, double> summary = CalculateSummary(players);
            DisplayProcessedData(players, summary);
            SaveProcessedData(players);

            Console.Write("Press any key to exit ... ");
            Console.ReadKey();
        }

        static List<Player> ExtractData(string[][] content) 
        {
            
            return content.Select(data => new Player
            {
                Surname = data[0],
                IDNumber = data[1],
                GamesPlayed = int.Parse(data[2]),
                PointsScored = int.Parse(data[3]),
                Assists = int.Parse(data[4]),
                Rebounds = int.Parse(data[5])
            }).ToList();
        }

        static void DisplayRawData(List<Player> players) 
        {
         
            Console.WriteLine("ID Number\tSurname\t\tGames Played\tPoints Scored\tAssists\tRebounds"); 
           
            Console.WriteLine("--------------------------------------------------------------------------------");
            foreach (var player in players.OrderBy(p => p.Surname))
            {
                Console.Write(player.IDNumber.ToString().PadRight(15)); 
                Console.Write(player.Surname.ToString().PadRight(20));
                Console.Write(player.GamesPlayed.ToString().PadRight(17)); 
                Console.Write(player.PointsScored.ToString().PadRight(15)); 
                Console.Write(player.Assists.ToString().PadRight(8)); 
                Console.Write(player.Rebounds.ToString().PadRight(8)); 
                Console.WriteLine();
            }
        }

     
        static void PerformCalculations(List<Player> players) 
            foreach (var player in players)
            {
                
                player.Remark = player.PointsScored switch
                {
                    > 500 => "Elite Scorer",
                    >= 400 => "Star Player",
                    >= 300 => "Reliable Contributor",
                    _ => "Developing Player"
                };
            }
        }

        static Tuple<int, int, int, int, double> CalculateSummary(List<Player> players) 
        {
            int totalGames = players.Sum(p => p.GamesPlayed); 
            int totalPoints = players.Sum(p => p.PointsScored);
            int totalAssists = players.Sum(p => p.Assists); 
            int totalRebounds = players.Sum(p => p.Rebounds); s
            double avgGamesPlayed = Math.Round(players.Average(p => p.GamesPlayed), 1); 

            
            return Tuple.Create(totalGames, totalPoints, totalAssists, totalRebounds, avgGamesPlayed);
        }

        static void DisplayProcessedData(List<Player> players, Tuple<int, int, int, int, double> summary) 
          
            Console.WriteLine("\nID Number\tSurname\t\tGames Played\tPoints Scored\tAssists\tRebounds\tRemark");
          
            Console.WriteLine("--------------------------------------------------------------------------------------------------------");
            foreach (var player in players.OrderBy(p => p.Surname))
            {
                Console.Write(player.IDNumber.ToString().PadRight(15)); 
                Console.Write(player.Surname.ToString().PadRight(20));
                Console.Write(player.GamesPlayed.ToString().PadRight(17)); 
                Console.Write(player.PointsScored.ToString().PadRight(15)); 
                Console.Write(player.Assists.ToString().PadRight(8));
                Console.Write(player.Rebounds.ToString().PadRight(8)); 
                Console.Write(player.Remark.ToString().PadRight(8)); 
                Console.WriteLine();

            }
            Console.Write("TOTALS:".PadRight(35)); 
            Console.Write((summary.Item1).ToString().PadRight(17)); 
            Console.Write(summary.Item2.ToString().PadRight(15)); 
            Console.Write(summary.Item3.ToString().PadRight(8)); 
            Console.Write(summary.Item4); 
            Console.WriteLine();
            
            Console.Write("AVERAGES:".PadRight(35));
            Console.WriteLine((summary.Item5)); 

        }

        static void SaveProcessedData(List<Player> players) 
        {
            string[][] output = new string[players.Count + 2][]; 
            
            output[0] = new string[] { "Surname", "ID Number", "Games Played", "Points Scored", "Assists", "Rebound", "Remark" };
            for (int i = 0; i < players.Count; i++) 
            {
                output[i + 1] = new string[]
                {
                players[i].Surname, 
                players[i].IDNumber, 
                players[i].GamesPlayed.ToString(), 
                players[i].PointsScored.ToString(),
                players[i].Assists.ToString(), 
                players[i].Rebounds.ToString(),
                players[i].Remark
                };
            }

            output[players.Count + 1] = new string[] 
            {
            
            "TOTALS", CalculateSummary(players).Item1.ToString(), CalculateSummary(players).Item2.ToString(), CalculateSummary(players).Item3.ToString(), "\nAVERAGE:", CalculateSummary(players).Item5.ToString()
            };
           
            bool success = FileManagement.Save("ProcessedBasketballStats.csv", output);
            
            Console.WriteLine(success ? "File saved successfully." : "File save failed.");
        }
    }
}
