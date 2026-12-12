using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClassementController : MonoBehaviour
{
    [SerializeField] private TMP_Text[] player1Texts;
    [SerializeField] private TMP_Text[] player2Texts;
    [SerializeField] private InputActionReference continueKey;



    private void Start()
    {

        for (int i = 0; i < player1Texts.Length; i++)
        {
            float seconds = Finder.RaceTimes.GetTime(i);
            player1Texts[i].text = "Carte " + (i + 1) + " : " + FormatTime(seconds);
        }

        for (int i = 0; i < player2Texts.Length; i++)
        {
            if (Finder.AppController.twoPlayers)
            {
                float seconds = Finder.RaceTimes.GetTime(
                    i,
                    Player.PlayerIndex.Player2);
                player2Texts[i].text = "Carte " + (i + 1) + " : " + FormatTime(seconds);
            }
            else
            {
                player2Texts[i].text = "";
            }
        }
    }

    private void OnEnable()
    {
        continueKey.action.Enable();
    }

    private void OnDisable()
    {
        continueKey.action.Disable();
    }

    private void Update()
    {
        if (continueKey.action.WasPressedThisFrame())
        {
            Finder.AppController.Load("Credits");
        }
    }

    // demander a l'ai pour avoir 2 chiffre alors ca fait 05 
    private string FormatTime(float seconds)
    {
        if (seconds <= 0f) return "--:--.--";

        int minutes = (int)(seconds / 60f);
        float rest = seconds - minutes * 60f;
        return minutes.ToString("00") + ":" + rest.ToString("00.00");
    }
}