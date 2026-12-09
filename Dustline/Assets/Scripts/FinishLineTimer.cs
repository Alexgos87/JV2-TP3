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

    // dictionary pour chaque voiture combien de fois elle traverse
    private readonly Dictionary<Stopwatch, int> crossings = new Dictionary<Stopwatch, int>();

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.gameObject.GetComponent<Player>();
        if (player == null) return;

        Stopwatch stopwatch = player.GetComponentInChildren<Stopwatch>();
        if (stopwatch == null) return;

        int count = crossings.ContainsKey(stopwatch) ? crossings[stopwatch] : 0;
        count++;
        crossings[stopwatch] = count;

        switch (mode)
        {
            case LineMode.StartAndFinish:
                if (count == 1) StartTimer(stopwatch);
                else if (count == 2) StopTimer(stopwatch);
                break;
            case LineMode.StartOnly:
                if (count == 1) StartTimer(stopwatch);
                break;
            case LineMode.FinishOnly:
                if (count == 1) StopTimer(stopwatch);
                break;
        }
    }

    private void StartTimer(Stopwatch stopwatch)
    {
        stopwatch.ResetTimer();
        stopwatch.StartTimer();
    }

    private void StopTimer(Stopwatch stopwatch)
    {
        stopwatch.PauseTimer();
        Finder.RaceTimes.SetTime(mapIndex, stopwatch.GetTime());
        Debug.Log("Time saved: " + stopwatch.GetTime());
    }
}