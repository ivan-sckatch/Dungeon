using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIHud : MonoBehaviour
{
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text scoreText;      // время
    [SerializeField] private TMP_Text killScoreText;  // очки за убийства

    [Header("Auto-bind")]
    [SerializeField] private Health playerHealth;

    private void Start()
    {
        if (playerHealth == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerHealth = player.GetComponent<Health>();
        }

        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += HandleHpChanged;
            HandleHpChanged(playerHealth.CurrentHp, playerHealth.MaxHp);
        }

        SetScore(0f);
        SetKillScore(0);
    }

    private void HandleHpChanged(float current, float max)
    {
        if (hpSlider == null) return;
        hpSlider.minValue = 0f;
        hpSlider.maxValue = max;
        hpSlider.value = current;
    }

    public void SetScore(float scoreSeconds)
    {
        if (scoreText == null) return;
        int s = Mathf.FloorToInt(scoreSeconds);
        scoreText.text = $"Time: {s}";
    }

    public void SetKillScore(int score)
    {
        if (killScoreText == null) return;
        killScoreText.text = $"Kills: {score}";
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= HandleHpChanged;
    }
}
