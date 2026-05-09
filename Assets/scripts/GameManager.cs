using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool isPaused = false;

    [Header("UI Elements")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI coinText;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Settings")]
    public float timeLimit = 90f;

    [Header("Coins System")]
    public int coinsCollected = 0;
    public int coinsRequired = 5;
    public GameObject exitDoor;

    private float currentTime;
    public bool gameActive = true;
    private int currentLevel = 1;

    public void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    public void Start()
    {
        currentTime = timeLimit;
        winPanel.SetActive(false);
        losePanel.SetActive(false);

        // جيب رقم الليفل من الـ Scene Index
        currentLevel = SceneManager.GetActiveScene().buildIndex;
        levelText.text = "Level : " + currentLevel;

        UpdateCoinUI();
    }
    public void Update()
    {
        if (!gameActive) return;
        if (isPaused) return; // ← زودي دي

        currentTime -= Time.deltaTime;
        UpdateTimerUI();

        if (currentTime <= 0)
        {
            currentTime = 0;
            Lose();
        }
    }

    void UpdateTimerUI()
    {
        int seconds = Mathf.CeilToInt(currentTime);
        timerText.text = "Time : " + seconds;

        if (currentTime <= 10f)
            timerText.color = Color.red;
        else
            timerText.color = new Color(1f, 0.84f, 0f); // دهبي
    }

    // 🎯 جمع الكوين
    public void CollectCoin()
    {
        coinsCollected++;
        UpdateCoinUI();

        StartCoroutine(CoinEffect());

        if (coinsCollected >= coinsRequired)
        {
            OpenExit();
        }
    }

    void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = "Coins: " + coinsCollected + "/" + coinsRequired;
    }

    // 🔓 فتح الباب
    void OpenExit()
    {
        exitDoor.GetComponent<MeshRenderer>().enabled = false;
    }

    // ✅ شرط الفوز
    public bool CanWin()
    {
        return coinsCollected >= coinsRequired;
    }

    public void Win()
    {
        gameActive = false;

        AudioManager.instance.musicSource.Stop(); // 🔥 وقف الموسيقى
        AudioManager.instance.PlaySFX(AudioManager.instance.win);

        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Lose()
    {
        gameActive = false;
        AudioManager.instance.StopAllSounds();
        AudioManager.instance.PlaySFX(AudioManager.instance.lose);
        losePanel.SetActive(true);
        StartCoroutine(FreezeAfterDelay());
    }

    IEnumerator FreezeAfterDelay()
    {
        yield return new WaitForSecondsRealtime(2f); // استنى الصوت يخلص
        Time.timeScale = 0f;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        StartCoroutine(RestartCoroutine());
    }

    IEnumerator RestartCoroutine()
    {
        AudioManager.instance.StopAllSounds();

        yield return new WaitForSecondsRealtime(0.1f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        yield return null;

        AudioManager.instance.PlayMusic(AudioManager.instance.background);
    }
    public void NextLevel()
    {
        Time.timeScale = 1f;
        AudioManager.instance.StopAllSounds();
        AudioManager.instance.PlayMusic(AudioManager.instance.background);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    
    IEnumerator CoinEffect()
    {
        AudioManager.instance.musicSource.volume = 0.2f;

        AudioManager.instance.PlaySFX(AudioManager.instance.coin);

        yield return new WaitForSeconds(0.3f);

        AudioManager.instance.musicSource.volume = 0.5f;
    }
}