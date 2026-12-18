using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class AlienHealth : MonoBehaviour
{
    public float health = 100f;

    public void TakeDamage(float damage)
    {
        health -= damage;

        Debug.Log("Alien health remaining: " + health);

        if (health <= 0)
        {
            Destroy(gameObject);
            Debug.Log("Alien defeated!");
        }
    }
}
