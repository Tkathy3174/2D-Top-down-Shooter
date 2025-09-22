using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public GameObject bulletPrefab; // Assign this prefab in the Inspector (Prefab can include a sprite, Rigidbody2D, and Collider2D)


    // Bullet spawn point; prefab appears at firePoint's position and rotation, typically an empty child of the player at the gun barrel

    public Transform firePoint;

    public float fireForce = 15f; // Shooting force (bullet speed). Adjust in the Inspector to increase or decrease speed.

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }

    public void Fire()
    {
        // Instantiate a new bullet from bulletPrefab. Position: firePoint.position. Rotation: firePoint.rotation. 'bullet' refers to the newly spawned object.
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // Get mouse position (in world space)
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0; // Fix Z to prevent errors

        // Calculate direction from player (firePoint) to mouse
        Vector2 direction = (mousePos - firePoint.position).normalized;

        // Add force to the bullet to make it move in the correct direction
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic; // Enable physics
        rb.velocity = direction * fireForce;

        // Get the Rigidbody2D of the newly created bullet. Use AddForce() to propel it in the direction of firePoint.up (the up vector of firePoint).
        // Multiply by fireForce to adjust speed. ForceMode2D.Impulse applies the force immediately (gives the bullet initial speed).
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
}
