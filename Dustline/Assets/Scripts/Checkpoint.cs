using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private readonly HashSet<Player> playersWhoPassed = new HashSet<Player>();

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    [System.Obsolete]
    private void OnTriggerEnter(Collider other)
    {
        Player car = other.GetComponentInParent<Player>();
        if (car == null || !car.PassCheckpoint(this))
        {
            return;
        }

        playersWhoPassed.Add(car);
        UpdateVisibility();
    }

    [System.Obsolete]
    private void UpdateVisibility()
    {
        Player[] activePlayers = FindObjectsOfType<Player>();

        if (activePlayers.Length == 0 || meshRenderer == null)
        {
            return;
        }

        foreach (Player player in activePlayers)
        {
            if (!playersWhoPassed.Contains(player))
            {
                meshRenderer.enabled = true;
                return;
            }
        }

        meshRenderer.enabled = false;
    }

    public void ResetForPlayer(Player player)
    {
        if (playersWhoPassed.Remove(player))
        {
            UpdateVisibility();
        }
    }
}