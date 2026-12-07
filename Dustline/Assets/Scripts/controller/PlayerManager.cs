using UnityEngine;
using UnityEngine.InputSystem;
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

    [Header("Paramètres")]
    [SerializeField] private bool TowPlayers = false;
    [SerializeField] private Vector3 PlayerSpawnPoint;
    [SerializeField] private Vector3 PlayerRespawnPoint;

    private void Awake()
    {
        TowPlayers = Finder.AppController.twoPlayers;
        SetTwoPlayers();
    }

    private void Start()
    {
        UpdateLayout();
    }

    public void SetTwoPlayers()
    {
        PlayerOne.SetActive(TowPlayers);
        UpdateLayout();
    }

    private void UpdateLayout()
    {
        bool j1 = PlayerOne.activeSelf;
        bool j2 = PlayerTwo.activeSelf;

        if (j1 && j2)
        {
            camera2.rect = new Rect(0f, 0f, 0.5f, 1f);   // J2 à gauche
            camera1.rect = new Rect(0.5f, 0f, 0.5f, 1f); // J1 à droite
        }
        else if (j2)
        {
            camera2.rect = new Rect(0f, 0f, 1f, 1f);
        }
        else if (j1)
        {
            camera1.rect = new Rect(0f, 0f, 1f, 1f);
        }
    }
}