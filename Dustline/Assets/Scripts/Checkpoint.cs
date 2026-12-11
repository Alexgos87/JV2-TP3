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
        var car = other.GetComponent<Player>();
        if (car == null)
        {
            return;
        }

        if (car.PassCheckpoint(this))
        {
            meshRenderer.enabled = false;
        }
    }
}