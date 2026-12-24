using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class SessionUI : MonoBehaviour
{
    // => Initialization
    [SerializeField] private int _maxPlayerCount;
    [SerializeField] private int _listSize;

    // => InputFields
    [SerializeField] private TMP_InputField _roomNameInput;
    [SerializeField] private TMP_InputField _joinCodeInput;

    // => Buttons
    [SerializeField] private Button _createButton;
    [SerializeField] private Button _refreshButton;
    [SerializeField] private Button _joinButton;

    // => Session Buttons
    [SerializeField] private Button[] _sessionButtons;

    // => Session Panel Object
    [SerializeField] private GameObject _sessionPanel;

    // => Dependencies
    [SerializeField] private RoomPanelUI _roomPanel;

    private TextMeshProUGUI[] _sessionButtonTexts;

    private ISession _session;

    private void Awake() => CacheComponents();
    private void Start() => BindNetworkEvents();
    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindNetworkEvents();

    private void BindButtonEvents()
    {
        _createButton.onClick.AddListener(OnCreateButtonClicked);
        _refreshButton.onClick.AddListener(OnRefreshButtonClicked);
        _joinButton.onClick.AddListener(OnJoinButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _createButton.onClick.RemoveAllListeners();
        _refreshButton.onClick.RemoveAllListeners();
        _joinButton.onClick.RemoveAllListeners();
    }

    private async void OnCreateButtonClicked()
    {
        if (!TryReadRoomName(out string roomName)) return;

        SetButtonsInteractable(false);
        try
        {
            await SingInAsync();
            _session = await CreateSessionAsync(roomName);
            HideSessionPanel();
            ShowRoomPanel();
        }
        catch (ServicesInitializationException e) // => Unity Service
        {
            SetButtonsInteractable(true);
            Debug.LogError($"{name} : 서비스 초기화 실패 - {e.Message}");
        }
        catch (SessionException e) // => Session
        {
            SetButtonsInteractable(true);
            Debug.LogError($"{name} : 세션 생성 실패 -  {e.Error} / {e.Message}");
        }
        catch (RequestFailedException e) // => Request
        {
            SetButtonsInteractable(true);
            Debug.LogError($"{name} : 로그인 실패 - {e.Message}");
        }
    }

    private async void OnRefreshButtonClicked()
    {
        SetButtonsInteractable(false);
        try
        {
            await SingInAsync();
            IList<ISessionInfo> sessions = await QuerySessionAsync();
            Debug.Log($"{name} : 방 목록 - {sessions.Count} 개");
            ShowSessionList(sessions);
        }
        catch (ServicesInitializationException e) // => Unity Service
        {
            Debug.LogError($"{name} : 서비스 초기화 실패 - {e.Message}");
        }
        catch (SessionException e) // => Session
        {
            Debug.LogError($"{name} : 세션 목록 조회 실패 -  {e.Error} / {e.Message}");
        }
        catch (RequestFailedException e) // => Request
        {
            Debug.LogError($"{name} : 로그인 실패 - {e.Message}");
        }

        SetButtonsInteractable(true);
    }

    private async void OnJoinButtonClicked()
    {
        if (!TryReadRoomCode(out string roomCode)) return;

        SetButtonsInteractable(false);

        try
        {
            await SingInAsync();
            _session = await MultiplayerService.Instance.JoinSessionByCodeAsync(roomCode);
            ShowRoomPanel();
            HideSessionPanel();
        }
        catch (ServicesInitializationException e)
        {
            SetButtonsInteractable(true);
            Debug.LogError($"{name} : 서비스 초기화 실패 - {e.Message}");
        }
        catch (SessionException e)
        {
            SetButtonsInteractable(true);
            Debug.LogError($"{name} : 세션 참여 실패 - {e.Error} / {e.Message}");
        }
        catch (RequestFailedException e)
        {
            SetButtonsInteractable(true);
            Debug.LogError($"{name} : 로그인 실패 - {e.Message}");
        }

    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnConnectionEvent += HandleConnectionEvents;
    }

    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnConnectionEvent -= HandleConnectionEvents;
    }

    private void HandleConnectionEvents(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"{name} : {eventData.EventType}, 클라이언트 {eventData.ClientId}");
    }

    private async Task SingInAsync()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log($"{name} : 로그인 완료, Player ID : {AuthenticationService.Instance.PlayerId}");
        }
    }

    private async Task<ISession> CreateSessionAsync(string roomName)
    {
        SessionOptions options = new();
        options.Name = roomName;
        options.MaxPlayers = _maxPlayerCount;

        IHostSession session = await MultiplayerService.Instance.CreateSessionAsync(options.WithRelayNetwork());
        return session;
    }

    private async Task<IList<ISessionInfo>> QuerySessionAsync()
    {
        QuerySessionsOptions _options = new();
        _options.Count = _listSize;

        QuerySessionsResults results = await MultiplayerService.Instance.QuerySessionsAsync(_options);
        return results.Sessions;
    }

    private void SetButtonsInteractable(bool isInteractable)
    {
        _createButton.interactable = isInteractable;
        _refreshButton.interactable = isInteractable;
        _joinButton.interactable = isInteractable;

        foreach (Button sessionButton in _sessionButtons)
        {
            sessionButton.interactable = isInteractable;
        }
    }

    private void HideSessionPanel()
    {
        SetButtonsInteractable(true);
        _sessionPanel.SetActive(false);
        //TODO : Session 리스트 초기화, 비활성화
    }

    private void ShowRoomPanel()
    {
        _roomPanel.Open(_session);
    }

    private bool TryReadRoomName(out string roomName)
    {
        roomName = _roomNameInput.text.Trim();

        if (!string.IsNullOrEmpty(roomName)) return true;

        Debug.LogWarning($"{name} : 룸 이름 입력 오류");
        return false;
    }

    private bool TryReadRoomCode(out string roomCode)
    {
        roomCode = _joinCodeInput.text.Trim();

        if (!string.IsNullOrEmpty(roomCode)) return true;

        Debug.LogWarning($"{name} : 룸 코드 입력 오류");
        return false;
    }

    private void ShowSessionList(IList<ISessionInfo> sessions)
    {
        for (int i = 0; i < _sessionButtons.Length; i++)
        {
            bool hasSession = i < sessions.Count;
            _sessionButtons[i].gameObject.SetActive(hasSession);
            if (!hasSession) continue;

            SetSessionButton(i, sessions[i]);
        }
    }

    private void SetSessionButton(int index, ISessionInfo info)
    {
        int playerCount = info.MaxPlayers - info.AvailableSlots;
        _sessionButtonTexts[index].text = $"{info.Name} ({playerCount} / {info.MaxPlayers})";

        string sessionId = info.Id;
        _sessionButtons[index].onClick.RemoveAllListeners();
        _sessionButtons[index].onClick.AddListener(async () =>
        {
            SetButtonsInteractable(false);

            try
            {
                _session = await MultiplayerService.Instance.JoinSessionByIdAsync(sessionId);
                ShowRoomPanel();
                HideSessionPanel();
            }
            catch (SessionException e)
            {
                Debug.Log($"{name} : 세션 참가 실패 - {e.Error} / {e.Message}");
            }

            SetButtonsInteractable(true);
        });
    }

    private void CacheComponents()
    {
        _sessionButtonTexts = new TextMeshProUGUI[_sessionButtons.Length];

        for (int i = 0; i < _sessionButtons.Length; i++)
        {
            _sessionButtonTexts[i] = _sessionButtons[i].GetComponentInChildren<TextMeshProUGUI>();
        }
    }
}
