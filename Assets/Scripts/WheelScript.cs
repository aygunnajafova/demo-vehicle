using UnityEngine;

public class wheel : MonoBehaviour
{
    public WheelCollider wheelCollider;
    public Transform wheelMesh;
    public bool wheelTurn; // true for front wheels (steer), false for rear

    void Update()
    {
        // Apply steering angle (only on wheels that actually steer)
        if (wheelTurn == true)
        {
            wheelMesh.localEulerAngles = new Vector3(
                wheelMesh.localEulerAngles.x,
                wheelCollider.steerAngle,
                wheelMesh.localEulerAngles.z);
        }

        // Spin the wheel around its local X axis based on rpm
        wheelMesh.Rotate(
            wheelCollider.rpm / 60f * 360f * Time.deltaTime,
            0f,
            0f,
            Space.Self);
    }
}