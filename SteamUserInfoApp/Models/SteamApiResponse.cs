using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using static SteamUserInfoApp.Program;

namespace SteamUserInfoApp.Models
{
    internal class SteamApiResponse
    {
        [JsonPropertyName("response")]
        public OwnedGamesResponse Response { get; set; }
    }
}
