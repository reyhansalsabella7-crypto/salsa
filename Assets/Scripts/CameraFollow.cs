using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float distance = 8f, height = 3.5f, smoothTime = 0.15f;
    Vector3 velocity;

    void LateUpdate()
    {
        if (!target) return;
        Vector3 back = Vector3.ProjectOnPlane(target.forward, Vector3.up).normalized;
        Vector3 wanted = target.position - back * distance + Vector3.up * height;
        transform.position = Vector3.SmoothDamp(transform.position, wanted, ref velocity, smoothTime);
        transform.LookAt(target.position + Vector3.up);
    }
}
