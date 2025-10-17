using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 10f;
    public float stopDistance = 2f;
    
    private NavMeshAgent agent;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool isActive = true;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        // Lưu vị trí và rotation ban đầu
        startPosition = transform.position;
        startRotation = transform.rotation;
        
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }
    
    void Update()
    {
        if (!isActive) return;
        
        if (player == null) return;
        
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        if (distanceToPlayer <= detectionRange && distanceToPlayer > stopDistance)
        {
            agent.SetDestination(player.position);
        }
        else if (distanceToPlayer <= stopDistance)
        {
            agent.ResetPath();
        }
    }
    
    public void StopEnemy()
    {
        isActive = false;
        
        // Dừng NavMeshAgent
        if (agent != null)
        {
            agent.ResetPath();
            agent.velocity = Vector3.zero;
        }
        
        // Ẩn enemy
        MeshRenderer[] meshRenderers = GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mr in meshRenderers)
        {
            mr.enabled = false;
        }
    }
    
    public void ResetEnemy()
    {
        isActive = true;
        
        // Reset vị trí và rotation về ban đầu
        transform.position = startPosition;
        transform.rotation = startRotation;
        
        // Reset NavMeshAgent
        if (agent != null)
        {
            agent.Warp(startPosition);
            agent.ResetPath();
            agent.velocity = Vector3.zero;
        }
        
        // Hiện lại enemy
        MeshRenderer[] meshRenderers = GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mr in meshRenderers)
        {
            mr.enabled = true;
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}
