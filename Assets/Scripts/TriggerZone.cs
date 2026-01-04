using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public int healAmount = 10;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered: " + other.gameObject.name);
            var health = other.GetComponent<PlayerHealth>();
            health.Heal(healAmount);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
