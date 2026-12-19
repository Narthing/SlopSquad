using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Movement movement;
    public int health = 20;

    public void Start()
    {
        GameObject player = GameObject.Find("Player");
        movement = player.GetComponent<Movement>();
    }

    public void DecreaseHealth(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            movement.kills++;
                Destroy(gameObject);
            
        }
    }
}
