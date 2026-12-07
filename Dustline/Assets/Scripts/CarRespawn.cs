using UnityEngine;
using UnityEngine.InputSystem;

public class CarRespawn : MonoBehaviour
{
    [SerializeField] private InputActionReference respawnKey;

    private Rigidbody rb;
    private Transform respawnPoint;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        respawnPoint = new GameObject("RespawnPoint").transform;
        SaveRespawnPoint();
    }

    private void OnEnable()
    {
        respawnKey.action.Enable();
    }

    private void OnDisable()
    {
        respawnKey.action.Disable();
    }

    private void Update()
    {
        if (respawnKey.action.WasPressedThisFrame())
        {
            ResetPosition();
        }
    }

    public void SaveRespawnPoint()
    {
        respawnPoint.position = transform.position;
        //claude pour pas avoir la voiture penché au respawn
        respawnPoint.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
    }

    public void ResetPosition()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;
    }
}