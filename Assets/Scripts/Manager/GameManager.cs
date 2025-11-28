using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // 1. Private Static Field (The Singleton Instance)
    public static GameManager _instance;
    // 2. Public Static Property (Global Access Point)
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("GameManager instance is null! Is it in the scene?");
            }
            return _instance;
        }
    }

    [Header("Game State")]
    public Player player;
    public bool isGamePaused = false;

    [Header("UI Game")]
    public GameObject pauseMenuUI;
    public GameObject settingsMenuUI;
    public Slider HPBar;

    [Header("Death Screen")]
    public GameObject deathScreenUI;
    public AudioClip DeathSoundEffect;

    [Header("Time & Day Cycle")]
    public float timeLimitPerDay = 20f;
    public float currentTime = 0f;
    public int currentDay = 1;
    public TextMeshProUGUI dayText;

    public string mainMenuSceneName = "MainMenu";
    public GameObject gameCanvasRoot;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("GameManager Singleton Initialized.");
        }
        else if (_instance != this)
        {
            if (SceneManager.GetActiveScene().name == "MainMenu" || SceneManager.GetActiveScene().name == mainMenuSceneName)
            {
                Debug.Log("Duplicate GameManager found in MainMenu or exiting to MainMenu. Destroying self.");
            }
            else
            {
                Debug.Log("Duplicate GameManager found. Destroying self.");
            }
            Destroy(gameObject);
            return;
        }
    }

    // ------------------- Singleton Functionality -------------------
    public void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        if (HPBar != null)
        {
            HPBar.maxValue = maxHealth;
            HPBar.value = currentHealth;
            Debug.Log($"Health updated: {currentHealth}/{maxHealth}");
        }
        else
        {
            Debug.LogWarning("HPBar reference is missing in GameManager.");
        }
    }
    public void ResumeGame()
    {
        isGamePaused = false;
        Time.timeScale = 1f;

        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
        if (settingsMenuUI != null) 
        {
            settingsMenuUI.SetActive(false);
        }
 
        if (SoundManager.Instance != null)
        {
            if (SoundManager.Instance.musicSource != null && !SoundManager.Instance.musicSource.isPlaying)
            {
                SoundManager.Instance.PlayMusic(SoundManager.Instance.defaultBackgroundMusic);
            }
        }
        Debug.Log("Game Resumed.");
    }

    public void OpenSettings() 
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
        if (settingsMenuUI != null)
        {
            settingsMenuUI.SetActive(true);
        }

        Debug.Log("Settings Opened.");
    }

    public void CloseSettings()
    {
        if (settingsMenuUI != null)
        {
            settingsMenuUI.SetActive(false);
        }
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(true);
        }
        Debug.Log("Settings Closed. Back to Pause Menu.");
    }

    public void ExitToMainMenu()
    {
        if (gameCanvasRoot != null)
        {

            Destroy(gameCanvasRoot);
            Debug.Log("Destroyed Game Level Canvas before exiting.");
        }
        else if (pauseMenuUI != null && pauseMenuUI.transform.parent != null)
        {
            Destroy(pauseMenuUI.transform.root.gameObject);
        }


        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayDefaultButtonClick();
        }

        SceneManager.LoadScene(mainMenuSceneName);
        Debug.Log($"Exiting to Main Menu Scene: {mainMenuSceneName}");
    }

    public void TogglePause()
    {
        if (deathScreenUI != null && deathScreenUI.activeSelf)
        {
            return;
        }

        if (isGamePaused)
        {
            ResumeGame();
        }

        else
        {
            isGamePaused = true;
            Time.timeScale = 0f;

            if (pauseMenuUI != null)
            {
                pauseMenuUI.SetActive(true);
            }
            Debug.Log("Game Paused: true");
        }
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        if (!isGamePaused)
        {
            currentTime += Time.deltaTime;

            if (currentTime >= timeLimitPerDay)
            {
                EndDay();
            }
            UpdateDayUI();
        }
    }

    public void EndDay()
    {
        currentTime = 0f;
        currentDay++;
        Debug.Log($"New Day! Welcome to Day {currentDay}");
    }

    private void UpdateDayUI()
    {
        if (dayText != null)
        {
            dayText.text = $"Day {currentDay}\nTime: {Mathf.FloorToInt(currentTime)}s / {timeLimitPerDay}s";
        }
    }

    public void ShowDeathScreen()
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
        if (deathScreenUI != null)
        {
            deathScreenUI.SetActive(true);
        }
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopAllMusicAndSFX();
        }

        if (DeathSoundEffect != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayOneShotIgnoringTimeScale(DeathSoundEffect);
            Debug.Log($"Playing Death Screen sound: {DeathSoundEffect.name}");
        }

        Time.timeScale = 0f;
        isGamePaused = true;
        Debug.Log("Player has died. Showing Death Screen.");
    }


    public void ToggleMusic()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.ToggleMusic();
            SoundManager.Instance.PlayDefaultButtonClick();
        }
    }

    public void ToggleSFX()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.ToggleSFX();
            SoundManager.Instance.PlayDefaultButtonClick();
        }
    }
}
