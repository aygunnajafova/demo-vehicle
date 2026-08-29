using UnityEngine;

public class TouchDriveControls : MonoBehaviour
{
    bool steerLeftHeld;
    bool steerRightHeld;
    bool accelerateHeld;
    bool brakeHeld;

    public float Horizontal
    {
        get
        {
            if (steerLeftHeld && steerRightHeld)
                return 0f;
            if (steerLeftHeld)
                return -1f;
            if (steerRightHeld)
                return 1f;
            return 0f;
        }
    }

    public float Vertical
    {
        get
        {
            if (accelerateHeld && brakeHeld)
                return 0f;
            if (accelerateHeld)
                return 1f;
            if (brakeHeld)
                return -1f;
            return 0f;
        }
    }

    public bool HasInput => Horizontal != 0f || Vertical != 0f;

    public void SetSteerLeft(bool held) => steerLeftHeld = held;
    public void SetSteerRight(bool held) => steerRightHeld = held;
    public void SetAccelerate(bool held) => accelerateHeld = held;
    public void SetBrake(bool held) => brakeHeld = held;

    public void ResetToCheckpoint()
    {
        if (CheckpointManager.Instance != null)
            CheckpointManager.Instance.ResetToLastCheckpoint();
    }
}
