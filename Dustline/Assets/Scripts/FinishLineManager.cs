using System.Collections.Generic;
using UnityEngine;

public class FinishLineManager : MonoBehaviour
{
    [SerializeField] private int checkpointNumberRequired;

    private List<Player> playersFinished = new List<Player>();
    private bool levelEnding;

    private void OnTriggerEnter(Collider other)
    {
        if (levelEnding) return;
        if (!other.CompareTag("Player")) return;

        var player = other.GetComponent<Player>();
        if (player == null) return;
        if (player.getCheckpointCross() < checkpointNumberRequired) return;
        if (playersFinished.Contains(player)) return;

        playersFinished.Add(player);

        int playersNeeded = Finder.AppController.twoPlayers ? 2 : 1;

        if (playersFinished.Count >= playersNeeded)
        {
            levelEnding = true;
            Finder.AppController.loadNextLevel();
        }
        else
        {
            player.enabled = false;
        }
    }
}