using Xunit;
using Tournament_Statistics_Console_App;

namespace Tests
{
    public class IntegrationTests
    {
        private static void WritePlayersCsv(string path)
        {
            File.WriteAllLines(path, new[]
            {
                "Id,Name,CountryCode",
                "1,Alex,RU",
                "2,Boris,DE"
            });
        }

        private static void WriteMatchesCsv(string path, bool useHeader = true)
        {
            if (useHeader)
                File.WriteAllLines(path, new[] { "Id,Player1Id,Player2Id,Player1Score,Player2Score,CompletedAt" });

            File.AppendAllLines(path, new[]
            {
                "101,1,2,0,2,2026-11-01T10:00:00+08:00"
            });
        }

        [Fact]
        public void GetRawLeaderboard_AfterCsvImport_RanksWinnerFirst()
        {
            var folder = Directory.CreateTempSubdirectory("tournament-test-");

            string[] expectedResult = new[]
            {
                "Position,Id,Name,Played,Wins,Losses,Draws,Points,ScoreFor,ScoreAgainst,ScoreDifference",
                "1,2,Boris,1,1,0,0,3,2,0,2",
                "2,1,Alex,1,0,1,0,0,0,2,-2"
            };

            Archive archive = Archive.Instance;

            try
            {
                var playersPath = Path.Combine(folder.FullName, "players.csv");
                var matchesPath = Path.Combine(folder.FullName, "matches.csv");

                WritePlayersCsv(playersPath);
                WriteMatchesCsv(matchesPath);
                
                archive.ReadCSVs(playersPath, matchesPath);
            }
            finally
            {
                Directory.Delete(folder.FullName, recursive: true);
            }

            List<string> result = archive.GetRawLeaderboard();

            Assert.Equal<string>(expectedResult, result);
        }

        [Fact]
        public void GetRawLeaderboard_AfterCsvImport_DoesNotCountDuplicateMatches() {
            var folder = Directory.CreateTempSubdirectory("tournament-test-");

            Archive archive = Archive.Instance;

            string[] expectedResult = new[]
            {
                "Position,Id,Name,Played,Wins,Losses,Draws,Points,ScoreFor,ScoreAgainst,ScoreDifference",
                "1,2,Boris,1,1,0,0,3,2,0,2",
                "2,1,Alex,1,0,1,0,0,0,2,-2"
            };

            try
            {
                var playersPath = Path.Combine(folder.FullName, "players.csv");
                var matchesPath = Path.Combine(folder.FullName, "matches.csv");

                WritePlayersCsv(playersPath);
                WriteMatchesCsv(matchesPath);
                WriteMatchesCsv(matchesPath, useHeader: false);

                archive.ReadCSVs(playersPath, matchesPath);
            } 
            finally
            {
                Directory.Delete(folder.FullName, recursive: true);
            }

            List<string> result = archive.GetRawLeaderboard();

            Assert.Equal<string>(expectedResult, result);
        }
    }
}
