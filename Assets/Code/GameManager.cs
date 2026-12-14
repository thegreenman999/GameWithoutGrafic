using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {

    [SerializeField]
    private TMP_Text checkpointsText;

    [SerializeField]
    private GameObject missingCheckpoint;

    private static bool raceStarted = false;
    private static bool raceEnded = false;

    private void Start() {
        raceStarted = false;
        raceEnded = false;
    }

    // Returns if the race has Started
    public static bool hasRaceStarted() {
        return raceStarted;
    }

    // Returns if the race has ended
    public static bool hasRaceEnded() {
        return raceEnded;
    }

    // Check if the race is started else starts the race
    public static void startRace() {
        if (raceStarted) {
            return;
        }

        raceStarted = true;

    }

    // Stops the race if there is one
    public static void stopRace() {
        if (!raceStarted) {
            return;
        }

        raceEnded = true;
        Time.timeScale = 0;
        FindFirstObjectByType<TimeManager>().saveTime();
        SceneManager.LoadScene("WinScreen", LoadSceneMode.Single);
    }

    // Uppdates the checkpoints text
    private void Update() {
        CheckPointManager checkPointManager = FindFirstObjectByType<CheckPointManager>();

        FinishLine finish = FindFirstObjectByType<FinishLine>();

        checkpointsText.text = checkPointManager.getNextCheckpoint() + "/" + finish.getIndex();
    }

    // Displays that there is a checkpoint missing
    public void MissingCheckpointDisplay(bool enable) {
        missingCheckpoint.gameObject.SetActive(enable);
    }

}
