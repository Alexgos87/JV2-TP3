using TMPro;
using UnityEngine;

public class Stopwatch : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI stopwatchText;
    [SerializeField] private bool startOnAwake = false;

    private float elapsedTime;
    private bool isRunning;

    private void Start()
    {
        isRunning = startOnAwake;
        UpdateDisplay();
    }

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (stopwatchText == null)
        {
            return;
        }

        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        int hundredths = Mathf.FloorToInt(elapsedTime * 100f % 100f);

        stopwatchText.text = $"{minutes:00}:{seconds:00}.{hundredths:00}";
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void PauseTimer()
    {
        isRunning = false;
    }

    public void ResetTimer()
    {
        elapsedTime = 0f;
        UpdateDisplay();
    }

    public float GetTime()
    {
        return elapsedTime;
    }
}