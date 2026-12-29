using UnityEngine;

public class RealisticRaceController : MonoBehaviour
{
    [Header("Car Physics")]
    public Rigidbody rb;
    public float maxSpeed = 65f;
    public float accelForce = 2800f;
    public float brakeForce = 3500f;
    public float turnTorque = 900f;

    [Header("Boost / NOS")]
    public float boostMultiplier = 1.65f;
    public float boostMeter = 100f;
    public float boostDrainRate = 28f;
    public float boostRechargeRate = 10f;
    public Camera activeCamera;
    public float normalFOV = 60f;
    public float boostFOV = 78f;

    [Header("Cameras (1-Click Cockpit Toggle)")]
    public Transform chaseCamAnchor;
    public Transform cockpitCamAnchor;
    public Transform steeringWheelMesh;
    public float maxWheelVisualAngle = 35f;
    private bool isCockpitView = false;

    [Header("5-Min Dynamic Difficulty")]
    public float raceDuration = 300f; // 5 minutes
    private float elapsedTime = 0f;
    public int currentPhase = 1; // 1 to 5
    public float trafficDensityMultiplier = 1f;

    [Header("Mobile UI Input States")]
    public bool gasPressed;
    public bool brakePressed;
    public bool boostPressed;
    public float steerInput; // -1 to 1

    public float ElapsedTime => elapsedTime;
    public bool IsRaceFinished => elapsedTime >= raceDuration;

    void Update()
    {
        UpdateRaceDifficulty();
        UpdateCameraRig();
        UpdateSteeringVisual();
    }

    void FixedUpdate()
    {
        if (IsRaceFinished || rb == null) return;

        float speed = rb.linearVelocity.magnitude;
        bool canBoost = boostPressed && boostMeter > 1f && gasPressed;

        if (canBoost)
            boostMeter = Mathf.Max(0f, boostMeter - boostDrainRate * Time.fixedDeltaTime);
        else
            boostMeter = Mathf.Min(100f, boostMeter + boostRechargeRate * Time.fixedDeltaTime);

        if (gasPressed && speed < maxSpeed * (canBoost ? boostMultiplier : 1.15f))
        {
            float force = accelForce * (canBoost ? boostMultiplier : 1f);
            rb.AddForce(transform.forward * force, ForceMode.Acceleration);
        }

        if (brakePressed)
        {
            if (Vector3.Dot(rb.linearVelocity, transform.forward) > 1.5f)
                rb.AddForce(-transform.forward * brakeForce, ForceMode.Acceleration);
            else
                rb.AddForce(-transform.forward * (accelForce * 0.5f), ForceMode.Acceleration);
        }

        float speedFactor = Mathf.Clamp01(speed / 12f);
        float reverseSign = Vector3.Dot(rb.linearVelocity, transform.forward) >= -0.5f ? 1f : -1f;
        rb.AddTorque(Vector3.up * (steerInput * turnTorque * speedFactor * reverseSign), ForceMode.Force);

        if (activeCamera != null)
        {
            float targetFOV = canBoost ? boostFOV : normalFOV;
            activeCamera.fieldOfView = Mathf.Lerp(activeCamera.fieldOfView, targetFOV, Time.fixedDeltaTime * 8f);
        }
    }

    void UpdateRaceDifficulty()
    {
        elapsedTime += Time.deltaTime;
        int newPhase = Mathf.Clamp(Mathf.FloorToInt(elapsedTime / 60f) + 1, 1, 5);

        if (newPhase != currentPhase)
        {
            currentPhase = newPhase;
            trafficDensityMultiplier = 1f + (currentPhase - 1) * 0.45f;
        }
    }

    void UpdateCameraRig()
    {
        if (activeCamera == null) return;
        Transform target = isCockpitView ? cockpitCamAnchor : chaseCamAnchor;
        if (target == null) return;

        float lerpSpeed = isCockpitView ? 25f : 8f;
        activeCamera.transform.position = Vector3.Lerp(activeCamera.transform.position, target.position, Time.deltaTime * lerpSpeed);
        activeCamera.transform.rotation = Quaternion.Slerp(activeCamera.transform.rotation, target.rotation, Time.deltaTime * lerpSpeed);
    }

    void UpdateSteeringVisual()
    {
        if (steeringWheelMesh == null) return;
        float targetAngle = -steerInput * maxWheelVisualAngle;
        steeringWheelMesh.localRotation = Quaternion.Euler(0f, 0f, targetAngle);
    }

    public void ToggleCameraView() => isCockpitView = !isCockpitView;
    public void SetGas(bool pressed) => gasPressed = pressed;
    public void SetBrake(bool pressed) => brakePressed = pressed;
    public void SetBoost(bool pressed) => boostPressed = pressed;
    public void SetSteer(float value) => steerInput = Mathf.Clamp(value, -1f, 1f);
}
