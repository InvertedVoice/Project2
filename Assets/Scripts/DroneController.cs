using UnityEngine;

public class DroneController : MonoBehaviour
{
    [Header("Hand Tracking")]
    public Transform leftWrist;
    public Transform rightWrist;

    [Header("Flight Settings")]
    public float forwardSpeed = 5f;
    public float verticalSpeed = 3f;
    public float turnSpeed = 45f;
    public float tiltThreshold = 15f; // degrees of tilt before movement starts

    void Update()
    {
        if (leftWrist == null || rightWrist == null) return;

        // get left wrist rotation angles
        float leftPitch = leftWrist.localEulerAngles.x; // forward/backward tilt
        float leftRoll = leftWrist.localEulerAngles.z;  // left/right tilt

        // normalize angles from 0-360 to -180 to 180
        if (leftPitch > 180) leftPitch -= 360;
        if (leftRoll > 180) leftRoll -= 360;

        // get right wrist rotation
        float rightPitch = rightWrist.localEulerAngles.x; // up/down
        if (rightPitch > 180) rightPitch -= 360;

        // apply threshold
        float forwardInput = Mathf.Abs(leftPitch) > tiltThreshold ? leftPitch : 0;
        float turnInput = Mathf.Abs(leftRoll) > tiltThreshold ? leftRoll : 0;
        float verticalInput = Mathf.Abs(rightPitch) > tiltThreshold ? rightPitch : 0;

        // normalize by dividing by 90 to get -1 to 1 range
        forwardInput /= 90f;
        turnInput /= 90f;
        verticalInput /= 90f;

        // apply movement
        Vector3 movement = Vector3.zero;
        movement += transform.forward * -forwardInput * forwardSpeed;
        movement += Vector3.up * -verticalInput * verticalSpeed;

        transform.position += movement * Time.deltaTime;
        transform.Rotate(0, turnInput * turnSpeed * Time.deltaTime, 0);
    }
}