using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 1;

    public AudioClip pickupSound;

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            if (playerHealth.health < playerHealth.maxHealth)
            {
                playerHealth.Heal(healAmount);

                Debug.Log("Health Pickup Collected!");

                // Play pickup sound
                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(
                        pickupSound,
                        transform.position
                    );
                }

                Destroy(gameObject);
            }
        }
    }
}
