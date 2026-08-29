using UnityEngine;
using UnityEngine.UI;

public class CheckpointUI : MonoBehaviour
{
    public Text statusText;

    void Update()
    {
        CheckpointManager mgr = CheckpointManager.Instance;
        if (mgr == null || statusText == null)
            return;

        if (mgr.ShowWrongCheckpoint)
        {
            statusText.text = "Wrong checkpoint";
            return;
        }

        if (mgr.IsRaceComplete)
        {
            statusText.text = "All checkpoints passed";
            return;
        }

        if (mgr.CheckpointsPassed == 0)
            statusText.text = "Start";
        else
            statusText.text = $"Checkpoint {mgr.CheckpointsPassed}";
    }
}
