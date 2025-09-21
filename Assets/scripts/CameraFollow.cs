using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Assign the player transform in inspector
    public float smoothSpeed = 10f;
    public Vector3 offset = new Vector3(0, 0, -10); // 2D camera offset

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, offset.z);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        // For 2D, no rotation needed
    }
}
