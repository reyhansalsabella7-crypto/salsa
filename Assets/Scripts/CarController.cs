using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public string carName = "Mobil";
    public float maxSpeed = 150f;      // km/jam
    public float motorTorque = 1200f;  // akselerasi
    public float steerAngle = 30f;     // handling
    public float grip = 1.5f;
    public float brakeTorque = 3000f;
    public WheelCollider[] wheels;     // FL, FR, RL, RR
    public Transform[] visuals;        // urutan sama
    [HideInInspector] public bool canDrive;

    Rigidbody rb;
    float gas, steer;
    bool handbrake;

    public float SpeedKmh { get { return rb ? rb.linearVelocity.magnitude * 3.6f : 0f; } }
    public bool IsBraking { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, 0.2f, 0f);
        foreach (WheelCollider w in wheels)
        {
            WheelFrictionCurve f = w.sidewaysFriction;
            f.stiffness = grip;
            w.sidewaysFriction = f;
        }
    }

    void Update()
    {
        gas = canDrive ? Input.GetAxisRaw("Vertical") : 0f;
        steer = canDrive ? Input.GetAxis("Horizontal") : 0f;
        handbrake = canDrive && Input.GetKey(KeyCode.Space);
        for (int i = 0; i < wheels.Length; i++)
        {
            Vector3 p; Quaternion r;
            wheels[i].GetWorldPose(out p, out r);
            visuals[i].SetPositionAndRotation(p, r);
        }
    }

    void FixedUpdate()
    {
        float forward = transform.InverseTransformDirection(rb.linearVelocity).z;
        // S saat maju = rem, S saat berhenti = mundur
        bool braking = (gas < 0 && forward > 1f) || (gas > 0 && forward < -1f);
        float limit = gas < 0 ? 40f : maxSpeed;
        float torque = (!braking && SpeedKmh < limit) ? gas * motorTorque : 0f;
        // makin cepat, sudut belok makin kecil agar stabil
        float angle = steer * Mathf.Lerp(steerAngle, steerAngle * 0.35f, SpeedKmh / maxSpeed);
        IsBraking = canDrive && (braking || handbrake) && SpeedKmh > 8f;

        for (int i = 0; i < wheels.Length; i++)
        {
            bool front = i < 2;
            wheels[i].steerAngle = front ? angle : 0f;
            wheels[i].motorTorque = torque;
            float brake = braking ? brakeTorque : 0f;
            if (handbrake && !front) brake = brakeTorque * 2f;
            if (!canDrive) brake = brakeTorque;
            wheels[i].brakeTorque = brake;
        }
        rb.AddForce(-transform.up * rb.linearVelocity.magnitude * 50f); // downforce
    }
}
