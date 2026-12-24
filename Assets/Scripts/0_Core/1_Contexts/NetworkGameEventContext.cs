
using System;
using UnityEngine.Events;

[Serializable]
public struct GameEventContext
{
    public NetworkGameEvent GameEvent;
    public UnityEvent Response;
}
