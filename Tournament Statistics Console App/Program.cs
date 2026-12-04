using System.Globalization;

namespace Tournament_Statistics_Console_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Archive archive = Archive.Instance;

            Writer writer = new Writer();

            archive.ReadCSVs();

            writer.WriteReport(archive.GetRawLeaderboard(), "results.csv");
            
            writer.WriteReport(archive.GetRawLeaderboard(left: DateTimeOffset.Parse("2026-11-01T00:00:00+00:00"), right: DateTimeOffset.Parse("2026-11-05T00:00:00+00:00")), "bounded_results.csv");
            
            writer.WriteReport(archive.GetRawPlayerHistory(1), "player1.txt");
            writer.WriteReport(archive.GetRawPlayerHistory(6), "player6.txt");
            writer.WriteReport(archive.GetRawPlayerHistory(999), "player999.txt");

            writer.WriteReport(archive.GetRawCountrySummary("RU"), "RussiaSummary.txt");
            writer.WriteReport(archive.GetRawCountrySummary("DE"), "DeutschSummary.txt");

            writer.WriteReport(archive.GetRawMostActivePlayers(3), "Active3.csv");

            writer.WriteReport(archive.GetRawImportStatistics(), "ImportStats.txt");

            Logger.Close();
        }
    }
}
    