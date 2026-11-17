using UnityEngine;

public class FixedXFollowCameraMode : ICameraMode
{
    public void UpdateCamera(Transform cameraTransform, Transform target, Vector3 offset, Quaternion rotation, float speed)
    {
        Vector3 desiredPosition = new Vector3(offset.x, target.position.y + offset.y, target.position.z + offset.z);
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, desiredPosition, speed * Time.deltaTime);
        
        cameraTransform.rotation = rotation;
    }
}