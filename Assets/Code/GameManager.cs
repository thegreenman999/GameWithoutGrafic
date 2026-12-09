using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour {

    [SerializeField]
    private TMP_Text checkpointsText;

    [SerializeField]
    private TMP_Text missingCheckpoint;

    private static bool raceStarted = false;
    private static bool raceEnded = false;


    public static bool hasRaceStarted() {
        return raceStarted;
    }

    public static bool hasRaceEnded() {
        return raceEnded;
    }

    public static void startRace() {
        if (raceStarted) {
            return;
        }

        raceStarted = true;

    }

    public static void stopRace() {
        if (!raceStarted) {
            return;
        }

        raceEnded = true;
        Time.timeScale = 0;
        FindFirstObjectByType<TimeManager>().saveTime();
    }

    private void Update() {
        CheckPointManager checkPointManager = FindFirstObjectByType<CheckPointManager>();

        FinishLine finish = FindFirstObjectByType<FinishLine>();

        checkpointsText.text = checkPointManager.getNextCheckpoint() + "/" + finish.getIndex();
    }

    public void MissingCheckpointDisplay(bool enable) {
        missingCheckpoint.gameObject.SetActive(enable);
    }

}
