using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Get the Rigidbody2D attached to the bullet
        rb.velocity = transform.right * speed; // Shoot in the direction the bullet is facing
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>(); // Get the Enemy component from the collided object
            if (enemy != null && !enemy.isDead) // Check if the enemy is not null and has not been destroyed

            {
                enemy.isDead = true; // Mark the enemy as dead
                ScoreManager.instance.AddScore(1); // Add points to the player
                Destroy(collision.gameObject); // Delete enemy
                Destroy(gameObject);           // delete bullet
            }
        }
    }
}