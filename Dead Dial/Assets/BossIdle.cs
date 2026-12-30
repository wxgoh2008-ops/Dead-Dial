using UnityEngine;

public class BossIdle : StateMachineBehaviour
{
    public float detectRange = 6f;   // how close the player must be to wake the boss
    Transform player;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        else Debug.LogError("No object tagged Player found", animator.gameObject);
    }

    //OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (player == null) return;   // nothing to detect

        float dist = Vector2.Distance(animator.transform.position, player.position);
        if (dist <= detectRange)
            animator.SetTrigger("Detect");
    }

    //OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger("Detect");
    }


}
