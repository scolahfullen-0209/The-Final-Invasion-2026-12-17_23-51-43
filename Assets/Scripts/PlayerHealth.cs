using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int health = 5;
    public int maxHealth = 5;

    public GameObject loserScreen;

    void Start()
    {
        if (loserScreen != null)
        {
            loserScreen.SetActive(false);
        }
    }

    public void TakeDamage(int damage)
    {
        if (health <= 0)
            return;

        health -= damage;

        if (health < 0)
        {
            health = 0;
        }

        Debug.Log("PLAYER HEALTH: " + health);

        if (health <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        if (loserScreen != null)
        {
            loserScreen.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        Debug.Log("GAME OVER!");
    }

    public void Heal(int amount)
    {
        health += amount;
        health = Mathf.Min(health, maxHealth);
    }
}