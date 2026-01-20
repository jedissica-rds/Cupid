using UnityEngine;

public class ProjectileSimulator : MonoBehaviour
{
    public static ProjectileSimulator Instance;
    
    [Header("Trajectory Prediction Visuals")]
    public LineRenderer lineRenderer;
    public int resolution = 50;
    [SerializeField] private float maxTrajectoryTime = 3f;
    
    void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    
    public void PredictTrajectory(Vector3 startPos, float speed, Vector3 direction)
    {
        lineRenderer.positionCount = resolution + 1;
        
        
        Vector3 velocity = direction.normalized * speed;
        
       
        float timeStep = maxTrajectoryTime / resolution;
        
        Vector3 currentPosition = startPos;
        Vector3 currentVelocity = velocity;
        
        lineRenderer.SetPosition(0, currentPosition);
        
        
        for (int i = 1; i <= resolution; i++)
        {
            currentVelocity += Physics.gravity * timeStep;

            currentPosition += currentVelocity * timeStep;
            
            lineRenderer.SetPosition(i, currentPosition);
            
            if (currentPosition.y < startPos.y - 5f)
            {
                lineRenderer.positionCount = i + 1;
                break;
            }
        }
        
        lineRenderer.enabled = true;
    }
    
    public void ClearPath()
    {
        if (lineRenderer != null)
            lineRenderer.enabled = false;
    }
}