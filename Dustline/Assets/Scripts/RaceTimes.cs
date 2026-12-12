using UnityEngine;

public class RaceTimes : MonoBehaviour
{
    private readonly float[,] times = new float[4, 2];

    public void SetTime(
        int mapIndex,
        Player.PlayerIndex player,
        Player.PlayerIndex playerIndex,
        float seconds)
    {
        times[mapIndex, (int)player] = seconds;
    }

    public float GetTime(
        int mapIndex,
        Player.PlayerIndex player)
    {
        return times[mapIndex, (int)player];
    }

    public float GetTime(int mapIndex)
    {
        return GetTime(mapIndex, Player.PlayerIndex.Player1);
    }
}