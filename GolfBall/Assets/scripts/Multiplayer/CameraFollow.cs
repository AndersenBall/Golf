using UnityEngine;
using Unity.Netcode;

public class CameraFollow : MonoBehaviour
{
    public Vector3 offset = new Vector3(0, 5, -6);
    private Transform target;

    void LateUpdate()
    {
        if (target == null)
        {
            FindLocalPlayer();
            return;
        }

        transform.position = target.position + offset;
        transform.LookAt(target);
    }

    void FindLocalPlayer()
    {
        foreach (var obj in NetworkManager.Singleton.SpawnManager.SpawnedObjectsList)
        {
            if (obj.IsOwner && obj.TryGetComponent(out PlayerMovement pm))
            {
                target = obj.transform;
                break;
            }
        }
    }
}