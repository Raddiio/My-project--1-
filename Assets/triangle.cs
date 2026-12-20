using UnityEngine;

public class triangle : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public Transform target;
public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            NewMonoBehaviourScript player = other.GetComponent<NewMonoBehaviourScript>();
        
            if (player != null)
            {
                player.TakeDamage(10);
            }
            }
    }
    void Update()
    {
        if (target != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, 2f * Time.deltaTime);
        }
    }
}
