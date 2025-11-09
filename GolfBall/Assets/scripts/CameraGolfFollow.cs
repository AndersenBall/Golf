using UnityEngine;

public class CameraGolfFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 5, -8);
    [SerializeField] private float smoothSpeed = 8f;
    [SerializeField] private bool lookAtTarget = true;

    public void SetTarget(Transform t) => target = t;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);

        if (lookAtTarget)
            transform.LookAt(target);
    }
}