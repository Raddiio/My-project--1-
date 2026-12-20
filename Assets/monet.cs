using UnityEngine;

public class monet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

        public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            NewMonoBehaviourScript player = other.GetComponent<NewMonoBehaviourScript>();
        
            if (player != null)
            {
                player.AddScore(10);
            }
            Destroy(gameObject);
            }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
