using System;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    [SerializeField] private int _defaultHealth;

    [SerializeField] private TextMeshProUGUI _healthText;

    private NetworkVariable<int> _health = new();
    public event Action OnDied;
    public int Health => _health.Value;

    public override void OnNetworkSpawn()
    {
        Init();
        BindHealthEvents();
        InitDisplay();
    }

    public override void OnNetworkDespawn() => UnbindHealthEvents();

    private void Init() => ResetHealth();

    private void InitDisplay()
    {
        ShowHealth(Health);
    }

    public void ResetHealth()
    {
        if (!IsServer) return;
        _health.Value = _defaultHealth;
    }

    private void ShowHealth(int health)
    {
        _healthText.text = $"Health : {Health}";
    }

    private void HandleOnHealthChanged(int prev, int curr) => ShowHealth(curr);

    private void BindHealthEvents()
    {
        _health.OnValueChanged += HandleOnHealthChanged;
    }

    private void UnbindHealthEvents()
    {
        _health.OnValueChanged -= HandleOnHealthChanged;
    }

    public void TakeDamage(float amount)
    {
        if (!IsServer) return;
        _health.Value = Mathf.Max((_health.Value - (int)amount), 0);

        if (_health.Value > 0) return;
        
        OnDied?.Invoke();
    }
}
