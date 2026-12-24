using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GameEvent", menuName = "Scriptable Objects/GameEvent")]
public class NetworkGameEvent : ScriptableObject
{

    private List<NetworkGameEventListener> _listeners = new();

    public void Raise()
    {
        for(int i = _listeners.Count - 1; i >= 0; i--)
        {
            _listeners[i].OnRaised(this);
        }
    }

    public void RegisterListener(NetworkGameEventListener listener)
    {
        if (_listeners.Contains(listener)) return;
        _listeners.Add(listener);
    }

    public void UnregisterListener(NetworkGameEventListener listener)
    {
        if (!_listeners.Contains(listener)) return;
        _listeners.Remove(listener);
    }
}
