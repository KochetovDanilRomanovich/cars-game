using UnityEngine;

public class FollowCameraMode : ICameraMode
{
    public void UpdateCamera(Transform cameraTransform, Transform target, Vector3 offset, Quaternion rotation, float speed)
    {
        Vector3 desiredPosition = target.position + offset;
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, desiredPosition, speed * Time.deltaTime);
        
        cameraTransform.rotation = rotation;
    }
}