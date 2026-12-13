using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int damage = 1;
    public float attackCD = 1f;        // seconds between hits
    private float attackTimer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        attackTimer -= Time.deltaTime; // same countdown as your attack cooldown
    }

    // runs every physics frame while the zombie is touching another collider
    void OnCollisionStay2D(Collision2D collision)
    {
        if (attackTimer > 0f) return;  // still on cooldown

        if (collision.gameObject.TryGetComponent(out Player_Health p))
        {
            p.TakeDamage(damage);
            attackTimer = attackCD;
        }
    }
}
