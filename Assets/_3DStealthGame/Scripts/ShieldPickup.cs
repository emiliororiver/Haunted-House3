using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    public float shieldDuration = 5f; // duration given by this pickup

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerShield playerShield = other.GetComponent<PlayerShield>();
            if (playerShield != null)
            {
                playerShield.ActivateShield(shieldDuration); // pass duration
            }

            Destroy(gameObject); // remove the pickup
        }
    }
}