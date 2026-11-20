using UnityEngine;

public class Wheel : MonoBehaviour {

    public Transform wheelModel;

    [HideInInspector]
    public WheelCollider wheelCollider;

    public bool steerable;
    public bool motorized;

    private Vector3 position;
    private Quaternion rotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        wheelCollider = GetComponent<WheelCollider>();
    }

    // Update is called once per frame
    void Update() {
        wheelCollider.GetWorldPose(out position, out rotation);
        wheelModel.transform.position = position;
        wheelModel.transform.eulerAngles = rotation.eulerAngles;
        print(rotation.eulerAngles);
        print(position);
    }
}
