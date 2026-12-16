using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameObject gameOverPanel;

    public delegate void IntChangedHandler(int value);
    public delegate void LivesChangedHandler(int playerIndex, int lives);

    public event IntChangedHandler OnScoreChanged;
    public event LivesChangedHandler OnLivesChanged;

    private int score = 0;
    private int playersAlive;

    public GameState CurrentState { get; private set; } = GameState.Playing;

    public float checkpointInterval = 20f;
    private float checkpointTimer = 0f;
    private SaveSystem saveSystem = new SaveSystem();

    public GameObject pausePanel;

    public TextMeshProUGUI countdownText;
    public float countdownSeconds = 3f;
    private float countdownLeft;

    public int Score
    {
        get { return score; }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        GameSettings.ApplySavedSettings();
        playersAlive = GameSettings.GetPlayerCount();
        if (GameSettings.IsLoadRequested() && saveSystem.HasSave())
        {
            ApplySave(saveSystem.Load());
        }
        GameSettings.SetLoadRequested(false);
        StartCountdown();
        UpdateScoreText();
    }

    void SetState(GameState newState)
    {
        CurrentState = newState;

        switch (newState)
        {
            case GameState.Playing:
                Time.timeScale = 1f;
                gameOverPanel.SetActive(false);
                pausePanel.SetActive(false);
                break;
            case GameState.Paused:
                Time.timeScale = 0f;
                pausePanel.SetActive(true);
                break;
            case GameState.GameOver:
                Time.timeScale = 0f;
                pausePanel.SetActive(false);
                gameOverPanel.SetActive(true);
                LeaderboardStorage.TryAddScore(score);
                saveSystem.Delete();
                break;
            case GameState.Countdown:
                Time.timeScale = 0f;
                gameOverPanel.SetActive(false);
                pausePanel.SetActive(false);
                break;
        }
    }

    void StartCountdown()
    {
        countdownLeft = countdownSeconds;
        countdownText.gameObject.SetActive(true);
        SetState(GameState.Countdown);
    }

    void HandleCountdown()
    {
        countdownLeft -= Time.unscaledDeltaTime;

        if (countdownLeft > 0f)
        {
            countdownText.text = Mathf.CeilToInt(countdownLeft).ToString();

            float frac = countdownLeft - Mathf.Floor(countdownLeft);
            countdownText.transform.localScale = Vector3.one * (0.8f + frac * 0.4f);
        }
        else
        {
            countdownText.gameObject.SetActive(false);
            SetState(GameState.Playing);
        }
    }

    public void TogglePause()
    {
        if (CurrentState == GameState.Playing)
        {
            SetState(GameState.Paused);
        }
        else if (CurrentState == GameState.Paused)
        {
            SetState(GameState.Playing);
        }
    }

    public void AddScore(int points)
    {
        if (CurrentState != GameState.Playing) return;
        score += points;
        UpdateScoreText();
    }

    public void LoseLife(PlayerController hitPlayer)
    {
        if (CurrentState != GameState.Playing) return;
        if (hitPlayer == null) return;
        if (hitPlayer.isShielded || hitPlayer.isInvulnerable) return;

        hitPlayer.lives--;
        if (OnLivesChanged != null) OnLivesChanged(hitPlayer.playerIndex, hitPlayer.lives);

        if (hitPlayer.lives <= 0)
        {
            hitPlayer.Die();
            playersAlive--;

            if (playersAlive <= 0)
            {
                SetState(GameState.GameOver);
            }
        }
        else
        {
            hitPlayer.StartHitInvulnerability();
        }
    }

    public void AddLife(PlayerController player)
    {
        if (CurrentState != GameState.Playing || player == null) return;

        if (player.lives >= player.maxLives)
        {
            AddScore(50);
            return;
        }

        player.lives++;
        if (OnLivesChanged != null) OnLivesChanged(player.playerIndex, player.lives);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void UpdateScoreText()
    {
        if (OnScoreChanged != null) OnScoreChanged(score);
    }

    void Update()
    {
        if (CurrentState == GameState.Countdown)
        {
            HandleCountdown();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape)) TogglePause();

        if (CurrentState != GameState.Playing) return;

        checkpointTimer += Time.deltaTime;
        if (checkpointTimer >= checkpointInterval)
        {
            checkpointTimer = 0f;
            SaveCheckpoint();
        }
    }

    void SaveCheckpoint()
    {
        SaveData data = new SaveData();
        data.score = score;
        data.playerCount = GameSettings.GetPlayerCount();

        foreach (PlayerController p in FindObjectsByType<PlayerController>())
        {
            if (p.playerIndex == 0) data.lives0 = p.lives;
            else data.lives1 = p.lives;
        }

        EnemySpawner spawner = FindAnyObjectByType<EnemySpawner>();
        if (spawner != null) data.spawnInterval = spawner.currentSpawnInterval;

        saveSystem.Save(data);
    }

    void ApplySave(SaveData data)
    {
        score = data.score;

        foreach (PlayerController p in FindObjectsByType<PlayerController>())
        {
            p.lives = (p.playerIndex == 0) ? data.lives0 : data.lives1;
            if (OnLivesChanged != null) OnLivesChanged(p.playerIndex, p.lives);

            if (p.lives <= 0)
            {
                p.gameObject.SetActive(false);
                playersAlive--;
            }
        }

        EnemySpawner spawner = FindAnyObjectByType<EnemySpawner>();
        if (spawner != null) spawner.currentSpawnInterval = data.spawnInterval;
    }

    public void SaveAndGoToMenu()
    {
        if (CurrentState != GameState.GameOver)
        {
            SaveCheckpoint();
        }
        GoToMenu();
    }
}