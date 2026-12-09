using UnityEngine;

public class FinishLine : MonoBehaviour {

    [SerializeField]
    int finishIndex;
    
    public void checkFinish(GameObject car) {

        CheckPointManager checkPointManager = car.GetComponent<CheckPointManager>();


        if (finishIndex == checkPointManager.getNextCheckpoint()) {
            GameManager.stopRace();
        }
    }

    public int getIndex() {
        return finishIndex;
    }
    

}
