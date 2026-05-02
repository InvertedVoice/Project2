using UnityEngine;
using UnityEngine.XR;

public class DroneController : MonoBehaviour
{
    [Header("Hand Tracking")]
    public Transform leftWrist;   // drag L_Wrist here
    public Transform rightWrist;  // drag R_Wrist here

    [Header("Flight Settings")]
    public float forwardSpeed = 10f;
    public float verticalSpeed = 5f;
    public float turnSpeed = 60f;

    private Vector3 neutralLeftPos;
    private Vector3 neutralRightPos;
    private bool neutralSet = false;

    void Update()
    {
        if (leftWrist == null || rightWrist == null) return;

        // set neutral position once on start
        if (!neutralSet)
        {
            neutralLeftPos = leftWrist.position;
            neutralRightPos = rightWrist.position;
            neutralSet = true;
        }

        // forward/backward — left hand height relative to neutral
        float leftDelta = leftWrist.position.y - neutralLeftPos.y;
        Vector3 forward = transform.forward * leftDelta * forwardSpeed;

        // altitude — right hand height relative to neutral
        float rightDelta = rightWrist.position.y - neutralRightPos.y;
        Vector3 vertical = Vector3.up * rightDelta * verticalSpeed;

        // turning — left hand roll (x rotation)
        float turn = leftWrist.localEulerAngles.z;
        if (turn > 180) turn -= 360; // normalize to -180 to 180
        transform.Rotate(0, -turn * turnSpeed * Time.deltaTime, 0);

        // apply movement
        transform.position += (forward + vertical) * Time.deltaTime;
    }
}