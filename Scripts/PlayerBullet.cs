using UnityEngine;

// PlayerBullet is a Projectile.
public class PlayerBullet : Projectile
{
    // Inherited/Polymorphic OnTriggerEnter2D implementation
    protected override void OnTriggerEnter2D(Collider2D other)
    {
        // The collision handling logic is mostly handled in the Alien script.
        // We ensure we don't accidentally collide with the Player itself.
    }
}