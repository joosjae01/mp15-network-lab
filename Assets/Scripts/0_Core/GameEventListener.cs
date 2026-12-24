using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class NetworkGameEventListener : NetworkBehaviour
{
    [SerializeField] private GameEventContext[] _gameEventContexts;
    private Dictionary<NetworkGameEvent, UnityEvent> _eventDictionary = new();

    private void Awake() => Init();
    private void OnEnable() => RegisterEvents();
    private void OnDisable() => UnregisterEvents();

    private void Init()
    {
        foreach(GameEventContext gameEventContext in _gameEventContexts)
        {
            _eventDictionary.Add(gameEventContext.GameEvent, gameEventContext.Response);
        }
    }

    private void RegisterEvents()
    {
        foreach(GameEventContext gameEventContext in _gameEventContexts)
        {
            gameEventContext.GameEvent.RegisterListener(this);
        }
    }

    private void UnregisterEvents()
    {
        foreach(GameEventContext gameEventContext in _gameEventContexts)
        {
            gameEventContext.GameEvent.UnregisterListener(this);
        }
    }

    public void OnRaised(NetworkGameEvent gameEvent)
    {
        if (!_eventDictionary.TryGetValue(gameEvent, out UnityEvent response)) return;
        response?.Invoke();
    }
}
