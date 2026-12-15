using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("LevelSelect");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
