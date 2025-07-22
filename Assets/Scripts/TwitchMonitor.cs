using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;

public class TwitchMonitor : MonoBehaviour
{
    private Thread _clientThread;
    private TcpClient _tcpClient;
    private StreamReader _streamReader;
    private StreamWriter _streamWriter;

    public UnityAction<string, string> OnMessageReceived;
    
    private static readonly ConcurrentQueue<Action> _mainThreadActions = new();

    public static void EnqueueMessage(Action action)
    {
        _mainThreadActions.Enqueue(action);
    }

    public void Update()
    {
        while (_mainThreadActions.TryDequeue(out var action))
        {
            action?.Invoke();
        }
    }

    public void Start()
    {
        _clientThread = new Thread(ConnectToTwitch)
        {
            IsBackground = true
        };
        _clientThread.Start();
    }

    private async void ConnectToTwitch()
    {
        try
        {
            var accessToken = await TwitchTokenRefresher.RefreshToken();
            
            var twitchConfig = TwitchConfig.Instance;
            
            _tcpClient = new TcpClient("irc.chat.twitch.tv", 6667);
            var networkStream = _tcpClient.GetStream();
            _streamReader = new StreamReader(networkStream);
            _streamWriter = new StreamWriter(networkStream);
            
            _streamWriter.WriteLine($"PASS oauth:{accessToken}");
            _streamWriter.WriteLine($"NICK {twitchConfig.UserName}");

            // Request capitalizations
            _streamWriter.WriteLine($"CAP REQ :twitch.tv/tags");
            _streamWriter.WriteLine($"CAP REQ :twitch.tv/commands");
            _streamWriter.WriteLine($"CAP REQ :twitch.tv/membership");
            
            _streamWriter.WriteLine($"JOIN #{twitchConfig.ChannelName}");

            _streamWriter.Flush();

            while (true)
            {
                if (!_tcpClient.Connected)
                    break;

                var message = _streamReader.ReadLine();

                if (message == null)
                    continue;

                Debug.Log($"Raw IRC: {message}");

                string displayName = null;
                if (message.StartsWith("@"))
                {
                    int tagEnd = message.IndexOf(" ");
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
                
                if (message.Contains("PRIVMSG"))
                {
                    string chatMessage = message.Substring(message.IndexOf(":", 1, StringComparison.Ordinal) + 1);
                    
                    EnqueueMessage(() =>
                    {
                        OnMessageReceived?.Invoke(displayName, chatMessage);
                    });
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Twitch connection error: {e.Message}");
        }
    }

    private void OnApplicationQuit()
    {
        _streamReader?.Close();
        _streamWriter?.Close();
        _tcpClient?.Close();
        _clientThread?.Abort();
    }
}
