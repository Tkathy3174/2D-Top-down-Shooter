using UnityEngine;
using System;

[RequireComponent(typeof(Collider2D))]
public class Enemy : MonoBehaviour
{
    public float moveSpeed = 3f;
    private Transform player; // Store the Player's position variable
    public bool isDead = false;
    // Event triggered when an Enemy is destroyed
    public event Action OnEnemyDestroyed;

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        else Debug.LogWarning("Enemy: Can not find Player (tag 'Player').");
    }

    void Update()
    {
        if (player == null) return;

        transform.position = Vector2.MoveTowards(
            transform.position, player.position, moveSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D enemy)
    {
        if (enemy.CompareTag("Bullet"))
        {
            Destroy(enemy.gameObject);     // Delete bullet
            OnEnemyDestroyed?.Invoke();    // Notify the Spawner
            Destroy(gameObject);           // delete enemy
        }
        else if (enemy.CompareTag("Player"))
        {
            Debug.Log("Enemy kill Player");
            GameManager.instance.Endgame();
        }
    }
}