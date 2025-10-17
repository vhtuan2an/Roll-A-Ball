using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private int count;
    private int totalPickUps;
    public float force = 10f;
    private Vector2 movementInput;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    
    [Header("Respawn Settings")]
    public Transform spawnPoint;
    public float fallThreshold = -5f;

    [Header("Audio")]
    public AudioSource backgroundMusic;
    public AudioClip pickUpSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    private AudioSource audioSource;
    
    [Header("Damping Settings")]
    public float linearDamping = 0.5f;
    public float angularDamping = 0.5f;
    
    [Header("Jump Settings")]
    public float jumpForce = 5f;
    public bool allowDoubleJump = false;
    private int jumpCount = 0;
    private bool isGrounded = false;
    
    [Header("Dash Settings")]
    public float dashForce = 15f;
    public float dashCooldown = 1f;
    private float dashCooldownTimer = 0f;
    
    // Thêm biến để track trạng thái game
    private bool isGameActive = true;
    private float originalForce;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = linearDamping;
        rb.angularDamping = angularDamping;
        
        audioSource = GetComponent<AudioSource>();
        originalForce = force;
        
        // Save spawn point if not set
        if (spawnPoint == null)
        {
            GameObject spawnObj = new GameObject("SpawnPoint");
            spawnObj.transform.position = transform.position;
            spawnPoint = spawnObj.transform;
        }
        
        // Count total pickups
        totalPickUps = GameObject.FindGameObjectsWithTag("PickUp").Length;
        
        count = 0;
        SetCountText();
        winTextObject.SetActive(false);
        
        // Play background music
        if (backgroundMusic != null)
        {
            backgroundMusic.loop = true;
            backgroundMusic.Play();
        }
    }

    void Update()
    {
        // Handle cooldown
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
        
        // Check if fallen
        if (transform.position.y < fallThreshold && isGameActive)
        {
            ResetLevel();
        }
    }

    void FixedUpdate()
    {
        if (!isGameActive) return; // Không di chuyển khi game không active
        
        Vector3 move = new Vector3(movementInput.x, 0f, movementInput.y);
        rb.AddForce(move * force);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && isGameActive)
        {
            HandleLose();
        }
    }
    
    private void HandleLose()
    {
        isGameActive = false;
        
        // Dừng timer
        GameTimer gameTimer = FindFirstObjectByType<GameTimer>();
        if (gameTimer != null)
        {
            gameTimer.StopTimer();
        }
        
        // Dừng nhạc nền
        backgroundMusic.Stop();
        
        // Dừng player (set force = 0 và dừng velocity)
        force = 0f;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        
        // Ẩn player
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.enabled = false;
        }
        
        // Phát âm thanh lose
        if (loseSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(loseSound);
        }
        
        // Hiển thị text "You Lose!"
        winTextObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
        
        if (count == totalPickUps && isGameActive)
        {
            isGameActive = false;
            
            // Dừng timer
            GameTimer gameTimer = FindFirstObjectByType<GameTimer>();
            if (gameTimer != null)
            {
                gameTimer.StopTimer();
            }
            
            backgroundMusic.Stop();
            
            // Dừng player
            force = 0f;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            
            // Ẩn player
            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderer.enabled = false;
            }
            
            // Play win sound
            if (winSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(winSound);
            }
            
            winTextObject.SetActive(true);
            
            // Ẩn và dừng enemy thay vì destroy
            GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
            if (enemy != null)
            {
                EnemyMovement enemyMovement = enemy.GetComponentInParent<EnemyMovement>();
                if (enemyMovement != null)
                {
                    enemyMovement.StopEnemy();
                }
            }
        }
    }
    
    public void ResetLevel()
    {
        // Kích hoạt lại game
        isGameActive = true;
        backgroundMusic.Play();
        
        // Hiện lại player
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.enabled = true;
        }
        
        // Reset position to spawn point
        transform.position = spawnPoint.position;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        
        // Reset score
        count = 0;
        
        // Check if using PickUpSpawner
        PickUpSpawner pickUpSpawner = FindFirstObjectByType<PickUpSpawner>();
        if (pickUpSpawner != null)
        {
            // Respawn pickups at random positions
            pickUpSpawner.SpawnPickUps();
        }
        else
        {
            // Reactivate all pickups (old method)
            GameObject[] pickUps = GameObject.FindGameObjectsWithTag("PickUp");
            foreach (GameObject pickUp in pickUps)
            {
                pickUp.SetActive(true);
            }
        }
        
        // Update total count
        totalPickUps = GameObject.FindGameObjectsWithTag("PickUp").Length;
        
        // Reset UI
        SetCountText();
        winTextObject.SetActive(false);
        
        // Reset timer if exists
        GameTimer gameTimer = FindFirstObjectByType<GameTimer>();
        if (gameTimer != null)
        {
            gameTimer.ResetTimer();
        }
        
        // Reset enemy về vị trí ban đầu và hiện lại
        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        if (enemy != null)
        {
            EnemyMovement enemyMovement = enemy.GetComponentInParent<EnemyMovement>();
            if (enemyMovement != null)
            {
                enemyMovement.ResetEnemy();
            }
        }
        
        // Reset force
        force = originalForce;
        
        // Restart background music
        if (backgroundMusic != null)
        {
            backgroundMusic.Play();
        }
        
        Debug.Log("Level Reset!");
    }

    void OnMove(InputValue movementValue)
    {
        movementInput = movementValue.Get<Vector2>();
    }
    
    void OnJump(InputValue value)
    {
        if (value.isPressed && isGameActive)
        {
            if (isGrounded || (allowDoubleJump && jumpCount < 2))
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                jumpCount++;
                Debug.Log("Jump! Count: " + jumpCount);
            }
        }
    }
    
    void OnDash(InputValue value)
    {
        Debug.Log("Dash input detected! IsPressed: " + value.isPressed);
        
        if (value.isPressed && dashCooldownTimer <= 0f && isGameActive)
        {
            if (movementInput.magnitude > 0.1f)
            {
                Vector3 dashDirection = new Vector3(movementInput.x, 0f, movementInput.y).normalized;
                rb.AddForce(dashDirection * dashForce, ForceMode.Impulse);
                Debug.Log("Dash activated!");
            }
            else
            {
                rb.AddForce(transform.forward * dashForce, ForceMode.Impulse);
                Debug.Log("Dash forward!");
            }
            
            dashCooldownTimer = dashCooldown;
        }
        else if (dashCooldownTimer > 0f)
        {
            Debug.Log("Dash on cooldown: " + dashCooldownTimer.ToString("F1") + "s");
        }
    }
    
    void OnReset(InputValue value)
    {
        if (value.isPressed)
        {
            ResetLevel();
        }
    }
    
    void OnCollisionStay(Collision collision)
    {
        isGrounded = true;
        jumpCount = 0;
    }

    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp") && isGameActive)
        {
            other.gameObject.SetActive(false);
            count++;
            
            // Play pickup sound
            if (pickUpSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(pickUpSound);
            }
            
            SetCountText();
        }
    }
}
