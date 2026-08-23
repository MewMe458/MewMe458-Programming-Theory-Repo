using UnityEngine;

// INHERITANCE: AlienShip inherits properties and methods from the base Target class.
public class AlienShip : Target
{
    protected override void Start()
    {
        maxHealth = 30;
        health = maxHealth;
        speed = 3f;
        scoreValue = 100;
        base.Start();
    }

    // POLYMORPHISM: Overriding the abstract method to define specifically how an AlienShip reacts to damage.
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