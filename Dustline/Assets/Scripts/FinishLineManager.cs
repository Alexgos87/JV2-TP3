using System.Collections.Generic;
using UnityEngine;

public class FinishLineManager : MonoBehaviour
{
    public enum LineMode
    {
        StartAndFinish,
        StartOnly,
        FinishOnly
    }

    [SerializeField] private LineMode mode = LineMode.StartAndFinish;
    [SerializeField] private int mapIndex;
    [SerializeField] private int checkpointNumberRequired;

    private readonly HashSet<Player> playersStarted = new HashSet<Player>();
    private readonly HashSet<Player> playersFinished = new HashSet<Player>();
    private bool levelEnding;

    private void OnTriggerEnter(Collider other)
    {
        if (levelEnding) return;

        var player = other.GetComponentInParent<Player>();
        if (player == null) return;
        if (playersFinished.Contains(player)) return;

        var stopwatch = player.GetComponentInChildren<Stopwatch>();
        if (stopwatch == null)
        {
            Debug.LogError(
                $"Finish line cannot record a time because {player.name} has no Stopwatch.",
                player);
            return;
        }

        if (mode != LineMode.FinishOnly && !playersStarted.Contains(player))
        {
            playersStarted.Add(player);
            StartTimer(stopwatch);
            return;
        }

        if (mode == LineMode.StartOnly) return;
        if (player.getCheckpointCross() < checkpointNumberRequired) return;

        Finish(player, stopwatch);
    }

    private void StartTimer(Stopwatch stopwatch)
    {
        stopwatch.ResetTimer();
        stopwatch.StartTimer();
    }

    private void Finish(Player player, Stopwatch stopwatch)
    {
        playersFinished.Add(player);

        stopwatch.PauseTimer();
        Finder.RaceTimes.SetTime(
            mapIndex,
            player.GetPlayerIndex(),
            stopwatch.GetTime());
        Debug.Log("Time saved: " + stopwatch.GetTime());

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

    public void ResetForPlayer(Player player)
    {
        playersStarted.Remove(player);
        playersFinished.Remove(player);
        levelEnding = false;
    }
}