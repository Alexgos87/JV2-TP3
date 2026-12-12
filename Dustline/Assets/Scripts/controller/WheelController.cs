using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class WheelController : MonoBehaviour
{
    public enum PlayerIndex
    {
        Player1,
        Player2
    }

    [Header("Input")]
    [SerializeField] private PlayerIndex player = PlayerIndex.Player1;
    [SerializeField] private InputActionReference throttleAction;
    [SerializeField] private InputActionReference steerAction;
    [SerializeField] private InputActionReference brakeAction;

    [Header("Wheel Colliders")]
    [SerializeField] private WheelCollider frontRight;
    [SerializeField] private WheelCollider frontLeft;
    [SerializeField] private WheelCollider backRight;
    [SerializeField] private WheelCollider backLeft;

    [Header("Wheel Meshes")]
    [SerializeField] private Transform frontRightTransform;
    [SerializeField] private Transform frontLeftTransform;
    [SerializeField] private Transform backRightTransform;
    [SerializeField] private Transform backLeftTransform;

    [Header("Moteur")]
    [SerializeField] private float acceleration = 2000f;
    [SerializeField] private float maxSpeed = 150f;
    [SerializeField] private float maxReverseSpeed = 30f;

    [Header("Freins")]
    [SerializeField] private float brakingForce = 3000f;
    [Range(0f, 1f)]
    [SerializeField] private float frontBrakeBias = 0.7f;
    [SerializeField] private float directionChangeSpeed = 0.5f;

    [Header("Direction")]
    [SerializeField] private AnimationCurve steeringCurve = new AnimationCurve(
        new Keyframe(0f, 35f),
        new Keyframe(60f, 20f),
        new Keyframe(150f, 8f));
    [SerializeField] private float steerSmoothing = 8f;
    [Range(0f, 1f)]
    [SerializeField] private float countersteer = 1f;
    [SerializeField] private float maxSteerAngle = 60f;

    [Header("Adhérence")]
    [SerializeField] private float forwardStiffness = 2f;
    [SerializeField] private float sidewaysStiffness = 2f;

    [Header("Stabilité")]
    [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.5f, 0f);

    [Header("Traces de pneus")]
    public GameObject tireTrail;
    [SerializeField] private float trailSlip = 0.4f;
    [SerializeField] private float trailHeight = 0.02f;

    [Header("Décélération")]
    [SerializeField] private float engineBrakingDeceleration = 0.5f;

    private Rigidbody rb;
    private float currentSteer = 0f;
    private WheelCollider[] wheels;
    private TrailRenderer[] trails;
    private int playerIndex = 1;

    public void SetPlayerIndex(int index)
    {
        playerIndex = Mathf.Clamp(index, 1, 2);
    }

    private InputAction ResolveAction(InputActionReference reference, string playerOneName, string playerTwoName)
    {
        if (playerIndex == 1 && reference != null)
            return reference.action;

        string actionName = playerIndex == 1 ? playerOneName : playerTwoName;
        return InputSystem.actions.FindAction(actionName);
    }

    public void SetPlayer(PlayerIndex playerIndex)
    {
        player = playerIndex;

        if (isActiveAndEnabled)
        {
            EnableActions();
        }
    }

    private InputAction GetThrottleAction()
    {
        return FindAction(
            player == PlayerIndex.Player1 ? "Throttle_player1" : "Throttle_player2",
            throttleAction);
    }

    private InputAction GetSteerAction()
    {
        return FindAction(
            player == PlayerIndex.Player1 ? "Steer_player1" : "Steer_player2",
            steerAction);
    }

    private InputAction GetBrakeAction()
    {
        return FindAction(
            player == PlayerIndex.Player1 ? "brake_player1" : "brake_player2",
            brakeAction);
    }

    private static InputAction FindAction(string actionName, InputActionReference fallback)
    {
        if (fallback != null)
        {
            InputActionMap map = fallback.action.actionMap;
            if (map != null)
            {
                InputAction action = map.FindAction(actionName);
                if (action != null) return action;
            }
        }

        return null;
    }

    private void EnableActions()
    {
        EnableAction(GetThrottleAction());
        EnableAction(GetSteerAction());
        EnableAction(GetBrakeAction());
    }

    private void DisableActions()
    {
        DisableAction(GetThrottleAction());
        DisableAction(GetSteerAction());
        DisableAction(GetBrakeAction());
    }

    private static void EnableAction(InputAction action)
    {
        if (action != null) action.Enable();
    }

    private static void DisableAction(InputAction action)
    {
        if (action != null) action.Disable();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass += centerOfMassOffset;

        SetFriction(frontRight);
        SetFriction(frontLeft);
        SetFriction(backRight);
        SetFriction(backLeft);

        CreateTrails();
    }

    private void OnEnable()
    {
        EnableActions();
    }

    private void OnDisable()
    {
        DisableActions();
    }

    private void FixedUpdate()
    {
        InputAction throttle = GetThrottleAction();
        InputAction steer = GetSteerAction();
        InputAction brake = GetBrakeAction();

        float gas = throttle != null ? throttle.ReadValue<float>() : 0f;
        float steerInput = steer != null ? steer.ReadValue<float>() : 0f;
        bool handBrake = brake != null && brake.IsPressed();

        Vector3 velocity = rb.linearVelocity;
        float forwardSpeed = Vector3.Dot(velocity, transform.forward);
        float speedKmh = velocity.magnitude * 3.6f;

        ApplyBrake(gas, forwardSpeed, handBrake);
        ApplyEngineBraking(gas, velocity, handBrake);
        ApplyMotor(gas, forwardSpeed, handBrake);
        ApplySteering(steerInput, velocity, speedKmh);
    }

    private void ApplyBrake(float gas, float forwardSpeed, bool handBrake)
    {
        float brakeInput = 0f;
        if ((gas > 0f && forwardSpeed < -directionChangeSpeed) ||
            (gas < 0f && forwardSpeed > directionChangeSpeed))
        {
            brakeInput = Mathf.Abs(gas);
        }

        if (handBrake)
        {
            brakeInput = 1f;
        }

        brakeInput = Mathf.Clamp01(brakeInput);

        float front = brakeInput * brakingForce * frontBrakeBias;
        float back = brakeInput * brakingForce * (1f - frontBrakeBias);

        frontRight.brakeTorque = front;
        frontLeft.brakeTorque = front;
        backRight.brakeTorque = back;
        backLeft.brakeTorque = back;
    }

    private void ApplyEngineBraking(float gas, Vector3 velocity, bool handBrake)
    {
        if (handBrake || Mathf.Abs(gas) > 0.01f)
        {
            return;
        }

        float engineBrakeTorque = -engineBrakingDeceleration * rb.mass;
        rb.AddForce(transform.forward * engineBrakeTorque);
    }

    private void ApplyMotor(float gas, float forwardSpeed, bool handBrake)
    {
        float torque = acceleration * gas;

        float forwardKmh = forwardSpeed * 3.6f;
        if (gas > 0f && forwardKmh >= maxSpeed) torque = 0f;
        if (gas < 0f && -forwardKmh >= maxReverseSpeed) torque = 0f;

        if (handBrake) torque = 0f;

        backRight.motorTorque = torque;
        backLeft.motorTorque = torque;
    }

    private void ApplySteering(float steerInput, Vector3 velocity, float speedKmh)
    {
        currentSteer = Mathf.Lerp(currentSteer, steerInput, steerSmoothing * Time.fixedDeltaTime);

        float steerAngle = currentSteer * steeringCurve.Evaluate(speedKmh);

        float slipAngle = Vector3.Angle(transform.forward, velocity - transform.forward);
        if (slipAngle < 120f)
        {
            Vector3 flatVelocity = Vector3.ProjectOnPlane(velocity, transform.up);
            steerAngle += Vector3.SignedAngle(transform.forward, flatVelocity + transform.forward, transform.up) * countersteer;
        }

        steerAngle = Mathf.Clamp(steerAngle, -maxSteerAngle, maxSteerAngle);
        frontRight.steerAngle = steerAngle;
        frontLeft.steerAngle = steerAngle;
    }

    private void Update()
    {
        UpdateWheel(frontLeft, frontLeftTransform);
        UpdateWheel(frontRight, frontRightTransform);
        UpdateWheel(backLeft, backLeftTransform);
        UpdateWheel(backRight, backRightTransform);

        UpdateTrails();
    }

    private void SetFriction(WheelCollider col)
    {
        WheelFrictionCurve forward = col.forwardFriction;
        forward.stiffness = forwardStiffness;
        col.forwardFriction = forward;

        WheelFrictionCurve sideways = col.sidewaysFriction;
        sideways.stiffness = sidewaysStiffness;
        col.sidewaysFriction = sideways;
    }

    private void CreateTrails()
    {
        wheels = new[] { frontRight, frontLeft, backRight, backLeft };
        trails = new TrailRenderer[wheels.Length];
        if (tireTrail == null) return;

        for (int i = 0; i < wheels.Length; i++)
        {
            GameObject trail = Instantiate(tireTrail, wheels[i].transform.position,
                transform.rotation * Quaternion.Euler(90f, 0f, 0f), wheels[i].transform);
            trails[i] = trail.GetComponent<TrailRenderer>();
            if (trails[i] == null) continue;

            trails[i].alignment = LineAlignment.TransformZ;
            trails[i].emitting = false;
        }
    }

    private void UpdateTrails()
    {
        for (int i = 0; i < wheels.Length; i++)
        {
            if (trails[i] == null) continue;

            bool slipping = false;
            if (wheels[i].GetGroundHit(out WheelHit hit))
            {
                trails[i].transform.position = hit.point + hit.normal * trailHeight;
                slipping = Mathf.Abs(hit.forwardSlip) + Mathf.Abs(hit.sidewaysSlip) > trailSlip;
            }
            trails[i].emitting = slipping;
        }
    }

    private void UpdateWheel(WheelCollider col, Transform wheel)
    {
        col.GetWorldPose(out Vector3 position, out Quaternion rotation);
        wheel.position = position;
        wheel.rotation = rotation;
    }
}