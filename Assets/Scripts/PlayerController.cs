using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5.5f;
    public float sprintSpeed = 8.5f;
    public float jumpSpeed = 7f;
    public float gravity = 20f;

    private CharacterController characterController;
    private Vector3 velocity;
    private VehicleController currentVehicle;
    private Camera mainCamera;

    public void Initialize()
    {
        characterController = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (currentVehicle != null)
            return;

        Vector2 input = GetMoveInput();
        bool sprint = Input.GetKey(KeyCode.LeftShift) || MobileControls.Instance != null && MobileControls.Instance.SprintHeld;

        Vector3 forward = mainCamera != null
            ? Vector3.ProjectOnPlane(mainCamera.transform.forward, Vector3.up).normalized
            : Vector3.forward;
        Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
        Vector3 move = (forward * input.y + right * input.x);
        move = Vector3.ClampMagnitude(move, 1f);

        if (move.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(move), 12f * Time.deltaTime);
        }

        float speed = sprint ? sprintSpeed : walkSpeed;
        if (characterController.isGrounded)
        {
            velocity.y = -1f;
            if (Input.GetButtonDown("Jump"))
                velocity.y = jumpSpeed;
        }
        velocity.y -= gravity * Time.deltaTime;
        characterController.Move((move * speed + Vector3.up * velocity.y) * Time.deltaTime);

        bool interact = Input.GetKeyDown(KeyCode.E) ||
                        (MobileControls.Instance != null && MobileControls.Instance.ConsumeAction());
        if (interact)
            TryInteract();
    }

    private Vector2 GetMoveInput()
    {
        Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (MobileControls.Instance != null)
        {
            Vector2 mobile = MobileControls.Instance.MoveInput;
            if (mobile.sqrMagnitude > keyboard.sqrMagnitude)
                return mobile;
        }
        return keyboard;
    }

    private void TryInteract()
    {
        VehicleController nearest = null;
        float nearestDistance = 3.5f;
        foreach (var vehicle in FindObjectsOfType<VehicleController>())
        {
            float distance = Vector3.Distance(transform.position, vehicle.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = vehicle;
            }
        }

        if (nearest != null)
        {
            nearest.Enter(this);
            currentVehicle = nearest;
            gameObject.SetActive(false);
        }
    }

    public void ExitVehicle(VehicleController vehicle)
    {
        currentVehicle = null;
        gameObject.SetActive(true);
        transform.position = vehicle.transform.position + vehicle.transform.right * 3f + Vector3.up;
    }
}
