using UnityEngine;
using UnityEngine.InputSystem;

// Space        = thrust (pushes out of the rocket's bottom, so it flies the way it leans)
// Arrow keys   = lean that way on screen: Up = forward, Down = back, Left = left, Right = right
// Let go of the arrows and the rocket straightens up by itself.
// Lean towards where you want to go and hold Space.
public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] float thrustStrength = 750f;
    [SerializeField] float leanSpeed = 40f;      // degrees per second while an arrow is held
    [SerializeField] float maxLean = 25f;        // can't lean further than this
    [SerializeField] float levelSpeed = 30f;     // how fast it straightens up when the arrows are released
    [SerializeField] ParticleSystem mainEngineParticles;
    [SerializeField] ParticleSystem leftThrusterParticles;
    [SerializeField] ParticleSystem rightThrusterParticles;

    InputAction steer;
    Rigidbody rb;
    Quaternion facing;      // the direction the rocket faces never changes, so the camera never swings
    Vector2 lean;           // x = sideways lean, y = forward lean, in degrees

    private void Awake()
    {
        steer = new InputAction("Steer", InputActionType.Value);
        steer.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
    }

    private void OnEnable()
    {
        thrust.Enable();
        steer.Enable();
    }

    private void OnDisable()
    {
        thrust.Disable();
        steer.Disable();
        Stop(mainEngineParticles);
        Stop(leftThrusterParticles);
        Stop(rightThrusterParticles);
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        facing = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
    }

    private void FixedUpdate()
    {
        ProcessThrust();
        ProcessLean();
    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);
            Play(mainEngineParticles);
        }
        else
        {
            Stop(mainEngineParticles);
        }
    }

    private void ProcessLean()
    {
        Vector2 input = steer.ReadValue<Vector2>();
        lean.x = LeanTowards(lean.x, input.x);
        lean.y = LeanTowards(lean.y, input.y);

        // Side thrusters: leaning right fires the left thruster (it pushes you right), and the other way round.
        if (input.x > 0) { Play(leftThrusterParticles); Stop(rightThrusterParticles); }
        else if (input.x < 0) { Play(rightThrusterParticles); Stop(leftThrusterParticles); }
        else { Stop(leftThrusterParticles); Stop(rightThrusterParticles); }

        // Forward lean tips the top towards +Z, sideways lean tips it towards +X.
        // The rocket always sits exactly at this angle: bumps can't send it spinning.
        rb.angularVelocity = Vector3.zero;
        rb.MoveRotation(facing * Quaternion.Euler(lean.y, 0f, -lean.x));
    }

    float LeanTowards(float current, float input)
    {
        if (input != 0f)
            return Mathf.Clamp(current + input * leanSpeed * Time.fixedDeltaTime, -maxLean, maxLean);
        return Mathf.MoveTowards(current, 0f, levelSpeed * Time.fixedDeltaTime);
    }

    static void Play(ParticleSystem ps)
    {
        if (ps != null && !ps.isPlaying) ps.Play();
    }

    static void Stop(ParticleSystem ps)
    {
        if (ps != null && ps.isPlaying) ps.Stop();
    }
}
