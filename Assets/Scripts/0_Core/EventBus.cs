using System;
using System.Collections.Generic;
using Unity.Netcode;

public static class EventBus
{
    private static Dictionary<Type, Action<GameEvent>> _eventDictionary = new();

    public static void Publish<T>(GameEvent gameEvent)
    {
        Type type = typeof(T);
        if (!_eventDictionary.ContainsKey(type)) return;

        _eventDictionary[type]?.Invoke(gameEvent);
    }

    public static void Subscribe<T>(Action<T> callback) where T : GameEvent
    {
        Type type = typeof(T);
        if (!_eventDictionary.ContainsKey(type))
        {
            _eventDictionary.Add(type, delegate { });
        }

        _eventDictionary[type] += (gameEvent) => callback((T)gameEvent);
    }

    public static void Unsubscribe<T>(Action<T> callback) where T : GameEvent
    {
        Type type = typeof(T);
        if (_eventDictionary.ContainsKey(type))
        {
            _eventDictionary[type] -= (gameEvent) => callback((T)gameEvent);
        }
    }
}
