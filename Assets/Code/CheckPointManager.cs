using UnityEngine;

public class CheckPointManager : MonoBehaviour {

    private int nextCheckpointIndex = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other) {
        Checkpoint checkpoint = other.GetComponent<Checkpoint>();
        if (checkpoint == null) {
            FinishLine finishLine = other.GetComponent<FinishLine>();
            if (finishLine != null) {
                finishLine.checkFinish(this.gameObject);
            }
            return;
        }

        int index = checkpoint.getIndex();

        if (nextCheckpointIndex == index) {
            nextCheckpointIndex++;
            print(nextCheckpointIndex);
            return;
        }
        // TODO: handle if misst a checkpoint
    }

    public int getNextCheckpoint() {
        return nextCheckpointIndex;
    }
}
