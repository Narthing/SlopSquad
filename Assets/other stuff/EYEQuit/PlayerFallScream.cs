using UnityEngine;

public class PlayerFallScream : MonoBehaviour
{
    public float fallSpeedThreshold = -10f;
    public float fallTimeThreshold = 0.7f;
    public AudioClip[] screamSounds;

    private Rigidbody rb;
    private AudioSource audioSource;
    private float fallTimer = 0f;
    private bool hasScreamed = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (rb.linearVelocity.y < fallSpeedThreshold)
        {
            fallTimer += Time.deltaTime;

            if (!hasScreamed && fallTimer >= fallTimeThreshold)
            {
                PlayRandomScream();
                hasScreamed = true;
            }
        }
        else
        {
            fallTimer = 0f;
            hasScreamed = false;
        }
    }

    void PlayRandomScream()
    {
        if (screamSounds.Length == 0) return;

        int index = Random.Range(0, screamSounds.Length);
        audioSource.PlayOneShot(screamSounds[index]);
    }
}
