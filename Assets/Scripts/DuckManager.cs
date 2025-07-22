using System.Collections.Generic;
using UnityEngine;

public class DuckManager : MonoBehaviour
{
    private static readonly Dictionary<string, Duck> _ducks = new();

    public TwitchMonitor TwitchMonitor;
    public DuckSpawner DuckSpawner;

    public void OnEnable()
    {
        TwitchMonitor.OnMessageReceived += HandleTwitchMessageReceived;
    }
    
    public void OnDisable()
    {
        TwitchMonitor.OnMessageReceived -= HandleTwitchMessageReceived;
    }

    private void HandleTwitchMessageReceived(string userName, string message)
    {
        if (_ducks.ContainsKey(userName))
            return;

        var newDuck = DuckSpawner.SpawnDuck();

        newDuck.TwitchName = userName;
        
        _ducks.Add(userName, newDuck);
    }
}
