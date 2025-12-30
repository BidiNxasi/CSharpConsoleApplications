using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CricketStatsAnalyzer
{
    internal class Client
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            string[][] content = PlayerManagement.Read("Cricket.csv");
            List<CricketPlayer> players = ExtractData(content);
            DisplayRawData(players);
            PerformCalculations(players);
            var summary = CalculateSummary(players);
            DisplayProcessedData(players, summary);
            SaveProcessedData(players);

            Console.Write("Press any key to exit ... ");
            Console.ReadKey();


        }

        static List<CricketPlayer> ExtractData(string[][] data)
        {
            List<CricketPlayer> players = new List<CricketPlayer>();
            for (int i=0; i< data.Length; i++)
            {
                int rank = int.Parse(data[i][0]);
                string name = data[i][1];
                string team = data[i][2];
                CricketPlayer player = new CricketPlayer(rank, name, team);
                
                _ = int.TryParse(data[i][3], out int Matches);
                _ = double.TryParse(data[i][4], out double BattingAverage);
                _ = double.TryParse(data[i][5], out double StrikeRate);
                _ = double.TryParse(data[i][6], out double TotalRuns);
                _ = double.TryParse(data[i][7], out double ESPNRating);

                player.AddPerformanceMetric(new PerformanceMetric("Matches", Matches));
                player.AddPerformanceMetric(new PerformanceMetric("Batting Average", BattingAverage));
                player.AddPerformanceMetric(new PerformanceMetric("Strike Rate", StrikeRate));
                player.AddPerformanceMetric(new PerformanceMetric("Total Runs", TotalRuns));
                player.AddPerformanceMetric(new PerformanceMetric("ESPN Rating", ESPNRating));

                players.Add(player);
            }
            return players;
        }

        static void DisplayRawData(List<CricketPlayer> players)
        {
            Console.WriteLine("RAW DATA:");

            Console.WriteLine("------------------------------------------------------------------------------------------------");
            Console.WriteLine("Rank\tPLAYER\t\tTEAM\tMatches\tBatting Avg\tStrike Rate\tTotal Runs   ESPN Rating");
            Console.WriteLine("------------------------------------------------------------------------------------------------");
            //Console.WriteLine("Rank | Player | Team | Matches | Batting Avg | Strike Rate | Total Runs | ESPN Rating");
            foreach (var player in players)
            {
                Console.Write(player.Rank.ToString().PadRight(7));
                Console.Write(player.Player.PadRight(16));
                Console.Write(player.Team.PadRight(10));
                Console.Write(player["Matches"].Score.ToString().PadRight(10));
                Console.Write(player["Batting Average"].Score.ToString().PadRight(15));
                Console.Write(player["Strike Rate"].Score.ToString().PadRight(15));
                Console.Write(player["Total Runs"].Score.ToString().PadRight(15));
                Console.Write(player["ESPN Rating"].Score.ToString().PadRight(15));
                Console.WriteLine();
                //Console.WriteLine($"{player.Rank.ToString().PadRight(15)}\t{player.Player.PadRight(10)}\t{player.Team}\t{player["Matches"].Score}\t{player["Batting Average"].Score}\t{player["Strike Rate"].Score}\t{player["Total Runs"].Score}\t{player["ESPN Rating"].Score}");
                //Console.WriteLine($"{player.Rank.ToString().PadRight(15)}\t{player.Player}\t{player.Team}\t{player["Matches"].Score}\t{player["Batting Average"].Score}\t{player["Strike Rate"].Score}\t{player["Total Runs"].Score}\t{player["ESPN Rating"].Score}");
                //Console.WriteLine($"{player.Rank} | {player.Player} | {player.Team} | " +
                //    $"{player["Matches"].Score} | {player["Batting Average"].Score} | " +
                //    $"{player["Strike Rate"].Score} | {player["Total Runs"].Score} | {player["ESPN Rating"].Score}");
            }
        }

        static void PerformCalculations(List<CricketPlayer> players)
        {
            foreach (CricketPlayer player in players)
            {
                double totalScore = player["Total Runs"].Score * player["Matches"].Score;
                player.AddPerformanceMetric(new PerformanceMetric("Total Score", totalScore));
            }
        }

        static Tuple<double, double, double, double, double> CalculateSummary(List<CricketPlayer> players)
        {
            double avgMatches = players.Average(p => p["Matches"].Score);
            double avgBattingAvg = players.Average(p => p["Batting Average"].Score);
            double avgStrikeRate = players.Average(p => p["Strike Rate"].Score);
            double avgTotalRuns = players.Average(p => p["Total Runs"].Score);
            double avgESPN = players.Average(p => p["ESPN Rating"].Score);

            return Tuple.Create(avgMatches, avgBattingAvg, avgStrikeRate, avgTotalRuns, avgESPN);
        }

        static void DisplayProcessedData(List<CricketPlayer> players, Tuple<double, double, double, double, double> summary)
        {
            Console.WriteLine("\nPROCESSED DATA:");
            //Console.WriteLine("Rank | Player | Team | Matches | Batting Avg | Strike Rate | Total Runs | ESPN Rating | Performance");
            Console.WriteLine("----------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("Rank\tPLAYER\t\tTEAM\tMatches\tBatting Avg\tStrike Rate\tTotal Runs\tESPN Rating   Performance");
            Console.WriteLine("----------------------------------------------------------------------------------------------------------------");
            foreach (CricketPlayer player in players)
            {
                Console.Write(player.Rank.ToString().PadRight(7));
                Console.Write(player.Player.PadRight(16));
                Console.Write(player.Team.PadRight(10));
                Console.Write(player["Matches"].Score.ToString().PadRight(10));
                Console.Write(player["Batting Average"].Score.ToString().PadRight(15));
                Console.Write(player["Strike Rate"].Score.ToString().PadRight(17));
                Console.Write(player["Total Runs"].Score.ToString().PadRight(15));
                Console.Write(player["ESPN Rating"].Score.ToString().PadRight(13));
                Console.Write(player.Performance);
                Console.WriteLine();
                
                //Console.WriteLine($"{player.Rank} | {player.Player} | {player.Team} | " +
                //    $"{player["Matches"].Score} | {player["Batting Average"].Score} | " +
                //    $"{player["Strike Rate"].Score} | {player["Total Runs"].Score} | " +
                //    $"{player["ESPN Rating"].Score} | {player.Performance}");
            }
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine($"\t\t\tAVG:\t{summary.Item1:F2}\t   {summary.Item2:F2}\t  {summary.Item3}\t  {summary.Item4:F2}\t {summary.Item5:F2}");
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------------");
        }

        static void SaveProcessedData(List<CricketPlayer> players)
        {
            string[][] output = players.Select(p =>
                new string[]
                {
                    p.Rank.ToString(),
                    p.Player,
                    p.Team,
                    p["Matches"].Score.ToString(),
                    p["Batting Average"].Score.ToString(),
                    p["Strike Rate"].Score.ToString(),
                    p["Total Runs"].Score.ToString(),
                    p["ESPN Rating"].Score.ToString(),
                    p.Performance.ToString()
                }).ToArray();

            if (PlayerManagement.Save("ProcessedCricketStats.csv", output))
                Console.WriteLine("File saved successfully!");
            else
                Console.WriteLine("Error saving the file.");
        }
    }
}
