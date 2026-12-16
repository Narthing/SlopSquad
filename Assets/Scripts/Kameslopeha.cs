using UnityEngine;

public class Kameslopeha : MonoBehaviour
{
    public GameObject kameslopprefab;
    public bool shouldgrow = true;
    void Start()
    {
        
    }

    
    void FixedUpdate()
    {
        if(shouldgrow == true)
        {
            Vector3 ballgrow = new Vector3(0.007f, 0.007f, 0.007f); //define how fast the ball grows
            transform.localScale += ballgrow; //make ball grow
        }

        if(transform.localScale.x >= 1 && shouldgrow == true) //make ball stop growing if scale of it is above 1
        {
            shouldgrow = false;
        }

    }
}
