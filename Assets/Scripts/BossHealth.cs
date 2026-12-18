using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
    public float health = 100f;
    public GameObject victoryScreen;

    void Start()
    {
        if (victoryScreen != null)
        {
            victoryScreen.SetActive(false);
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;

        Debug.Log("Boss health: " + health);

        if (health <= 0)
        {
            if (victoryScreen != null)
            {
                victoryScreen.SetActive(true);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;

            Destroy(gameObject);
        }
    }
}
