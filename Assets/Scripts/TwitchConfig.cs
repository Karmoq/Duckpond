using System.IO;
using Sirenix.Serialization;
using UnityEngine;

public class TwitchConfig
{
    public string UserName = string.Empty;
    public string ClientID = string.Empty;
    public string ClientSecret = string.Empty;
    public string RefreshToken = string.Empty;

    public string ChannelName;

    public static string Path => $"{Application.dataPath}/twitch_config.json";
    
    private static TwitchConfig _instance;
    public static TwitchConfig Instance => _instance ??= LoadConfig();

    public static void SaveConfig(TwitchConfig config)
    {
        var bytes = SerializationUtility.SerializeValue(config, DataFormat.JSON);
        System.IO.File.WriteAllBytes(Path, bytes);
        
        _instance = config; // Update the instance to the new config
    }
    
    private static TwitchConfig LoadConfig()
    {
        if (!File.Exists(Path))
            SaveConfig(new TwitchConfig());
        
        var bytes = System.IO.File.ReadAllBytes(Path);
        return SerializationUtility.DeserializeValue<TwitchConfig>(bytes, DataFormat.JSON);
    }
}
