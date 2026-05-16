using UnityEngine;

public class Billboard : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Space(7)]
    [Header("Floats")]
    public float offsetAnglex = -90f;
    public float offsetAngley = 0f;
    public float offsetAnglez = 0f;

    private void Start()
    {
        GameObject player = GameObject.Find("Player");
        target = player.transform;
    }
    void Update()
    {
        
        if (gameObject.tag == "Chipmunk" || gameObject.name == "the kid")
        {
            
            transform.LookAt(target.position);

            
            
            transform.Rotate(offsetAnglex, offsetAngley, offsetAnglez);
        }
        else
        {
            transform.LookAt(target);
        }
    }
}
