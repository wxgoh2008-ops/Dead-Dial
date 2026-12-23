using UnityEngine; // Unity's basic tools
using UnityEngine.InputSystem; // lets us read the E key

public class WeaponPickup : MonoBehaviour // sits on the pickup object
{
    public WeaponData weapon; // the weapon asset (WaterPipe)
    private PlayerCombat nearbyPlayer; // the player standing on it, or null (nobody)

    void OnTriggerEnter2D(Collider2D other) // something walked into the trigger
    {
        if (other.TryGetComponent(out PlayerCombat combat)) nearbyPlayer = combat; // if it's the player, remember them
    }

    void OnTriggerExit2D(Collider2D other) // something walked out
    {
        if (other.TryGetComponent(out PlayerCombat combat)) nearbyPlayer = null; // if it's the player, forget them
    }

    void Update() // runs every frame
    {
        if (nearbyPlayer == null || Keyboard.current == null) return; // no player or no keyboard, so stop
        if (Keyboard.current.eKey.wasPressedThisFrame) // E was just pressed
        {
            nearbyPlayer.AtkDMG = weapon.damage; // give the player the weapon's damage
            nearbyPlayer.AtkCD = weapon.attackCooldown; // and its cooldown
            nearbyPlayer.attackRange = weapon.range; // and its range
            Debug.Log("Picked up " + weapon.weaponName); // confirm in the Console
            Destroy(gameObject); // remove the pickup
        }
    }

    void OnGUI() // Unity calls this to draw simple on-screen UI
    {
        if (nearbyPlayer == null || Camera.main == null) return; // only show when the player is on it

        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 0.8f); // turn the spot above the pipe into screen pixels
        Rect box = new Rect(screenPos.x - 30, Screen.height - screenPos.y - 20, 60, 40); // left, top, width, height (GUI counts y from the top)
        GUI.Box(box, "[E]"); // draw a small box with [E] in it
    }
}