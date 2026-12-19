using UnityEngine;

public class CastleSign : MonoBehaviour
{
    public Material funnysign;
    
    void Start()
    {
        Renderer sign = GetComponent<Renderer>(); //define the sign's renderer
        int Specialsignroll = Random.Range(1, 300); //roll for random number between 1 and 300
        Debug.Log(Specialsignroll.ToString());
        if(Specialsignroll == 5)
        {
            sign.material = funnysign; //if 5 then change texture to funny
        }
    }
}
