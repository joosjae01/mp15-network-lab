using Unity.Netcode;

public class PlayerScore : NetworkBehaviour
{
    public NetworkVariable<int> Score;

    public override void OnNetworkSpawn()
    {
        Score = new(0);
    }
    public void Increase(int amount)
    {
        Score.Value += amount;
    }
}
