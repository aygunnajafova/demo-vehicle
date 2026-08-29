using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    public Rigidbody car;
    public Transform[] checkpoints;

    int nextCheckpointOrder = 1;
    Vector3 lastPosition;
    Quaternion lastRotation;

    void Awake()
    {
        Instance = this;

        for (int i = 0; i < checkpoints.Length; i++)
        {
            if (checkpoints[i] == null)
                continue;

            Checkpoint checkpoint = checkpoints[i].GetComponent<Checkpoint>();
            if (checkpoint == null)
                checkpoint = checkpoints[i].gameObject.AddComponent<Checkpoint>();

            checkpoint.Setup(i + 1);
        }
    }

    void Start()
    {
        SaveCheckpoint(car.position, car.rotation);
    }

    public void TryPassCheckpoint(Checkpoint checkpoint)
    {
        if (checkpoint.Order != nextCheckpointOrder)
            return;

        SaveCheckpoint(checkpoint.transform.position, checkpoint.transform.rotation);
        nextCheckpointOrder++;

        if (nextCheckpointOrder > checkpoints.Length)
            nextCheckpointOrder = checkpoints.Length + 1;
    }

    public void ResetToLastCheckpoint()
    {
        car.linearVelocity = Vector3.zero;
        car.angularVelocity = Vector3.zero;
        car.position = lastPosition;
        car.rotation = lastRotation;
    }

    void SaveCheckpoint(Vector3 position, Quaternion rotation)
    {
        lastPosition = position;
        lastRotation = rotation;
    }
}
