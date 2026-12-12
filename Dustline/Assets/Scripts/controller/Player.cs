using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Respawn Setting")]
    [SerializeField] private int checkpointCross;

    [SerializeField] private InputActionReference respawnKey;
    [SerializeField] private InputActionReference resetKey;

    private Rigidbody rb;
    private Transform lastCheckpoint;
    private Transform spawnPoint;
    private HashSet<Checkpoint> checkpointsPassed = new HashSet<Checkpoint>();
    private int playerIndex = 1;

    public void SetPlayerIndex(int index)
    {
        playerIndex = Mathf.Clamp(index, 1, 2);
    }

    private InputAction ResolveAction(InputActionReference reference, string playerOneName, string playerTwoName)
    {
        if (playerIndex == 1 && reference != null)
            return reference.action;

        string actionName = playerIndex == 1 ? playerOneName : playerTwoName;
        return InputSystem.actions.FindAction(actionName);
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        checkpointCross = 0;

        spawnPoint = new GameObject("SpawnPoint").transform;
        spawnPoint.position = transform.position;
        spawnPoint.rotation = transform.rotation;

        lastCheckpoint = new GameObject("LastCheckpoint").transform;
        lastCheckpoint.position = spawnPoint.position;
        lastCheckpoint.rotation = spawnPoint.rotation;
    }

    private void OnEnable()
    {
        InputAction respawn = ResolveAction(respawnKey, "Respawn_player1", "Respawn_player2");
        InputAction reset = ResolveAction(resetKey, "Replay", "Replay");
        respawn?.Enable();
        reset?.Enable();
    }

    private void OnDisable()
    {
        InputAction respawn = ResolveAction(respawnKey, "Respawn_player1", "Respawn_player2");
        InputAction reset = ResolveAction(resetKey, "Replay", "Replay");
        respawn?.Disable();
        reset?.Disable();
    }

    private void Update()
    {
        InputAction respawn = ResolveAction(respawnKey, "Respawn_player1", "Respawn_player2");
        InputAction reset = ResolveAction(resetKey, "Replay", "Replay");

        if (respawn != null && respawn.WasPressedThisFrame())
        {
            ResetPosition();
        }

        if (reset != null && reset.WasPressedThisFrame())
        {
            ResetRace();
        }
    }

    public bool PassCheckpoint(Checkpoint checkpoint)
    {
        if (!checkpointsPassed.Add(checkpoint)) return false;

        checkpointCross = checkpointsPassed.Count;
        SaveCheckpoint();
        return true;
    }

    private void SaveCheckpoint()
    {
        lastCheckpoint.position = transform.position;
        lastCheckpoint.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
    }

    public void ResetPosition()
    {
        MoveTo(lastCheckpoint);
    }

    private void ResetRace()
    {
        checkpointsPassed.Clear();
        checkpointCross = 0;
        lastCheckpoint.position = spawnPoint.position;
        lastCheckpoint.rotation = spawnPoint.rotation;
        MoveTo(spawnPoint);
    }

    private void MoveTo(Transform point)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.position = point.position;
        transform.rotation = point.rotation;
    }

    public int getCheckpointCross()
    {
        return checkpointCross;
    }
}