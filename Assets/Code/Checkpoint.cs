using UnityEngine;

public class Checkpoint : MonoBehaviour {

    [SerializeField]
    private int index;
    
    // Returns the index
    public int getIndex() {
        return index;
    }

}
