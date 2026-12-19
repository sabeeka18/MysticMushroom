using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("EndlessRunner");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}