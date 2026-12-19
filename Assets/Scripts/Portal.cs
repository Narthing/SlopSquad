using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    
    private void OnTriggerEnter(Collider other)
    {
        Scene scene = SceneManager.GetActiveScene();
        if(scene.name == "SampleScene 2" && other.gameObject.name == "Player")
        {
            SceneManager.LoadScene("SampleScene 3");
        }
    }
}
