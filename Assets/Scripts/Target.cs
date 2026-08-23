using UnityEngine;
using UnityEngine.UI;

// ABSTRACTION: An abstract class provides a template for all targets, but cannot be attached to an object directly.
public abstract class Target : MonoBehaviour
{
    // ENCAPSULATION: Protected fields hide internal state from outside scripts but allow child classes to access them.
    protected int health;
    protected int maxHealth = 30;
    protected float speed;
    protected int scoreValue = 100;

    public GameObject explosionPrefab; 
    public Slider healthBarSlider; 

    // ENCAPSULATION: canMove is strictly private and controlled via the public StopMoving() method.
    private bool canMove = true;

    protected virtual void Start()
    {
        if (healthBarSlider != null)
        {
            healthBarSlider.maxValue = maxHealth;
            healthBarSlider.value = health;
        }
    }

    void Update()
    {
        if (canMove)
        {
            MoveTowardsCenter();
        }
    }

    private void MoveTowardsCenter()
    {
        transform.position = Vector3.MoveTowards(transform.position, Vector3.zero, speed * Time.deltaTime);
    }

    // ABSTRACTION: An abstract method forces all child classes to implement their own version of taking damage.
    public abstract void TakeDamage(int damageAmount);

    protected void Die()
    {
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosion, 2f);
        }
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Turret hitTurret = other.GetComponent<Turret>();
            if (hitTurret != null)
            {
                hitTurret.TakeDamage(1);
            }
            
            Die(); 
        }
    }

    public void StopMoving()
    {
        canMove = false;
    }
}