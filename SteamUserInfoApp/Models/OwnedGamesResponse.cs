using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SteamUserInfoApp.Models
{
    public class OwnedGamesResponse
    {
        [JsonPropertyName("game_count")]
        public int GameCount { get; set; }

        [JsonPropertyName("games")]
        public List<OwnedGame> Games { get; set; } = new();
    }
}
