using UnityEngine;

public class TheKidScript : MonoBehaviour
{
    
    [Header("Other Scripts")]
    public Enemy enemys;

    [Space(7)]
    [Header("AudioSource things")]
    public AudioSource aud;
    public AudioClip thekidline;
    public AudioClip thekiddeath;

    [Space(7)]
    [Header("Bools")]
    public bool dead = false;
    public bool played = false;

    

    

    private void Start()
    {
        aud = GetComponent<AudioSource>();
    }
    public void Update()
    {
        if (enemys.health <= 0 && played == false)
        {
            played = true;
            aud.PlayOneShot(thekiddeath, 0.12f);
            dead = true;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && dead == false)
        {
            aud.PlayOneShot(thekidline);
        }
        
    }
}
