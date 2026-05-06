using System.Runtime.CompilerServices;
using UnityEngine;

public class DroneCollision : MonoBehaviour
{
    public CheckpointSystem checkpointSystem;
    public GameManager gameManager;
    public DroneController droneController;
    public float crashPenalty = 3f;
    private bool started = false; 

    void OnTriggerEnter(Collider other)
    {
        if (Time.time < 0.5f) return;
        
        // checkpoint detection
        if (other.gameObject.name.StartsWith("Checkpoint_"))
        {
            UnityEngine.Debug.Log("Triggered by: " + other.gameObject.name + " at time: " + Time.time);
            int index = int.Parse(other.gameObject.name.Replace("Checkpoint_", ""));
            checkpointSystem.ReachCheckpoint(index);
        }

        // crash detection � hit terrain or building
        if (other.gameObject.name == "default")
        {
            Crash();
        }
    }

    private void OnTriggerStay(Collider other)
    {

        if (started)
        {
            return;
        }
        
        started = true; 

        // checkpoint detection
        if (other.gameObject.name.StartsWith("Checkpoint_"))
        {
            UnityEngine.Debug.Log("Triggered by: " + other.gameObject.name + " at time: " + Time.time);
            int index = int.Parse(other.gameObject.name.Replace("Checkpoint_", ""));
            checkpointSystem.ReachCheckpoint(index);
        }

        // crash detection � hit terrain or building
        if (other.gameObject.name == "default")
        {
            Crash();
        }
 
    }

    void Crash()
    {
        // disable drone movement
        droneController.enabled = false;

        // move drone back to last checkpoint
        transform.position = checkpointSystem.GetCurrentCheckpointPosition();

        // restart countdown after penalty
        gameManager.StartCountdown();

        UnityEngine.Debug.Log("Crashed! Respawning in " + crashPenalty + " seconds");
    }
}