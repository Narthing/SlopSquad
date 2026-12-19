using System.Collections;
using UnityEngine;

public class DoorScript : MonoBehaviour
{
    public AudioSource aud;

    public AudioClip line1;
    public AudioClip line2;
    public AudioClip line3;

    public bool Playedline = false;

    private void Start()
    {
        aud = gameObject.GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collision");
        if(other.gameObject.tag == "Player" && Playedline == false)
        {
            Debug.Log("player collision");
            Playedline = true;
            StartCoroutine(playdoorsound());
        }
    }

    IEnumerator playdoorsound()
    {
        
        int Randomnumber = Random.Range(1, 4);
        if(Randomnumber == 1)
        {
            aud.PlayOneShot(line1);
            yield return new WaitForSeconds(2);
        }
        else if (Randomnumber == 2)
        {
            aud.PlayOneShot(line2);
            yield return new WaitForSeconds(2);
        }
        else if (Randomnumber == 3)
        {
            aud.PlayOneShot(line3);
            yield return new WaitForSeconds(15);
        }

        yield return new WaitForSeconds(1);
        Playedline = false;
    }

}
