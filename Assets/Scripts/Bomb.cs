
using UnityEngine;

public class Bomb : MonoBehaviour
{
    [SerializeField] private float radius = 5f;
    [SerializeField] private float explosionForce = 20f;
    public GameObject explosionPrefab;
    private void OnTriggerEnter(Collider other)
    {
        Explode();
    }

    private void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider collider in colliders)
        {
            Rigidbody rb = collider.attachedRigidbody;

            if (rb != null)
            {
                rb.AddExplosionForce(
                    explosionForce,
                    transform.position,
                    radius,
                    1f,
                    ForceMode.Impulse
                );
            }
            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}