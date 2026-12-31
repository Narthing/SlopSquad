using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Axe : MonoBehaviour
{
    
    public GameObject RtPoint;
    public bool SwingDirection = false;


    void FixedUpdate()
    {
        // choose the axis based on local space instead of world space
        Vector3 localRight = transform.up;   // the axe's own right direction
        Vector3 localLeft = -transform.up;   // the axe's own left direction

        if (!SwingDirection)
        {
            // rotate around right side in local space
            transform.RotateAround(RtPoint.transform.position, localRight, 700 * Time.deltaTime);
        }
        else
        {
            // rotate around left side in local space
            transform.RotateAround(RtPoint.transform.position, localLeft, 700 * Time.deltaTime);
        }
    }

    void OnCollisionEnter(Collider other) //change swing direction based off if the bool is checked
    {
        /*if(gameObject.tag == "Axe")
        {
            if (SwingDirection == false)
            {
                if (col.gameObject.tag == "Player")
                {
                    col.gameObject.GetComponent<Rigidbody>().AddForce(0, 300, -10000);

                }
            }
            if (SwingDirection == true)
            {
                if (col.gameObject.tag == "Player")
                {
                    col.gameObject.GetComponent<Rigidbody>().AddForce(0, -300, 10000);
                }
            }
        }
        if(gameObject.tag == "spinny")
        {
            //dont do anything
        }*/
        if (other.gameObject.name == "Player")
        {
            Movement healthscript = other.gameObject.GetComponent<Movement>();
            if (healthscript.iframes == false)
            {
                healthscript.Hurt(1);
            }

        }
    }
    
}
