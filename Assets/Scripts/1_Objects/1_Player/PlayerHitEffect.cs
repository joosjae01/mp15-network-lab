using Unity.Netcode;
using UnityEngine;

public class PlayerHitEffect : NetworkBehaviour
{
    [Rpc(SendTo.ClientsAndHost)]
    public void PlayEffectRpc()
    {
        Debug.Log("이펙트 출현");
    }
}
