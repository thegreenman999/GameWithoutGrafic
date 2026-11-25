using Unity.VisualScripting;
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
        wheelModel.transform.rotation = Quaternion.Euler(
            rotation.eulerAngles.x,
            rotation.eulerAngles.y,
            90 + rotation.eulerAngles.z
            );
        print(rotation);
    }
    //new Vector3(rotation.x, wheelCollider.steerAngle, 0);
}
