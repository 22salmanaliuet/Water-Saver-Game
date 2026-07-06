using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    private float screenBoundsX;

    void Start()
    {
        // Calculate screen bounds based on orthographic camera
        float cameraHeight = Camera.main.orthographicSize;
        float cameraWidth = cameraHeight * Camera.main.aspect;
        
        // Calculate dynamic width based on the sprite
        float bucketWidth = 0.5f;
        if (GetComponent<SpriteRenderer>() != null) {
            bucketWidth = GetComponent<SpriteRenderer>().bounds.extents.x;
        }
        screenBoundsX = cameraWidth - bucketWidth; 
    }

    void Update()
    {
        // Only move if the game is playing
        if (GameManager.Instance != null && !GameManager.Instance.IsGamePlaying())
            return;

        float horizontalInput = Input.GetAxis("Horizontal");
        
        // Move the player
        transform.Translate(Vector3.right * horizontalInput * moveSpeed * Time.deltaTime);

        // Clamp the position to keep the bucket on screen
        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, -screenBoundsX, screenBoundsX);
        transform.position = clampedPosition;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGamePlaying())
            return;

        // Check what we collided with
        if (other.gameObject.CompareTag("CleanDrop"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore();
            }
            Destroy(other.gameObject); // Destroy the drop
        }
        else if (other.gameObject.CompareTag("PollutedDrop"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TakeDamage();
            }
            Destroy(other.gameObject); // Destroy the drop
        }
    }
}
