using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallSound : MonoBehaviour
{
    public AudioSource hitSource;   // Hit sound (one-shot)
    private bool hitOccurred = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        hitOccurred = false;
        if (hitSource != null)
            hitSource.Stop();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pin") && !hitOccurred && rb.velocity.magnitude > 0.5f)
        {
            hitOccurred = true;
            if (hitSource != null)
                hitSource.Play();
        }
    }

    public void ResetHit()
    {
        hitOccurred = false;
    }
}
