using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ButtonsManager : MonoBehaviour
{
    public Button retrybutton;

    void Start()
    {
        retrybutton.onClick.AddListener(() => resetcurrentscene());
    }

    
    void resetcurrentscene()
    {
        Scene currentscene = SceneManager.GetActiveScene();
        string currentstring = currentscene.name;
        SceneManager.LoadScene(currentstring);

    }
}
