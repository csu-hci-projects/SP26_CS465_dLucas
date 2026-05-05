using UnityEngine;

namespace AerialNav.Navigation
{
    // Viltrumite-style flight locomotion. Attach to Locomotion alongside FistDetector.
    // Gesture contract:
    //   Fist above head (wrist Y > head Y) and extended -> ascend, speed scaled by extension
    //   Fist extended forward                           -> fly in wrist-forward direction, speed by extension
    //   Fist at chest (< minExtension)                  -> hover brake
    //   Open hand                                       -> decelerate to rest
    //
    // Grounded contract:
    //   When IsContactingTerrain, only gestures whose intended direction has a positive
    //   dot product with the surface normal are applied. All others suppress to HoverBrake.
    //   EnforceTerrainFloor strips any residual velocity pointing into the surface.
    public class ViltrumiteController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FistDetector fistDetector;
        [SerializeField] private Transform xrOrigin;
        [SerializeField] private Transform headTransform;
        [SerializeField] private Transform rightWristTransform;
        [SerializeField] private Transform leftWristTransform;

        [Header("Extension Thresholds")]
        [Tooltip("Wrist-to-head distance for hover dead zone (m).")]
        [SerializeField] private float minExtension = 1f;

        [Tooltip("Wrist-to-head distance for full speed (m).")]
        [SerializeField] private float maxExtension = 2.5f;

        [Header("Speed")]
        [Tooltip("Speed cap at full extension (m/s).")]
        [SerializeField] private float maxSpeed = 2000f;

        [Header("Cinematic Motion")]
        [Tooltip("Acceleration time constant (s). Higher = weightier ramp-up.")]
        [SerializeField] private float accelerationTau = 100f;

        [Tooltip("Deceleration lerp coefficient. Lower = longer coast.")]
        [SerializeField] private float decelerationRate = 3f;

        [Header("Terrain Safety")]
        [Tooltip("Minimum height above terrain (m).")]
        [SerializeField] private float terrainFloorOffset = 2f;

        [Tooltip("How far above the camera to start the terrain raycast (m).")]
        [SerializeField] private float raycastUpwardOffset = 100f;

        [Tooltip("Maximum raycast distance downward (m).")]
        [SerializeField] private float raycastMaxDistance = 200f;

        [Tooltip("LayerMask for terrain raycasting.")]
        [SerializeField] private LayerMask terrainLayer = ~0;

        [Header("Debug")]
        [SerializeField] private bool enableDebugLogging = false;

        private Vector3 _currentVelocity = Vector3.zero;
        private const string LOG_TAG = "[ViltrumiteController]";

        public float SpeedMetersPerSecond => _currentVelocity.magnitude;

        private void Start()
        {
            ValidateReferences();
        }

        private Vector3 GetIntendedDirection(float extension)
        {
            if (extension < minExtension)
                return Vector3.zero;

            if (rightWristTransform.position.y > headTransform.position.y)
                return Vector3.up;

            return rightWristTransform.forward;
        }

        private void Update()
        {
            if (!ReferencesValid()) return;

            bool grounded = IsContactingTerrain(out Vector3 surfaceNormal);

            if (fistDetector.IsRightFist)
            {
                float extension = Vector3.Distance(rightWristTransform.position, headTransform.position);

                if (grounded)
                {
                    Vector3 intendedDirection = GetIntendedDirection(extension);
                    bool movingAwayFromSurface = Vector3.Dot(intendedDirection, surfaceNormal) > 0f;

                    if (movingAwayFromSurface)
                    {
                        if (rightWristTransform.position.y > headTransform.position.y)
                            Ascend(extension);
                        else
                            Fly(extension);
                    }
                    else
                    {
                        HoverBrake();
                    }
                }
                else
                {
                    if (extension < minExtension)
                        HoverBrake();
                    else if (rightWristTransform.position.y > headTransform.position.y)
                        Ascend(extension);
                    else
                        Fly(extension);
                }
            }
            else
            {
                Decelerate();
            }

            ApplyMovement();
            EnforceTerrainFloor();
        }

        // Wrist above head and past dead zone — accelerate upward, speed scaled by extension
        private void Ascend(float extension)
        {
            float extensionNormalized = Mathf.Clamp01(Mathf.InverseLerp(minExtension, maxExtension, extension));
            float speed = Mathf.Pow(extensionNormalized, 2f) * maxSpeed;
            Vector3 targetVelocity = Vector3.up * speed;

            float alpha = 1f - Mathf.Exp(-Time.deltaTime / accelerationTau);
            _currentVelocity = Vector3.Lerp(_currentVelocity, targetVelocity, alpha);

            if (enableDebugLogging)
                Debug.Log($"{LOG_TAG} [ASCEND] speed={_currentVelocity.magnitude:F1}m/s | ext={extension:F2}m | extNorm={extensionNormalized:F2}");
        }

        // Fist at chest — active deceleration to hover
        private void HoverBrake()
        {
            if (_currentVelocity.sqrMagnitude < 0.01f)
            {
                _currentVelocity = Vector3.zero;
                return;
            }

            _currentVelocity = Vector3.Lerp(_currentVelocity, Vector3.zero, decelerationRate * Time.deltaTime);

            if (enableDebugLogging)
                Debug.Log($"{LOG_TAG} [HOVER-BRAKE] speed={_currentVelocity.magnitude:F1}m/s");
        }

        // Fist extended — accelerate in wrist-forward direction, scaled by extension
        private void Fly(float extension)
        {
            float extensionNormalized = Mathf.Clamp01(Mathf.InverseLerp(minExtension, maxExtension, extension));
            float speed = Mathf.Pow(extensionNormalized, 5f) * maxSpeed;
            Vector3 targetVelocity = rightWristTransform.forward * speed;

            float alpha = 1f - Mathf.Exp(-Time.deltaTime / accelerationTau);
            _currentVelocity = Vector3.Lerp(_currentVelocity, targetVelocity, alpha);

            if (enableDebugLogging)
                Debug.Log($"{LOG_TAG} [FLY] speed={_currentVelocity.magnitude:F1}m/s | ext={extension:F2}m | extNorm={extensionNormalized:F2}");
        }

        // Open hand — decelerate to rest
        private void Decelerate()
        {
            if (_currentVelocity.sqrMagnitude < 0.01f)
            {
                _currentVelocity = Vector3.zero;
                return;
            }

            _currentVelocity = Vector3.Lerp(_currentVelocity, Vector3.zero, decelerationRate * Time.deltaTime);

            if (enableDebugLogging)
                Debug.Log($"{LOG_TAG} [DECEL] speed={_currentVelocity.magnitude:F1}m/s");
        }

        private void ApplyMovement()
        {
            if (_currentVelocity.sqrMagnitude < 0.001f) return;
            xrOrigin.position += _currentVelocity * Time.deltaTime;
        }

        private bool IsContactingTerrain(out Vector3 surfaceNormal)
        {
            surfaceNormal = Vector3.up;
            Vector3 rayOrigin = headTransform.position + Vector3.up * raycastUpwardOffset;

            if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit,
                    raycastUpwardOffset + terrainFloorOffset + 0.5f, terrainLayer,
                    QueryTriggerInteraction.Ignore))
                return false;

            surfaceNormal = hit.normal;
            return (hit.point.y + terrainFloorOffset) >= headTransform.position.y;
        }

        private void EnforceTerrainFloor()
        {
            if (!IsContactingTerrain(out Vector3 surfaceNormal)) return;

            _currentVelocity = Vector3.zero;

            // Ensure the user is never closer than terrainFloorOffset to the surface
            Vector3 rayOrigin = headTransform.position + Vector3.up * raycastUpwardOffset;
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit,
                    raycastUpwardOffset + terrainFloorOffset + 0.5f, terrainLayer,
                    QueryTriggerInteraction.Ignore))
            {
                float minAllowedY = hit.point.y + terrainFloorOffset;
                if (xrOrigin.position.y < minAllowedY)
                {
                    Vector3 corrected = xrOrigin.position;
                    corrected.y = minAllowedY;
                    xrOrigin.position = corrected;
                }
            }
        }

        private void ValidateReferences()
        {
            if (fistDetector == null)
            {
                fistDetector = GetComponent<FistDetector>();
                if (fistDetector == null)
                    Debug.LogError($"{LOG_TAG} FistDetector not found on this GameObject.");
            }

            if (xrOrigin == null)
            {
                var found = FindFirstObjectByType<Unity.XR.CoreUtils.XROrigin>();
                if (found != null)
                {
                    xrOrigin = found.transform;
                    Debug.Log($"{LOG_TAG} Auto-assigned XR Origin: {xrOrigin.name}");
                }
                else Debug.LogError($"{LOG_TAG} XR Origin not found!");
            }

            if (headTransform == null)
            {
                var cam = Camera.main;
                if (cam != null)
                {
                    headTransform = cam.transform;
                    Debug.Log($"{LOG_TAG} Auto-assigned Head Transform: {headTransform.name}");
                }
                else Debug.LogError($"{LOG_TAG} Main Camera not found!");
            }

            if (rightWristTransform == null)
                Debug.LogError($"{LOG_TAG} Right Wrist Transform must be assigned.");

            if (leftWristTransform == null)
                Debug.LogError($"{LOG_TAG} Left Wrist Transform must be assigned.");
        }

        private bool ReferencesValid()
        {
            return fistDetector != null
                && xrOrigin != null
                && headTransform != null
                && rightWristTransform != null
                && leftWristTransform != null;
        }
    }
}