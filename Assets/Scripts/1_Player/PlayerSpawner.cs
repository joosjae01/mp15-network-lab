using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawner : NetworkBehaviour
{
    [SerializeField] private string _gameSceneName = "SCN_01_Game";
    [SerializeField] private NetworkObject _playerPrefab;
    [SerializeField] private Transform[] _spawnPoints;

    private Dictionary<ulong, int> _slotByClient = new();
    private Dictionary<ulong, NetworkObject> _spawnedPrefabs = new();

    public override void OnNetworkSpawn() => BindNetworkEvents();
    public override void OnNetworkDespawn() => UnbindNetworkEvents();

    private void BindNetworkEvents()
    {
        if (!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted += HandleLoadEventCompleted;
        NetworkManager.OnConnectionEvent += HandleConnectionEvent;
    }

    private void UnbindNetworkEvents()
    {
        if (!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted -= HandleLoadEventCompleted;
        NetworkManager.OnConnectionEvent -= HandleConnectionEvent;
    }

    private void HandleLoadEventCompleted(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimeOut)
    {
        if (_gameSceneName != sceneName) return;

        foreach(ulong clientId in clientsCompleted) SpawnPlayer(clientId);
    }

    private void HandleConnectionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        if (eventData.EventType == ConnectionEvent.ClientConnected)
        {
            SpawnPlayer(eventData.ClientId);
        } 
        else if(eventData.EventType == ConnectionEvent.ClientDisconnected)
        {
            ReleaseSlot(eventData.ClientId);
            _spawnedPrefabs[eventData.ClientId].Despawn();
            _spawnedPrefabs.Remove(eventData.ClientId);
        }
    }

    private void SpawnPlayer(ulong clientId)
    {
        if (_slotByClient.ContainsKey(clientId)) return;

        int slot = FindEmptySlot();
        if(slot == -1)
        {
            Debug.LogWarning($"{name} : 빈 스폰 지점 없음 - {clientId}");
            return;
        }

        _slotByClient.Add(clientId, slot);
        Transform point = _spawnPoints[slot];
        NetworkObject player = Instantiate(_playerPrefab, point.position, point.rotation);
        _spawnedPrefabs.Add(clientId, player);
        player.SpawnAsPlayerObject(clientId, false);
        player.GetComponent<PlayerRespawn>().SetSpawnPosition(point.position);
    }

    private int FindEmptySlot()
    {
        for(int i = 0; i < _spawnPoints.Length; i++)
        {
            if (!_slotByClient.ContainsValue(i)) return i;
        }

        return -1;
    }

    private void ReleaseSlot(ulong clientId)
    {
        _slotByClient.Remove(clientId);
    }
}
