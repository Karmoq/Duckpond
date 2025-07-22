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

                if (message.Contains("PRIVMSG"))
                {
                    string sender = message.Substring(1, message.IndexOf("!", StringComparison.Ordinal) - 1);
                    string chatMessage = message.Substring(message.IndexOf(":", 1, StringComparison.Ordinal) + 1);
                    
                    EnqueueMessage(() =>
                    {
                        OnMessageReceived?.Invoke(sender, chatMessage);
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
