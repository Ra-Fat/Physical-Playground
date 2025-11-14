using UnityEngine;
using System.Collections;

public class BallPickup : MonoBehaviour
{
    public Transform holdPoint;           // Assign the empty HoldPoint object here
    public float pickupRange = 3f;        // Max distance to pick up the ball
    public KeyCode pickupKey = KeyCode.E; // Key to pick up the ball
    public KeyCode dropKey = KeyCode.Q;   // Key to drop and push the ball

    private GameObject ballInHand = null;
    private Rigidbody ballRigidbody;

    private Vector3 originalScale;        // Store original scale of the picked ball

    void Update()
    {
        if (ballInHand != null)
        {
            // Keep ball at holdPoint position, rotation, and original scale
            ballInHand.transform.position = holdPoint.position;
            ballInHand.transform.rotation = holdPoint.rotation;
            ballInHand.transform.localScale = originalScale;

            if (Input.GetKeyDown(dropKey))
            {
                DropBall();
            }
        }
        else if (Input.GetKeyDown(pickupKey))
        {
            TryPickupBall();
        }
    }

    void TryPickupBall()
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");

        foreach (GameObject ball in balls)
        {
            float dist = Vector3.Distance(transform.position, ball.transform.position);

            if (dist <= pickupRange)
            {
                ballInHand = ball;
                ballRigidbody = ballInHand.GetComponent<Rigidbody>();

                if (ballRigidbody == null)
                {
                    Debug.LogWarning("The ball has no Rigidbody component!");
                    ballInHand = null;
                    return;
                }

                // Store the original scale of this ball
                originalScale = ballInHand.transform.localScale;

                // Make ball kinematic to stop physics while held
                ballRigidbody.isKinematic = true;

                // Do NOT parent the ball to holdPoint to avoid scale issues
                ballInHand.transform.SetParent(null);

                // Reset hit sound flag when picking up
                ballInHand.GetComponent<BallSound>()?.ResetHit();

                break;
            }
        }
    }

    void DropBall()
    {
        if (ballInHand != null)
        {
            // Restore physics
            ballRigidbody.isKinematic = false;

            // Detach from holdPoint
            ballInHand.transform.SetParent(null);

            // Restore the original scale again just in case
            ballInHand.transform.localScale = originalScale;

            // Push forward gently (no upward force)
            Vector3 pushDirection = holdPoint.forward;

            // Small impulse push so ball rolls/slides over the ground
            ballRigidbody.AddForce(pushDirection.normalized * 800f, ForceMode.Impulse);

            // Reset hit flag after physics update delay
            StartCoroutine(ResetHitFlagNextFrame(ballInHand));

            ballInHand = null;
            ballRigidbody = null;
        }
        else
        {
            Debug.LogWarning("No ball to drop!");
        }
    }

    private IEnumerator ResetHitFlagNextFrame(GameObject ball)
    {
        yield return new WaitForFixedUpdate();  // wait for physics update
        ball.GetComponent<BallSound>()?.ResetHit();
    }
}
