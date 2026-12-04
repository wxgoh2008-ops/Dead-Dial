using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{

    public Animator animator;
    public Player_Movements direction;
    public float attackRange = 0.5f;
    public LayerMask Enemylayer;
    public Transform attackPoint;
    public float AtkCD = 0.8f;
    private float AttackTimer = 0f;
    public Vector2 AttackOffSet = new Vector2(0, -0.5f); // tinkering with the offset - vector2 is like the dimension
    public int AtkDMG = 1;
    public GameObject slashPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        attackPoint.position = transform.position + (Vector3)(direction.AimDir * 0.8f) + (Vector3)AttackOffSet;

        //deduct attack timer by every frame. it a very small number like -0.16 every frame
        AttackTimer -= Time.deltaTime;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && AttackTimer <= 0f)
        {
            // we add number to whatever number AtkCD is so it will not attack until Attacktimer reach zero
            AttackTimer = AtkCD;
            Attack();
        }
    }
    
    void Attack()
    {
        //attack 
        animator.SetTrigger("Attack");
        float angle = Mathf.Atan2(direction.AimDir.y, direction.AimDir.x) * Mathf.Rad2Deg;
        GameObject slash = Instantiate(slashPrefab, attackPoint.position, Quaternion.Euler(0, 0, angle));
        Destroy(slash, 0.5f);
        //detect enemy
        Collider2D[] HitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, Enemylayer);

        //damage enemy
        if (HitEnemies.Length == 0)
            Debug.Log("Missed");

        foreach (Collider2D enemy in HitEnemies) // if it collide with the enemy it will trigger
        {
            Debug.Log("We hit " + enemy.name);
            if(enemy.TryGetComponent(out EnemyHealth e)) // this will search for EnemyHealth script on object it collide
            {
                e.TakeDamage(AtkDMG); // passs the AtkDMG value to TakeDamage() in EnemyHealth script
            }
        }
    }
    void OnDrawGizmos() // show the attack hitbox (very usefull)
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
