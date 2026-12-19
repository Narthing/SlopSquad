using UnityEngine;

public class Respawn : MonoBehaviour
{
    public AudioSource aud;

    public AudioClip r1;
    public AudioClip r2;
    public AudioClip r3;
    public AudioClip r4;
    public AudioClip r5;
    public AudioClip r6;
    public AudioClip r7;
    public AudioClip r8;
    public AudioClip r9;

    private void Start()
    {
        aud = GetComponent<AudioSource>();
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("respawn trigger entered");

        if (other.CompareTag("Player"))
        {
            Debug.Log("respawn tag passed");

            CharacterController cc = other.GetComponent<CharacterController>();

            if (cc != null)
            {
                int randomint = Random.Range(1, 10);
                if(randomint == 1) { aud.PlayOneShot(r1, 3.4f); }
                else if(randomint == 2) { aud.PlayOneShot(r2, 3.4f); }
                else if(randomint == 3) { aud.PlayOneShot(r3, 3.4f); }
                else if(randomint == 4) { aud.PlayOneShot(r4, 3.4f); }
                else if(randomint == 5) { aud.PlayOneShot(r5, 3.4f); }
                else if(randomint == 6) { aud.PlayOneShot(r6, 3.4f); }
                else if(randomint == 7) { aud.PlayOneShot(r7, 3.4f); }
                else if(randomint == 8) { aud.PlayOneShot(r8, 3.4f); }
                else if(randomint == 9) { aud.PlayOneShot(r9, 3.4f); }
                cc.enabled = false; // temporarily disable to stop momentum
                other.transform.position = new Vector3(-1.81f, 4, -10.894f);
                cc.enabled = true;  // re-enable
            }
        }
        if (other.CompareTag("enemy"))
        {
            other.transform.position = new Vector3(6.4f, 49, 42);
        }
    }
}
