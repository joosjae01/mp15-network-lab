using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class Coin : NetworkBehaviour
{
    [SerializeField] private int _point;
    [SerializeField] private LayerMask _playerMask;
    [SerializeField] private float _rotateSpeed;
    [SerializeField] private float _lifeTime;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        StartCoroutine(ReturnRoutine());
    }

    private void FixedUpdate() => Rotate();
    private void OnTriggerEnter(Collider other)
    {
        if ((_playerMask & (1 << other.gameObject.layer)) != 0)
        {
            if (!other.TryGetComponent<PlayerScore>(out PlayerScore score)) return;
            if (!IsServer) return;
            score.Increase(_point);
            Destroy(gameObject);
        }
    }

    private void Rotate()
    {
        transform.Rotate(Vector3.up * _rotateSpeed);
    }

    private IEnumerator ReturnRoutine()
    {
        yield return new WaitForSeconds(_lifeTime);
        if (!IsSpawned) yield break;
        NetworkObject.Despawn();
    }
}
