using UnityEngine;                       // Unity's basic tools
using UnityEngine.UI;                    // gives the Button type
using UnityEngine.SceneManagement;       // gives us SceneManager (basically changing scenes)

public class LevelSelectMenu : MonoBehaviour // sits on LevelSelectManager
{
    public Button[] levelButtons;        // list [] of the 6 level buttons, filled in the Inspector

    void Start()                         // runs once when the scene opens
    {
        int highestUnlocked = PlayerPrefs.GetInt("HighestUnlocked", 1); // read saved progress, default 1

        for (int i = 0; i < levelButtons.Length; i++) // loop: i = 0,1,2... up to 5 (Length = 6)
        {
            int levelNumber = i + 1;     // list starts at 0 but levels start at 1, so add 1
            levelButtons[i].interactable = levelNumber <= highestUnlocked; // clickable only if unlocked (<= = "less than or equal")
            levelButtons[i].onClick.AddListener(() => LoadLevel(levelNumber)); // when clicked, run LoadLevel (=> means "do this")
        }
    }

    void LoadLevel(int levelNumber)      // opens the chosen level
    {
        SceneManager.LoadScene("Level" + levelNumber); // "Level" + 3 = "Level3", then load that scene
    }

    public void BackToMenu()             // public so the Back button's OnClick can call it
    {
        SceneManager.LoadScene("Main Menu"); // go back to the main menu scene
    }
}