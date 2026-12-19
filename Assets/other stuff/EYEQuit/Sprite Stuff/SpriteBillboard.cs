using UnityEngine;

public class SpriteBillboard : MonoBehaviour
{
    [SerializeField] bool freezeXZAxis = true;

    private Camera targetCamera;

    private void Start()
    {
        targetCamera = Camera.main; 
    }

    private void Update()
    {

        if (freezeXZAxis)
        {
            transform.rotation = Quaternion.Euler(0f, targetCamera.transform.rotation.eulerAngles.y, 0f);
        }
        else
        {
            transform.rotation = targetCamera.transform.rotation;
        }
    }
}
