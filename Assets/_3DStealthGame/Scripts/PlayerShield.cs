using UnityEngine;
using System.Collections;

public class PlayerShield : MonoBehaviour
{
    public GameObject shieldVisual;      // Assign shield object in Inspector
    private bool isShielded = false;
    private float shieldDuration = 5f;   // default duration

    void Start()
    {
        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }

    // Activate shield with a given duration
    public void ActivateShield(float duration)
    {
        shieldDuration = duration;

        if (shieldVisual != null)
            shieldVisual.SetActive(true);

        isShielded = true;
        StartCoroutine(ShieldTimer());
    }

    private IEnumerator ShieldTimer()
    {
        yield return new WaitForSeconds(shieldDuration);

        isShielded = false;
        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }

    public bool IsShielded()
    {
        return isShielded;
    }

    // Trigger to destroy ghosts
    void OnTriggerEnter(Collider other)
    {
        if (!isShielded)
            return;

        if (other.CompareTag("Ghost"))
        {
            Destroy(other.gameObject);
        }
    }
}