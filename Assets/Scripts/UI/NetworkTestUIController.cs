using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class NetworkTestUIController : MonoBehaviour
{
    [SerializeField] private Button _hostButton;
    [SerializeField] private Button _cilentButton;

    private void OnEnable() => BindButtonEvents();
    private void Start() => BindNetworkEvents();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindNetworkEvents();

    private void HandleConnectionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"{name} : 접속 - {eventData.EventType}, 클라이언트 - {eventData.ClientId}");
    }

    private void OnHostButtonClick()
    {
        if (!NetworkManager.Singleton.StartHost()) return;
        _hostButton.gameObject.SetActive(false);
    }

    private void OnClientButtonClick()
    {
        if (!NetworkManager.Singleton.StartClient()) return;
        _cilentButton.gameObject.SetActive(false);
    }

    private void BindButtonEvents()
    {
        _hostButton.onClick.AddListener( OnHostButtonClick );
        _cilentButton.onClick.AddListener( OnClientButtonClick );
    }

    private void UnbindButtonEvents()
    {
        _hostButton.onClick.RemoveAllListeners();
        _cilentButton.onClick.RemoveAllListeners();
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnConnectionEvent += HandleConnectionEvent;
    }

    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnConnectionEvent -= HandleConnectionEvent;
    }
}
