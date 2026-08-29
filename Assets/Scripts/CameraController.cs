using UnityEngine;

public class CameraController : MonoBehaviour
{

    public Transform playerCar;
    private Rigidbody playerCarRigidbody;
    public Vector3 offset;
    public float cameraSpeed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCarRigidbody = playerCar.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
