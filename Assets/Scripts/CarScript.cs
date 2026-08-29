using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarScript : MonoBehaviour
{
    public Rigidbody rigid;
    public WheelCollider wheel1, wheel2, wheel3, wheel4;
    public float drivespeed, steerspeed;
    public float brakepower = 1500f;
    float horizontalInput, verticalInput;

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        float motor = verticalInput * drivespeed;

        float currentBrake = (verticalInput == 0) ? brakepower : 0f;

        ApplyDrive(motor, currentBrake);
        ApplySteering();
    }

    void ApplyDrive(float motor, float brake)
    {
        wheel1.motorTorque = motor;
        wheel2.motorTorque = motor;
        wheel3.motorTorque = motor;
        wheel4.motorTorque = motor;

        wheel1.brakeTorque = brake;
        wheel2.brakeTorque = brake;
        wheel3.brakeTorque = brake;
        wheel4.brakeTorque = brake;
    }

    void ApplySteering()
    {
        float steer = horizontalInput * steerspeed;
        wheel1.steerAngle = steer;
        wheel2.steerAngle = steer;
    }
}