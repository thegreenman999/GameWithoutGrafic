using UnityEngine;

public class FinishLine : MonoBehaviour {

    [SerializeField]
    int finishIndex;
    
    // Checks if the player has the last checkpoint and stop the race
    public void checkFinish(GameObject car) {

        CheckPointManager checkPointManager = car.GetComponent<CheckPointManager>();


        if (finishIndex == checkPointManager.getNextCheckpoint()) {
            GameManager.stopRace();
        }
    }

    // Returns the index of the finish line
    public int getIndex() {
        return finishIndex;
    }
    

}
