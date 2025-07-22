
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEngine;

public static class TwitchTokenRefresher
{
    public static async Task<string> RefreshToken()
    {
        var config = TwitchConfig.Instance;

        using var client = new HttpClient();

        var content = new FormUrlEncodedContent(new Dictionary<string, string>()
        {
            { "grant_type", "refresh_token" },
            { "refresh_token", config.RefreshToken },
            { "client_id", config.ClientID },
            { "client_secret", config.ClientSecret },
        });
        
        var response = await client.PostAsync("https://id.twitch.tv/oauth2/token", content);
        
        var result = await response.Content.ReadAsStringAsync();
        
        if (!response.IsSuccessStatusCode)
            throw new Exception($"Twitch token refresh failed: {result}");

        var json = JsonUtility.FromJson<TwitchTokenResponse>(result);
        config.RefreshToken = json.refresh_token;
        TwitchConfig.SaveConfig(config);
        return json.access_token;
    }
    
    [Serializable]
    public class TwitchTokenResponse
    {
        public string access_token;
        public string refresh_token;
        public int expires_in;
        public string token_type;
    }
}
