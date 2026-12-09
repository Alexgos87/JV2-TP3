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

    [Header("Camera")]
    [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 3f, -6f);
    [SerializeField] private float cameraFollowSmoothTime = 0.15f;
    [SerializeField] private float cameraLookAhead = 4f;
    [SerializeField] private float cameraLookHeight = 1f;
    [SerializeField] private float cameraRotationSpeed = 8f;

    [Header("Paramètres")]
    [SerializeField] private bool TwoPlayers = false;
    [SerializeField] private Vector3 PlayerSpawnPoint;
    [SerializeField] private Vector3 PlayerRespawnPoint;

    private Vector3 camera1Velocity;
    private Vector3 camera2Velocity;

    private void Awake()
    {
        ConfigurePlayer(PlayerOne, WheelController.PlayerIndex.Player1, Player.PlayerIndex.Player1);
        ConfigurePlayer(PlayerTwo, WheelController.PlayerIndex.Player2, Player.PlayerIndex.Player2);
        camera1.transform.SetParent(null, true);
        camera2.transform.SetParent(null, true);
        SetTwoPlayers();
    }

    private static void ConfigurePlayer(
        GameObject playerObject,
        WheelController.PlayerIndex wheelPlayer,
        Player.PlayerIndex playerIndex)
    {
        if (playerObject == null) return;

        WheelController wheelController = playerObject.GetComponent<WheelController>();
        if (wheelController != null) wheelController.SetPlayer(wheelPlayer);

        Player player = playerObject.GetComponent<Player>();
        if (player != null) player.SetPlayer(playerIndex);
    }

    private void Start()
    {
        UpdateLayout();
    }

    private void LateUpdate()
    {
        FollowPlayer(camera1, PlayerOne.transform, ref camera1Velocity);
        if (TwoPlayers)
            FollowPlayer(camera2, PlayerTwo.transform, ref camera2Velocity);
    }

    private void FollowPlayer(Camera playerCamera, Transform player, ref Vector3 positionVelocity)
    {
        Vector3 targetPosition = player.TransformPoint(cameraOffset);
        playerCamera.transform.position = Vector3.SmoothDamp(
            playerCamera.transform.position,
            targetPosition,
            ref positionVelocity,
            cameraFollowSmoothTime);

        Vector3 lookTarget = player.position
            + player.forward * cameraLookAhead
            + Vector3.up * cameraLookHeight;
        Vector3 lookDirection = lookTarget - playerCamera.transform.position;
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            float rotationFactor = 1f - Mathf.Exp(-cameraRotationSpeed * Time.deltaTime);
            playerCamera.transform.rotation = Quaternion.Slerp(
                playerCamera.transform.rotation,
                targetRotation,
                rotationFactor);
        }
    }

    public void SetTwoPlayers()
    {
        PlayerOne.SetActive(true);
        PlayerTwo.SetActive(TwoPlayers);
        camera1.gameObject.SetActive(true);
        camera2.gameObject.SetActive(TwoPlayers);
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