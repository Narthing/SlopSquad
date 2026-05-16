using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    
    
    void Start()
    {
        Scene scene = SceneManager.GetActiveScene();
        if(scene.name == "SampleScene 1")
        {
            StartCoroutine(nextscene());
        }
        if(gameObject.name == "SkiptextGO")
        {
            StartCoroutine(Dissapearafterabit());
        }
    }

    private void Update()
    {
        if(gameObject.name == "SkiptextGO")
        {
            if (Input.GetKeyDown(KeyCode.B))
            {
                SceneManager.LoadScene("SampleScene 2");
            }
        }
        
    }

    

    IEnumerator nextscene()
    {
        yield return new WaitForSeconds(66);
        SceneManager.LoadScene("SampleScene 2");
    }
    IEnumerator Dissapearafterabit()
    {
        yield return new WaitForSeconds(2.5f);
        transform.position = new Vector3(-4000, 0, 0);
    }
}
