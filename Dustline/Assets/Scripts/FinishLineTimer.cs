using System.Collections.Generic;
using UnityEngine;

public class FinishLineTimer : MonoBehaviour
{
    public enum LineMode
    {
        StartAndFinish,
        StartOnly,
        FinishOnly
    }

    [SerializeField] private int mapIndex;
    [SerializeField] private LineMode mode = LineMode.StartAndFinish;

    private readonly Dictionary<Player, int> crossings =
        new Dictionary<Player, int>();

    private readonly HashSet<Player> playersInsideLine =
        new HashSet<Player>();

    private void OnTriggerEnter(Collider other)
    {
        // Arrivee prefabs use FinishLineManager as the authoritative handler.
        if (GetComponent<FinishLineManager>() != null)
        {
            return;
        }

        Player player = other.GetComponentInParent<Player>();
        if (player == null || playersInsideLine.Contains(player))
        {
            return;
        }

        playersInsideLine.Add(player);

        Stopwatch stopwatch = player.GetComponentInChildren<Stopwatch>();
        if (stopwatch == null)
        {
            Debug.LogWarning(
                $"Aucun Stopwatch trouvé sur {player.name}.",
                player);

            return;
        }

        int crossingCount = crossings.ContainsKey(player)
            ? crossings[player] + 1
            : 1;

        crossings[player] = crossingCount;

        switch (mode)
        {
            case LineMode.StartAndFinish:
                if (crossingCount == 1)
                {
                    StartTimer(stopwatch);
                }
                else if (crossingCount == 2)
                {
                    StopTimer(player, stopwatch);
                }

                break;

            case LineMode.StartOnly:
                if (crossingCount == 1)
                {
                    StartTimer(stopwatch);
                }

                break;

            case LineMode.FinishOnly:
                if (crossingCount == 1)
                {
                    StopTimer(player, stopwatch);
                }

                break;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();
        if (player != null)
        {
            playersInsideLine.Remove(player);
        }
    }

    private static void StartTimer(Stopwatch stopwatch)
    {
        stopwatch.ResetTimer();
        stopwatch.StartTimer();
    }

    private void StopTimer(Player player, Stopwatch stopwatch)
    {
        stopwatch.PauseTimer();

        float time = stopwatch.GetTime();

        if (Finder.RaceTimes != null)
        {
            Finder.RaceTimes.SetTime(
                mapIndex,
                player.GetPlayerIndex(),
                time);
        }

        Debug.Log(
            $"{player.GetPlayerIndex()} a terminé en {time:0.00} secondes.");
    }
}