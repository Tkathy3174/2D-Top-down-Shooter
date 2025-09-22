using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D Item)
    {
        if (Item.CompareTag("Player"))
        {
            Destroy(gameObject); // Player touches the item => destroy it
            ScoreManager.instance.AddScore(3);

        }
    }
}
