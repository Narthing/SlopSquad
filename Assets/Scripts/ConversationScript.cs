using System.Collections;
using UnityEngine;

public class ConversationScript : MonoBehaviour
{
    [Header("Other Scripts")]
    public Enemy enemys;

    [Space(6)]
    [Header("Audiosource")]
    public AudioSource aud;

    [Space(6)]
    [Header("Me")]
    public AudioClip hi;
    public AudioClip explain;
    public AudioClip death;
    [Space(3)]
    public bool talkedto1 = false;
    public bool deathplayed1 = false;

    
    void Start()
    {
        aud = GetComponent<AudioSource>();
        enemys = GetComponent<Enemy>();
    }

    private void Update()
    {
        if(enemys.health <= 0 && deathplayed1 == false)
        {
            deathplayed1 = true;
            aud.PlayOneShot(death, 0.7f);
            transform.position = new Vector3(0, -10, 0);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (gameObject.name == "rubilee" && talkedto1 == false && other.gameObject.tag == "Player")
        {
            StartCoroutine(Convo1());
        }
    }

    IEnumerator Convo1()
    {
        talkedto1 = true;
        aud.PlayOneShot(hi, 2);
        yield return new WaitForSeconds(2.3f);
        aud.PlayOneShot(explain, 2);
    }
}
