using UnityEngine;

public interface ICameraMode
{
    void UpdateCamera(Transform cameraTransform, Transform target, Vector3 offset, Quaternion rotation, float speed);
}