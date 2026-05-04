using UnityEngine;

namespace AerialNav.Comfort
{
    /// <summary>
    /// Cybersickness mitigation via speed-driven vignette and FOV reduction.
    ///
    /// Attach to Main Camera. Assign the ComfortVignetteMat material.
    /// Locomotion-agnostic: derives speed by self-sampling XR Origin position.
    ///
    /// Two independent AnimationCurves map normalized speed [0,1] to effect intensity [0,1].
    /// Reshape curves in Inspector to switch between linear, smoothstep, or exponential
    /// response without touching code.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class LocomotionComfortFilter : MonoBehaviour
    {
        // ── References ────────────────────────────────────────────────────────
        [Header("References")]
        [Tooltip("Material using the AerialNav/ComfortVignette shader.")]
        [SerializeField] private Material vignetteMaterial;

        [Tooltip("Transform of the XR Origin (the root that locomotion moves). " +
                 "Auto-found if null.")]
        [SerializeField] private Transform xrOrigin;

        // ── Speed Thresholds ──────────────────────────────────────────────────
        [Header("Speed Thresholds (m/s)")]
        [Tooltip("Speed below which no effect is applied.")]
        [SerializeField] private float comfortSpeed    = 50f;

        [Tooltip("Speed at which both effects reach full curve output.")]
        [SerializeField] private float maxEffectSpeed  = 800f;

        // ── Vignette ──────────────────────────────────────────────────────────
        [Header("Vignette")]
        [Tooltip("Maps normalized speed [0,1] to vignette intensity [0,1]. " +
                 "Reshape freely — smoothstep default.")]
        [SerializeField] private AnimationCurve vignetteCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 0f),
            new Keyframe(0.5f, 0.35f, 0.8f, 0.8f),
            new Keyframe(1f, 0.72f, 0f, 0f));

        [Tooltip("Maximum vignette intensity passed to the shader [0,1]. " +
                 "Acts as a global scale on top of the curve output.")]
        [SerializeField] [Range(0f, 1f)] private float maxVignetteIntensity = 0.72f;

        // ── FOV ───────────────────────────────────────────────────────────────
        [Header("FOV")]
        [Tooltip("Maps normalized speed [0,1] to FOV reduction [0,1]. " +
                 "Reshape freely — smoothstep default.")]
        [SerializeField] private AnimationCurve fovCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 0f),
            new Keyframe(0.5f, 0.4f, 0.8f, 0.8f),
            new Keyframe(1f, 1f, 0f, 0f));

        [Tooltip("Baseline FOV when stationary (degrees).")]
        [SerializeField] private float baseFov     = 60f;

        [Tooltip("Minimum FOV at maximum effect (degrees). " +
                 "Decrease for stronger tunnel effect; keep above 35 to avoid disorientation.")]
        [SerializeField] private float minimumFov  = 45f;

        // ── Smoothing ─────────────────────────────────────────────────────────
        [Header("Smoothing")]
        [Tooltip("Time constant (s) for effect onset. Prevents jarring snap on acceleration.")]
        [SerializeField] private float onsetTau    = 0.12f;

        [Tooltip("Time constant (s) for effect release. Slightly longer than onset feels natural.")]
        [SerializeField] private float releaseTau  = 0.25f;

        // ── Debug ─────────────────────────────────────────────────────────────
        [Header("Debug")]
        [SerializeField] private bool enableDebugLogging = false;

        // ── Private ───────────────────────────────────────────────────────────
        private Camera   _camera;
        private Vector3  _previousOriginPosition;
        private float    _smoothedIntensity;
        private bool     _originFound;

        private static readonly int ShaderIntensity = Shader.PropertyToID("_Intensity");

        // ── Lifecycle ─────────────────────────────────────────────────────────
        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _camera.fieldOfView = baseFov;

            TryFindOrigin();
        }

        private void Start()
        {
            if (_originFound)
                _previousOriginPosition = xrOrigin.position;
        }

        private void Update()
        {
            if (!_originFound)
            {
                TryFindOrigin();
                return;
            }

            float speed = SampleSpeed();
            float normalizedSpeed = NormalizeSpeed(speed);

            float targetIntensity = normalizedSpeed > 0f
                ? vignetteCurve.Evaluate(normalizedSpeed) * maxVignetteIntensity
                : 0f;

            float tau = targetIntensity > _smoothedIntensity ? onsetTau : releaseTau;
            _smoothedIntensity = Mathf.Lerp(
                _smoothedIntensity,
                targetIntensity,
                1f - Mathf.Exp(-Time.deltaTime / tau));

            ApplyFov(normalizedSpeed);

            if (enableDebugLogging)
                Debug.Log($"[ComfortFilter] speed={speed:F1}m/s | norm={normalizedSpeed:F2} | " +
                          $"intensity={_smoothedIntensity:F3} | fov={_camera.fieldOfView:F1}°");
        }

        // OnRenderImage executes once per eye in Multi-Pass stereo.
        // src = camera color buffer this eye; dest = render target.
        private void OnRenderImage(RenderTexture src, RenderTexture dest)
        {
            if (vignetteMaterial == null || _smoothedIntensity < 0.001f)
            {
                Graphics.Blit(src, dest);
                return;
            }

            vignetteMaterial.SetFloat(ShaderIntensity, _smoothedIntensity);
            Graphics.Blit(src, dest, vignetteMaterial);
        }

        // ── Speed Sampling ────────────────────────────────────────────────────
        private float SampleSpeed()
        {
            Vector3 currentPosition = xrOrigin.position;
            float   speed           = Vector3.Distance(currentPosition, _previousOriginPosition)
                                      / Mathf.Max(Time.deltaTime, 0.0001f);
            _previousOriginPosition = currentPosition;
            return speed;
        }

        private float NormalizeSpeed(float speed)
        {
            if (speed <= comfortSpeed)   return 0f;
            if (speed >= maxEffectSpeed) return 1f;
            return (speed - comfortSpeed) / (maxEffectSpeed - comfortSpeed);
        }

        // ── FOV ───────────────────────────────────────────────────────────────
        private void ApplyFov(float normalizedSpeed)
        {
            float fovReduction = fovCurve.Evaluate(normalizedSpeed) * (baseFov - minimumFov);
            float targetFov    = baseFov - fovReduction;

            float tau = targetFov < _camera.fieldOfView ? onsetTau : releaseTau;
            _camera.fieldOfView = Mathf.Lerp(
                _camera.fieldOfView,
                targetFov,
                1f - Mathf.Exp(-Time.deltaTime / tau));
        }

        // ── Origin Discovery ──────────────────────────────────────────────────
        private void TryFindOrigin()
        {
            if (xrOrigin != null)
            {
                _originFound            = true;
                _previousOriginPosition = xrOrigin.position;
                return;
            }

            var found = FindFirstObjectByType<Unity.XR.CoreUtils.XROrigin>();
            if (found != null)
            {
                xrOrigin                = found.transform;
                _originFound            = true;
                _previousOriginPosition = xrOrigin.position;
                Debug.Log("[ComfortFilter] Auto-assigned XR Origin.");
            }
            else
            {
                Debug.LogWarning("[ComfortFilter] XR Origin not found — retrying next frame.");
            }
        }

        // ── Editor Validation ─────────────────────────────────────────────────
        private void OnValidate()
        {
            baseFov    = Mathf.Max(baseFov,    minimumFov + 1f);
            minimumFov = Mathf.Clamp(minimumFov, 20f, baseFov - 1f);

            if (comfortSpeed >= maxEffectSpeed)
                maxEffectSpeed = comfortSpeed + 1f;
        }

        // ── Cleanup ───────────────────────────────────────────────────────────
        private void OnDestroy()
        {
            if (_camera != null)
                _camera.fieldOfView = baseFov;
        }
    }
}