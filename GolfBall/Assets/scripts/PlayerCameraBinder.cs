using Unity.Netcode;
using UnityEngine;
using System.Collections;

public class PlayerCameraBinder : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        StartCoroutine(BindWhenCameraReady());
    }

    private IEnumerator BindWhenCameraReady()
    {
        // Camera.main can be null the first frame in some setups
        while (Camera.main == null) yield return null;

        var camFollow = Camera.main.GetComponent<CameraGolfFollow>();
        if (camFollow == null)
            camFollow = Camera.main.gameObject.AddComponent<CameraGolfFollow>();

        camFollow.SetTarget(transform);
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        // Optional: stop following on despawn (prevents dangling refs if you respawn)
        if (Camera.main != null)
        {
            var camFollow = Camera.main.GetComponent<CameraGolfFollow>();
            if (camFollow != null) camFollow.SetTarget(null);
        }
    }
}