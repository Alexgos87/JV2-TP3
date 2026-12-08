using UnityEngine;

public class FinishLineManager : MonoBehaviour
{
    [SerializeField] private int checkpointNumberRequired = 0;
    [SerializeField] private int nbPlayersRequired = 2;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var player = other.GetComponent<Player>();
            if (player.getCheckpointCross() >= checkpointNumberRequired)
            {
                if(Finder.AppController != null && Finder.AppController.twoPlayers)
                    if(Finder.AppController.player1.getCheckpointCross() >= checkpointNumberRequired && Finder.AppController.player2.getCheckpointCross() >= checkpointNumberRequired)
                        Finder.AppController.loadNextLevel();
            }
        }
    }
}
