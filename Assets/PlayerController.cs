using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerController : MonoBehaviour

{
    public float moveSpeed = 5f; // The moveSpeed variable controls the player's movement speed.

    public Rigidbody2D rb;  // rb references the player's Rigidbody2D for physics-based movement

    public Weapon weapon; // weapon references the Weapon script for shooting


    Vector2 moveDirection; // Stores movement direction based on input (WASD or arrow keys)

    Vector2 mousePosition; // Mouse position in world space


    private void Update()
    {
        float moveX = Input.GetAxis("Horizontal"); // Get horizontal axis input (A/D, left/right arrow keys)

        float moveY = Input.GetAxis("Vertical"); // Get vertical axis input (W/S, up/down arrow keys)


        // Left click triggers Weapon.Fire()

        if (Input.GetMouseButtonDown(0))
        {
            weapon.Fire();
        }

        // Left click triggers Weapon.Fire()
        moveDirection = new Vector2(moveX, moveY).normalized;

        // Converts the mouse position from screen coordinates to world space coordinates
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(moveDirection.x * moveSpeed, moveDirection.y * moveSpeed); // Adjust the Rigidbody2D velocity based on direction and speed

        Vector2 aimDirection = mousePosition - rb.position; // Calculate the vector from the player to the mouse position (aim direction)

        float aimAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg - 90f; // Calculate the angle to rotate the player
                                                                                            // Mathf.Atan2(y, x) returns the angle pointing toward the mouse (in radians)
                                                                                            // * Mathf.Rad2Deg converts radians to degrees
                                                                                            // -90f adjusts the angle for the player sprite (default sprite orientation may be off)

        rb.rotation = aimAngle; // Rotate the Rigidbody2D so the player always faces the mouse cursor

    }
}
