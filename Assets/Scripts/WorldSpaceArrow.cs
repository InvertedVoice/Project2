using UnityEngine;
using TMPro;

public class WorldSpaceArrow : MonoBehaviour
{
    [Header("References")]
    public Transform droneTransform;
    public CheckpointSystem checkpointSystem;
    public TextMeshProUGUI distanceLabel;  

    [Header("Settings")]
    [Tooltip("How high above the drone the arrow floats (world units)")]
    public float hoverHeight = 0.5f;

    [Tooltip("How fast the arrow rotates to face the next checkpoint")]
    public float rotationSpeed = 5f;

    void Update()
    {
        if (droneTransform == null || checkpointSystem == null) return;

        // Float above the drone in world space
        Vector3 targetPosition = droneTransform.position + Vector3.up * hoverHeight;
        transform.position = targetPosition;

        // Rotate to point at the next checkpoint (world space direction)
        Vector3 checkpointPos = checkpointSystem.GetNextCheckpointPosition();
        Vector3 direction = (checkpointPos - transform.position).normalized;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 0f, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Update the distance label
        if (distanceLabel != null)
        {
            float distance = Vector3.Distance(droneTransform.position, checkpointPos);
            distanceLabel.text = $"{distance:F1} m";
        }
    }
}
