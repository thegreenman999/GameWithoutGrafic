using UnityEngine;

public class Checkpoint : MonoBehaviour {

    [SerializeField]
    private int checkpointIndex;
    
    public int getIndex() {
        return checkpointIndex;
    }

}
