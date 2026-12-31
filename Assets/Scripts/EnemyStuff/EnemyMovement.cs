using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using NUnit.Framework;

public class EnemyMovement : MonoBehaviour
{
    [Space(7)]
    [Header("Floats / Rb")]
    public Rigidbody rb;
    public float movespeed = 16;
    public float climbspeed = 16;
    public float SSspeed = 4;
    public float Damage = 1;

    [Space(7)]
    [Header("Bools")]
    public bool startedcoroutine = true;
    public bool ssdash = false;

    [Space(7)]
    [Header("Player")]
    public Transform Player;

    [Space(7)]
    [Header("Scene")]
    public Scene currentscene;

    [Space(5)]
    [Header("Audio")]
    public AudioManager audmanager;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        GameObject player = GameObject.Find("Player");
        Player = player.transform;
        currentscene = SceneManager.GetActiveScene();

        audmanager = GameObject.Find("AudioManager").GetComponent<AudioManager>(); 
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(gameObject.layer == 7 && startedcoroutine == false) //Super Sanic
        {
            rb.AddForce(transform.up * SSspeed, ForceMode.Force);
        }
        if(gameObject.layer == 7) //misc super sanic stuff
        {
            float distance = Vector3.Distance(gameObject.transform.position, Player.transform.position);
            if(distance <= 15 && ssdash == false && gameObject.name.Contains("Super"))
            {
                StartCoroutine(dash(120));
            }
            else if (distance <= 30 && ssdash == false)
            {
                StartCoroutine(dash(30));
            }
        }
        rb.AddForce(transform.forward * movespeed, ForceMode.Force);
        StartCoroutine(SuperSanicBehavior());

        if(transform.position.y == -70){transform.position = new Vector3(6.4f, 49, 42);} //respawn enemy back onto map if they go too far down
    }


    public void OnCollisionEnter(Collision other) // hurt the player
    {
        if(other.gameObject.name == "Player")
        {
            Movement healthscript = other.gameObject.GetComponent<Movement>();
            if(healthscript.iframes == false && currentscene.name == "SampleScene 3")
            {
                healthscript.Hurt(Damage);
            }
            
        }
    }
    IEnumerator SuperSanicBehavior()
    {
        
        yield return new WaitForSeconds(8);
        startedcoroutine = false;
        yield return new WaitForSeconds(2);
        startedcoroutine = true;
    }
    /*IEnumerator SSbehaviortwo(float time)
    {
        float timer = 0.0f;
        while (timer < time)
        {
            timer += Time.deltaTime;
        }
    }*/
    IEnumerator dash(float power)
    {
        ssdash = true;
        Vector3 explosionPos = transform.position - transform.forward * 5f;

        audmanager.PlaySSdash();
        rb.AddExplosionForce(power, explosionPos, 8, -0.7f, ForceMode.VelocityChange);
        yield return new WaitForSeconds(4.5f);
        ssdash = false;
    }
}
