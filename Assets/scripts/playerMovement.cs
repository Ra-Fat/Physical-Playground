using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float mouseSensitivity = 2f;
    public float gravity = -9.81f;
    public float turnSpeed = 90f;
    public Vector3 startPosition; 

    private CharacterController controller;
    private Transform cameraTransform;
    private float rotationX = 0f;
    private Vector3 velocity;

    private Vector3 cameraOffset = new Vector3(0, 1.6f, 0);

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cameraTransform = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (startPosition != Vector3.zero)
        {
            transform.position = startPosition;
        }
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.rotation *= Quaternion.Euler(0f, mouseX, 0f);

        if (Input.GetKey(KeyCode.R))
            transform.rotation *= Quaternion.Euler(0f, turnSpeed * Time.deltaTime, 0f);
        else if (Input.GetKey(KeyCode.Q))
            transform.rotation *= Quaternion.Euler(0f, -turnSpeed * Time.deltaTime, 0f);

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);
        cameraTransform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);

        cameraTransform.position = transform.position + cameraOffset;

        float moveZ = Input.GetAxis("Vertical");
        float moveX = Input.GetAxis("Horizontal");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * moveSpeed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
