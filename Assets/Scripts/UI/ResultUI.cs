using TMPro;
using Unity.Netcode;
using UnityEngine;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Start() => ShowMyScore();

    private void ShowMyScore()
    {
        NetworkObject player = NetworkManager.Singleton.LocalClient.PlayerObject;
        PlayerScore score = player.GetComponent<PlayerScore>();
        _resultText.text = $"My Score  : {score.Score.Value}";
    }
}
