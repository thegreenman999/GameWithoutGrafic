using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CheckPointManager : MonoBehaviour {

    private int nextCheckpointIndex = 1;

    [SerializeField]
    List<Checkpoint> checkpoints;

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

        GameManager gameManager = FindFirstObjectByType<GameManager>();

        if (nextCheckpointIndex == index) {
            nextCheckpointIndex++;
        }
        // handle if misst a checkpoint
        gameManager.MissingCheckpointDisplay(checkCheckpoint(checkpoint));

    }

    public int getNextCheckpoint() {
        return nextCheckpointIndex;
    }

    private bool checkCheckpoint(Checkpoint checkpoint) {
        if (checkpoint == checkpoints.ElementAt<Checkpoint>(0)) {
            checkpoints.RemoveAt(0);
            return false;
        }
        else {
            return true;
        }
    }
}
