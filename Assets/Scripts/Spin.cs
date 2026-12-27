using UnityEngine;

public class Spin : MonoBehaviour {

    
    [Header("ints")]
    public int speed = 10;

    [Space(7)]
    [Header("Alts")]
    public bool alt1 = false;
	public bool alt2 = false;
	public bool alt3 = false;
	public bool alt4 = false;
	public bool alt5 = false;

    [Space(7)]
    [Header("XYZ alt 3")]
    public float x = 0;
	public float y = 0;
	public float z = 0;

    [Space(7)]
    [Header("Unused scale thingy")]
    public Vector3 targetmaxscale = new Vector3(3, 3, 3);

    // Update is called once per frame
    void FixedUpdate () {
		if (alt1 == true)
		{
			transform.Rotate(Random.Range(10, 32), Random.Range(10, 32), Random.Range(10, 32) * Time.deltaTime );
			
			if(transform.localScale.x > targetmaxscale.x)
			{
				
			}
		}
        else if (alt2 == true)
        {
            transform.Rotate(Random.Range(1, 5), Random.Range(1, 5), Random.Range(1, 5) * Time.deltaTime);
        }
		else if (alt3 == true)
		{
			transform.Rotate(x, y, z);
		}
		else if (alt4 == true)
		{
            transform.Rotate(0, 0, 0.2f);
        }
		else if (alt5 == true)
		{
            transform.Rotate(0, 0, -0.2f);
        }
		else
		{
			transform.Rotate(0, speed, 0 * Time.deltaTime);
		}
        
    }
}
