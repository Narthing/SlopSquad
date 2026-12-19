using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class EnemyMovement : MonoBehaviour
{
    [Space(7)]
    [Header("Floats / Rb")]
    public Rigidbody rb;
    public float movespeed = 16;
    public float climbspeed = 16;
    public float SSspeed = 4;

    [Space(7)]
    [Header("Bools")]
    public bool startedcoroutine = true;
    public bool ssdash = false;

    [Space(7)]
    [Header("Audio")]
    public AudioSource aud;
    public AudioClip SSDASH;
    public AudioMixerGroup Dashgroup;

    [Space(7)]
    [Header("Player")]
    public Transform Player;

    [Space(7)]
    [Header("Player")]
    public Scene currentscene;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        GameObject player = GameObject.Find("Player");
        Player = player.transform;
        if(gameObject.name.Contains("Super Sanic"))
        {
            aud = GetComponent<AudioSource>();
            aud.outputAudioMixerGroup = Dashgroup;
        }
        currentscene = SceneManager.GetActiveScene();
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
            if(distance <= 15 && ssdash == false)
            {
                Debug.Log("Dash Preformed");
                
                StartCoroutine(dash());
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
                healthscript.Hurt(1);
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
    IEnumerator dash()
    {
        ssdash = true;
        Vector3 explosionPos = transform.position - transform.forward * 5f;

        aud.PlayOneShot(SSDASH, 0.2f);
        rb.AddExplosionForce(120, explosionPos, 8, -0.7f, ForceMode.VelocityChange);
        yield return new WaitForSeconds(4.5f);
        ssdash = false;
    }
}
