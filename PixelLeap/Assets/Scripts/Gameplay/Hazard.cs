using UnityEngine;

/// <summary>
/// Anything that should "kill" the player on touch (spikes, lava, an enemy).
/// On touch, loses a life and respawns the player at the last checkpoint
/// instead of destroying/reloading the whole scene.
/// Attach to a GameObject with a Collider2D set to "Is Trigger".
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Hazard : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.Instance?.LoseLife();

        var rb = other.attachedRigidbody;
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            other.transform.position = GameManager.Instance != null
                ? GameManager.Instance.GetRespawnPoint()
                : other.transform.position;
        }
    }
}
