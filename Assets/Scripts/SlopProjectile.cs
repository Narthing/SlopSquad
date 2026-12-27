using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class SlopProjectile : MonoBehaviour
{
    [Header("Audio")]
    public AudioManager audmanager;

    [Space(7)]
    [Header("Ints")]
    public int Damage = 5;
    public float speed = 55;


    private void Start()
    {
        
        audmanager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        StartCoroutine(Despawn()); //start despawn timer
    }
    
    void FixedUpdate()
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
        
            if(other.gameObject.tag == "enemy" || other.gameObject.tag == "Chipmunk")
            {
                Enemy enemy = other.gameObject.GetComponent<Enemy>(); //get enemy script
                enemy.DecreaseHealth(Damage); //deal damage
                if(enemy.health <= 0)
                {
                    if (other.CompareTag("Chipmunk"))
                    {
                        audmanager.ChipmunkNoises(3); //play chipmunk killsound since its not 1 or 2
                    }
                    else
                    {
                        audmanager.PlayKillsound();
                    }
                }
                else
                {
                    if (other.CompareTag("Chipmunk"))
                    {
                        int randomint = Random.Range(0, 2);
                        audmanager.ChipmunkNoises(randomint);
                    }
                    else
                    {
                        audmanager.PlayHitsound();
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
