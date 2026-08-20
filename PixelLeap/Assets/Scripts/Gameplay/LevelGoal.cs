using UnityEngine;

/// <summary>
/// The end-of-level flag/door. Touching it as the player completes the level.
/// Attach to a GameObject with a Collider2D set to "Is Trigger".
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LevelGoal : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance?.CompleteLevel();
    }
}
