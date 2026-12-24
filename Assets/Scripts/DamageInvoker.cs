using UnityEngine;

public class DamageInvoker : MonoBehaviour
{
    [SerializeField] private IntVariable _playerHealth;
    [SerializeField] private NetworkGameEvent _onDamaged;

    private void Start()
    {
        _playerHealth.Value = 100;
        _playerHealth.Value -= 50;
        _onDamaged.Raise();
    }
}
