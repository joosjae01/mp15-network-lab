using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class PlayerRespawn : NetworkBehaviour
{
    private PlayerHealth _health;
    private NetworkTransform _networkTransform;
    private Vector3 _spawnPosition;

    private void Awake() => CacheComponents();
    public override void OnNetworkSpawn() => BindHealthEvents();
    public override void OnNetworkDespawn() => UnbindHealthEvents();

    public void SetSpawnPosition(Vector3 spawnPosition)
    {
        _spawnPosition = spawnPosition;
    }

    private void BindHealthEvents()
    {
        if (!IsServer) return;
        _health.OnDied += HandleDied;
    }

    private void UnbindHealthEvents()
    {
        if (!IsServer) return;
        _health.OnDied -= HandleDied;
    }

    private void HandleDied() => Respawn();

    private void Respawn()
    {
        _health.ResetHealth();
        RequestTeleportRpc(_spawnPosition);
    }

    [Rpc(SendTo.Owner)]
    private void RequestTeleportRpc(Vector3 position)
    {
        _networkTransform.Teleport(position, Quaternion.identity, transform.localScale);
    }

    private void CacheComponents()
    {
        _health = GetComponent<PlayerHealth>();
        _networkTransform = GetComponent<NetworkTransform>();
    }
}
