using UnityEngine;

public class FinishLineManager : MonoBehaviour
{
    [SerializeField] private int checkpointNumberRequired;
    [SerializeField] private int nbPlayerCross = 0;

    private void Awake()
    {
        nbPlayerCross = 0;    
    }

    private void OnTriggerEnter(Collider other)
    {
        // collison
        if (other.CompareTag("Player"))
        {
            // comvert in player
            var player = other.GetComponent<Player>();

            //look if player has cross enough check point to fini the race
            if (player.getCheckpointCross() >= checkpointNumberRequired)
            {
                // look if it is a tow player race
                if (Finder.AppController.twoPlayers)
                {
                    player.enabled = false;
                    nbPlayerCross++;
                    if (nbPlayerCross >= 2)
                    {
                        Finder.AppController.twoPlayers = false;
                    }
                }
                else
                {
                    Finder.AppController.loadNextLevel();
                }
            }
        }
    }
}
