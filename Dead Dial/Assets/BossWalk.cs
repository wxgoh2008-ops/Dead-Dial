using UnityEngine;

public class BossWalk : StateMachineBehaviour
{
    public float wanderTime = 3f;        // How long randomly walking
    public float changeDirTime = 1f;     // pick new direction time
    public float wanderSpeed = 1.5f;
    public float chaseSpeed = 3f;
    public float attackRange = 2f;

    Transform player;
    Rigidbody2D rb;
    Vector2 wanderDir;
    float wanderTimer;
    float dirTimer;
    bool chasing;
    bool attacked;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = animator.GetComponent<Rigidbody2D>();

        chasing = false;
        attacked = false;
        wanderTimer = wanderTime;
        PickDirection();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!chasing)
        {
            // want to add idle also. currently only random walking.
            // some thing random(walk, idle);

            // wander phase
            rb.linearVelocity = wanderDir * wanderSpeed;

            dirTimer -= Time.deltaTime;
            if (dirTimer <= 0f) PickDirection();

            wanderTimer -= Time.deltaTime;
            if (wanderTimer <= 0f) chasing = true;
        }
        else
        {
            // chase phase
            Vector2 toPlayer = player.position - animator.transform.position;
            rb.linearVelocity = toPlayer.normalized * chaseSpeed;

            if (!attacked && toPlayer.magnitude <= attackRange)
            {
                attacked = true;                    // only set the trigger once
                animator.SetTrigger("Attack");
            }
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        rb.linearVelocity = Vector2.zero;
    }

    void PickDirection()
    {
        wanderDir = Random.insideUnitCircle.normalized;
        dirTimer = changeDirTime;
    }
}
