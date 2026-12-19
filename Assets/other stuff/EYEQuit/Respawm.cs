using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Respawm : MonoBehaviour
{
    void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.tag == "Player")
        {
            Debug.Log("works");
            other.transform.position = new Vector3(2.349358f, 3.035828f, -41.77351f);
        }
    }
}
