using UnityEngine;

// Alien is a Destructible object.
public class Alien : Destructible
{
    // Set lives in the Inspector for this specific alien type (Encapsulation)
    [SerializeField] private int initialLives = 1;

    private void Start()
    {
        // Initialize lives
        currentLives = initialLives;
    }

    // Inherited/Polymorphic Die implementation
    protected override void Die()
    {
        // Notify the GameManager when an alien is destroyed.
        GameManager.Instance.AlienDestroyed();

        // Simple destruction without animation
        Destroy(gameObject);
    }

    // Handles collision with a player bullet
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerBullet"))
        {
            // Take damage and destroy the bullet
            TakeDamage();
            Destroy(other.gameObject);
            Debug.Log("Alien hit!!!");
        }
    }
}