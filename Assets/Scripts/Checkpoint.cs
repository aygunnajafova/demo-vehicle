using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    int order;

    public int Order => order;

    public void Setup(int checkpointOrder)
    {
        order = checkpointOrder;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<CarScript>() == null)
            return;

        CheckpointManager.Instance.TryPassCheckpoint(this);
    }
}
