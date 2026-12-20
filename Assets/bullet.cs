using Unity.AppUI.UI;
using UnityEngine;

public class bullet : MonoBehaviour
{
    public Transform target;
    public float speed = 5f;
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        GameObject.FindGameObjectWithTag("Player");
        Vector2 direction = target.position - transform.position;
        transform.up = direction;
        Destroy(gameObject, 2.5f);

    }
public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            NewMonoBehaviourScript player = other.GetComponent<NewMonoBehaviourScript>();
        
            if (player != null)
            {
                player.TakeDamage(20);
                Destroy(gameObject);
            }
            }
    }


    // Update is called once per frame
    void Update()
    {

        transform.Translate(Vector2.up * speed * Time.deltaTime);

    }
}
