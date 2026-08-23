using UnityEngine;

// INHERITANCE: Asteroid inherits properties and methods from the base Target class.
public class Asteroid : Target
{
    protected override void Start()
    {
        maxHealth = 15;
        health = maxHealth;
        speed = 1.5f;
        scoreValue = 50;
        base.Start();
    }

    // POLYMORPHISM: Overriding the abstract method to define specifically how an Asteroid reacts to damage.
    public override void TakeDamage(int damageAmount)
    {
        health -= damageAmount;

        if (healthBarSlider != null)
        {
            healthBarSlider.value = health;
        }

        if (health <= 0)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(scoreValue);
            }
            Die();
        }
    }
}