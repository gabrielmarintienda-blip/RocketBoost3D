using UnityEngine;

// Projectile fired by the boss. Tag it "Explosion": CollisionManager already makes
// the player lose a life and plays the hit feedback for that tag.
[RequireComponent(typeof(Rigidbody))]
public class BossProjectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 6f;

    private Vector3 direction;
    private float speed;
    private float timeAlive;

    void Awake()
    {
        // Kinematic: we move it by code, so it also freezes with the time stop
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    public void Launch(Vector3 newDirection, float newSpeed)
    {
        direction = newDirection.normalized;
        speed = newSpeed;
    }

    void Update()
    {
        // Time stop: the projectile freezes too
        if (TimeStopManager.IsStopped) return;

        transform.position += direction * speed * Time.deltaTime;

        timeAlive += Time.deltaTime;
        if (timeAlive >= lifeTime) Destroy(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Temporary: shows in the Console what the projectile hit
        Debug.Log("BossProjectile hit: " + collision.gameObject.name + " (tag: " + collision.gameObject.tag + ")");

        // Don't vanish against the boss or its minions
        if (collision.gameObject.CompareTag("Enemies")) return;

        // Disappear on any other impact (player, rocks...)
        Destroy(gameObject);
    }
}