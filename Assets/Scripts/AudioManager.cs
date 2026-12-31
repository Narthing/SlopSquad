using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    [Header("resolution thingies just in case")]
    public int targetWidth = 1920;
    public int targetHeight = 1080;

    void Awake()
    {
        // false means it is in windowed mode
        // for fullscreen set the third parameter to true or use a FullScreenMode parameter
        //Screen.SetResolution(targetWidth, targetHeight, false);
        //Debug.Log("Resolution set to " + targetWidth + "x" + targetHeight);
        SSanicfixer.volume = 0.3f;
        Hitsoundfixer.volume = 0.3f;
    }

    

    [Space(6)]
    [Header("Audio thingies")]

    [Space(6)]
    [Header("Audio thingies")]
    public AudioSource aud;
    public AudioSource SSanicfixer;
    public AudioSource Hitsoundfixer; //these are labled fixer just so only one clip plays at a time.
    public AudioSource Killsoundfixer;

    [Space(3)]
    public AudioClip SSdash;
    public AudioClip Hitsound;
    public AudioClip Killsound;

    [Space(3)]
    public AudioClip chipmunkOUCH;
    public AudioClip chipmunkSTOP;
    public AudioClip chipmunkDEATH;

    void Start()
    {
        aud = GetComponent<AudioSource>();
        Scene scene = SceneManager.GetActiveScene();
        
    }

    public void PlayHitsound()
    {
        Hitsoundfixer.clip = Hitsound;
        Hitsoundfixer.Play();
    }
    public void PlayKillsound()
    {
        Killsoundfixer.clip = Killsound;
        Killsoundfixer.Play();
    }
    public void PlaySSdash()
    {
        SSanicfixer.clip = SSdash;
        SSanicfixer.Play();
    }
    public void ChipmunkNoises(int sound) //noises for chipmunk, 0 and 1 are hitsounds, anything else is killsound.
    {
        if(sound == 0)
        {
            aud.PlayOneShot(chipmunkOUCH);
        }
        else if(sound == 1)
        {
            aud.PlayOneShot(chipmunkSTOP);
        }
        else
        {
            aud.PlayOneShot(chipmunkDEATH);
        }
    }
}
