using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifetime = 3f;
    private int damage;
    private Health targetHealth;
    private Shield targetShield;
    private bool initialized = false;
    private Vector2 direction;
    private Rigidbody2D rb;

    public void Initialize(int dmg, Health health, Shield shield)
    {
        damage = dmg;
        targetHealth = health;
        targetShield = shield;
        initialized = true;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifetime);
    }
    
    void Update()
    {
        if (rb != null)
        {
            rb.velocity = Vector2.left * speed;
        }
    }
    
    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!initialized) return;

        if (other.GetComponent<Health>() == targetHealth)
        {
            int finalDamage = damage;
            if (targetShield != null)
                finalDamage = targetShield.ProcessIncomingDamage(damage);

            if (finalDamage > 0)
                targetHealth.TakeDamage(finalDamage);

            Destroy(gameObject);
        }
    }
}
