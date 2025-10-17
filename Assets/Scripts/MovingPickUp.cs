using UnityEngine;

public class MovingPickUp : MonoBehaviour
{
    public enum MovementType { Rotate, Float, Path, RotateAround }
    public MovementType movementType = MovementType.Rotate;
    
    [Header("Rotation")]
    public Vector3 rotationSpeed = new Vector3(15, 30, 45);
    
    [Header("Float")]
    public float floatAmplitude = 0.5f;
    public float floatSpeed = 1f;
    
    [Header("Path Movement")]
    public Vector3 pathDirection = Vector3.right;
    public float pathDistance = 3f;
    public float pathSpeed = 2f;
    
    [Header("Rotate Around")]
    public Vector3 rotateAroundPoint = Vector3.zero;
    public float rotateRadius = 2f;
    public float rotateSpeed = 30f;
    
    private Vector3 startPosition;
    private float pathProgress = 0f;
    private float rotateAngle = 0f;
    
    void Start()
    {
        startPosition = transform.position;
        
        if (movementType == MovementType.RotateAround)
        {
            rotateAroundPoint = startPosition;
        }
    }
    
    void Update()
    {
        switch (movementType)
        {
            case MovementType.Rotate:
                transform.Rotate(rotationSpeed * Time.deltaTime);
                break;
                
            case MovementType.Float:
                transform.Rotate(rotationSpeed * Time.deltaTime);
                float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
                transform.position = new Vector3(transform.position.x, newY, transform.position.z);
                break;
                
            case MovementType.Path:
                pathProgress += Time.deltaTime * pathSpeed;
                float offset = Mathf.PingPong(pathProgress, pathDistance) - (pathDistance / 2f);
                transform.position = startPosition + pathDirection.normalized * offset;
                transform.Rotate(rotationSpeed * Time.deltaTime);
                break;
                
            case MovementType.RotateAround:
                rotateAngle += rotateSpeed * Time.deltaTime;
                float x = rotateAroundPoint.x + Mathf.Cos(rotateAngle * Mathf.Deg2Rad) * rotateRadius;
                float z = rotateAroundPoint.z + Mathf.Sin(rotateAngle * Mathf.Deg2Rad) * rotateRadius;
                transform.position = new Vector3(x, startPosition.y, z);
                transform.Rotate(rotationSpeed * Time.deltaTime);
                break;
        }
    }
}