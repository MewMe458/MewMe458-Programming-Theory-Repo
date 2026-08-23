using UnityEngine;
using UnityEngine.UI;

public class Turret : MonoBehaviour
{
    public float rotationSpeed = 100f;
    public GameObject laserPrefab;
    public Transform firePoint; 
    public int maxHealth = 5;

    // ENCAPSULATION: currentHealth is completely private. External scripts cannot alter it directly and must use the public TakeDamage() method.
    private int currentHealth;

    public GameObject explosionPrefab; 
    public Slider healthBarSlider; 

    void Start()
    {
        currentHealth = maxHealth;
        if (healthBarSlider != null)
        {
            healthBarSlider.maxValue = maxHealth;
            healthBarSlider.value = currentHealth;
        }
    }

    void Update()
    {
        float rotation = Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;
        transform.Rotate(0, rotation, 0);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject laser = Instantiate(laserPrefab, firePoint.position, firePoint.rotation);
        laser.GetComponent<Rigidbody>().linearVelocity = firePoint.forward * 20f;
        Destroy(laser, 2f);
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        
        if (healthBarSlider != null)
        {
            healthBarSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosion, 2f);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.EndGame();
        }

        Destroy(gameObject);
    }
}