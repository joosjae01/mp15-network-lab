using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class RoomPanelUI : MonoBehaviour
{
    [Header("[0] Player Properties")]
    [SerializeField] private string _readyKey = "ready";
    [SerializeField] private string _readyTrue = "true";
    [SerializeField] private string _readyFalse = "false";

    [Header("[1] Options")]
    [SerializeField] private int _minPlayers;
    [SerializeField] private int _idLength;

    [Header("[2] Dependencies")]
    [SerializeField] private GameStarter _gameStarter;

    [Header("[3] UI Bindings")]
    [SerializeField] private GameObject _roomPanel;
    [SerializeField] private TextMeshProUGUI _roomNameText;
    [SerializeField] private TextMeshProUGUI _roomCodeText;
    [SerializeField] private Button _startButton;

    [Header("[4] Player List")]
    [SerializeField] private GameObject[] _playerRows;
    [SerializeField] private TextMeshProUGUI[] _playerIdText;
    [SerializeField] private Button[] _readyButtons;
    [SerializeField] private TextMeshProUGUI[] _readyTexts;

    private ISession _session;
    private bool _isSaving;
    private bool _isStarting;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindSessionEvents();

    public void Open(ISession session)
    {
        _isSaving = false;
        _isStarting = false;
        _session = session;
        _roomPanel.SetActive(true);
        BindSessionEvents();
        ShowRoom();
    }

    private void ShowRoom()
    {
        _roomNameText.text = $"Room Name : {_session.Name}";
        _roomCodeText.text = $"Room Code : {_session.Code}";
        // => 플레이어 리스트 최신화
        ShowPlayers();
        // => 버튼 상태 최신화
        ShowStartButton();
    }

    private void ShowPlayers()
    {
        IReadOnlyList<IReadOnlyPlayer> players = _session.Players;
        for (int i = 0; i < _playerRows.Length; i++)
        {
            bool hasPlayer = i < players.Count;
            _playerRows[i].SetActive(hasPlayer);

            if (!hasPlayer) continue;

            SetPlayerRow(i, players[i]);
        }
    }

    private void ShowStartButton()
    {
        _startButton.gameObject.SetActive(_session.IsHost);
        _startButton.interactable = CanStartGame();
    }

    private void SetPlayerRow(int index, IReadOnlyPlayer player)
    {
        string host = player.Id == _session.Host ? "(Host) " : "";
        _playerIdText[index].text = $"{player.Id.Substring(0, _idLength)}{host}";

        _readyTexts[index].text = IsReady(player) ? "Ready" : "Not Ready";

        bool isMine = _session.CurrentPlayer.Id == player.Id;
        _readyButtons[index].interactable = isMine && !_isSaving && !_isStarting;
    }

    private void OnStartButtonClicked()
    {
        // => 게임을 시작할 수 없는 상태면 return
            // 1. 본인이 호스트가 아닐 때
            // 2. Ready 버튼을 누르지 않았을 때
            // 3. 최소 플레이 인원을 충족하지 않았을 때

        _isStarting = true;
        try
        {
            // => 세션 잠그는 처리 (비동기)
            _gameStarter.GameStart();
        }
        catch (Exception e)
        {
            _isStarting = false;
        }
    }

    private async void OnReadyButtonClicked()
    {
        _isSaving = true;
        ShowRoom();

        try
        {
            string value = IsReady(_session.CurrentPlayer) ? _readyFalse : _readyTrue;
            // => Player Property 수정 (로컬)
            PlayerProperty property = new(value, VisibilityPropertyOptions.Member);
            _session.CurrentPlayer.SetProperty(_readyKey, property);

            // => Player Property 수정 제출
            await _session.SaveCurrentPlayerDataAsync();
        }
        catch(SessionException e)
        {
            Debug.Log($"{name} : 준비 상태 저장 실패 - {e.Error} / {e.Message}");
        }

        _isSaving = false;
        if (_session != null) ShowRoom();
    }

    private void HandleSessionChanged()
    {
        if (_session.State != SessionState.Connected) return;

        ShowRoom();
    }

    private bool IsReady(IReadOnlyPlayer player)
    {
        if (!player.Properties.TryGetValue(_readyKey, out PlayerProperty property)) return false;
        property = player.Properties[_readyKey];

        return property.Value == _readyTrue;
    }

    private bool AreAllPlayersReady()
    {
        IReadOnlyList<IReadOnlyPlayer> players = _session.Players;
        if (players.Count < _minPlayers) return false;

        foreach(IReadOnlyPlayer player in players)
        {
            if (!IsReady(player)) return false;
        }

        return true;
    }

    private bool CanStartGame()
    {
        if (!_session.IsHost || _isStarting) return false;
        return AreAllPlayersReady();
    }

    private void BindSessionEvents()
    {
        _session.Changed += HandleSessionChanged;
    }

    private void UnbindSessionEvents()
    {
        _session.Changed -= HandleSessionChanged;
    }

    private void BindButtonEvents()
    {
        _startButton.onClick.AddListener(OnStartButtonClicked);
        foreach(Button readyButton in _readyButtons)
        {
            readyButton.onClick.AddListener(OnReadyButtonClicked);
        }
    }

    private void UnbindButtonEvents()
    {
        _startButton.onClick.RemoveListener(OnStartButtonClicked);
        foreach (Button readyButton in _readyButtons)
        {
            readyButton.onClick.RemoveListener(OnReadyButtonClicked);
        }
    }
}
