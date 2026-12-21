using Unity.Netcode;
using UnityEditor.UIElements;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    public void TakeDamage(float amount)
    {
        Debug.Log($"{OwnerClientId} : {amount} 피해 발생");
    }
}
