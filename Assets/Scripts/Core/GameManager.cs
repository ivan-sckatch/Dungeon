using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    private Health playerHealth;
    private UIHud uiHud;
    private GameObject pausePanel;

    private bool isPaused;
    private bool isGameEnded;
    private float scoreTime;
    private int killScore;
    public int KillScore => killScore;

    public void AddKillScore(int amount)
    {
        if (amount <= 0) return;
        killScore += amount;
        if (uiHud != null) uiHud.SetKillScore(killScore);
    }
    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;

        // На старте — нормализуем состояние
        Time.timeScale = 1f;
        isPaused = false;
        isGameEnded = false;
        scoreTime = 0f;
    }

    private void OnDestroy()
    {
        if (I == this) I = null;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        UnsubscribePlayer();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Всегда возвращаем время при смене сцены
        Time.timeScale = 1f;
        isPaused = false;

        if (scene.name == "Game")
        {
            // Новый заход в игру — сброс состояния
            isGameEnded = false;
            scoreTime = 0f;
            killScore = 0;


            // Перебинд всего из активной сцены
            RebindGameScene();

            // Спрячем паузу на всякий случай
            if (pausePanel != null) pausePanel.SetActive(false);
            if (uiHud != null) uiHud.SetScore(0f);
        }
        else
        {
            // На других сценах паузу держим выключенной
            if (pausePanel != null) pausePanel.SetActive(false);
        }
    }

    private void Update()
    {
        // Esc обрабатываем только в Game
        if (SceneManager.GetActiveScene().name != "Game") return;
        if (isGameEnded) return;

        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();

        if (!isPaused)
        {
            scoreTime += Time.deltaTime;
            if (uiHud != null) uiHud.SetScore(scoreTime);
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        // Если ссылка потерялась — найдём заново прямо сейчас
        if (pausePanel == null)
            pausePanel = FindPausePanelInActiveSceneEvenIfInactive();

        if (pausePanel == null)
        {
            Debug.LogError("[GameManager] PausePanel still not found in active scene (name must be 'PausePanel').");
            return;
        }

        pausePanel.SetActive(isPaused);

        // Поднимаем панель поверх остальных UI
        pausePanel.transform.SetAsLastSibling();

        // Жёсткая диагностика (помогает сразу понять, включилась ли реально и где она живёт)
        Debug.Log($"[GameManager] PausePanel setActive({isPaused}). activeSelf={pausePanel.activeSelf}, scene={pausePanel.scene.name}, id={pausePanel.GetInstanceID()}");
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel == null)
            pausePanel = FindPausePanelInActiveSceneEvenIfInactive();

        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void RebindGameScene()
    {
        UnsubscribePlayer();

        // Player
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerHealth = playerObj.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.OnDied += HandlePlayerDied;
            }
            else
            {
                Debug.LogWarning("[GameManager] Player found but Health component missing.");
            }
        }
        else
        {
            Debug.LogWarning("[GameManager] Player not found by tag 'Player'.");
        }
        if (uiHud != null) uiHud.SetKillScore(killScore);


        // UIHud (ищем даже если выключен)
        uiHud = FindFirstObjectByType<UIHud>(FindObjectsInactive.Include);
        if (uiHud == null)
            Debug.LogWarning("[GameManager] UIHud not found in Game scene.");

        // PausePanel (по имени, даже если выключена, и только в активной сцене)
        pausePanel = FindPausePanelInActiveSceneEvenIfInactive();
        if (pausePanel == null)
            Debug.LogWarning("[GameManager] PausePanel not found by name 'PausePanel' in ACTIVE Game scene.");
    }

    private GameObject FindPausePanelInActiveSceneEvenIfInactive()
    {
        var activeScene = SceneManager.GetActiveScene();

        // Ищем среди всех трансформов, включая неактивные
        var allTransforms = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        for (int i = 0; i < allTransforms.Length; i++)
        {
            var t = allTransforms[i];
            if (t == null) continue;

            if (t.name == "PausePanel" && t.gameObject.scene == activeScene)
                return t.gameObject;
        }

        return null;
    }

    private void UnsubscribePlayer()
    {
        if (playerHealth != null)
            playerHealth.OnDied -= HandlePlayerDied;
    }

    private void HandlePlayerDied()
    {
        isGameEnded = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOver");
    }
}
