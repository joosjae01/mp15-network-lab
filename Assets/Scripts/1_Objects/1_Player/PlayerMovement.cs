using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private float _moveSpeed;
    private Vector3 _direction = Vector3.zero;
    private Rigidbody _rigidBody;

    public override void OnNetworkSpawn() => InitOwnerInput();
    private void FixedUpdate() => Move();
    public override void OnNetworkDespawn() => ReleaseOwnerInput();

    private void Move()
    {
        if (!IsOwner) return;
        _rigidBody.linearVelocity = _direction * _moveSpeed;
    }
    private void HandleMoveInput(InputAction.CallbackContext ctx)
    {
        Vector2 readValue = ctx.ReadValue<Vector2>().normalized;

        _direction.x = readValue.x;
        _direction.y = 0f;
        _direction.z = readValue.y;
    }

    private void InitOwnerInput()
    {
        if (!IsOwner) return;
        CacheComponents();
        ActiveInputActions();
        BindInputActions();
    }

    private void ReleaseOwnerInput()
    {
        if (!IsOwner) return;
        DeactiveInputActions();
        UnbindInputActions();
    }

    private void ActiveInputActions()
    {
        _moveAction.action.Enable();
    }

    private void DeactiveInputActions()
    {
        _moveAction.action.Disable();
    }

    private void BindInputActions()
    {
        _moveAction.action.performed += HandleMoveInput;
        _moveAction.action.canceled += HandleMoveInput;
    }

    private void UnbindInputActions()
    {
        _moveAction.action.performed -= HandleMoveInput;
        _moveAction.action.canceled -= HandleMoveInput;
    }

    private void CacheComponents()
    {
        _rigidBody = GetComponent<Rigidbody>();
    }
}
