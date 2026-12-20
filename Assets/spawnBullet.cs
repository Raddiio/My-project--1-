using UnityEngine;
using UnityEngine.AI;

public class spawnBullet : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float spawnDelay = 4f;

    public void Spawn()
    {
        Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        if (GameObject.FindGameObjectWithTag("Player") == null)
        {
            CancelInvoke("Spawn");
        }
        return;
    }
    void Start()
    {
        InvokeRepeating("Spawn", 1f, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
