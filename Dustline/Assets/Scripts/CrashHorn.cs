using UnityEngine;

public class CrashHorn : MonoBehaviour
{
    [Header("General")]
    [SerializeField] private float volume = 0.2f;
    [SerializeField] private float minImpactSpeed = 8f;
    [Header("Clips")]
    [SerializeField] private AudioClip hornClip;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = hornClip;
        audioSource.volume = volume;
        audioSource.loop = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude < minImpactSpeed) return;
        if (Vector3.Dot(collision.GetContact(0).normal, Vector3.up) > 0.5f) return;
        if (audioSource.isPlaying) return;

        audioSource.Play();
    }
}