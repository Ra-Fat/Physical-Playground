using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BasketballThrow : MonoBehaviour
{
    public float baseThrowForce = 10f;         // Base force magnitude of the throw
    public KeyCode throwKey = KeyCode.Space;   // Key to throw the ball
    public Transform holdPoint;                 // Where the ball is held before throw

    private Rigidbody rb;
    private bool isHeld = false;

    // Define your fixed scale vector
    private readonly Vector3 fixedScale = new Vector3(20f, 20f, 20f);

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // Ball held initially

        // Force initial scale to fixed size
        transform.localScale = fixedScale;
    }

    void Update()
    {
        if (isHeld)
        {
            // Keep ball at holdPoint position and rotation
            transform.position = holdPoint.position;
            transform.rotation = holdPoint.rotation;

            // Force scale to fixed size every frame while held
            transform.localScale = fixedScale;

            if (Input.GetKeyDown(throwKey))
            {
                ThrowBall();
            }
        }
    }

    public void PickUp()
    {
        isHeld = true;
        rb.isKinematic = true;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Reset scale on pickup to fixed size
        transform.localScale = fixedScale;
    }

    public void Drop()
    {
        isHeld = false;
        rb.isKinematic = false;

        // Reset scale on drop as well (just in case)
        transform.localScale = fixedScale;
    }

    private void ThrowBall()
    {
        Drop();

        // Direction forward from holdPoint
        Vector3 throwDir = holdPoint.forward + Vector3.up * 0.5f; // Add upward arc
        throwDir.Normalize();

        // Calculate impulse force based on mass and base force
        Vector3 impulse = throwDir * baseThrowForce;

        // Apply impulse force for realistic throw
        rb.AddForce(impulse, ForceMode.Impulse);

        transform.localScale = fixedScale;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Basket"))
        {
            Debug.Log("Score! Ball went into the basket!");
        }
    }
}
