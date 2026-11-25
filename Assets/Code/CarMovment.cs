using UnityEngine;

public class CarMovment : MonoBehaviour {


    [Header("Car Properties")]
    public float motorTorque = 2000f;
    public float brakeTorque = 2000f;
    public float maxSpeed = 20f;
    public float steeringRange = 30f;
    public float steeringRangeAtMaxSpeed = 10f;
    public float centreOfGravityOffset = -1f;
    public float handBrakeTorque = 4000f;

    Rigidbody rigidbody;

    Wheel[] wheels;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        rigidbody = GetComponent<Rigidbody>();

        // Adjust center of mass to improve stability and prevent rolling
        Vector3 centerOfMass = rigidbody.centerOfMass;
        centerOfMass.y += centreOfGravityOffset;
        rigidbody.centerOfMass = centerOfMass;

        wheels = GetComponentsInChildren<Wheel>();
    }

    // Update is called once per frame
    void Update() {
        
    }


    void FixedUpdate() {

        float vInput = getAcceleration();
        float hInput = getSteering();


        float forwardSpeed = Vector3.Dot(transform.forward, rigidbody.linearVelocity);
        float speedFactor = Mathf.InverseLerp(0, maxSpeed, Mathf.Abs(forwardSpeed));

        // Reduce motor torque and steering at high speeds for better handling
        float currentMotorTorque = Mathf.Lerp(motorTorque, 0, speedFactor);
        float currentSteerRange = Mathf.Lerp(steeringRange, steeringRangeAtMaxSpeed, speedFactor);

        // Determine if the player is accelerating or trying to reverse
        bool isAccelerating = Mathf.Sign(vInput) == Mathf.Sign(forwardSpeed);

        bool isBreaking = Input.GetKey(KeyBindManager.getKeyCode("handbreak"));

        foreach (Wheel wheel in wheels) {
            if (wheel.steerable) {
                wheel.wheelCollider.steerAngle = hInput * currentSteerRange;
            }
            if (isAccelerating) {
                if (wheel.motorized) {
                    wheel.wheelCollider.motorTorque = vInput * currentMotorTorque;
                }
                wheel.wheelCollider.brakeTorque = 0f;
            }
            else {
                wheel.wheelCollider.motorTorque = 0f;
                wheel.wheelCollider.brakeTorque = Mathf.Abs(vInput) * brakeTorque;
            }
            if (isBreaking) {
                wheel.wheelCollider.brakeTorque = handBrakeTorque;
            }
        }
    }


    private int getSteering() {
        if (Input.GetKey(KeyBindManager.getKeyCode("left"))) {
            return -1;
        }
        else if (Input.GetKey(KeyBindManager.getKeyCode("right"))) {
            return  1;
        }
        else {
            return 0;
        }
    }

    private int getAcceleration() {
        if (Input.GetKey(KeyBindManager.getKeyCode("accelerat"))) {
            return 1;
        }
        else if (Input.GetKey(KeyBindManager.getKeyCode("break"))) {
            return -1;
        }
        else {
            return 0;
        }
    }
}
