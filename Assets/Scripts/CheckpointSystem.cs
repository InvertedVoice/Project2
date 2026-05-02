using System.Collections.Generic;
using UnityEngine;

public class CheckpointSystem : MonoBehaviour
{
    public TextAsset file;
    public GameObject checkpointPrefab;

    private List<Vector3> checkpointPositions = new List<Vector3>();
    private List<GameObject> checkpoints = new List<GameObject>();
    private int currentCheckpoint = 0;

    float ScaleFactor = 1.0f / 39.37f;

    List<Vector3> ParseFile()
    {
        List<Vector3> positions = new List<Vector3>();
        string content = file.ToString();
        string[] lines = content.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            string[] coords = lines[i].Trim().Split(new char[] { ' ', '\t' },
                              System.StringSplitOptions.RemoveEmptyEntries);
            Vector3 pos = new Vector3(float.Parse(coords[0]), float.Parse(coords[1]), float.Parse(coords[2]));
            positions.Add(pos * ScaleFactor);
        }
        return positions;
    }

    void Start()
    {
        checkpointPositions = ParseFile();
        SpawnCheckpoints();
    }

    void SpawnCheckpoints()
    {
        for (int i = 0; i < checkpointPositions.Count; i++)
        {
            GameObject cp = Instantiate(checkpointPrefab, checkpointPositions[i], Quaternion.identity);
            cp.name = "Checkpoint_" + i;
            checkpoints.Add(cp);
        }
    }

    public Vector3 GetCurrentCheckpointPosition()
    {
        return checkpointPositions[currentCheckpoint];
    }

    public void ReachCheckpoint(int index)
    {
        if (index == currentCheckpoint)
        {
            checkpoints[currentCheckpoint].SetActive(false);
            currentCheckpoint++;
            if (currentCheckpoint >= checkpointPositions.Count)
            {
                Debug.Log("Training Complete!");
            }
        }
    }
}