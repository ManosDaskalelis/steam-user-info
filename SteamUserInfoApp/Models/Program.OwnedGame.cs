using System.Text.Json.Serialization;

namespace SteamUserInfoApp;

public class OwnedGame
{
    [JsonPropertyName("appid")] public int AppId { get; set; }

    [JsonPropertyName("playtime_2weeks")] public int? PlaytimeLastTwoWeeks { get; set; }

    [JsonPropertyName("playtime_forever")] public int PlaytimeForever { get; set; }

    [JsonPropertyName("playtime_windows_forever")]
    public int PlaytimeWindowsForever { get; set; }

    [JsonPropertyName("playtime_mac_forever")]
    public int PlaytimeMacForever { get; set; }

    [JsonPropertyName("playtime_linux_forever")]
    public int PlaytimeLinuxForever { get; set; }

    [JsonPropertyName("playtime_deck_forever")]
    public int PlaytimeDeckForever { get; set; }

    [JsonPropertyName("rtime_last_played")]
    public long RtimeLastPlayed { get; set; }

    [JsonPropertyName("playtime_disconnected")]
    public int PlaytimeDisconnected { get; set; }

    [JsonPropertyName("name")] public string? Name { get; set; }

    [JsonPropertyName("img_icon_url")] public string? ImgIconUrl { get; set; }

    [JsonPropertyName("img_logo_url")] public string? ImgLogoUrl { get; set; }

    public DateTime LastTimePlayed => DateTimeOffset.FromUnixTimeSeconds(RtimeLastPlayed).DateTime;
}
