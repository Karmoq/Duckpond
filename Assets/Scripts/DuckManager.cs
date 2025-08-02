using System.Collections.Generic;
using UnityEngine;

public class DuckManager : MonoBehaviour
{
    private static readonly Dictionary<string, Duck> _ducks = new();

    public DuckSpawner DuckSpawner;

    public void OnEnable()
    {
        TwitchManager.Instance.OnChatMessageReceived += HandleChatMessageReceived;
    }
    
    public void OnDisable()
    {
        TwitchManager.Instance.OnChatMessageReceived -= HandleChatMessageReceived;
    }

    private void HandleChatMessageReceived(string userName, string message)
    {
        if (_ducks.ContainsKey(userName))
            return;

        var newDuck = DuckSpawner.SpawnDuck();

        newDuck.TwitchName = userName;
        
        _ducks.Add(userName, newDuck);
    }

    public void ResetDucks()
    {
        foreach (var duck in _ducks)
        {
            Destroy(duck.Value.gameObject);
        }
        
        _ducks.Clear();
    }
}
