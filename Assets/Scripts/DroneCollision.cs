using UnityEngine;

public class DroneCollision : MonoBehaviour
{
    public CheckpointSystem checkpointSystem;

    void OnTriggerEnter(Collider other)
    {
        // check if we hit a checkpoint
        if (other.gameObject.name.StartsWith("Checkpoint_"))
        {
            // get the checkpoint index from its name
            int index = int.Parse(other.gameObject.name.Replace("Checkpoint_", ""));
            checkpointSystem.ReachCheckpoint(index);
        }
    }
}