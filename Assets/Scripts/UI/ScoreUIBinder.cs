using TMPro;
using Unity.Netcode;
using UnityEngine;

public class CoinUIBinder : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private PlayerScore _score;

    public override void OnNetworkSpawn()
    {
        InitText();
        BindText();
    }

    public override void OnNetworkDespawn()
    {
        UnbindText();
    }

    private void InitText()
    {
        _scoreText.text = "Score : 0";
    }

    private void RefreshText(int prev, int curr)
    {
        _scoreText.text = $"Score : {curr}";
    }

    private void BindText()
    {
        _score.Score.OnValueChanged += RefreshText;
    }

    private void UnbindText()
    {
        _score.Score.OnValueChanged -= RefreshText;
    }
}
