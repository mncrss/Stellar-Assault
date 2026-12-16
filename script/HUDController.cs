using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI livesTextP2;

    private bool twoPlayers;

    void Start()
    {
        twoPlayers = GameSettings.GetPlayerCount() == 2;
        livesTextP2.gameObject.SetActive(twoPlayers);

        GameManager gm = GameManager.Instance;
        gm.OnScoreChanged += UpdateScore;
        gm.OnLivesChanged += UpdateLives;

        UpdateScore(gm.Score);

        foreach (PlayerController p in FindObjectsByType<PlayerController>())
        {
            UpdateLives(p.playerIndex, p.lives);
        }
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -= UpdateScore;
            GameManager.Instance.OnLivesChanged -= UpdateLives;
        }
    }

    void UpdateScore(int value)
    {
        scoreText.text = "Score: " + value.ToPaddedString(6);
    }

    void UpdateLives(int playerIndex, int value)
    {
        TextMeshProUGUI target = (playerIndex == 0) ? livesText : livesTextP2;
        string label = twoPlayers ? "P" + (playerIndex + 1) + " Lives: " : "Lives: ";
        target.text = label + value;
    }
}