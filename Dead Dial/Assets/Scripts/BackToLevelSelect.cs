using UnityEngine; // gives us MonoBehaviour
using UnityEngine.InputSystem; // gives us Keyboard
using UnityEngine.SceneManagement; // gives us SceneManager

public class BackToLevelSelect : MonoBehaviour // goes on LevelManager
{
    void Update() // runs every frame
    {
        if (Keyboard.current == null) return; // no keyboard, do nothing

        if (Keyboard.current.escapeKey.wasPressedThisFrame) // was Esc just pressed?
        {
            SceneManager.LoadScene("LevelSelect"); // go to Level Select
        }
    }
}