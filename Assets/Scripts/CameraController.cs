using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform playerCar;
    private Rigidbody playerCarRigidbody;

    public Vector3 offset;
    public float cameraSpeed = 5f;

    public bool followCarRotation = true;

    void Start()
    {
        playerCarRigidbody = playerCar.GetComponent<Rigidbody>();
        playerCarRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void LateUpdate()
    {
        Vector3 desiredPosition = followCarRotation
            ? playerCar.position + playerCar.TransformDirection(offset)
            : playerCar.position + offset;

        transform.position = Vector3.Lerp(
            transform.position, desiredPosition, cameraSpeed * Time.deltaTime);

        transform.LookAt(playerCar);
    }
}
