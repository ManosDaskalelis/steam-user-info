using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SteamUserInfoApp.Models;

namespace SteamUserInfoApp
{
    public class Utils
    {
        private readonly IConfiguration _configuration;

        public Utils(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private void DataDir(string Content)
        {
            string projectDirectory = Directory.GetParent(AppContext.BaseDirectory)
                .Parent
                .Parent
                .Parent
                .FullName;
            string dirName = Path.Combine(projectDirectory, "GameData");
            if (!Directory.Exists(dirName))
            {
                Directory.CreateDirectory(dirName);
            }

            using (var writer = new StreamWriter($"{dirName}/games.txt", true))
            {
                writer.WriteLineAsync(Content);
            }
        }

        public async Task<string> GetUserInfo()
        {
            using (var client = new HttpClient())
            {
                var apiKey = _configuration["Steam:ApiKey"];
                var steamId = _configuration["Steam:SteamId"];
                System.Diagnostics.Debug.WriteLine($"{apiKey}===={steamId}");
                var response = await client.GetAsync(
                    $"https://api.steampowered.com/IPlayerService/GetOwnedGames/v0001/?include_appinfo=1&key={apiKey}&steamid={steamId}&format=json");

                if (!response.IsSuccessStatusCode)
                {
                    return response.StatusCode switch
                    {
                        HttpStatusCode.Unauthorized => "401 - Invalid API key.",
                        HttpStatusCode.Forbidden => "403 - Access denied.",
                        HttpStatusCode.NotFound => "404 - Endpoint not found.",
                        _ => $"{(int)response.StatusCode} - Steam API request failed."
                    };
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<SteamApiResponse>(content);
                Console.WriteLine($"User's game count {result.Response.GameCount}");
                foreach (var game in result.Response.Games.OrderByDescending(t => t.PlaytimeForever).Take(20))
                {
                    Console.WriteLine(
                        $"[Game: {game.Name}]\n\t[overall playtime is:{game.PlaytimeForever / 60}h]\n\t[Last time played: {game.LastTimePlayed}]\n====================================================");
                    DataDir(
                        $"[Game: {game.Name}]\n\t[overall playtime is:{game.PlaytimeForever / 60}h]\n\t[Last time played: {game.LastTimePlayed}]\n====================================================");
                }

                return content;
            }
        }
    }
}
