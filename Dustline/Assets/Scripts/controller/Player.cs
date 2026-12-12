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
        EnableActions();
    }

    private void OnDisable()
    {
        DisableActions();
    }

    private void Update()
    {
        if (GetRespawnAction() != null &&
            GetRespawnAction().WasPressedThisFrame())
        {
            ResetPosition();
        }

        if (GetResetAction() != null &&
            GetResetAction().WasPressedThisFrame())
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

    private InputAction GetRespawnAction()
    {
        return FindAction(
            player == PlayerIndex.Player1 ? "Respawn_player1" : "Respawn_player2",
            respawnKey);
    }

    private InputAction GetResetAction()
    {
        return FindAction("Replay", resetKey);
    }

    private static InputAction FindAction(string actionName, InputActionReference fallback)
    {
        if (fallback != null)
        {
            InputActionMap map = fallback.action.actionMap;
            if (map != null)
            {
                InputAction action = map.FindAction(actionName);
                if (action != null) return action;
            }
        }

        return null;
    }

    private void EnableActions()
    {
        if (GetRespawnAction() != null) GetRespawnAction().Enable();
        if (GetResetAction() != null) GetResetAction().Enable();
    }

    private void DisableActions()
    {
        if (GetRespawnAction() != null) GetRespawnAction().Disable();
        if (GetResetAction() != null) GetResetAction().Disable();
    }


    public int getCheckpointCross()
    {
        return checkpointCross;
    }

    public PlayerIndex GetPlayerIndex()
    {
        return player;
    }
}