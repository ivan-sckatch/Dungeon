using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseUI : MonoBehaviour
{
    public void OnResumeClicked()
    {
        if (GameManager.I != null)
            GameManager.I.Resume();
        else
        {
            // запасной вариант на случай, если GM почему-то отсутствует
            Time.timeScale = 1f;
            gameObject.SetActive(false);
        }
    }

    public void OnMainMenuClicked()
    {
        Time.timeScale = 1f;
        if (GameManager.I != null) GameManager.I.Resume(); // сбросит isPaused и спрячется
        SceneManager.LoadScene("MainMenu");
    }
}
