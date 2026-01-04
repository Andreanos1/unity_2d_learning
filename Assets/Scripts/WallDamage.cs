using UnityEngine;

public class WallDamage : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public int dmgAmount = 10;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Collision and destroying: " + gameObject.name);
            
            var health = collision.gameObject.GetComponent<PlayerHealth>();
            health.TakeDamage(dmgAmount);
            Destroy(gameObject);
        }
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
