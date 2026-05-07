using UnityEngine;
using TMPro;

public class HeadSpaceArrow : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public CheckpointSystem checkpointSystem;
    public TextMeshProUGUI arrowText;

    [Header("Settings")]
    public float rotationSpeed = 8f;

    void Update()
    {
        if (playerCamera == null || checkpointSystem == null || arrowText == null) return;

        Vector3 checkpointPos = checkpointSystem.GetNextCheckpointPosition();

        // Get direction from camera to checkpoint in world space
        Vector3 worldDirection = (checkpointPos - playerCamera.transform.position).normalized;

        // Project into camera local space (head space)
        Vector3 localDirection = playerCamera.transform.InverseTransformDirection(worldDirection);

        // Compute 2D angle for rotation
        float angle = Mathf.Atan2(-localDirection.x, localDirection.y) * Mathf.Rad2Deg;

        // Smoothly rotate the triangle text
        Quaternion targetRot = Quaternion.Euler(0f, 0f, -angle);
        arrowText.rectTransform.localRotation = Quaternion.Slerp(
            arrowText.rectTransform.localRotation,
            targetRot,
            rotationSpeed * Time.deltaTime
        );
    }
}