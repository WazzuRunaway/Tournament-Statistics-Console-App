using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Tournament_Statistics_Console_App
{
    public class Archive
    {
        private List<Player> _players;
        private List<Match> _matches;

        private static Archive _instance;

        public static Archive Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new Archive();

                return _instance;
            }
        }

        private Archive()
        {
            _players = new List<Player>();
            _matches = new List<Match>();
        }

        public void ReadCSVs()
        {
            ReadCSVs(Path.Combine(AppContext.BaseDirectory, "Data", "players.csv"), 
                Path.Combine(AppContext.BaseDirectory, "Data", "matches.csv"));
        }

        public void ReadCSVs(string playersPath, string matchesPath)
        {
            string[] lines;
            try
            {
                lines = File.ReadAllLines(playersPath);
                ParsePlayersLines(lines.Skip(1).ToArray());
            } catch (Exception e)
            {
                Logger.WriteLine(e.Message);
            }

            try
            {
                lines = File.ReadAllLines(matchesPath);
                ParseMatchesLines(lines.Skip(1).ToArray());
            } catch (Exception e)
            {
                Logger.WriteLine(e.Message);
            } 
        }

        private void ParsePlayersLines(string[] lines)
        {
            _players.Clear();
            Player.Clear();

            for (int i = 0; i < lines.Length; i++)
            {
                string[] fields = lines[i].Split(',');
                
                try
                {
                    _players.Add(new Player(uint.Parse(fields[0]), fields[1], fields[2]));
                }
                catch (Exception e)
                {
                    Logger.WriteLine($"Error occured on players input line {i + 1}!");
                    Logger.WriteLine(e.Message);
                    Logger.WriteLine();
                }
            }
        }

        private void ParseMatchesLines(string[] lines)
        {
            _matches.Clear();
            Match.Clear();

            for (int i = 0; i < lines.Length; i++)
            {
                string[] fileds = lines[i].Split(",");

                Match? newMatch = null;

                try
                {
                    uint id = uint.Parse(fileds[0]);
                    uint pId1 = uint.Parse(fileds[1]);
                    uint pId2 = uint.Parse(fileds[2]);
                    uint s1 = uint.Parse(fileds[3]);
                    uint s2 = uint.Parse(fileds[4]);

                    DateTimeOffset time = DateTimeOffset.ParseExact(fileds[5], "yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture);

                    bool existed = Match.DoesExist(id);

                    newMatch = new Match(id, (pId1, s1), (pId2, s2), time);

                    if (existed && Match.GetById(id) == newMatch)
                        Logger.WriteLine($"Exact copy for match {id} found!");
                    
                    else if (existed && Match.GetById(id) != newMatch)
                        Logger.WriteLine($"Conflicting copy of match {id} found!");
                    
                    else
                        _matches.Add(newMatch);
                }
                catch (Exception e)
                {
                    Match.AddRejected();
                    Logger.WriteLine($"Error occured on matches input line {i+1}!");
                    Logger.WriteLine(e.Message);
                    Logger.WriteLine();
                }
            }
        }

        public List<string> GetRawLeaderboard(DateTimeOffset? left = null, DateTimeOffset? right = null)
        {
            if (left is not null && right is not null && left >= right)
                return new List<string> { "ERROR: right boundary must be strictly greater than the left one!" };

            string header = "Position,Id,Name,Played,Wins,Losses,Draws,Points,ScoreFor,ScoreAgainst,ScoreDifference";

            var result = _players.Select(p => new
            {
                PlayerEntity = p,
                Matches = _matches.Where(entry =>
                    (entry.Player1.ID == p.ID ||
                    entry.Player2.ID == p.ID) &&
                    entry.IsBetween(left, right)).ToList()
            }
            ).Select(entry => new
            {
                ID = entry.PlayerEntity.ID,
                Name = entry.PlayerEntity.Name,
                MatchesPlayed = entry.Matches.Count,
                Wins = entry.Matches.Where(m => m.GetOutcome(entry.PlayerEntity) == MatchOutcome.Win).Count(),
                Draws = entry.Matches.Where(m => m.GetOutcome(entry.PlayerEntity) == MatchOutcome.Tie).Count(),
                Losses = entry.Matches.Where(m => m.GetOutcome(entry.PlayerEntity) == MatchOutcome.Loss).Count(),
                ScoreFor = entry.Matches.Select(m => m.GetPlayerScore(entry.PlayerEntity.ID)).Sum(n => (long)n),
                ScoreAgainst = entry.Matches.Select(m => m.GetOpponentRecord(entry.PlayerEntity.ID).Score).Sum(n => (long)n)
            }
            ).OrderByDescending(n => 3 * n.Wins + n.Draws).ThenByDescending(n => n.ScoreFor - n.ScoreAgainst)
            .ThenByDescending(n => n.ScoreFor).ThenBy(n => n.Name, StringComparer.OrdinalIgnoreCase).ThenBy(n => n.ID)
            .Select(n => $"{n.ID},{n.Name},{n.MatchesPlayed},{n.Wins},{n.Losses},{n.Draws},{3 * n.Wins + n.Draws},{n.ScoreFor},{n.ScoreAgainst},{n.ScoreFor - n.ScoreAgainst}")
            .ToList();


            for (int i = 0; i < result.Count; i++)
            {
                result[i] = $"{i + 1}," + result[i];
            }


            result.Insert(0, header);

            return result;
        }

        public List<string> GetRawPlayerHistory(Player player)
        {
            string header = $"Player {player.Name}. ID: {player.ID}";

            uint id = player.ID;

            var result = _matches
                .Where(match => match.Player1.ID == id || match.Player2.ID == id)
                .OrderBy(match => match.CompletionTime).ThenBy(match => match.ID)
                .Select(match => new { 
                    MatchExact = match,
                    MatchID = match.ID, 
                    OpponentName = Player.GetById(match.GetOpponentRecord(id).ID).Name, 
                    OpponentID = match.GetOpponentRecord(id).ID,
                    PlayerScore = match.GetPlayerScore(id), 
                    OpponentScore = match.GetOpponentRecord(id).Score})
                .Select( entry =>
                $"[{entry.MatchExact.CompletionTime}] Match {entry.MatchID}. Opponent: {entry.OpponentName}. Opponent ID: {entry.OpponentID}. " +
                $"Score: {entry.PlayerScore}-{entry.OpponentScore}. {entry.MatchExact.GetResultString()}.")
                .ToList();

            if (result.Count == 0)
            {
                result.Add("No matches found!");
            }

            result.Insert(0, header);

            return result;
        }

        public List<string> GetRawPlayerHistory(uint Id)
        {
            try
            {
                return GetRawPlayerHistory(Player.GetById(Id));
            }
            catch (Exception e)
            {
                Logger.WriteLine($"Error on player {Id} history occured:");
                Logger.WriteLine(e.Message);
                Logger.WriteLine();
                return new List<string> { $"Player {Id} not found"};
            }
        }

        public List<string> GetRawCountrySummary(string countryCode)
        {
            string exactCode = countryCode.Trim().ToUpper();

            if (!Regex.IsMatch(exactCode, @"^([A-Z]){2}$"))
                throw new ArgumentException("Country code must be a 2-letter uppercase string.");

            var pointSums = _players
                .Where(p => p.CountryCode == exactCode)
                .Select(p =>
                    _matches
                    .Where(m => m.Player1.ID == p.ID || m.Player2.ID == p.ID)
                    .Where(m => m.GetOutcome(p) != MatchOutcome.Loss)
                    .Select(m => m.GetOutcome(p) == MatchOutcome.Win ? 3 : 1)
                    .Sum()
                ).ToList();

            long total = pointSums.Sum();

            string result =
                $"Total players: {pointSums.Count}\n" +
                $"Total points: {total}\n" +
                $"Avg. points: { ((pointSums.Count > 0) ? ((double) total / pointSums.Count) : 0)}";

            return new List<string> { exactCode, result};   
        }

        public List<string> GetRawMostActivePlayers(int count)
        {
            if (count < 0)
                return new List<string> { "ERROR: players count must be positive!" };


            string header = "PlayerID,Name,Matches";

            if (count == 0)
                return new List<string> { header };

            var result = _players.Select(p => new
            {
                PlayerEntry = p,
                MatchesCount = _matches.Where(m => m.Player1.ID == p.ID || m.Player2.ID == p.ID).Count()
            })
            .Where(entry => entry.MatchesCount > 0)
            .OrderByDescending(entry => entry.MatchesCount)
            .ThenBy(entry => entry.PlayerEntry.ID)
            .Take(count)
            .Select(entry => $"{entry.PlayerEntry.ID},{entry.PlayerEntry.Name},{entry.MatchesCount}")
            .ToList();

            result.Insert( 0, header );

            return result;
        }

        public List<string> GetRawImportStatistics()
        {
            string message =
                "Import statistics:\n" +
                $"Matches accepted: {Match.AcceptedMatches}\n" +
                $"Invalid matches: {Match.RejectedMatches}\n" +
                $"Exact copies: {Match.ExactDuplicates}\n" +
                $"Conflicting copies: {Match.ConflictingDuplicates}";

            return new List<string> { message };
        }
    }
}
