using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class SlopProjectile : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource aud;
    public AudioClip killsound;
    public AudioClip hitsound;

    public AudioClip chipmunkOUCH;
    public AudioClip chipmunkSTOP;
    public AudioClip chipmunkDEATH;
    
    public AudioMixerGroup hitsoundmixergroup;

    [Space(7)]
    [Header("Ints")]
    public int Damage = 5;
    public float speed = 55;


    private void Start()
    {
        StartCoroutine(Despawn()); //start despawn timer
        aud = GetComponent<AudioSource>();
        aud.outputAudioMixerGroup = hitsoundmixergroup; //define the audio mixer the aud is using
    }
    
    void Update()
    {
        if(gameObject.tag == "slopshoot")
        {
            transform.Translate(0, 0, speed * Time.deltaTime); //move projectile
            float rtat = transform.rotation.z;

            if (!gameObject.name.Contains("ChargedShotRevamp"))
            {transform.Rotate(0, 0, rtat + 18);} //make projectile spin
            else
            {transform.Rotate(0, 0, rtat + 1);}
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("triggered");
        
            if(other.gameObject.tag == "enemy" || other.gameObject.tag == "Chipmunk")
            {
                Enemy enemy = other.gameObject.GetComponent<Enemy>(); //get enemy
                enemy.DecreaseHealth(Damage); //deal damage
                if(enemy.health <= 0)
                {
                    if (other.CompareTag("Chipmunk"))
                    {
                        aud.PlayOneShot(chipmunkDEATH, 0.8f);
                    }
                    else
                    {
                        aud.PlayOneShot(killsound);
                    }
                }
                else
                {
                    if (other.CompareTag("Chipmunk"))
                    {
                        int randomint = Random.Range(1, 3);
                        if(randomint == 2)
                        {
                            aud.PlayOneShot(chipmunkOUCH);
                        }
                        if (randomint == 1)
                        {
                            aud.PlayOneShot(chipmunkSTOP);
                        }
                    }
                    else
                    {
                        aud.PlayOneShot(hitsound);
                    }
                }
            }
    }

    IEnumerator Despawn()
    {
        yield return new WaitForSeconds(8);
        Destroy(gameObject);
    }
}
