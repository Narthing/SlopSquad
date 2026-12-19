using UnityEngine;

public class BlobShadow : MonoBehaviour
{
    public Transform shadowObject;
    public float maxShadowSize = 1f;
    public float minShadowSize = 0.2f;
    public float maxHeight = 5f;

    void Update()
    {
        RaycastHit hit;

        //cast down from player
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 100f))
        {
            //put the shadow on the ground
            shadowObject.position = hit.point + Vector3.up * 0.02f;

            //find distance from player to ground
            float height = hit.distance;

            //scale shadow with height
            float t = Mathf.InverseLerp(0f, maxHeight, height);
            float size = Mathf.Lerp(maxShadowSize, minShadowSize, t);

            shadowObject.localScale = new Vector3(size, size, size);
            shadowObject.rotation = Quaternion.Euler(90f, 0f, 0f);

            shadowObject.gameObject.SetActive(true);
        }
        else
        {
            //no ground under player
            shadowObject.gameObject.SetActive(false);
        }
    }
}
