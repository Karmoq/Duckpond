using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class TwitchMonitor
{
    private Thread _listenerThread;
    private TcpClient _tcpClient;
    private StreamReader _streamReader;
    private StreamWriter _streamWriter;

    public Action<string> OnMessageReceived;
    
    private static readonly ConcurrentQueue<Action> _mainThreadActions = new();

    public bool IsConnected => _tcpClient != null && _tcpClient.Connected;
    
    private string _currentChannelName = string.Empty;
    public string ConnectedChannelName => _currentChannelName;

    public bool PrintRawMessages = false;
    
    public static void EnqueueMessage(Action action)
    {
        _mainThreadActions.Enqueue(action);
    }

    
    public void ReadQueue()
    {
        while (_mainThreadActions.TryDequeue(out var action))
            action?.Invoke();
    }

    public async Task Connect()
    {
        try
        {
            var accessToken = await TwitchAuthenticator.RetrieveToken();
            
            _tcpClient = new TcpClient("irc.chat.twitch.tv", 6667);
            var networkStream = _tcpClient.GetStream();
            _streamReader = new StreamReader(networkStream);
            _streamWriter = new StreamWriter(networkStream);
            
            await _streamWriter.WriteLineAsync($"PASS oauth:{accessToken}");
            await _streamWriter.WriteLineAsync($"NICK {TwitchConfig.BOT_NAME}");

            // Request capitalizations
            await _streamWriter.WriteLineAsync($"CAP REQ :twitch.tv/tags");
            await _streamWriter.WriteLineAsync($"CAP REQ :twitch.tv/commands");
            await _streamWriter.WriteLineAsync($"CAP REQ :twitch.tv/membership");

            await _streamWriter.FlushAsync();

            _listenerThread = new Thread(ListenToTwitch)
            {
                IsBackground = true
            };

            _listenerThread.Start();
        }
        catch (Exception e)
        {
            Debug.LogError($"Twitch connection error: {e.Message}");
        }
    }
    
    public void Disconnect()
    {
        if (IsConnected)
        {
            _streamWriter?.WriteLine($"PART #{_currentChannelName}");
            _streamWriter?.Flush();
            _streamReader?.Close();
            _streamWriter?.Close();
            _tcpClient.Close();
        }

        _listenerThread?.Join();
        _listenerThread = null;
        _tcpClient = null;
    }

    /// <summary>
    /// Listener method running in background thread to read messages from Twitch IRC.
    /// </summary>
    private void ListenToTwitch()
    {
        try
        {
            while (true)
            {
                if (Thread.CurrentThread.ThreadState is ThreadState.Aborted or ThreadState.AbortRequested)
                    break;
                
                if (!_tcpClient.Connected)
                    break;

                var message = _streamReader.ReadLine();

                if (message == null)
                    continue;

                if (PrintRawMessages)
                    Debug.Log($"Raw IRC: {message}");

                EnqueueMessage(() => { OnMessageReceived?.Invoke(message); });
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Exception on Twitch listener thread: {e.Message}");
        }
    }
    
    #region API
    public string JoinChannel(string newChannelName)
    {
        if (!IsConnected)
        {
            Debug.LogError($"Not connected to Twitch. Cannot join channel: {newChannelName}");
            return string.Empty;
        }
        
        if (!string.IsNullOrEmpty(_currentChannelName))
            _streamWriter.WriteLine($"PART #{_currentChannelName}");
        
        _streamWriter.WriteLine($"JOIN #{newChannelName}");
        _streamWriter.Flush();

        _currentChannelName = newChannelName;

        return newChannelName;
    }
    #endregion
}
