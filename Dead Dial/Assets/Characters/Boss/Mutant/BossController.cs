using UnityEngine;

public class BossController : MonoBehaviour
{
    public Transform player;
    private SpriteRenderer sr;
    Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("L_Attack")) return;

        sr.flipX = player.position.x > transform.position.x;   // facing player
    }
}
