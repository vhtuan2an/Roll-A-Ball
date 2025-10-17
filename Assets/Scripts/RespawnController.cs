using UnityEngine;

public class RespawnController : MonoBehaviour
{
    [Header("Respawn Settings")]
    public Transform spawnPoint;
    public float fallThreshold = -5f;
    
    private Rigidbody rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // If no spawn point assigned, save current position
        if (spawnPoint == null)
        {
            GameObject spawnObj = new GameObject("SpawnPoint");
            spawnObj.transform.position = transform.position;
            spawnPoint = spawnObj.transform;
        }
    }
    
    void Update()
    {
        // Check if player fell below threshold
        if (transform.position.y < fallThreshold)
        {
            Respawn();
        }
    }
    
    void Respawn()
    {
        // Reset position to spawn point
        transform.position = spawnPoint.position;
        
        // Clear all velocities
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        
        Debug.Log("Player respawned!");
    }
}
