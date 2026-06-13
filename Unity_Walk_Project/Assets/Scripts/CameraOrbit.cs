using UnityEngine;

public class AutoCameraOrbit : MonoBehaviour
{
    [Header("Target")]
    public Transform target; 

    [Header("Orbit Parameters")]
    public float radius = 4f; // Distance (radius of the circle)
    public float rotationSpeed = 45f; // Rotation speed in degrees per second
    public float heightY = 1f; // Fixed height relative to the ground (or zero point)

    private float currentAngle = 0f;

    // Using LateUpdate to ensure the character has finished moving before the camera updates
    void LateUpdate()
    {
        if (target == null) return;

        // 1. Continuously increase the angle
        currentAngle += rotationSpeed * Time.deltaTime;

        // 2. Convert angle to radians (required by Mathf.Cos and Sin)
        float radians = currentAngle * Mathf.Deg2Rad;

        // 3. Calculate the position on the circle (XZ Plane)
        float x = target.position.x + Mathf.Cos(radians) * radius;
        float z = target.position.z + Mathf.Sin(radians) * radius;

        // 4. Apply the position with Y locked to the desired height
        transform.position = new Vector3(x, heightY, z);

        // 5. Force the camera to look at the center of the character
        // We set the target's Y to "heightY" so the camera looks straight, parallel to the ground
        Vector3 lookTarget = new Vector3(target.position.x, heightY, target.position.z);
        transform.LookAt(lookTarget);
    }
}