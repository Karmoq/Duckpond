using System;
using UnityEngine;
using UnityEngine.Events;

public class TwitchManager : KARBehaviour
{
    public static TwitchManager Instance;

    private static TwitchMonitor _twitchMonitor;
    
    public string ChannelName { get; private set; }= string.Empty;
    
    private string _statusMessage = string.Empty;
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetField(ref _statusMessage, value);
    }

    public string ConnectedChannelName => _twitchMonitor.ConnectedChannelName;
    
    public UnityAction<string, string> OnChatMessageReceived;

    public bool PrintRawMessages;
    
    #region Unity Events ===============================================================================================
    private void Awake()
    {
        Instance = this;
        ChannelName = TwitchConfig.Instance.ChannelName;

        _twitchMonitor = new TwitchMonitor();
    }

    private void OnEnable()
    {
        _twitchMonitor.Connect().ContinueWith(_ =>
        {
            if (!string.IsNullOrEmpty(ChannelName))
                _twitchMonitor.JoinChannel(ChannelName);
        });
        _twitchMonitor.OnMessageReceived += ParseMessage;
    }
    
    private void OnDisable()
    {
        _twitchMonitor.OnMessageReceived -= ParseMessage;
        _twitchMonitor.Disconnect();
    }

    private void Update()
    {
        _twitchMonitor.PrintRawMessages = PrintRawMessages;
        _twitchMonitor.ReadQueue();
    }
    #endregion
    
    #region Channel Management =========================================================================================
    public void JoinChannel(string channelName)
    {
        ChannelName = _twitchMonitor.JoinChannel(channelName);
        if (string.IsNullOrEmpty(ChannelName))
        {
            Debug.LogError("Failed to join channel: " + channelName);
            return;
        }
        
        TwitchConfig.Instance.ChannelName = ChannelName;
        TwitchConfig.Instance.SaveConfig();
    }
    #endregion
    
    #region Message Parsing ============================================================================================
    private void ParseMessage(string message)
    {
        if (message.Contains("PRIVMSG"))
            ParseChatMessage(message);
        else if (message.Contains("JOIN"))
            ParseJoinMessage(message);
    }

    private void ParseJoinMessage(string message)
    {
        int startIndex = message.IndexOf("#", StringComparison.Ordinal) + 1;
        
        string channelName = message.Substring(startIndex, message.Length - startIndex);
        if (string.IsNullOrEmpty(channelName))
        {
            Debug.LogError("Failed to parse join message: " + message);
            return;
        }

        StatusMessage = $"Joined channel: {channelName}";
    }

    private void ParseChatMessage(string message)
    {
        string displayName = null;
        if (message.StartsWith("@"))
        {
            int tagEnd = message.IndexOf(" ", StringComparison.Ordinal);
            string tagSection = message.Substring(1, tagEnd - 1);
                    
            var tags = tagSection.Split(';');
            foreach (var tag in tags)
            {
                var kv = tag.Split('=');
                if (kv.Length == 2 && kv[0] == "display-name")
                {
                    displayName = kv[1];
                    break;
                }
            }
        }
            
        string chatMessage = message.Substring(message.IndexOf(":", 1, StringComparison.Ordinal) + 1);
        OnChatMessageReceived?.Invoke(displayName, chatMessage);
    }
    #endregion
}
