using UnityEngine;

public class GolfBallRoll : MonoBehaviour
{
    Rigidbody rb;
    public float rollResistance = 0.4f; // tweak for your feel

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Only apply when touching ground and moving
        if (rb.linearVelocity.sqrMagnitude > 0.01f && IsGrounded())
        {
            Vector3 rollForce = -rb.linearVelocity.normalized * rollResistance * Time.fixedDeltaTime;
            rb.AddForce(rollForce, ForceMode.VelocityChange);
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 0.11f);
    }
}