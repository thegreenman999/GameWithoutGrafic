using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CheckPointManager : MonoBehaviour {

    private int nextCheckpointIndex = 1;

    [SerializeField]
    List<Checkpoint> checkpoints;

    private void OnTriggerEnter(Collider other) {
        // Gets the collider is a checkpoint
        Checkpoint checkpoint = other.GetComponent<Checkpoint>();
        if (checkpoint == null) {
            // If not, checks if it is the finish line
            FinishLine finishLine = other.GetComponent<FinishLine>();
            if (finishLine != null) {
                // If it is the finish it checks last checkpoint
                finishLine.checkFinish(this.gameObject);
            }
            return;
        }

        // Gets the checkpoint index
        int index = checkpoint.getIndex();

        // Gets the game manager
        GameManager gameManager = FindFirstObjectByType<GameManager>();

        // Checks if the next checkpoint index if the same as the checkpoint
        if (nextCheckpointIndex == index) {
            nextCheckpointIndex++;
        }

        // Handles if one is missing a checkpoint
        gameManager.MissingCheckpointDisplay(checkCheckpoint(checkpoint));

    }

    // Returns the next checkpoint index
    public int getNextCheckpoint() {
        return nextCheckpointIndex;
    }

    // Checks if the checkpoint is the first need to get
    private bool checkCheckpoint(Checkpoint checkpoint) {
        if (checkpoint == checkpoints.ElementAt<Checkpoint>(0)) {
            checkpoints.RemoveAt(0);
            return false;
        }
        else {
            return true;
        }
    }

    public Vector3 getCheckpointPos() {
        Checkpoint checkpoint = checkpoints.ElementAt<Checkpoint>(0);
        print(transform.forward);
        Vector3 pos = checkpoint.transform.position - transform.forward;

        return pos; 
    }
}
