using UnityEngine;

// PlayerController is a Destructible object.
public class PlayerController : Destructible
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Bullet")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform[] firePoints; // Assign multiple points for Level 2

    private int bulletsPerShot = 1;
    private float fireRate = 0.5f;
    private float nextFireTime = 0f;

    // Encapsulation: Public method to set initial state from GameManager
    public void Setup(int initialLives, int bullets)
    {
        currentLives = initialLives;
        bulletsPerShot = bullets;
        Debug.Log("Player setup: Lives=" + currentLives + ", Bullets=" + bulletsPerShot);
    }

    private void Update()
    {
        HandleMovement();
        HandleShooting();
    }

    private void HandleMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        Vector3 movement = new Vector3(horizontalInput, 0, 0) * moveSpeed * Time.deltaTime;
        transform.Translate(movement);

        // Keep player within simple screen boundaries (Encapsulation)
        float clampedX = Mathf.Clamp(transform.position.x, -5f, 5f);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    private void HandleShooting()
    {
        if (Input.GetButtonDown("Jump") && Time.time > nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            // Fire 1 or 2 bullets based on the current level/setup
            for (int i = 0; i < bulletsPerShot; i++)
            {
                // Use the correct fire point (i = 0 for single shot, i = 0 and 1 for double shot)
                Transform firePoint = firePoints[i];
                GameObject bulletGO = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

                // Get the PlayerBullet component and initialize it
                PlayerBullet bullet = bulletGO.GetComponent<PlayerBullet>();
                if (bullet != null)
                {
                    // Pass parameters to the projectile (Encapsulation/Initialization)
                    bullet.Initialize(Vector3.up, 1, 10f);
                    bulletGO.tag = "PlayerBullet"; // Tag for collision detection
                }
            }
        }
    }

    // Inherited/Polymorphic Die implementation
    protected override void Die()
    {
        Debug.Log("Player Died!");
        // Notify the Game Manager (Encapsulation)
        GameManager.Instance.PlayerDied();

        // Destroy the player object. GameManager will handle respawning.
        Destroy(gameObject);
    }
}