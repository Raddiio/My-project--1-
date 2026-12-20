using JetBrains.Annotations;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using TMPro;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = "Счет: 0";
        healthText.text = "Здоровье: 100";
    }

    public int score = 0;

    public float speed = 3f;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI healthText;

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.position += Vector3.up * speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.S))    
        {
            transform.position += Vector3.down * speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed = 6f;
        }
        else
        {
            speed = 3f;
        }

        
    }
    public void AddScore(int points)
    {
        score += points;
        Debug.Log($"счет: {score}");
        scoreText.text = $"Счет: {score}";
    }

    public int health = 100;

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log($"Здоровье: {health}");
        healthText.text = $"Здоровье: {health}";

        if (health == 0)
        {
            healthText.text = $"СДОХ!";
            Destroy(gameObject);
        }
    }
}