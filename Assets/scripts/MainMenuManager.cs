using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(1); // Level 1
    }
    public void QuitGame()
    {
         #if UNITY_EDITOR
           UnityEditor.EditorApplication.isPlaying = false;
         #else
           Application.Quit();
         #endif
    }
    public void ToggleMute()
    {
        AudioManager.instance.ToggleMute();
    }
}