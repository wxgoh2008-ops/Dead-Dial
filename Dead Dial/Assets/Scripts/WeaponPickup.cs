using UnityEngine; // Unity's basic tools
using UnityEngine.InputSystem; // lets us read the F key

public class WeaponPickup : MonoBehaviour // sits on the pickup object
{
    public WeaponData weapon; // the weapon asset (WaterPipe)
    public Vector2 handOffset = new Vector2(0.35f, -0.2f); // where the hand is, from the MC's centre
    public float heldScale = 0.7f; // smaller when held
    private PlayerCombat nearbyPlayer; // the player near it or holding it
    private bool isHeld = false; // true after pickup
    private float side = 1f; // 1 = right, -1 = left

    void OnTriggerEnter2D(Collider2D other) // something walked into the trigger
    {
        if (!isHeld && other.TryGetComponent(out PlayerCombat combat)) nearbyPlayer = combat; // remember the player
    }

    void OnTriggerExit2D(Collider2D other) // something walked out
    {
        if (!isHeld && other.TryGetComponent(out PlayerCombat combat)) nearbyPlayer = null; // forget the player
    }

    void Update() // runs every frame
    {
        if (isHeld || nearbyPlayer == null || Keyboard.current == null) return; // nothing to pick up
        if (Keyboard.current.fKey.wasPressedThisFrame) // F was just pressed
        {
            nearbyPlayer.AtkDMG = weapon.damage; // weapon's damage
            nearbyPlayer.AtkCD = weapon.attackCooldown; // weapon's cooldown
            nearbyPlayer.attackRange = weapon.range; // weapon's range
            Debug.Log("Picked up " + weapon.weaponName); // confirm in the Console
            isHeld = true; // now holding it
            transform.localScale *= heldScale; // shrink it
        }
    }

    void LateUpdate() // runs after the player has moved
    {
        if (!isHeld || nearbyPlayer == null) return; // only when held

        float aimX = nearbyPlayer.direction.AimDir.x; // which way the player faces
        if (aimX > 0.1f) side = 1f; // right
        if (aimX < -0.1f) side = -1f; // left

        transform.position = nearbyPlayer.transform.position + new Vector3(handOffset.x * side, handOffset.y, 0f); // follow the hand

        SpriteRenderer weaponSprite = GetComponent<SpriteRenderer>(); // weapon picture
        SpriteRenderer playerSprite = nearbyPlayer.GetComponent<SpriteRenderer>(); // player picture
        weaponSprite.flipX = side > 0f; // mirror to match the side
        weaponSprite.sortingLayerID = playerSprite.sortingLayerID; // same layer as the player
        weaponSprite.sortingOrder = playerSprite.sortingOrder + 1; // draw in front
    }

    void OnGUI() // simple on-screen UI
    {
        if (isHeld || nearbyPlayer == null || Camera.main == null) return; // only before pickup

        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 0.8f); // spot above the pipe
        Rect box = new Rect(screenPos.x - 30, Screen.height - screenPos.y - 20, 60, 40); // box position and size
        GUI.Box(box, "[F]"); // show [F]
    }
}