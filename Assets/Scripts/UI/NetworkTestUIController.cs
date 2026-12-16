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

    private void BindButtonEvents()
    {
        
    }

    private void UnbindButtonEvents()
    {
        
    }

    private void BindNetworkEvents()
    {

    }

    private void UnbindNetworkEvents()
    {

    }
}
