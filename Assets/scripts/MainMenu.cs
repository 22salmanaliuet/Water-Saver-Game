using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        // Load the scene named "Game" (Ensure you name your gameplay scene "Game")
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        // Quits the application (only works in a built executable, not the Unity Editor)
        Debug.Log("QUIT GAME");
        Application.Quit();
    }
}
