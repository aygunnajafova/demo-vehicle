using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarScript : MonoBehaviour
{
    public Rigidbody rigid;
    public WheelCollider wheel1, wheel2, wheel3, wheel4;
    public TouchDriveControls touchControls;
    public float drivespeed, steerspeed;
    public float brakepower = 1500f;
    float horizontalInput, verticalInput;

    void Update()
    {
        if (touchControls != null && touchControls.HasInput)
        {
            horizontalInput = touchControls.Horizontal;
            verticalInput = touchControls.Vertical;
        }
        else
        {
            horizontalInput = Input.GetAxis("Horizontal");
            verticalInput = Input.GetAxis("Vertical");
        }

        if (Input.GetKeyDown(KeyCode.R) && CheckpointManager.Instance != null)
            CheckpointManager.Instance.ResetToLastCheckpoint();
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
        wheel1.motorTorque = 0f;
        wheel2.motorTorque = 0f;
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
