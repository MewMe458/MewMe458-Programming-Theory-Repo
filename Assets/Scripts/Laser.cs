using UnityEngine;

public class Laser : MonoBehaviour
{
    public int damage = 15;

    void OnTriggerEnter(Collider other)
    {
        // ABSTRACTION: We reference the abstract base class "Target" without needing to know if it's an Asteroid or AlienShip.
        Target hitTarget = other.GetComponent<Target>();

        if (hitTarget != null)
        {
            // POLYMORPHISM: Calling the overridden method. The specific reaction depends on which child class (Asteroid or AlienShip) was actually hit!
            hitTarget.TakeDamage(damage);
            
            Destroy(gameObject);
        }
    }
}