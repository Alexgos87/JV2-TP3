//using UnityEngine;
//using UnityEngine.InputSystem;

//public class CarRespawn : MonoBehaviour
//{
//    [SerializeField] private InputActionReference respawnKey;

//    private Rigidbody rb;
//    private Transform lastCheckpoint;

//    private void Start()
//    {
//        rb = GetComponent<Rigidbody>();

//        lastCheckpoint = new GameObject("StartPoint").transform;
//        lastCheckpoint.position = transform.position;
//        lastCheckpoint.rotation = transform.rotation;
//    }

//    private void OnEnable()
//    {
//        respawnKey.action.Enable();
//    }

//    private void OnDisable()
//    {
//        respawnKey.action.Disable();
//    }

//    private void Update()
//    {
//        if (respawnKey.action.WasPressedThisFrame())
//        {
//            ResetPosition();
//        }
//    }

//    public void SetCheckpoint(Transform checkpoint)
//    {
//        lastCheckpoint = checkpoint;
//    }

//    public void ResetPosition()
//    {
//        rb.linearVelocity = Vector3.zero;
//        rb.angularVelocity = Vector3.zero;

//        transform.position = lastCheckpoint.position;
//        transform.rotation = lastCheckpoint.rotation;
//    }
//}
