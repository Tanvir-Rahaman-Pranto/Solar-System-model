using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Attach to the UFO parent object (the Main Camera should be a child of it).
public class SpacecraftController : MonoBehaviour
{
    [Header("Thrust")]
    public float thrust = 60f;            // acceleration (units/sec^2)
    public float boostMultiplier = 4f;    // hold Left Shift
    public float maxSpeed = 20f;
    public float boostMaxSpeed = 80f;

    [Header("Flight Assist (press Z to toggle)")]
    public bool flightAssist = true;      // slows you down when you let go of the keys
    public float assistDamping = 1.2f;
    public float brakeDamping = 4f;       // hold X to brake hard

    [Header("Rotation")]
    public float mouseSensitivity = 2f;
    public float rollSpeed = 70f;         // Q / E
    public float rotationSmoothing = 8f;  // higher = snappier, lower = floatier
    public bool invertY = false;

    Vector3 velocity;
    float smoothPitch, smoothYaw, smoothRoll;

    void Start()
    {
        LockCursor(true);
    }

    void Update()
    {
        HandleCursor();
        if (Cursor.lockState != CursorLockMode.Locked) return;

        if (Input.GetKeyDown(KeyCode.Z)) flightAssist = !flightAssist;

        Rotate();
        Move();
    }

    void Rotate()
    {
        float dt = Time.deltaTime;

        float pitchIn = Input.GetAxis("Mouse Y") * mouseSensitivity * (invertY ? 1f : -1f);
        float yawIn = Input.GetAxis("Mouse X") * mouseSensitivity;
        float rollIn = 0f;
        if (Input.GetKey(KeyCode.Q)) rollIn += rollSpeed * dt;  // roll left
        if (Input.GetKey(KeyCode.E)) rollIn -= rollSpeed * dt;  // roll right

        // Smooth the turning so the ship feels heavy instead of twitchy
        float t = 1f - Mathf.Exp(-rotationSmoothing * dt);
        smoothPitch = Mathf.Lerp(smoothPitch, pitchIn, t);
        smoothYaw = Mathf.Lerp(smoothYaw, yawIn, t);
        smoothRoll = Mathf.Lerp(smoothRoll, rollIn, t);

        // Rotate around the ship's own axes (full 3D freedom, like a real spacecraft)
        transform.Rotate(smoothPitch, smoothYaw, smoothRoll, Space.Self);
    }

    void Move()
    {
        float dt = Time.deltaTime;
        bool boosting = Input.GetKey(KeyCode.LeftShift);

        // Local-space thrust input: x = strafe, y = up/down, z = forward/back
        Vector3 input = Vector3.zero;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) input.z += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) input.z -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input.x += 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input.x -= 1f;
        if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.R)) input.y += 1f;   // up
        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.F) || Input.GetKey(KeyCode.C)) input.y -= 1f; // down
        if (input.sqrMagnitude > 1f) input.Normalize();

        // Thrust adds to velocity, so you keep drifting after releasing the keys
        float power = thrust * (boosting ? boostMultiplier : 1f);
        velocity += transform.TransformDirection(input) * power * dt;

        // Flight assist and brake
        if (Input.GetKey(KeyCode.X))
        {
            velocity = Vector3.Lerp(velocity, Vector3.zero, 1f - Mathf.Exp(-brakeDamping * dt));
        }
        else if (flightAssist && input == Vector3.zero)
        {
            velocity = Vector3.Lerp(velocity, Vector3.zero, 1f - Mathf.Exp(-assistDamping * dt));
        }

        // Speed limit
        float limit = boosting ? boostMaxSpeed : maxSpeed;
        if (velocity.magnitude > limit)
        {
            velocity = Vector3.Lerp(velocity, velocity.normalized * limit, 1f - Mathf.Exp(-3f * dt));
        }

        transform.position += velocity * dt;
    }

    void HandleCursor()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) LockCursor(false);
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked) LockCursor(true);
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    // Small on-screen readout
    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 24), "Speed: " + velocity.magnitude.ToString("F1"));
        GUI.Label(new Rect(10, 30, 300, 24), "Flight assist: " + (flightAssist ? "ON" : "OFF") + " (Z)");
    }
}