using UnityEngine;

// An abstract base class for any object that can be destroyed.
public abstract class Destructible : MonoBehaviour
{
    // Encapsulation: Health is private, but accessible via protected properties/methods
    // to derived classes and public methods for interaction.
    protected int currentLives;

    public virtual void TakeDamage(int damage = 1)
    {
        currentLives -= damage;
        Debug.Log(gameObject.name + " took damage. Lives remaining: " + currentLives);

        if (currentLives <= 0)
        {
            Die();
        }
    }

    // Polymorphism: Derived classes MUST implement their specific Die() behavior.
    protected abstract void Die();
}