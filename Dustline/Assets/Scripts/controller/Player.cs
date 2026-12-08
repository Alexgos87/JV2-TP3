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
    private Transform SpawnSpoint;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        checkpointCross = 0;
        lastCheckpoint = new GameObject("StartPoint").transform;
        lastCheckpoint.position = transform.position;
        lastCheckpoint.rotation = transform.rotation;
        SpawnSpoint.position = rb.position;
        SpawnSpoint.rotation = rb.rotation;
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
            resetRace();
            checkpointCross = 0;
        }
    }

    public void SetCheckpoint(Transform checkpoint)
    {
        lastCheckpoint = checkpoint;
    }

    public void ResetPosition()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.position = lastCheckpoint.position;
        transform.rotation = lastCheckpoint.rotation;
    }

    private void resetRace()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.position = SpawnSpoint.position;
        transform.rotation = SpawnSpoint.rotation;
    }

    public void IncrementCheckpoint()
    {
        checkpointCross++;
    }

    public int getCheckpointCross()
    {
        return checkpointCross;
    }
}
