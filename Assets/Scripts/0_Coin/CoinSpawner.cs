using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private NetworkObject _coinPrefab;
    [SerializeField] private float _spawnSize;
    [SerializeField] private float _spawnPeriod;

    private Coroutine _routine;

    private void Start() => BindNetworkEvents();
    private void OnDestroy() => UnbindNetworkEvents();

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnServerStarted += HandleServerStart;
        NetworkManager.Singleton.OnServerStopped += HandleServerStop;
    }

    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnServerStarted -= HandleServerStart;
        NetworkManager.Singleton.OnServerStopped -= HandleServerStop;
    }

    private void HandleServerStart()
    {
        if (_routine != null) return;
        _routine = StartCoroutine(SpawnRoutine());
    }

    private void HandleServerStop(bool isStopped)
    {
        if (_routine == null) return;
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
        NetworkObject networkObject = Instantiate(_coinPrefab, spawnPosition, Quaternion.identity);
        networkObject.Spawn();
    }
}
