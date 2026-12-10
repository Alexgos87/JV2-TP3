using UnityEngine;

public class EngineSound : MonoBehaviour
{
    [Header("General")] 
    [SerializeField] private float volume = 0.2f;
    [SerializeField] private float minPitch = 1f;
    [SerializeField] private float maxPitch = 1.5f;
    [SerializeField] private float maxPitchVelocity = 10;
    [Header("Clips")] 
    [SerializeField] private AudioClip engineClip;

    private Rigidbody rigidbody;
    private AudioSource audioSource;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = engineClip;
        audioSource.volume = volume;
        audioSource.loop = true;
    }

    private void OnEnable()
    {
        audioSource.Play();
    }

    private void FixedUpdate()
    {
        var speed = rigidbody.linearVelocity.magnitude;
        var pitch = speed / maxPitchVelocity;
        audioSource.pitch = Mathf.Lerp(minPitch, maxPitch, pitch);
    }

    private void OnDisable()
    {
        audioSource.Stop();
    }
}