using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class CheckpointSystem : MonoBehaviour
{
    public TextAsset file;
    public GameObject checkpointPrefab;
    public GameManager gameManager;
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
    void Awake()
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
        UpdateCheckpointColors();
    }
    public Vector3 GetCheckpointPosition(int index)
    {
        return checkpointPositions[index];
    }
    public Vector3 GetCurrentCheckpointPosition()
    {
        int respawnIndex = Mathf.Max(0, currentCheckpoint - 1);
        return checkpointPositions[respawnIndex];
    }
    public Vector3 GetNextCheckpointPosition()
    {
        int index = Mathf.Min(currentCheckpoint, checkpointPositions.Count - 1);
        return checkpointPositions[index];
    }
    public void ReachCheckpoint(int index)
    {
        if (Time.time < 0.5f) return;
        if (index == currentCheckpoint)
        {
            StartCoroutine(CheckpointReachedEffect(currentCheckpoint));
            currentCheckpoint++;
            if (currentCheckpoint >= checkpointPositions.Count)
            {
                UnityEngine.Debug.Log("Training Complete!");
                gameManager.StopRace();
            }
        }
    }
    IEnumerator CheckpointReachedEffect(int index)
    {
        Renderer rend = checkpoints[index].GetComponent<Renderer>();
        rend.material.SetColor("_BaseColor", Color.green);
        yield return new WaitForSeconds(0.5f);
        checkpoints[index].SetActive(false);
        UpdateCheckpointColors();
    }
    public void UpdateCheckpointColors()
    {
        for (int i = 0; i < checkpoints.Count; i++)
        {
            if (!checkpoints[i].activeSelf) continue;
            Renderer rend = checkpoints[i].GetComponent<Renderer>();
            if (i == currentCheckpoint)
            {
                rend.material.SetColor("_BaseColor", Color.blue);
            }
            else
            {
                rend.material.SetColor("_BaseColor", Color.red);
            }
        }
    }
}