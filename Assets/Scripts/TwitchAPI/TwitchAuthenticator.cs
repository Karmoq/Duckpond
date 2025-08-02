using System;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEngine;

public static class TwitchAuthenticator
{
    private const string TOKEN_URL = "https://auth.karmoq.com/token";
    
    public static async Task<string> RetrieveToken()
    {
        using var client = new HttpClient();
        var response = await client.GetAsync(TOKEN_URL);
        var result = await response.Content.ReadAsStringAsync();
        
        var tokenResponse = JsonUtility.FromJson<TwitchTokenResponse>(result);

        return tokenResponse?.access_token ?? string.Empty;
    }
    
    [Serializable]
    public class TwitchTokenResponse
    {
        public string access_token;
    }
}
