using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class ShootingIndicator : MonoBehaviour
{
    public Camera mainCamera;
    public float indicatorLength = 2f;
    private LineRenderer lineRenderer;

   void Start()
{
    lineRenderer = GetComponent<LineRenderer>();
    lineRenderer.positionCount = 2;
    lineRenderer.startWidth = 0.1f;
    lineRenderer.endWidth = 0.1f;
    
    // Fix the pink material issue
    lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
    lineRenderer.startColor = Color.red; // or any color you want
    lineRenderer.endColor = Color.red;
    
    if (mainCamera == null)
        mainCamera = Camera.main;
}

  void Update()
{
    Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
    mouseWorldPos.z = 0;
    Vector3 direction = (mouseWorldPos - transform.position).normalized;
    
    // Set Z position to be in front of the grid
    Vector3 startPoint = transform.position;
    startPoint.z = -10f; // Negative Z brings it forward
    
    Vector3 endPoint = startPoint + direction * indicatorLength;
    
    lineRenderer.SetPosition(0, startPoint);
    lineRenderer.SetPosition(1, endPoint);
}
}
