using UnityEngine;

public class DroneController : MonoBehaviour
{
    [Header("Hand Tracking")]
    public Transform leftHand;
    public Transform rightHand;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 90f;
    [SerializeField] private float gestureThreshold = 0.45f; 

    private float forwardInput;
    private float verticalInput;
    private float turnInput;

    private Rigidbody rb; 

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    { 
        Debug.DrawRay(leftHand.position, leftHand.forward * 2f, Color.blue);
        Debug.DrawRay(leftHand.position, leftHand.up * 2f, Color.green);
        Debug.DrawRay(leftHand.position, leftHand.right * 2f, Color.red);

        UnityEngine.Debug.Log("Left hand pos: " + leftHand.position);

        if (leftHand == null)
        {
            Debug.Log("LEFT HAND IS NULL");
            return;
        }

        Vector3 leftDir = leftHand.forward;

        float forwardAmount = Vector3.Dot(leftDir, transform.forward);
        float verticalAmount = Vector3.Dot(leftDir, Vector3.up);

        initializeForwardInput(forwardAmount); 
        initializeVerticalInput(verticalAmount);
        initializeTurnInput();

        ApplyMovement(forwardInput,turnInput,verticalInput);
    }

    private void initializeForwardInput(float forwardAmount)
    {
        forwardInput = 0f; 

        if (forwardAmount > gestureThreshold)
            forwardInput = -1f;   // point forward/up depending on your axis
        else if (forwardAmount < -gestureThreshold)
            forwardInput = 1f;
    }

    private void initializeVerticalInput(float verticalAmount)
    {
        verticalInput = 0f; 

        if (verticalAmount > gestureThreshold)
            verticalInput = -1f;
        else if (verticalAmount < -gestureThreshold)
            verticalInput = 1f;
    }

    private float initializeYaw()
    {
        float yaw = rightHand.localEulerAngles.y;
        if (yaw > 180f)
            yaw -= 360f;

        return yaw;
    }

    private void initializeTurnInput()
    {
        turnInput = initializeYaw() / 45f;
        turnInput = Mathf.Clamp(turnInput, -1f, 1f); 
    }

    private void ApplyMovement(float forwardInput, float turnInput, float verticalInput)
    {
       Vector3 movement = Vector3.zero;

        movement += transform.forward * -forwardInput * moveSpeed;
        movement += Vector3.up * -verticalInput * moveSpeed;

        rb.MovePosition(rb.position + movement * Time.fixedDeltaTime);

        Quaternion turnRotation = Quaternion.Euler(
            0,
            turnInput * turnSpeed * Time.fixedDeltaTime,
            0
        );

        rb.MoveRotation(rb.rotation * turnRotation); 
    }
}