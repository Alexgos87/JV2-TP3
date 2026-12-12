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

    [Header("Camera")]
    [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 3f, -6f);
    [SerializeField] private float cameraFollowSmoothTime = 0.35f;
    [SerializeField] private float cameraLookAhead = 4f;
    [SerializeField] private float cameraLookHeight = 1f;
    [SerializeField] private float cameraRotationSpeed = 5f;

    [Header("Paramètres")]
    [SerializeField] private bool TwoPlayers = false;
    [SerializeField] private Vector3 PlayerSpawnPoint;
    [SerializeField] private Vector3 PlayerRespawnPoint;

    private Vector3 camera1Velocity;
    private Vector3 camera2Velocity;

    private void Awake()
    {
        TwoPlayers = Finder.AppController.twoPlayers;

        Camera child1 = PlayerOne.GetComponentInChildren<Camera>(true);
        if (child1 != null) camera1 = child1;

        Camera child2 = PlayerTwo.GetComponentInChildren<Camera>(true);
        if (child2 != null) camera2 = child2;

        ConfigurePlayer(PlayerOne, WheelController.PlayerIndex.Player1, Player.PlayerIndex.Player1);
        ConfigurePlayer(PlayerTwo, WheelController.PlayerIndex.Player2, Player.PlayerIndex.Player2);

        camera1.transform.SetParent(null, true);
        camera2.transform.SetParent(null, true);

        SetTwoPlayers();
    }

    private void LateUpdate()
    {
        FollowPlayer(camera1, PlayerOne.transform, ref camera1Velocity);

        if (TwoPlayers)
            FollowPlayer(camera2, PlayerTwo.transform, ref camera2Velocity);
    }

    public void SetTwoPlayers()
    {
        PlayerOne.SetActive(true);
        PlayerTwo.SetActive(TwoPlayers);
        timerTwo.SetActive(TwoPlayers);

        UpdateLayout();
    }

    private void UpdateLayout()
    {
        if (TwoPlayers)
        {
            ConfigureCamera(camera1, new Rect(0.5f, 0f, 0.5f, 1f), 0, true);
            ConfigureCamera(camera2, new Rect(0f, 0f, 0.5f, 1f), 1, false);
        }
        else
        {
            ConfigureCamera(camera1, new Rect(0f, 0f, 1f, 1f), 0, true);
            ConfigureCamera(camera2, default, 0, false, false);
        }
    }

    private static void ConfigurePlayer(
        GameObject playerObject,
        WheelController.PlayerIndex wheelPlayer,
        Player.PlayerIndex playerIndex)
    {
        if (playerObject == null) return;

        if (playerObject.TryGetComponent(out WheelController wheel))
            wheel.SetPlayer(wheelPlayer);

        if (playerObject.TryGetComponent(out Player player))
            player.SetPlayer(playerIndex);
    }

    private static void ConfigureCamera(Camera cam, Rect viewport, int depth, bool audioListener, bool enabled = true)
    {
        cam.gameObject.SetActive(enabled);
        cam.enabled = enabled;
        cam.rect = viewport;
        cam.depth = depth;
        cam.targetDisplay = 0;

        if (cam.TryGetComponent(out AudioListener listener))
            listener.enabled = enabled && audioListener;
    }

    private void FollowPlayer(Camera cam, Transform target, ref Vector3 velocity)
    {
        Transform camTransform = cam.transform;

        Vector3 targetPosition = target.TransformPoint(cameraOffset);
        camTransform.position = Vector3.SmoothDamp(
            camTransform.position, targetPosition, ref velocity, cameraFollowSmoothTime);

        Vector3 lookTarget = target.position
            + target.forward * cameraLookAhead
            + Vector3.up * cameraLookHeight;
        Vector3 lookDirection = lookTarget - camTransform.position;

        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            float t = 1f - Mathf.Exp(-cameraRotationSpeed * Time.deltaTime);
            camTransform.rotation = Quaternion.Slerp(camTransform.rotation, targetRotation, t);
        }
    }
}