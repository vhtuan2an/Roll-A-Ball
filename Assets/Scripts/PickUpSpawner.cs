using UnityEngine;

public class PickUpSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject pickUpPrefab;
    public int numberOfPickUps = 5;
    public Vector3 spawnAreaMin = new Vector3(-8, 0.5f, -8);
    public Vector3 spawnAreaMax = new Vector3(8, 0.5f, 8);
    public float minDistanceBetweenPickUps = 2f;
    public bool respawnOnCollect = false; // Spawn lại khi collect hay không
    
    [Header("Visualization")]
    public bool showGizmo = true;
    public Color gizmoColor = new Color(1f, 1f, 0f, 0.3f); // Yellow transparent
    
    private GameObject[] spawnedPickUps;
    
    void Start()
    {
        SpawnPickUps();
    }
    
    public void SpawnPickUps()
    {
        // Clear existing pickups
        if (spawnedPickUps != null)
        {
            foreach (GameObject pickUp in spawnedPickUps)
            {
                if (pickUp != null)
                {
                    Destroy(pickUp);
                }
            }
        }
        
        spawnedPickUps = new GameObject[numberOfPickUps];
        
        for (int i = 0; i < numberOfPickUps; i++)
        {
            Vector3 spawnPosition = GetValidSpawnPosition(i);
            
            GameObject pickUp = Instantiate(pickUpPrefab, spawnPosition, Quaternion.identity);
            pickUp.tag = "PickUp";
            spawnedPickUps[i] = pickUp;
        }
        
        Debug.Log("Spawned " + numberOfPickUps + " PickUps at random positions");
    }
    
    Vector3 GetValidSpawnPosition(int currentIndex)
    {
        int maxAttempts = 50;
        int attempts = 0;
        
        while (attempts < maxAttempts)
        {
            Vector3 spawnPosition = GetRandomSpawnPosition();
            
            // Check if too close to other pickups
            if (IsTooCloseToOthers(spawnPosition, currentIndex))
            {
                attempts++;
                continue;
            }
            
            // Check if position overlaps with obstacles (walls, etc.)
            if (IsPositionObstructed(spawnPosition))
            {
                attempts++;
                continue;
            }
            
            // Valid position found
            return spawnPosition;
        }
        
        // If can't find valid position, return random position anyway
        Debug.LogWarning("Could not find ideal spawn position after " + maxAttempts + " attempts. Using random position.");
        return GetRandomSpawnPosition();
    }
    
    Vector3 GetRandomSpawnPosition()
    {
        float x = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
        float y = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
        float z = Random.Range(spawnAreaMin.z, spawnAreaMax.z);
        
        return new Vector3(x, y, z);
    }
    
    bool IsTooCloseToOthers(Vector3 position, int currentIndex)
    {
        for (int i = 0; i < currentIndex; i++)
        {
            if (spawnedPickUps[i] != null)
            {
                float distance = Vector3.Distance(position, spawnedPickUps[i].transform.position);
                if (distance < minDistanceBetweenPickUps)
                {
                    return true;
                }
            }
        }
        return false;
    }
    
    bool IsPositionObstructed(Vector3 position)
    {
        // Check for obstacles using OverlapSphere
        Collider[] colliders = Physics.OverlapSphere(position, 0.5f);
        
        foreach (Collider col in colliders)
        {
            // Ignore triggers (like other pickups)
            if (!col.isTrigger)
            {
                // There's a solid object here (wall, ground, etc.)
                // Check if it's the ground plane or a wall
                if (col.gameObject.CompareTag("Wall") || col.gameObject.name.Contains("Wall"))
                {
                    return true; // Position is obstructed
                }
            }
        }
        
        return false; // Position is clear
    }
    
    void OnDrawGizmos()
    {
        if (!showGizmo) return;
        
        // Draw spawn area
        Gizmos.color = gizmoColor;
        
        Vector3 center = (spawnAreaMin + spawnAreaMax) / 2f;
        Vector3 size = spawnAreaMax - spawnAreaMin;
        
        Gizmos.DrawWireCube(center, size);
        
        // Draw semi-transparent box
        Color fillColor = gizmoColor;
        fillColor.a = 0.1f;
        Gizmos.color = fillColor;
        Gizmos.DrawCube(center, size);
    }
}