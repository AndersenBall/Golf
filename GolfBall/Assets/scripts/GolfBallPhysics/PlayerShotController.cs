using UnityEngine;
using Unity.Netcode;

public class PlayerShotController : NetworkBehaviour
{
    [Header("Shot Settings")]
    public float shotSpeed = 40f;        // m/s
    public float backspinRpm = 3000f;    // positive = backspin
    public float sidespinRpm = 0f;       // + right, - left (fade/draw)

    [Header("References")]
    [SerializeField] private GolfBallPhysicsNet ball;

    private void Update()
    {
        if (!IsOwner) return; 

        if (Input.GetKeyDown(KeyCode.Space))
        {
            LaunchBall();
        }
    }

    private void LaunchBall()
    {
        // Forward direction from player/camera
        Vector3 dir = transform.forward;

        Vector3 launchVel = dir.normalized * shotSpeed;
        Vector3 spinRpm   = new Vector3(0f, sidespinRpm, backspinRpm);

        ball.RequestLaunch(launchVel, spinRpm);

        Debug.Log($"[Shot] Speed={shotSpeed} Backspin={backspinRpm} SideSpin={sidespinRpm}");
    }
}