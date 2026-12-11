using UnityEngine;
using UnityEngine.Serialization;

public class PlayerManager : MonoBehaviour
{
    [Header("Joueur 1")]
    [SerializeField] private GameObject PlayerOne;
    [SerializeField] private Camera camera1;

    [Header("Joueur 2")]
    [FormerlySerializedAs("PlayerTow")]
    [SerializeField] private GameObject PlayerTwo;
    [SerializeField] private Camera camera2;
    [SerializeField] private GameObject timerTwo;

    [Header("Paramètres")]
    [SerializeField] private bool TowPlayers = false;

    private void Awake()
    {
        TowPlayers = Finder.AppController.twoPlayers;
        SetTwoPlayers();
    }

    public void SetTwoPlayers()
    {
        PlayerOne.SetActive(true);
        PlayerTwo.SetActive(TowPlayers);
        timerTwo.SetActive(TowPlayers);
        UpdateLayout();
    }

    private void UpdateLayout()
    {
        if (TowPlayers)
        {
            camera1.rect = new Rect(0f, 0f, 0.5f, 1f);
            camera2.rect = new Rect(0.5f, 0f, 0.5f, 1f);
        }
        else
        {
            camera1.rect = new Rect(0f, 0f, 1f, 1f);
        }
    }
}