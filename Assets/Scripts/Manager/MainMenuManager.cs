using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("หน้าต่าง Settings UI ทั้งหมด")]
    public GameObject settingsMenuUI;

    [Header("Scene Settings")]
    [Tooltip("ชื่อ Scene ที่เป็น Level เกม (เช่น 'GameLevel')")]
    public string gameSceneName = "GameLevel";

    private void Start()
    {
        if (GameManager._instance != null) 
        {
            if (GameManager._instance.gameObject != this.gameObject)
            {
                Destroy(GameManager._instance.gameObject);
                GameManager._instance = null;
                Debug.Log("Destroyed redundant GameManager instance upon entering Main Menu.");
            }
        }


        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (settingsMenuUI != null)
        {
            settingsMenuUI.SetActive(false);
        }

        if (SoundManager.Instance != null && SoundManager.Instance.musicSource != null)
        {
            if (!SoundManager.Instance.musicSource.isPlaying)
            {
                SoundManager.Instance.PlayMusic(SoundManager.Instance.defaultBackgroundMusic);
            }
        }
    }

    // ------------------- Main Menu Functionality -------------------

    public void PlayGame()
    {
        if (string.IsNullOrEmpty(gameSceneName))
        {
            Debug.LogError("Game Scene Name is not set in MainMenuManager!");
            return;
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayDefaultButtonClick();
        }
        Destroy(gameObject);
        SceneManager.LoadScene(gameSceneName);
        Debug.Log($"Loading Game Scene: {gameSceneName}");
    }
    public void OpenSettings()
    {
        if (settingsMenuUI != null)
        {
            settingsMenuUI.SetActive(true);
            Debug.Log("Settings Opened.");
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayDefaultButtonClick();
        }
    }

    public void CloseSettings()
    {
        if (settingsMenuUI != null)
        {
            settingsMenuUI.SetActive(false);
            Debug.Log("Settings Closed. Back to Main Menu.");
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayDefaultButtonClick();
        }
    }

    // ------------------- Sound Toggles -------------------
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
        }
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Application Quit.");
    }
}
