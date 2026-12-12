using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public enum PlayerIndex
    {
        Player1,
        Player2
    }

    [Header("Respawn Setting")]
    [SerializeField] private PlayerIndex player = PlayerIndex.Player1;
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
        EnableActions();
    }

    private void OnDisable()
    {
        DisableActions();
    }

    private void Update()
    {
        if (respawnKey != null &&
            respawnKey.action.WasPressedThisFrame())
        {
            ResetPosition();
        }

        if (resetKey != null && resetKey.action.WasPressedThisFrame())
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
        foreach (Checkpoint checkpoint in checkpointsPassed)
        {
            checkpoint.ResetForPlayer(this);
        }

        checkpointsPassed.Clear();
        checkpointCross = 0;
        lastCheckpoint.position = spawnPoint.position;
        lastCheckpoint.rotation = spawnPoint.rotation;
        MoveTo(spawnPoint);

        Stopwatch stopwatch = GetComponentInChildren<Stopwatch>();
        if (stopwatch != null)
        {
            stopwatch.ResetTimer();
            stopwatch.PauseTimer();
        }

        foreach (FinishLineManager finishLine in FindObjectsOfType<FinishLineManager>())
        {
            finishLine.ResetForPlayer(this);
        }
    }

    private void MoveTo(Transform point)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.position = point.position;
        transform.rotation = point.rotation;
    }

    public void IncrementCheckpoint()
    {
        checkpointCross++;
    }

    public void SetPlayer(PlayerIndex playerIndex)
    {
        player = playerIndex;

        if (isActiveAndEnabled)
        {
            EnableActions();
        }
    }

    private void EnableActions()
    {
        if (respawnKey != null) respawnKey.action.Enable();
        if (resetKey != null) resetKey.action.Enable();
    }

    private void DisableActions()
    {
        if (respawnKey != null) respawnKey.action.Disable();
        if (resetKey != null) resetKey.action.Disable();
    }


    public int GetCheckpointCross()
    {
        return checkpointCross;
    }

    public PlayerIndex GetPlayerIndex()
    {
        return player;
    }
}