using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Tournament_Statistics_Console_App
{
    public record Player 
    {
        private static Dictionary<uint, Player> _players = new Dictionary<uint, Player>();

        public static void Clear() {
            _players.Clear();
        }

        public static Player GetById(uint playerID)
        {
            if (DoesExist(playerID))
                return _players[playerID];
            throw new KeyNotFoundException("No player with such ID exist");
        }

        public static bool DoesExist(uint playerID)
        {
            return _players.ContainsKey(playerID);
        }

        public uint ID { get; init; }

        private string _name;
        public string Name
        {
            get => _name;

            private set
            {
                if (string.IsNullOrEmpty(value.Trim()))
                {
                    throw new ArgumentException("Name cannot be null, empty or whitespace.");
                }

                _name = value.Trim();
            }
        }

        private string _country = "NAN";
        public string CountryCode
        {
            get => _country;

            private set
            {
                string newValue = value.Trim().ToUpperInvariant();

                if (Regex.IsMatch(newValue, @"^([A-Z]){2}$"))
                    _country = newValue;
                else
                    throw new ArgumentException("Country code must be a 2-letter uppercase string.");
            }
        } 

        public Player(uint id, string name, string countryCode)
        {
            if (id <= 0)
                throw new ArgumentException("Player id must be strictly positive!");

            if (_players.ContainsKey(id))
                throw new ArgumentException($"Player with id {id} already exists!");

            ID = id;
            Name = name;
            CountryCode = countryCode;

            _players[id] = this;
        }
    }
}
