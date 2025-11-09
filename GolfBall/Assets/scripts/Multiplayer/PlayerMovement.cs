using UnityEngine;
using Unity.Netcode;

public class PlayerMovement : NetworkBehaviour
{
    public float speed = 5f;

    void Update()
    {
        if (!IsOwner) return; // only the local player's instance reads input

        float dir = 0f;
        if (Input.GetKey(KeyCode.W)) dir += 1f;
        if (Input.GetKey(KeyCode.S)) dir -= 1f;

        if (dir != 0f)
        {
            MoveServerRpc(dir, Time.deltaTime);
        }
    }

    [ServerRpc]
    private void MoveServerRpc(float dir, float dt)
    {
        // server applies movement; position will sync to all clients
        transform.position += Vector3.up * (dir * speed * dt);
    }
}