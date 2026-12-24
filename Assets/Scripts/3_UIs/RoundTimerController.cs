using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoundTimerController : NetworkBehaviour
{
    [SerializeField] private string _gameSceneName = "SCN_01_Game";
    [SerializeField] private string _resultSceneName = "SCN_02_Result";

    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private int _roundSeconds;

    // => 남은 시간은 서버에서만 관리
    private NetworkVariable<int> _remainSeconds = new();
    private Coroutine _timerRoutine;

    public override void OnNetworkSpawn()
    {
        BindValueEvents();
        InitServerTimer();
        InitDisplay();
    }

    public override void OnNetworkDespawn()
    {
        StopTimer();
        UnbindValueEvents();
        UnbindSceneEvents();
    }

    private void InitServerTimer()
    {
        if (!IsServer) return;
        _remainSeconds.Value = _roundSeconds;
        BindSceneEvents();
    }

    private void BindSceneEvents()
    {
        NetworkManager.SceneManager.OnLoadEventCompleted += HandleLoadEventComplete;
    }

    private void UnbindSceneEvents()
    {
        if (!IsServer || NetworkManager.Singleton == null) return;
        NetworkManager.SceneManager.OnLoadEventCompleted -= HandleLoadEventComplete;
    }

    private void HandleLoadEventComplete(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimeOut)
    {
        if (sceneName != _gameSceneName) return;

        StartTimer();
    }

    private void StartTimer()
    {
        if (_timerRoutine != null) return;
        _timerRoutine = StartCoroutine(TimerRoutine());
    }

    private void StopTimer()
    {
        if (_timerRoutine == null) return;
        StopCoroutine(_timerRoutine);
        _timerRoutine = null;
    }

    private void InitDisplay()
    {
        _timerText.text = $"Time : {_remainSeconds.Value}";
    }

    private void RefreshTimer(int prev, int curr)
    {
        _timerText.text = $"Time : {curr}";
    }

    private IEnumerator TimerRoutine()
    {
        WaitForSeconds wait = new(1.0f);

        while (_remainSeconds.Value > 0)
        {
            yield return wait;
            _remainSeconds.Value--;
        }

        StopTimer();
        LoadResultScene();
    }

    private void LoadResultScene()
    {
        SceneEventProgressStatus status = NetworkManager.SceneManager.LoadScene(_resultSceneName, LoadSceneMode.Single);

        if (status == SceneEventProgressStatus.Started) return;

        Debug.LogWarning($"{name} : 결과 씬 로드 실패 - {status}");
    }

    private void BindValueEvents()
    {
        _remainSeconds.OnValueChanged += RefreshTimer;
    }

    private void UnbindValueEvents()
    {
        _remainSeconds.OnValueChanged -= RefreshTimer;
    }
}

