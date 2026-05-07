using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public Transform drone;
    public CheckpointSystem checkpointSystem;

    [Header("Countdown")]
    public float countdownTime = 3f;
    public TMP_Text countdownText;
    public TMP_Text stopwatchText;

    private float countdown;
    private float stopwatch = 0f;
    private bool countdownActive = false;
    private bool raceActive = false;

    void Start()
    {
        // position drone at first checkpoint facing second
        Vector3 startPos = checkpointSystem.GetCheckpointPosition(0);
        Vector3 nextPos = checkpointSystem.GetCheckpointPosition(1);

        startPos.z += 50; 

        drone.position = startPos;
        drone.rotation = Quaternion.LookRotation(nextPos - startPos);
        drone.eulerAngles = new Vector3(0, drone.eulerAngles.y, 0); // zero pitch and roll

        // start countdown
        countdown = countdownTime;
        countdownActive = true;

        // disable drone movement
        drone.GetComponent<DroneController>().enabled = false;
    }

    void Update()
    {
        if (countdownActive)
        {
            countdown -= Time.deltaTime;
            countdownText.text = Mathf.CeilToInt(countdown).ToString();

            if (countdown <= 0)
            {
                countdownActive = false;
                raceActive = true;
                countdownText.text = "GO!";
                Invoke("HideCountdown", 1f);
                drone.GetComponent<DroneController>().enabled = true;
            }
        }

        if (raceActive)
        {
            stopwatch += Time.deltaTime;
            int minutes = Mathf.FloorToInt(stopwatch / 60);
            int seconds = Mathf.FloorToInt(stopwatch % 60);
            int milliseconds = Mathf.FloorToInt((stopwatch * 100) % 100);
            stopwatchText.text = string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);
        }
    }

    void HideCountdown()
    {
        countdownText.gameObject.SetActive(false);
    }

    public void StopRace()
    {
        raceActive = false;
        drone.GetComponent<DroneController>().enabled = false;
        stopwatchText.text = "FINISHED: " + stopwatchText.text;
    }

    public void StartCountdown()
    {
        countdown = countdownTime;
        countdownActive = true;
        countdownText.gameObject.SetActive(true);
        drone.GetComponent<DroneController>().enabled = false;
    }
}