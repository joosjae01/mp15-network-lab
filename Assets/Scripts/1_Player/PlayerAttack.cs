using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : NetworkBehaviour
{
    [SerializeField] private InputActionReference _attackAction;
    [SerializeField] private float _coolDown;
    [SerializeField] private NetworkObject _projectilePrefab;
    [SerializeField] private Transform _muzzle;

    private float _nextFireTime;
    public override void OnNetworkSpawn() => InitOwnerAttack();
    public override void OnNetworkDespawn() => ReleaseOwnerAttack();

    private void InitOwnerAttack()
    {
        if (!IsOwner) return;
        _nextFireTime = Time.time;
        ActiveInputActions();
        BindInputEvents();
    }

    private void ReleaseOwnerAttack()
    {
        if (!IsOwner) return;
        UnbindInputEvents();
        DeactiveInputActions();
    }

    private void ActiveInputActions()
    {
        _attackAction.action.Enable();
    }

    private void DeactiveInputActions()
    {
        _attackAction.action.Disable();
    }

    private void BindInputEvents()
    {
        _attackAction.action.performed += HandleAttack;
    }
    private void UnbindInputEvents()
    {
        _attackAction.action.performed -= HandleAttack;
    }

    private void HandleAttack(InputAction.CallbackContext ctx)
    {
        FireRpc(_muzzle.forward);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    private void FireRpc(Vector3 direction)
    {
        if (!TryUseCoolDown()) return;
        SpawnProjectile(direction);
    }

    private void SpawnProjectile(Vector3 direction)
    {
        NetworkObject projectile = _projectilePrefab.InstantiateAndSpawn(
            NetworkManager.Singleton, 
            NetworkManager.ServerClientId, 
            false, 
            false, 
            false, 
            _muzzle.position, 
            Quaternion.LookRotation(direction));

        projectile.GetComponent<Projectile>().Init(OwnerClientId);
    }

    private bool TryUseCoolDown()
    {
        if (Time.time < _nextFireTime) return false;
        
        _nextFireTime = Time.time + _coolDown;
        return true;
    }
}
