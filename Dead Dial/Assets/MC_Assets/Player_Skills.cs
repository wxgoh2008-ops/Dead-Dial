 using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Skills : MonoBehaviour
{
    public Player_Health health;
    public ParticleSystem ImmuneParticle;
    public float ImmunityDuration = 2f;
    public float ImmunityCD = 5f;
    private float ImmunityCDTimer = 0f;
    private float ImmunityDurationTimer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ImmunityCDTimer -= Time.deltaTime;

        if (health.IsImmune)
        {
            ImmunityDurationTimer -= Time.deltaTime;

            if (ImmunityDurationTimer <= 0f)
            {
                ImmuneParticle.Stop();
                health.IsImmune = false;   // immunity ends
                Debug.Log("Immune end");
            }
        }
    }

    public void Immunity(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (ImmunityCDTimer > 0f || health.IsImmune) return;

        Debug.Log("Is immmune");
        ImmuneParticle.Play();
        health.IsImmune = true;
        ImmunityCDTimer = ImmunityCD;
        ImmunityDurationTimer = ImmunityDuration;
    }
}
