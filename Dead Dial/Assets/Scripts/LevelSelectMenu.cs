using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectMenu : MonoBehaviour
{
    public Button[] levelButtons;

    void Start()
    {
        int highestUnlocked = PlayerPrefs.GetInt("HighestUnlocked", 1);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;
            levelButtons[i].interactable = levelNumber <= highestUnlocked;
            levelButtons[i].onClick.AddListener(() => LoadLevel(levelNumber));
        }
    }
    void LoadLevel(int levelNumber)
    {
        SceneManager.LoadScene("Level" + levelNumber);
    }
    
    public void BackToMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}