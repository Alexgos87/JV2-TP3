using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private MeshRenderer meshRenderer;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        var car = other.GetComponent<CarRespawn>();
        if (car == null)
        {
            return;
        }

        car.SetCheckpoint(transform);
        meshRenderer.enabled = false;
    }
}