using UnityEngine;

public class GameManager : MonoBehaviour {

    private static bool raceStarted;



    public static bool hasRaceStarted() {
        return raceStarted;
    }

    public static void startRace() {
        if (raceStarted) {
            return;
        }

        raceStarted = true;

    }

}
