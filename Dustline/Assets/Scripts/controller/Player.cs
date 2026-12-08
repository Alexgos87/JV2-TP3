using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int playerNumber = 1;

    [SerializeField] private int checkpointCross;

    private void Awake()
    {
        checkpointCross = 0;
    }

    public void IncrementCheckpoint()
    {
        checkpointCross++;
    }

    public int getCheckpointCross()
    {
        return checkpointCross;
    }
}
