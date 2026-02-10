using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public void Play()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        // Останавливает Play Mode в редакторе
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Закрывает приложение в билде
        Application.Quit();
#endif
    }
}
