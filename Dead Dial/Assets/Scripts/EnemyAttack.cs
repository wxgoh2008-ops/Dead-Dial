using UnityEngine; // gives us Unity's tools 
using System.Collections; // needed for IEnumerator (coroutines = code that can wait)

public class EnemyAttack : MonoBehaviour // script that sits on the zombie
{
    public int damage = 1; // HP the MC loses per hit (can change to hit harder)
    public float attackCD = 1f; // the seconds the zombie rests after a hit (raise = slower attacks)
    public float windUpTime = 0.5f; // how long the "!" icon shows before the hit lands
    public GameObject warning; // the "!" object (dragged it in via the Inspector

    private float attackTimer = 0f; // live cooldown countdown, only this script uses it 
    private bool isAttacking = false; // true while the zombie is mid-attack (stops double attacks)

    void Start() //runs once when the game starts
    {
        if (warning != null) warning.SetActive(false); // hide the "!" at the start (!= null = "it exists")
    }

    void Update() // runs every frame
    {
        attackTimer -= Time.deltaTime; // count the cooldown down using real seconds
    }

    void OnCollisionStay2D(Collision2D collision) // runs every physics frame while touching something
    {
        if (isAttacking || attackTimer > 0f) return; // already attacking OR still resting? then stop here

        if (collision.gameObject.TryGetComponent(out Player_Health p)) // is the thing im affecting the 'MC'?
        {
            StartCoroutine(AttackRoutine(p)); // yes so start start the attack sequence
        }
    }
    IEnumerator AttackRoutine(Player_Health p) // the attack sequence (a coroutine, so it can pause)
    {
        isAttacking = true; // lock: no new attacks can start
        if (warning != null) warning.SetActive(true); // shows the "!"

        yield return new WaitForSeconds(windUpTime); // pauses here for 0.5s, then carry on

        if (warning != null) warning.SetActive(false); // hides the "!"

        if (p != null) // make sure the MC still exists (he might be dead lol)
        {
            StartCoroutine(FlashRed(p.gameObject)); // flashes the MC red
            p.TakeDamage(damage);        // hurts the MC using Aziz's function
        }

        attackTimer = attackCD;          // starts the rest time
        isAttacking = false;             // unlock: the zombie can attack again
    }

    IEnumerator FlashRed(GameObject target) // makes the target flash red for a moment
    {
        SpriteRenderer sr = target.GetComponent<SpriteRenderer>(); // grab the MC's picture component
        if (sr == null) yield break;     // no sprite found? quit this routine

        sr.color = Color.red;            // tint the MC red
        yield return new WaitForSeconds(0.15f);        // keep it red for 0.15s

        if (sr != null) sr.color = Color.white;        // back to normal (white = no tint)
    }
}