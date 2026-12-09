using UnityEngine;

public class RaceTimes : MonoBehaviour
{
 
    private readonly float[] times = new float[4];

    public void SetTime(int mapIndex, float seconds)
    {
        times[mapIndex] = seconds;
    }

    public float GetTime(int mapIndex)
    {
        return times[mapIndex];
    }
}