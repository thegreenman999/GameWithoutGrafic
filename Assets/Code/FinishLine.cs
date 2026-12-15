using UnityEngine;

public class FinishLine : Checkpoint {

    // Checks if the player has the last checkpoint and stop the race
    public void checkFinish(GameObject car) {

        CheckPointManager checkPointManager = car.GetComponent<CheckPointManager>();


        if (getIndex() == checkPointManager.getNextCheckpoint()) {
            GameManager.stopRace();
        }
    }

}
