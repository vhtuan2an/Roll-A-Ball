using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float timeLimit = 60f;
    public TextMeshProUGUI timerText;
    public GameObject gameOverText;

    [Header("Audio")]
    public AudioClip timeUpSound;
    private AudioSource audioSource;
    public AudioSource backgroundMusicSource;
    
    private float currentTime;
    private bool isGameOver = false;
    private PlayerController playerController;
    private float originalForce;
    
    void Start()
    {
        currentTime = timeLimit;
        playerController = FindObjectOfType<PlayerController>();
        audioSource = GetComponent<AudioSource>();
        
        if (playerController != null)
        {
            originalForce = playerController.force;
        }
        
        if (gameOverText != null)
        {
            gameOverText.SetActive(false);
        }
    }
    
    void Update()
    {
        if (isGameOver) return;
        
        currentTime -= Time.deltaTime;
        
        if (currentTime <= 0)
        {
            currentTime = 0;
            GameOver();
        }
        
        UpdateTimerDisplay();
    }
    
    void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            
            // Đổi màu khi còn ít thời gian
            if (currentTime <= 10f)
            {
                timerText.color = Color.red;
            }
            else if (currentTime <= 30f)
            {
                timerText.color = Color.yellow;
            }
            else
            {
                timerText.color = Color.white;
            }
            
            timerText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
        }
    }
    
    void GameOver()
    {
        isGameOver = true;
        
        // Ngừng nhạc nền
        backgroundMusicSource.Stop();
        
        // Phát âm thanh time up
        if (timeUpSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(timeUpSound);
        }
        
        if (gameOverText != null)
        {
            gameOverText.SetActive(true);
            gameOverText.GetComponent<TextMeshProUGUI>().text = "Time's Up!";
        }
        
        // Ẩn player và dừng chuyển động
        if (playerController != null)
        {
            playerController.force = 0;
            
            Rigidbody rb = playerController.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            
            MeshRenderer meshRenderer = playerController.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderer.enabled = false;
            }
        }
        
        Debug.Log("Game Over - Time's Up!");
    }
    
    public void StopTimer()
    {
        isGameOver = true;
    }
    
    public void ResetTimer()
    {
        currentTime = timeLimit;
        isGameOver = false;
        
        if (gameOverText != null)
        {
            gameOverText.SetActive(false);
        }
        
        if (playerController != null)
        {
            playerController.force = originalForce;
        }
        
        if (timerText != null)
        {
            timerText.color = Color.white;
        }
    }
}