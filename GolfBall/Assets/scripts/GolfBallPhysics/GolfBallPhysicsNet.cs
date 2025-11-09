using UnityEngine;
using Unity.Netcode;

/// Server-authoritative golf ball with air drag + Magnus (curve from spin).
/// Requires: NetworkObject, Rigidbody, NetworkTransform (server-authoritative).
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NetworkObject))]
public class GolfBallPhysicsNet : NetworkBehaviour
{
    [Header("Air Physics (server applies)")]
    [Tooltip("Drag strength. Fd = -dragK * v * |v|")]
    [SerializeField] private float dragK = 0.0025f;

    [Tooltip("Magnus strength. Fm = magnusK * (ω × v)")]
    [SerializeField] private float magnusK = 0.00045f;

    [Tooltip("Wind (world space, m/s)")]
    [SerializeField] private Vector3 wind = Vector3.zero;

    [Header("Ground Check")]
    [SerializeField] private float groundRayLength = 0.06f;

    [Header("Safety / Limits")]
    [SerializeField] private float maxLaunchSpeed = 95f;     // m/s
    [SerializeField] private float maxSpinRpm    = 9000f;    // rpm
    [SerializeField] private float maxAngularVel  = 200f;    // rad/s for Rigidbody

    private Rigidbody rb;
    private Vector3 omega;     // rad/s
    private bool launched;

    private const float RPM_TO_RAD = 2f * Mathf.PI / 60f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.maxAngularVelocity = maxAngularVel;
    }

    private void FixedUpdate()
    {
        // Only the server runs the flight forces
        if (!IsServer || !launched) return;

        if (!IsGrounded())
        {
            Vector3 v = rb.linearVelocity - wind;
            float speed = v.magnitude;
            if (speed > 0.001f)
            {
                // Drag
                Vector3 Fd = -dragK * v * speed;
                // Magnus (curve from spin)
                Vector3 Fm = magnusK * Vector3.Cross(omega, v);
                rb.AddForce(Fd + Fm, ForceMode.Force);
            }
        }
        else
        {
            // Optional: stop aero once grounded and slow
            if (rb.linearVelocity.sqrMagnitude < 0.1f * 0.1f)
                launched = false;
        }
    }

    private bool IsGrounded()
        => Physics.Raycast(transform.position, Vector3.down, groundRayLength);

    // --------- Public API (client calls this) ----------
    public void RequestLaunch(Vector3 initialVelocity, Vector3 spinRpm)
    {
        if (IsServer)
        {
            LaunchInternal(initialVelocity, spinRpm);
        }
        else
        {
            LaunchServerRpc(initialVelocity, spinRpm);
        }
    }

    // Clients send shot params here; server validates & applies.
    [ServerRpc(RequireOwnership = false)]
    private void LaunchServerRpc(Vector3 initialVelocity, Vector3 spinRpm, ServerRpcParams rpcParams = default)
    {
        // (Optional) Authorize who can hit which ball using rpcParams.Receive.SenderClientId
        LaunchInternal(initialVelocity, spinRpm);
    }

    // Runs only on server
    private void LaunchInternal(Vector3 initialVelocity, Vector3 spinRpm)
    {
        // Clamp inputs to prevent cheating
        Vector3 v = Vector3.ClampMagnitude(initialVelocity, maxLaunchSpeed);
        Vector3 rpm = new Vector3(
            Mathf.Clamp(spinRpm.x, -maxSpinRpm, maxSpinRpm),
            Mathf.Clamp(spinRpm.y, -maxSpinRpm, maxSpinRpm),
            Mathf.Clamp(spinRpm.z, -maxSpinRpm, maxSpinRpm)
        );

        rb.linearVelocity = v;

        omega = rpm * RPM_TO_RAD;
        rb.angularVelocity = omega;

        launched = true;
    }
}
