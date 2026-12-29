using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic; 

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
    // -----------------------------------------------------
    public bool IsRage;
    public int RageMult = 2;
    // --------------------------------------------------
    public float AttackClip = 0.40f;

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
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (!context.performed || AttackTimer > 0f || !direction.CanMove) return; // ignore release and cooldown

        AttackTimer = AtkCD;

        animator.SetFloat("ATKSpeed", Mathf.Max(1f, AttackClip / AtkCD));
        animator.SetTrigger("Attack");
        float angle = Mathf.Atan2(direction.AimDir.y, direction.AimDir.x) * Mathf.Rad2Deg;
        GameObject slash = Instantiate(slashPrefab, attackPoint.position, Quaternion.Euler(0, 0, angle));
        if (angle > 90 || angle < -90)   // facing left
        //{
        //    slash.transform.rotation = Quaternion.Euler(0,0,55f);
        //    ParticleSystem ps = slash.GetComponentInChildren<ParticleSystem>();
        //    var rot = ps.rotationOverLifetime;
        //    rot.z = new ParticleSystem.MinMaxCurve(rot.z.constant + 90f);       // this is tiring. I wanna fix the rotation problem.
        //}
        Destroy(slash, 0.5f);

        Collider2D[] HitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, Enemylayer);

        if (HitEnemies.Length == 0)
            Debug.Log("Missed");

        HashSet<GameObject> alreadyHit = new HashSet<GameObject>();

        foreach (Collider2D enemy in HitEnemies)
        {
            if (!alreadyHit.Add(enemy.gameObject)) continue;

            Debug.Log("We hit " + enemy.name);
            if (enemy.TryGetComponent(out EnemyHealth e))
            {
                int dmg = IsRage ? AtkDMG * RageMult : AtkDMG;
                e.TakeDamage(dmg);
            }
            else if (enemy.TryGetComponent(out BossHealth b))
            {
                int dmg = IsRage ? AtkDMG * RageMult : AtkDMG;
                b.TakeDamage(dmg);
            }
        }
    }
    void OnDrawGizmos() // show the attack hitbox (very usefull)
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
