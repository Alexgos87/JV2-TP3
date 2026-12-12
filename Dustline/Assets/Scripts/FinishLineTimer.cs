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

    private const int FirstCrossing = 1;
    private const int SecondCrossing = 2;

    private readonly Dictionary<Player, int> crossings = new Dictionary<Player, int>();
    private readonly HashSet<Player> playersInsideLine = new HashSet<Player>();

    private void OnTriggerEnter(Collider other)
    {
        // Arrivee prefabs use FinishLineManager as the authoritative handler.
        if (GetComponent<FinishLineManager>() != null)
        {
            return;
        }

        Player player = other.GetComponentInParent<Player>();
        if (player == null || !playersInsideLine.Add(player)) return;

        Stopwatch stopwatch = player.GetComponentInChildren<Stopwatch>();
        int count = RegisterCrossing(player);

        if (ShouldStart(count)) StartTimer(stopwatch);
        else if (ShouldStop(count)) StopTimer(player, stopwatch);
    }

    private void OnTriggerExit(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();
        if (player != null) playersInsideLine.Remove(player);
    }

    private int RegisterCrossing(Player player)
    {
        crossings.TryGetValue(player, out int count);
        count++;
        crossings[player] = count;
        return count;
    }

    private bool ShouldStart(int count)
    {
        return count == FirstCrossing && mode != LineMode.FinishOnly;
    }

    private bool ShouldStop(int count)
    {
        switch (mode)
        {
            case LineMode.StartAndFinish: return count == SecondCrossing;
            case LineMode.FinishOnly: return count == FirstCrossing;
            default: return false;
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

        if (Finder.RaceTimes == null) return;

        int index = (int)player.GetPlayerIndex();
        Finder.RaceTimes.SetTime(mapIndex, (Player.PlayerIndex)index, (Player.PlayerIndex)index, stopwatch.GetTime());
    }
}