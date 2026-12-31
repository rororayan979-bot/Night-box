using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    public float acceleration = 24f;
    public float reverseAcceleration = 12f;
    public float maxSpeed = 16f;
    public float turnSpeed = 55f;

    private Rigidbody rb;
    private PlayerController driver;

    public bool IsOccupied => driver != null;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (driver == null)
        {
            rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, Vector3.zero, 0.1f);
            return;
        }

        Vector2 input = PlayerMobileInput();
        float throttle = Input.GetAxisRaw("Vertical") + input.y;
        float steer = Input.GetAxisRaw("Horizontal") + input.x;

        Vector3 forwardVelocity = Vector3.Project(rb.velocity, transform.forward);
        float forwardSpeed = forwardVelocity.magnitude * (Vector3.Dot(forwardVelocity, transform.forward) >= 0f ? 1f : -1f);
        float speedLimit = Mathf.Abs(forwardSpeed) < maxSpeed ? 1f : 0f;

        if (throttle != 0f)
        {
            float force = throttle > 0f ? acceleration : -reverseAcceleration;
            rb.AddForce(transform.forward * throttle * force * speedLimit, ForceMode.Acceleration);
        }

        if (Mathf.Abs(forwardSpeed) > 0.5f)
        {
            float direction = forwardSpeed >= 0f ? 1f : -1f;
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f,
                steer * turnSpeed * direction * Time.fixedDeltaTime, 0f));
        }

        rb.velocity = Vector3.ClampMagnitude(rb.velocity, maxSpeed);
        rb.AddForce(-rb.velocity * 0.08f, ForceMode.Acceleration);
    }

    private void Update()
    {
        if (driver != null &&
            (Input.GetKeyDown(KeyCode.E) ||
             (MobileControls.Instance != null && MobileControls.Instance.ConsumeAction())))
        {
            Exit();
        }
    }

    private Vector2 PlayerMobileInput()
    {
        return MobileControls.Instance != null ? MobileControls.Instance.MoveInput : Vector2.zero;
    }

    public void Enter(PlayerController player)
    {
        driver = player;
        rb.isKinematic = false;
    }

    public void Exit()
    {
        if (driver == null) return;
        var previousDriver = driver;
        driver = null;
        previousDriver.ExitVehicle(this);
    }

    private void OnCollisionEnter(Collision collision)
    {
        var npc = collision.collider.GetComponent<NpcController>();
        if (npc == null)
            npc = collision.collider.GetComponentInParent<NpcController>();
        if (npc != null)
        {
            npc.ReactToHit();
        }
    }
}
