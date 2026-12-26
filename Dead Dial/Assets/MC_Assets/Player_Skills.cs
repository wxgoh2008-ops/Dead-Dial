 using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Skills : MonoBehaviour
{
    public Player_Movements movement;
    public Animator animator;
    public float HealCD = 1f;
    public int HealAmount = 1;
    private float HealCDTimer = 0f;
    private bool IsHealing = false;
// -------------------------------------------------------------------------
    public Player_Health health;
    public ParticleSystem ImmuneParticle;
    public float ImmunityDuration = 2f;
    public float ImmunityCD = 5f;
    private float ImmunityCDTimer = 0f;
    private float ImmunityDurationTimer = 0f;
    // --------------------------------------------------------------------------
    public PlayerCombat damage;
    public float RageDuration = 2f;
    public float RageCD = 5f;
    public float RageCDTimer = 0f;
    public float RageDurationTimer = 0f;
    public ParticleSystem RageParticle;
    // -------------------------------------------------------------------------
    public GameObject WindSlashPrefab;
    public float WindslashSpeed = 10f;
    public float WindslashCD = 2f;
    public float WindSlashTimer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Immune code timer ------------------------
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
        // Rage Part -------------------------
        RageCDTimer -= Time.deltaTime;
        if (damage.IsRage)
        {
            RageDurationTimer -= Time.deltaTime;
            if (RageDurationTimer <= 0f)
            {
                RageParticle.Stop();
                damage.IsRage = false;
                Debug.Log("Rage End");
            }
        }

        // Healing code timer and Windslash
        WindSlashTimer -= Time.deltaTime;
        HealCDTimer -= Time.deltaTime;
    }
    public void Healing(InputAction.CallbackContext context)
    {
        Debug.Log("Heal phase: " + context.phase + " | IsHealing: " + IsHealing);
        if (context.started)                 // start to hold
        {
            if (HealCDTimer > 0f || IsHealing) return;

            IsHealing = true;
            movement.CanMove = false;
            animator.SetBool("IsHealing", true);
        }
        else if (context.performed)          // heal when timer end
        {
            if (!IsHealing) return;          // heal was cancelled by damage, so no heal

            health.Heal(HealAmount);
            HealCDTimer = HealCD;
            IsHealing = false;
            movement.CanMove = true;
            animator.SetBool("IsHealing", false);
        }
        else if (context.canceled)           // let go early
        {
            CancelHeal();
        }
    }
    public void CancelHeal()
    {
        if (!IsHealing) return;

        HealCDTimer = 0f;
        IsHealing = false;
        movement.CanMove = true;
        animator.SetBool("IsHealing", false);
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
    public void Rage(InputAction.CallbackContext context)
    {
        if (!context.performed) return; // if still doing it return
        if (RageCDTimer > 0f || damage.IsRage) return;

        Debug.Log("Im mad rn");
        RageParticle.Play();
        damage.IsRage = true;
        RageCDTimer = RageCD;
        RageDurationTimer = RageDuration;
    }
    public void WindSlash(InputAction.CallbackContext context)
    {
        Debug.Log("WindSlash!");
        if (!context.performed || WindSlashTimer > 0f) return;

        animator.SetTrigger("IsWind");
        WindSlashTimer = WindslashCD;
        int SlashDMG = damage.AtkDMG * 3;

        if (damage.IsRage)
            SlashDMG = SlashDMG * damage.RageMult;

        float angle = Mathf.Atan2(movement.AimDir.y, movement.AimDir.x) * Mathf.Rad2Deg;
        GameObject w = Instantiate(WindSlashPrefab, damage.attackPoint.position, Quaternion.Euler(0, 0, angle));
        w.GetComponent<WindSlashSkill>().damage = SlashDMG;
        w.GetComponent<Rigidbody2D>().linearVelocity = movement.AimDir * WindslashSpeed;
        Destroy(w, 5f);
    }
}
