using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class BeamScript : MonoBehaviour
{
    public AudioManager audmanager;

    public float Damage = 1;

    void Start()
    {
        audmanager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.tag == "enemy")
        {
            other.attachedRigidbody.linearVelocity = Vector3.zero; //stop their momentum
            other.attachedRigidbody.angularVelocity = Vector3.zero;

            Enemy enemy = other.gameObject.GetComponent<Enemy>();
            EnemyMovement enemymov = other.gameObject.GetComponent<EnemyMovement>(); //get enemy stuff

            
            enemy.DecreaseHealth(Damage); //slow and hurt enemy

            if(enemy.health <= 0)
            {
                audmanager.PlayKillsound();
            }
            else
            {
                audmanager.PlayHitsound();
            }
                
            
        }
    }
}
