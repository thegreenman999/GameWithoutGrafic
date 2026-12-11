using UnityEngine;

public class Checkpoint : MonoBehaviour {

    [SerializeField]
    private int checkpointIndex;
    
    // Returns the index
    public int getIndex() {
        return checkpointIndex;
    }

}
