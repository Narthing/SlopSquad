using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    [Header("resolution thingies just in case")]
    public int targetWidth = 1920;
    public int targetHeight = 1080;
    public bool setFullScreen = true;

    void Awake()
    {
        // false means it is in windowed mode
        // for fullscreen set the third parameter to true or use a FullScreenMode parameter
        Screen.SetResolution(targetWidth, targetHeight, setFullScreen);
        Debug.Log("Resolution set to " + targetWidth + "x" + targetHeight);
    }

    

    [Space(6)]
    [Header("Audio thingies")]
    public Enemy thekidshealth;
    public bool played = false;

    [Space(6)]
    [Header("Audio thingies")]
    public AudioSource aud;
    public AudioClip HomeSweetGrave;

    void Start()
    {
        aud = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        Scene scene = SceneManager.GetActiveScene();
        if(scene.name != "SampleScene 3")
        {
            if (thekidshealth.health <= 0 && played == false)
            {
                played = true;
                StartCoroutine(Playhomesweetgrave());
            }
            else
            {

            }
        }
    }

    
    IEnumerator Playhomesweetgrave()
    {
        yield return new WaitForSeconds(8);
        aud.PlayOneShot(HomeSweetGrave, 0.13f);
    }
}
