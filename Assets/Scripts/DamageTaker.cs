using TMPro;
using Unity.Netcode;
using UnityEngine;

public class DamageTaker : MonoBehaviour
{
    [SerializeField] private IntVariableReference _health;
    [SerializeField] private TextMeshProUGUI _text;

    public void TakeDamage()
    {
        _text.text = $"Ã¼·Â : {_health.Value}";
    }
}
