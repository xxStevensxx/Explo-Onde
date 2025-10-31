using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }

    void Restart() 
    {
        //Patoun.ResetEvent();
        //BeatsSpawner.ResetEvent();
        SceneManager.LoadScene("Game");
    }

    void QuitGame()
    {
        Application.Quit();
    }
}
