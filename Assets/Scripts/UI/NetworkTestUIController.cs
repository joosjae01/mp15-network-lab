using UnityEngine.UI;
using UnityEngine;

using Unity.Services.Authentication;
using Unity.Services.Relay.Models;
using Unity.Services.Relay;
using Unity.Services.Core;

using System.Threading.Tasks;

using Unity.Netcode.Transports.UTP;
using Unity.Netcode;

using TMPro;

public class NetworkTestUIController : MonoBehaviour
{
    // 호스트를 제외한 최대 접속 인원
    private const int MAX_CONNECTIONS = 3;
    private const string CONNECTION_TYPE = "dtls"; // 접속 방식

    [SerializeField] private Button _hostButton;
    [SerializeField] private Button _cilentButton;

    [SerializeField] private TMP_InputField _joinCodeInput;

    private UnityTransport _transport;

    // ===== Event Methods =====> //

    private void OnEnable() => BindButtonEvents();
    private void Start()
    {
        CacheComponents();
        BindNetworkEvents();
    }
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindNetworkEvents();

    // ===== Event Methods =====> //

    private void HandleConnectionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"{name} : 접속 - {eventData.EventType}, 클라이언트 - {eventData.ClientId}");
    }

    private void HideStartButton()
    {
        _hostButton.gameObject.SetActive(false);
        _cilentButton.gameObject.SetActive(false);
    }

    private async Task<string> StartHostWithRelayAsync()
    {
        // => `할당 수행` 비동기 로직 시작
        Allocation allocation = await RelayService.Instance.CreateAllocationAsync(MAX_CONNECTIONS);

        // => `joinCode` 반환 비동기 로직 시작
        string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

        _transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, CONNECTION_TYPE));
        NetworkManager.Singleton.StartHost();
        return joinCode;
    }

    private async Task StartClientWithRelayAsync(string joinCode)
    {
        // => `joinCode` 를 통해, 할당 수행 비동기 로직 시작
        JoinAllocation allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);

        _transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, CONNECTION_TYPE));
        NetworkManager.Singleton.StartClient();
    }

    private async Task SignInAsync()
    {
        // => `UnityServices` 의 상태가 `초기화` 되지 않았다면
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            // => `초기화 수행` 비동기 로직 시작
            await UnityServices.InitializeAsync();
        }

        // => `AuthenticateionService` 에서 로그인 확인이 되지 않았다면
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            // => 익명 로그인 비동기 로직 시작 => 임시 `Key` 값 할당
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log($"{name} : 로그인 완료 - [PlayerId : {AuthenticationService.Instance.PlayerId}]");
        }
    }

    private async void OnHostButtonClick()
    {
        SetButtonInteractable(false);

        try
        {
            await SignInAsync();
            string joinCode = await StartHostWithRelayAsync();
            _joinCodeInput.text = joinCode;
            HideStartButton();
            Debug.Log($"{name} : 호스트 시작, 조인코드 - {joinCode}");
        }
        catch (ServicesInitializationException e)
        {
            Debug.Log($"{name} : 서비스 초기화 실패 - {e.Message}");
            SetButtonInteractable(true);
        }
        catch (RequestFailedException e)
        {
            Debug.Log($"{name} : 호스트 시작 실패 - {e.Message}");
            SetButtonInteractable(true);
        }
    }

    private async void OnClientButtonClick()
    {
        string joinCode = _joinCodeInput.text.Trim();
        if (string.IsNullOrEmpty(joinCode))
        {
            Debug.LogWarning("조인코드가 입력되지 않음");
            return;
        }

        SetButtonInteractable(false);

        try
        {
            await SignInAsync();
            await StartClientWithRelayAsync(joinCode);
            _joinCodeInput.text = $"조인코드 : {joinCode}";
            HideStartButton();
            Debug.Log($"{name} : 클라이언트 시작, 조인코드 - {joinCode}");
        }
        catch (ServicesInitializationException e)
        {
            Debug.Log($"{name} : 서비스 초기화 실패 - {e.Message}");
            SetButtonInteractable(true);
        }
        catch (RelayServiceException e)
        {
            Debug.Log($"{name} : 참가 실패 - {e.Message}");
            SetButtonInteractable(true);
        }
        catch (RequestFailedException e)
        {
            Debug.Log($"{name} : 클라이언트 시작 실패 - {e.Message}");
            SetButtonInteractable(true);
        }
        
    }

    private void SetButtonInteractable(bool isInteractable)
    {
        _hostButton.interactable = isInteractable;
        _hostButton.interactable = isInteractable;
    }

    private void BindButtonEvents()
    {
        _hostButton.onClick.AddListener(OnHostButtonClick);
        _cilentButton.onClick.AddListener(OnClientButtonClick);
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

    private void CacheComponents()
    {
        _transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
    }
}
