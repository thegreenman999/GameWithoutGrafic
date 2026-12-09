using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour {

    [SerializeField]
    private TMP_Text checkpointsText;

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
    }

    private void Update() {
        CheckPointManager checkPointManager = FindFirstObjectByType<CheckPointManager>();

        FinishLine finish = FindFirstObjectByType<FinishLine>();

        checkpointsText.text = checkPointManager.getNextCheckpoint() + "/" + finish.getIndex();
    }

}
