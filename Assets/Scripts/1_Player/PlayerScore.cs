using Unity.Netcode;

public class PlayerScore : NetworkBehaviour
{
    public NetworkVariable<int> Score = new();

    public void Increase(int amount)
    {
        Score.Value += amount;
    }
}
