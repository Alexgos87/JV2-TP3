using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerManager : MonoBehaviour
{
    [Header("Joueur 1")]
    public GameObject PlayerOne;
    public Camera camera1;

    [Header("Joueur 2")]
    [FormerlySerializedAs("PlayerTow")]
    public GameObject PlayerTwo;
    public Camera camera2;

    [Header("Paramètres")]
    public bool TwoPlayers = false;
    public Vector3 PlayerSpawnPoint;
    public Vector3 PlayerRespawnPoint;

    private void Awake()
    {
        // J2 est maintenant le joueur toujours actif, J1 devient optionnel
        PlayerTwo.SetActive(true);
        PlayerOne.SetActive(TwoPlayers);
    }

    private void Start()
    {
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