using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Required for restarting

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Settings")]
    public int scoreToWin = 30;
    public int maxHealth = 3;
    public float timeLimit = 60f;

    [Header("UI Elements")]
    public Text scoreText;
    public Text healthText;
    public Text timerText;
    
    [Header("Screens")]
    public GameObject gameOverScreen;
    public GameObject gameWonScreen;
    public Text endScoreText;

    private int currentScore = 0;
    private int currentHealth;
    private float timeRemaining;
    private bool isGamePlaying = false;

    private AudioSource audioSource;
    private AudioClip catchSound;
    private AudioClip damageSound;

    void Awake()
    {
        // Simple Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        catchSound = CreateBeep(800, 0.1f);
        damageSound = CreateBeep(150, 0.3f);

        if (scoreText != null) StyleText(scoreText);
        if (timerText != null) StyleText(timerText);
        if (healthText != null) StyleText(healthText);

        CreateRuntimeClouds();

        currentHealth = maxHealth;
        timeRemaining = timeLimit;
        isGamePlaying = true;
        
        // Ensure screens are hidden at start
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (gameWonScreen != null) gameWonScreen.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        if (isGamePlaying)
        {
            // Count down the timer
            timeRemaining -= Time.deltaTime;
            
            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                CheckWinCondition(); // Time's up, did we win?
            }
            
            UpdateTimerUI();
        }
    }

    public void AddScore()
    {
        if (audioSource != null) audioSource.PlayOneShot(catchSound);
        currentScore++;
        UpdateUI();
        
        if (currentScore >= scoreToWin)
        {
            GameWon();
        }
    }

    public void TakeDamage()
    {
        if (audioSource != null) audioSource.PlayOneShot(damageSound);
        currentHealth--;
        UpdateUI();

        if (currentHealth <= 0)
        {
            GameOver();
        }
    }

    private void CheckWinCondition()
    {
        // If time runs out, check if score is met
        if (currentScore >= scoreToWin)
        {
            GameWon();
        }
        else
        {
            // Ran out of time without reaching score
            GameOver();
        }
    }

    private void GameOver()
    {
        isGamePlaying = false;
        if (gameOverScreen != null) gameOverScreen.SetActive(true);
    }

    private void GameWon()
    {
        isGamePlaying = false;
        if (gameWonScreen != null) gameWonScreen.SetActive(true);
        if (endScoreText != null) endScoreText.text = "DROPS SAVED: " + currentScore;
    }

    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "PURE WATER: " + currentScore + " / " + scoreToWin;
        if (healthText != null) healthText.text = "INTEGRITY: " + currentHealth;
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            // Format time nicely
            int seconds = Mathf.FloorToInt(timeRemaining % 60);
            timerText.text = "TIME LEFT: " + seconds.ToString("00");
        }
    }

    public bool IsGamePlaying()
    {
        return isGamePlaying;
    }

    // UI Button functions
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void StyleText(UnityEngine.UI.Text txt)
    {
        txt.color = Color.white;
        if (txt.gameObject.GetComponent<UnityEngine.UI.Shadow>() == null)
        {
            UnityEngine.UI.Shadow shadow = txt.gameObject.AddComponent<UnityEngine.UI.Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.8f);
            shadow.effectDistance = new Vector2(2, -2);
        }
    }

    private void CreateRuntimeClouds()
    {
        if (GameObject.Find("RuntimeClouds") != null) return;
        
        GameObject cloudContainer = new GameObject("RuntimeClouds");
        Sprite realCloudSprite = CreateRealisticCloudSprite();
        
        if (realCloudSprite == null) return;
        
        // Beautiful realistic image-based clouds!
        CreateCloudPart(cloudContainer.transform, new Vector2(-4, 6.5f), new Vector2(1.5f, 1.5f), realCloudSprite, 0.9f);
        CreateCloudPart(cloudContainer.transform, new Vector2(0, 6.8f), new Vector2(2.2f, 2.2f), realCloudSprite, 1.0f);
        CreateCloudPart(cloudContainer.transform, new Vector2(4, 6.5f), new Vector2(1.5f, 1.5f), realCloudSprite, 0.9f);
        
        CreateCloudPart(cloudContainer.transform, new Vector2(-7, 6f), new Vector2(1.2f, 1.2f), realCloudSprite, 0.8f);
        CreateCloudPart(cloudContainer.transform, new Vector2(7, 6f), new Vector2(1.2f, 1.2f), realCloudSprite, 0.8f);
    }

    private Sprite CreateRealisticCloudSprite()
    {
        string path = Application.dataPath + "/Resources/RealCloud.png";
        if (!System.IO.File.Exists(path)) return null;

        byte[] fileData = System.IO.File.ReadAllBytes(path);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(fileData);

        Color[] pixels = tex.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
        {
            Color c = pixels[i];
            float brightness = Mathf.Max(c.r, c.g, c.b);
            pixels[i] = new Color(c.r, c.g, c.b, brightness);
        }
        tex.SetPixels(pixels);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
    }

    private void CreateCloudPart(Transform parent, Vector2 pos, Vector2 scale, Sprite sprite, float alphaMultiplier)
    {
        GameObject part = new GameObject("CloudPart");
        part.transform.SetParent(parent);
        part.transform.position = new Vector3(pos.x, pos.y, 0);
        part.transform.localScale = new Vector3(scale.x, scale.y, 1);
        SpriteRenderer sr = part.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        // Soft white with a very slight pure blue tint
        sr.color = new Color(0.95f, 0.98f, 1f, 0.9f * alphaMultiplier);
        sr.sortingOrder = -10; 
    }

    private AudioClip CreateBeep(float frequency, float duration)
    {
        int sampleRate = 44100;
        int samples = (int)(sampleRate * duration);
        AudioClip clip = AudioClip.Create("Beep", samples, 1, sampleRate, false);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float fade = 1.0f - t; 
            data[i] = Mathf.Sin(2 * Mathf.PI * frequency * i / sampleRate) * fade;
        }
        clip.SetData(data, 0);
        return clip;
    }
}
