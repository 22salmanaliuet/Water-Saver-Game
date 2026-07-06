using UnityEngine;

public class Drop : MonoBehaviour
{
    public float fallSpeed = 5f;
    private float destroyY = -10f; // Y position to destroy the drop if it misses

    void Update()
    {
        // Only move if game is playing
        if (GameManager.Instance != null && !GameManager.Instance.IsGamePlaying())
            return;

        // Move downwards
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        // If it falls below the screen, destroy it
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}
