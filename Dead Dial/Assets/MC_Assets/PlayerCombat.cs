using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{

    public Animator animator;
    public Player_Movements direction;
    public float attackRange = 0.5f;
    public LayerMask Enemylayer;
    public Transform attackPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Attack();
        }
    }
    
    void Attack()
    {
        //attack 
        animator.SetTrigger("Attack");

        //read direction

        //detect enemy
        Collider2D[] HitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, Enemylayer);

        //damage enemy
        foreach(Collider2D enemy in HitEnemies)
        {
            Debug.Log("We hit" + enemy.name);
        }
    }
}
