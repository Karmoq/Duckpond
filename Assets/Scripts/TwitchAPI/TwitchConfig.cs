using System.IO;
using Sirenix.Serialization;
using UnityEngine;

public class TwitchConfig
{
    public static string BOT_NAME = "karmoqsduckpond";
    public string ChannelName;

    public static string Path => $"{Application.dataPath}/twitch_config.json";
    
    private static TwitchConfig _instance;
    public static TwitchConfig Instance => _instance ??= LoadConfig();


    public void SaveConfig() => SaveConfig(this);
    
    public static void SaveConfig(TwitchConfig config = null)
    {
        config ??= Instance;      
        
        var bytes = SerializationUtility.SerializeValue(config, DataFormat.JSON);
        File.WriteAllBytes(Path, bytes);
        
        _instance = config; // Update the instance to the new config
    }
    
    private static TwitchConfig LoadConfig()
    {
        if (!File.Exists(Path))
            SaveConfig(new TwitchConfig());
        
        var bytes = File.ReadAllBytes(Path);
        return SerializationUtility.DeserializeValue<TwitchConfig>(bytes, DataFormat.JSON);
    }
}
