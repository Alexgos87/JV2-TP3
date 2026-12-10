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
        respawnKey.action.Enable();
        resetKey.action.Enable();
    }

    private void OnDisable()
    {
        respawnKey.action.Disable();
        resetKey.action.Disable();
    }

    private void Update()
    {
        if (respawnKey.action.WasPressedThisFrame())
        {
            ResetPosition();
        }

        if (resetKey.action.WasPressedThisFrame())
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