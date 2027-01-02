using System.Collections;
using UnityEngine;

public class ConversationScript : MonoBehaviour
{
    [Header("Other Scripts")]
    public Enemy enemys;

    [Space(6)]
    [Header("Audiosource")]
    public AudioSource aud;
    public AudioManager audmanager;

    [Space(6)]
    [Header("Me")]
    public AudioClip hi;
    public AudioClip explain;
    [Space(3)]
    public bool talkedto1 = false;

    
    void Start()
    {
        aud = GetComponent<AudioSource>();
        enemys = GetComponent<Enemy>();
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
