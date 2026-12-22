using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class CoinSpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject _coinPrefab;
    [SerializeField] private float _spawnSize;
    [SerializeField] private float _spawnPeriod;

    private Coroutine _routine;

    public override void OnNetworkSpawn() => StartSpawning();
    public override void OnNetworkDespawn() => StopSpawning();

    private void StartSpawning()
    {
        if (_routine != null || !IsServer) return;
        _routine = StartCoroutine(SpawnRoutine());
    }

    private void StopSpawning()
    {
        if (_routine == null || !IsServer) return;
        StopCoroutine(SpawnRoutine());
        _routine = null;
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_spawnPeriod);
            Spawn();
        }
    }

    private void Spawn()
    {
        float tempX = Random.Range(-_spawnSize * 0.5f, _spawnSize * 0.5f);
        float tempY = Random.Range(-_spawnSize * 0.5f, _spawnSize * 0.5f);

        Vector3 spawnPosition = new Vector3(tempX, 0.01f, tempY);

        _coinPrefab.InstantiateAndSpawn(
            NetworkManager.Singleton,
            NetworkManager.ServerClientId,
            true,
            false,
            false,
            spawnPosition,
            Quaternion.identity
            );
    }
}
