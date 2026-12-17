using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament_Statistics_Console_App
{
    public record Match
    {
        private static Dictionary<uint, Match> _matches = new Dictionary<uint, Match>();
        public static uint AcceptedMatches => (uint) _matches.Count;
        public static uint RejectedMatches { get; private set; }
        public static void AddRejected()
        {
            RejectedMatches++;
        }

        public static uint ExactDuplicates { get; private set; }
        public static uint ConflictingDuplicates { get; private set; }

        public static void Clear()
        {
            _matches.Clear();
            RejectedMatches = ExactDuplicates = ConflictingDuplicates = 0;
        }
        public static Match GetById(uint MatchID)
        {
            if (DoesExist(MatchID))
                return _matches[MatchID];

            throw new KeyNotFoundException("No match with such ID exist");
        }

        public static bool DoesExist(uint MatchID)
        {
            return _matches.ContainsKey(MatchID);
        }

        public uint ID { get; init; }

        public (uint ID, uint Score) Player1 { get; init; }
        public (uint ID, uint Score) Player2 { get; init; }
        public DateTimeOffset CompletionTime { get; init; }

        static Match()
        {
            RejectedMatches = ExactDuplicates = ConflictingDuplicates = 0;
        }

        public Match(uint MatchID, (uint ID, uint Score) player1, (uint ID, uint Score) player2, DateTimeOffset completionTime)
        {
            if (MatchID == 0)
                throw new ArgumentException("Match ID must be strictly positve!");

            if (!Player.DoesExist(player1.ID))
                throw new ArgumentException($"PLayer with id {player1.ID} does not exist!");

            if (!Player.DoesExist(player2.ID))
                throw new ArgumentException($"PLayer with id {player2.ID} does not exist!");

            if (player1.ID == player2.ID) 
                throw new ArgumentException("A player cannot play against themselves.");

            ID = MatchID;

            Player1 = player1;
            Player2 = player2;
            CompletionTime = completionTime;

            if (!_matches.ContainsKey(MatchID))
            {
                _matches.Add(MatchID, this);
            }
            else if (_matches[MatchID] == this)
            {
                ExactDuplicates++;
            } else
            {
                ConflictingDuplicates++;
            }
        }

        public Match(uint MatchID, Player player1, uint score1, Player player2, uint score2, DateTimeOffset completionTime)
            : this(MatchID, (player1.ID, score1), (player2.ID, score2), completionTime)
        { }

        public Match(uint MatchID, (Player Entity, uint Score) player1, (Player Entity, uint Score) player2, DateTimeOffset completionTime)
            : this(MatchID, (player1.Entity.ID, player1.Score), (player2.Entity.ID, player2.Score), completionTime)
        { }

        public uint GetPlayerScore(Player player)
        {
            return GetPlayerScore(player.ID);
        }

        public uint GetPlayerScore(uint playerID)
        {
            if (playerID == Player1.ID)
                return Player1.Score;
            else if (playerID == Player2.ID)
                return Player2.Score;
            throw new ArgumentException($"PLayer {playerID} has not participated in this match!");
        }

        public MatchOutcome GetOutcome(Player player)
        {
            if (Player1.Score == Player2.Score && (player.ID == Player1.ID || player.ID == Player2.ID))
                return MatchOutcome.Tie;

            else if (player.ID == Player2.ID)
                return Player1.Score < Player2.Score ?
                    MatchOutcome.Win : MatchOutcome.Loss;

            else if (player.ID == Player1.ID)
                return Player1.Score > Player2.Score ?
                    MatchOutcome.Win : MatchOutcome.Loss;

            throw new ArgumentException($"Player {player.ID} has not participated in this match!");
        }

        public (uint ID, uint Score) GetOpponentRecord(uint playerID)
        {
            if (playerID == Player1.ID)
                return Player2;
            else if (playerID == Player2.ID)
                return Player1;
            throw new ArgumentException($"PLayer {playerID} has not participated in this match!");
        }

        public uint GetOpponentScore(uint playerID)
        {
            if (playerID == Player1.ID)
                return Player2.Score;
            else if (playerID == Player2.ID)
                return Player1.Score;
            throw new ArgumentException($"PLayer {playerID} has not participated in this match!");
        }

        public bool IsBetween(DateTimeOffset? left, DateTimeOffset? right)
        {
            if (left is null && right is null)
                return true;

            if (left is null)
                return CompletionTime < right;

            if (right is null)
                return CompletionTime >= left;

            return CompletionTime >= left && CompletionTime < right;
        }

        public string GetResultString()
        {
            if (Player1.Score == Player2.Score)
                return "Draw";

            uint winnerId = Player1.Score > Player2.Score ? Player1.ID : Player2.ID;

            return $"Winner: {Player.GetById(winnerId).Name} (id: {winnerId})";
        }
    }
}
