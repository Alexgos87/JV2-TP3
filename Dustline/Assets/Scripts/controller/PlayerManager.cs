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
        if (PlayerOne != null)
            camera1 = PlayerOne.GetComponentInChildren<Camera>(true) ?? camera1;

        if (PlayerTwo != null)
            camera2 = PlayerTwo.GetComponentInChildren<Camera>(true) ?? camera2;

        TowPlayers = Finder.AppController.twoPlayers;
        SetTwoPlayers();
    }

    public void SetTwoPlayers()
    {
        if (PlayerOne != null)
        {
            PlayerOne.SetActive(true);
            WheelController playerOneWheel = PlayerOne.GetComponentInChildren<WheelController>(true);
            if (playerOneWheel != null) playerOneWheel.SetPlayerIndex(1);

            Player playerOne = PlayerOne.GetComponentInChildren<Player>(true);
            if (playerOne != null) playerOne.SetPlayerIndex(1);
        }

        if (PlayerTwo != null)
        {
            PlayerTwo.SetActive(TowPlayers);
            WheelController playerTwoWheel = PlayerTwo.GetComponentInChildren<WheelController>(true);
            if (playerTwoWheel != null) playerTwoWheel.SetPlayerIndex(2);

            Player playerTwo = PlayerTwo.GetComponentInChildren<Player>(true);
            if (playerTwo != null) playerTwo.SetPlayerIndex(2);
        }

        UpdateLayout();
    }

    private void UpdateLayout()
    {
        bool j1 = PlayerOne != null && PlayerOne.activeSelf;
        bool j2 = PlayerTwo != null && PlayerTwo.activeSelf;

        if (j1 && j2)
        {
            ConfigureCamera(camera1, true, new Rect(0.5f, 0f, 0.5f, 1f), 0, true);
            ConfigureCamera(camera2, true, new Rect(0f, 0f, 0.5f, 1f), 1, false);
        }
        else if (j2)
        {
            ConfigureCamera(camera1, false, default, 0, false);
            ConfigureCamera(camera2, true, new Rect(0f, 0f, 1f, 1f), 0, true);
        }
        else if (j1)
        {
            ConfigureCamera(camera2, false, default, 0, false);
            ConfigureCamera(camera1, true, new Rect(0f, 0f, 1f, 1f), 0, true);
        }
        else
        {
            ConfigureCamera(camera1, false, default, 0, false);
            ConfigureCamera(camera2, false, default, 0, false);
        }
    }

    private static void ConfigureCamera(Camera camera, bool enabled, Rect viewport, int depth, bool audioListenerEnabled)
    {
        if (camera == null) return;

        camera.enabled = enabled;
        camera.rect = viewport;
        camera.depth = depth;
        camera.targetDisplay = 0;

        AudioListener audioListener = camera.GetComponent<AudioListener>();
        if (audioListener != null)
            audioListener.enabled = enabled && audioListenerEnabled;
    }
}