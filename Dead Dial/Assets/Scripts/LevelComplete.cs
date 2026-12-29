using UnityEngine; // gives us MonoBehaviour, PlayerPrefs and Debug
using UnityEngine.SceneManagement; // gives us SceneManager so we can load scenes

public class LevelComplete : MonoBehaviour // this script goes on an empty object in each level
{
    public int levelNumber = 1; // which level this scene is (change it in the Inspector)
    public float delayBeforeExit = 2f; // seconds to wait after the last enemy dies before leaving
    private bool finished = false; // becomes true once the level is complete, so we only do it once

    void Update() // runs every frame
    {
        if (finished) return; // already completed, so stop checking

        EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None); // collect every active enemy in the scene
        if (enemies.Length == 0) // are there zero enemies left?
        {
            finished = true; // remember, so this block only runs once
            int highest = PlayerPrefs.GetInt("HighestUnlocked", 1); // read the saved highest unlocked level (1 if nothing saved)
            if (levelNumber + 1 > highest) // is the next level not unlocked yet?
            {
                PlayerPrefs.SetInt("HighestUnlocked", levelNumber + 1); // unlock the next level
                PlayerPrefs.Save(); // write it to disk
            }
            Debug.Log("Level " + levelNumber + " complete!"); // print to the Console so we can test it
            Invoke("GoToLevelSelect", delayBeforeExit); // call GoToLevelSelect after the delay
        }
    }

    void GoToLevelSelect() // runs after the delay
    {
        SceneManager.LoadScene("LevelSelect"); // go back to the Level Select screen
    }
}