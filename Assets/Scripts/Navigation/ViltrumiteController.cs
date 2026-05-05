using UnityEngine;

namespace AerialNav.Navigation
{
    public class ViltrumiteController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FistDetector fistDetector;
        [SerializeField] private Transform xrOrigin;
        [SerializeField] private Transform headTransform;
        [SerializeField] private Transform rightWristTransform;
        [SerializeField] private Transform leftWristTransform;

        [Header("Extension Thresholds (meters, wrist-to-head)")]
        [SerializeField] private float minExtension = 0.25f;   // dead zone
        [SerializeField] private float maxExtension = 4.00f;   // full-speed reach

        [Header("Speed")]
        // This is the ONLY speed dial. Units: meters/second.
        // At maxExtension, velocity targets exactly this value.
        // Time.deltaTime multiplied in ApplyMovement means 10 m/s → ~0.16m per frame at 60fps.
        [SerializeField] private float maxSpeed = 10f;

        [Header("Acceleration")]
        // Time constant for exponential approach to target velocity (seconds).
        // Smaller = snappier. At 0.1s you reach ~63% of target in one tau.
        // Formula: alpha = 1 - exp(-deltaTime / accelerationTau)
        [SerializeField] private float accelerationTau = 0.15f;

        [Header("Deceleration")]
        // Lerp coefficient per second toward zero when braking/open-hand.
        // Higher = faster stop. 5 = ~95% decelerated in ~0.6s.
        [SerializeField] private float decelerationRate = 5f;

        [Header("Terrain Safety")]
        [SerializeField] private float terrainFloorOffset  = 2f;
        [SerializeField] private float raycastUpwardOffset = 100f;
        [SerializeField] private LayerMask terrainLayer    = ~0;

        [Header("Debug")]
        [SerializeField] private bool enableDebugLogging = false;

        private Vector3 _velocity = Vector3.zero;
        private const string LOG_TAG = "[ViltrumiteController]";

        public float SpeedMetersPerSecond => _velocity.magnitude;

        private void Start() => ValidateReferences();

        private void Awake()
        {
            Debug.Log($"[ViltrumiteController] AWAKE — maxSpeed={maxSpeed} | accelerationTau={accelerationTau} | minExt={minExtension} | maxExt={maxExtension}");
        }

        private void Update()
        {
            if (!ReferencesValid()) return;

            bool grounded = IsContactingTerrain(out Vector3 surfaceNormal);

            if (fistDetector.IsRightFist)
            {
                float extension = Vector3.Distance(rightWristTransform.position, headTransform.position);

                if (extension < minExtension)
                {
                    // Inside dead zone: active brake.
                    Brake();
                }
                else
                {
                    Vector3 intendedDir = GetIntendedDirection();

                    // Suppress gestures that would drive into terrain.
                    if (grounded && Vector3.Dot(intendedDir, surfaceNormal) <= 0f)
                    {
                        Brake();
                    }
                    else
                    {
                        Accelerate(intendedDir, extension);
                    }
                }
            }
            else
            {
                // Open hand: coast to stop.
                Brake();
            }

            ApplyMovement();
            EnforceTerrainFloor();
        }

        // ── Locomotion ────────────────────────────────────────────────────────

        private Vector3 GetIntendedDirection()
        {
            return rightWristTransform.position.y > headTransform.position.y
                ? Vector3.up
                : rightWristTransform.forward;
        }

        private void Accelerate(Vector3 direction, float extension)
        {
            // Normalize extension into [0,1], apply quadratic ramp.
            float t      = Mathf.Clamp01(Mathf.InverseLerp(minExtension, maxExtension, extension));
            float speed  = t * t * maxSpeed;                             // quadratic feel

            Vector3 target = direction * speed;
            float   alpha  = 1f - Mathf.Exp(-Time.deltaTime / accelerationTau);
            _velocity      = Vector3.Lerp(_velocity, target, alpha);

            if (enableDebugLogging)
                Debug.Log($"{LOG_TAG} Accel | t={t:F2} speed={speed:F2} m/s | v={_velocity.magnitude:F2} m/s");
        }

        private void Brake()
        {
            if (_velocity.sqrMagnitude < 0.01f) { _velocity = Vector3.zero; return; }
            _velocity = Vector3.Lerp(_velocity, Vector3.zero, decelerationRate * Time.deltaTime);
        }

        private void ApplyMovement()
        {
            if (_velocity.sqrMagnitude < 0.001f) return;
            _velocity         = Vector3.ClampMagnitude(_velocity, maxSpeed);
            xrOrigin.position += _velocity * Time.deltaTime;
        }

        // ── Terrain ───────────────────────────────────────────────────────────

        private bool IsContactingTerrain(out Vector3 surfaceNormal)
        {
            surfaceNormal = Vector3.up;
            Vector3 rayOrigin = headTransform.position + Vector3.up * raycastUpwardOffset;
            float   maxDist   = raycastUpwardOffset + terrainFloorOffset + 0.5f;

            if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, maxDist,
                    terrainLayer, QueryTriggerInteraction.Ignore))
                return false;

            surfaceNormal = hit.normal;
            return (hit.point.y + terrainFloorOffset) >= headTransform.position.y;
        }

        private void EnforceTerrainFloor()
        {
            if (!IsContactingTerrain(out _)) return;

            _velocity = Vector3.zero;

            Vector3 rayOrigin = headTransform.position + Vector3.up * raycastUpwardOffset;
            float   maxDist   = raycastUpwardOffset + terrainFloorOffset + 0.5f;

            if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, maxDist,
                    terrainLayer, QueryTriggerInteraction.Ignore))
                return;

            float minY = hit.point.y + terrainFloorOffset;
            if (xrOrigin.position.y < minY)
            {
                Vector3 p = xrOrigin.position;
                p.y = minY;
                xrOrigin.position = p;
            }
        }

        // ── Validation ────────────────────────────────────────────────────────

        private void ValidateReferences()
        {
            if (fistDetector == null)
            {
                fistDetector = GetComponent<FistDetector>();
                if (fistDetector == null)
                    Debug.LogError($"{LOG_TAG} FistDetector missing.");
            }

            if (xrOrigin == null)
            {
                var found = FindFirstObjectByType<Unity.XR.CoreUtils.XROrigin>();
                if (found != null) xrOrigin = found.transform;
                else Debug.LogError($"{LOG_TAG} XR Origin not found.");
            }

            if (headTransform == null)
            {
                var cam = Camera.main;
                if (cam != null) headTransform = cam.transform;
                else Debug.LogError($"{LOG_TAG} Main Camera not found.");
            }

            if (rightWristTransform == null)
            {
                var go = GameObject.Find("R_Wrist");
                if (go != null) rightWristTransform = go.transform;
                else Debug.LogError($"{LOG_TAG} R_Wrist not found.");
            }

            if (leftWristTransform == null)
            {
                var go = GameObject.Find("L_Wrist");
                if (go != null) leftWristTransform = go.transform;
                else Debug.LogError($"{LOG_TAG} L_Wrist not found.");
            }
        }

        private bool ReferencesValid() =>
            fistDetector       != null &&
            xrOrigin           != null &&
            headTransform      != null &&
            rightWristTransform != null &&
            leftWristTransform != null;
    }
}