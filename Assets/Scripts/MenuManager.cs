using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

        public void PlayStartGame(int levels)
    {
        SceneManager.LoadScene($"Level{levels}"); // Load the game scene when the "Start Game" button is clicked
    }


    public void StartGameMenu()
    {
        SceneManager.LoadScene("SelectLevel"); // Load the game scene when the "Start Game" button is clicked
    }


    public void goToCredits()
    {
        SceneManager.LoadScene("Credits"); // Load the game scene when the "Return to Menu" button is clicked
    }

    public void goToSettings()
    {
        SceneManager.LoadScene("Settings"); // Load the game scene when the "Return to Menu" button is clicked
    }

    public void QuitGame()
    {
        Application.Quit(); // Quit the application when the "Quit" button is clicked
    }


}
