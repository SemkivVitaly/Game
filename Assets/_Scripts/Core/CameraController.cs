using UnityEngine;
using System.Collections;

/// <summary>
/// A third-person orbit camera controller with collision detection and shake effects.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The target transform for the camera to follow.")]
    public Transform target;
    [Tooltip("The default offset from the target.")]
    public Vector3 offset = new Vector3(0, 2, -5);

    [Header("Controls")]
    [Tooltip("How fast the camera rotates.")]
    public float lookSensitivity = 2.0f;
    [Tooltip("How fast the camera moves to its target position. Higher values are faster.")]
    public float smoothSpeed = 15.0f;
    [Tooltip("The minimum vertical angle in degrees.")]
    public float minYAngle = -80f;
    [Tooltip("The maximum vertical angle in degrees.")]
    public float maxYAngle = 80f;

    [Header("Collision")]
    [Tooltip("Layers the camera will collide with.")]
    public LayerMask collisionLayers = ~0;
    [Tooltip("The radius of the sphere used for collision detection to prevent clipping.")]
    public float collisionRadius = 0.2f;
    [Tooltip("A small buffer distance to keep the camera from touching the collision surface.")]
    public float collisionBuffer = 0.1f;
    [Tooltip("How quickly the camera returns to its original distance after a collision is resolved.")]
    public float collisionReturnSpeed = 5f;

    // Private state variables
    private float _yaw;
    private float _pitch;
    private float _currentDistance;
    private Vector3 _shakeOffset = Vector3.zero;
    private Coroutine _shakeCoroutine;

    private void Start()
    {
        if (target != null)
        {
            // Initialize rotation based on the initial angle to the target to prevent snapping
            Vector3 initialDirection = (transform.position - target.position).normalized;
            Quaternion initialRotation = Quaternion.LookRotation(-initialDirection);
            _yaw = initialRotation.eulerAngles.y;
            _pitch = initialRotation.eulerAngles.x;
        }
        
        _currentDistance = offset.magnitude;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        // The update loop follows a clear, sequential process:
        // 1. Calculate the desired rotation from input.
        Quaternion desiredRotation = HandleRotation();

        // 2. Calculate the desired position, adjusting for collisions.
        Vector3 desiredPosition = HandlePositionAndCollision(desiredRotation);

        // 3. Apply any active camera shake.
        Vector3 finalPosition = desiredPosition + _shakeOffset;

        // 4. Apply the final rotation and smoothly move to the final position.
        transform.rotation = desiredRotation;
        transform.position = Vector3.Lerp(transform.position, finalPosition, smoothSpeed * Time.deltaTime);
    }

    private Quaternion HandleRotation()
    {
        // Mouse input is not frame-rate dependent, so we don't multiply by Time.deltaTime
        float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;

        _yaw += mouseX;
        _pitch -= mouseY;
        _pitch = Mathf.Clamp(_pitch, minYAngle, maxYAngle);

        return Quaternion.Euler(_pitch, _yaw, 0);
    }

    private Vector3 HandlePositionAndCollision(Quaternion rotation)
    {
        float desiredDistance = offset.magnitude;
        Vector3 desiredDirection = (rotation * offset).normalized;

        // Perform a spherecast from the target to the desired camera position to detect collisions
        RaycastHit hit;
        Vector3 rayStart = target.position;
        if (Physics.SphereCast(rayStart, collisionRadius, desiredDirection, out hit, desiredDistance, collisionLayers, QueryTriggerInteraction.Ignore))
        {
            // If we hit something, adjust the distance to be just in front of the hit point
            _currentDistance = hit.distance - collisionBuffer;
        }
        else
        {
            // If no collision, smoothly return to the desired distance
            _currentDistance = Mathf.Lerp(_currentDistance, desiredDistance, collisionReturnSpeed * Time.deltaTime);
        }
        
        // Ensure distance is never negative
        _currentDistance = Mathf.Max(_currentDistance, 0);

        // Calculate the final desired position based on the adjusted distance
        return rayStart + desiredDirection * _currentDistance;
    }

    /// <summary>
    /// Sets a new target for the camera to follow.
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    /// <summary>
    /// Sets a new offset for the camera.
    /// </summary>
    public void SetOffset(Vector3 newOffset)
    {
        offset = newOffset;
    }

    /// <summary>
    /// Triggers a camera shake effect.
    /// </summary>
    /// <param name="intensity">The maximum displacement of the shake.</param>
    /// <param name="duration">How long the shake should last in seconds.</param>
    public void Shake(float intensity, float duration)
    {
        // Stop any existing shake coroutine to prevent conflicts
        if (_shakeCoroutine != null)
        {
            StopCoroutine(_shakeCoroutine);
        }
        _shakeCoroutine = StartCoroutine(ShakeCoroutine(intensity, duration));
    }

    private IEnumerator ShakeCoroutine(float intensity, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            // Calculate shake strength, decreasing over time
            float strength = Mathf.Lerp(intensity, 0, elapsed / duration);
            _shakeOffset = Random.insideUnitSphere * strength;

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Reset shake offset once the coroutine is finished
        _shakeOffset = Vector3.zero;
    }
}