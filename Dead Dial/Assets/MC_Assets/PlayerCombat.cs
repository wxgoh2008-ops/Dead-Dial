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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        attackPoint.position = transform.position + (Vector3)(direction.AimDir * 0.8f);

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

        //detect enemy
        Collider2D[] HitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, Enemylayer);

        //damage enemy
        if (HitEnemies.Length == 0)
            Debug.Log("Missed");

        foreach (Collider2D enemy in HitEnemies)
        {
            Debug.Log("We hit " + enemy.name);
        }
    }
    void OnDrawGizmos()
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
