using UnityEngine;

// An abstract base class for all projectiles.
public abstract class Projectile : MonoBehaviour
{
    // Encapsulation: Properties are private/protected and set via methods.
    protected float speed = 10f;
    protected int damage = 1;

    // The direction this projectile is traveling (up or down).
    protected Vector3 direction;

    public void Initialize(Vector3 moveDirection, int bulletDamage, float bulletSpeed)
    {
        direction = moveDirection;
        damage = bulletDamage;
        speed = bulletSpeed;
    }

    protected virtual void Update()
    {
        // Simple movement:
        transform.Translate(direction * speed * Time.deltaTime);

        // Optional: Destroy when it moves off-screen
        if (transform.position.y > 6 || transform.position.y < -6)
        {
            Destroy(gameObject);
        }
    }

    // Polymorphism: Derived classes can override this for specific behavior.
    protected abstract void OnTriggerEnter2D(Collider2D other);
}