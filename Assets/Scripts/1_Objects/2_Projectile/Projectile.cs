using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class Projectile : NetworkBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _lifeTime;
    [SerializeField] private int _damage;
    [SerializeField] private LayerMask _targetLayer;

    private ulong _shooterClientId;

    public override void OnNetworkSpawn() => StartLifetime();
    private void FixedUpdate() => Move();
    public void Init(ulong shooterId)
    {
        _shooterClientId = shooterId;
    }

    private void Move()
    {
        if (!IsServer) return;
        transform.position += transform.forward * _moveSpeed * Time.deltaTime;
    }

    private void StartLifetime()
    {
        if (!IsServer) return;
        StartCoroutine(DespawnAfterLifetime());
    }

    private IEnumerator DespawnAfterLifetime()
    {
        yield return new WaitForSeconds(_lifeTime);
        if (!IsSpawned) yield break;
        NetworkObject.Despawn();
    }

    private void OnTriggerEnter(Collider other) => TryHit(other);

    private void TryHit(Collider other)
    {
        if (!IsServer || !IsSpawned) return;
        if (other.isTrigger) return;
        if ((_targetLayer & (1 << other.gameObject.layer)) != 0)
        {
            if (!other.TryGetComponent<PlayerHealth>(out PlayerHealth playerHealth)) return;
            if (playerHealth.OwnerClientId == _shooterClientId) return;

            playerHealth.TakeDamage(_damage);
            Debug.Log($"{_shooterClientId} : {playerHealth.OwnerClientId} АјАн");
            other.GetComponent<PlayerHitEffect>().PlayEffectRpc();

            NetworkObject.Despawn();
        }
        else
        {
            NetworkObject.Despawn();
        }
    }
}
