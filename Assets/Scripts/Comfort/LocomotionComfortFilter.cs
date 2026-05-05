using UnityEngine;

namespace AerialNav.Comfort
{
    [RequireComponent(typeof(Camera))]
    public class LocomotionComfortFilter : MonoBehaviour
    {
        [SerializeField] private Material  vignetteMaterial;
        [SerializeField] private float     comfortSpeed   = 100f;
        [SerializeField] private float     maxEffectSpeed = 1000f;

        private Vector3 _prevPosition;

        private static readonly int ShaderIntensity = Shader.PropertyToID("_Intensity");

        private void Start()
        {
            _prevPosition = transform.position;
        }

        private void Update()
        {
            float speed = Vector3.Distance(transform.position, _prevPosition)
                          / Mathf.Max(Time.deltaTime, 0.0001f);
            _prevPosition = transform.position;

            float t = Mathf.Clamp01((speed - comfortSpeed) / (maxEffectSpeed - comfortSpeed));

            if (vignetteMaterial != null)
                vignetteMaterial.SetFloat(ShaderIntensity, t);
        }

        private void OnRenderImage(RenderTexture src, RenderTexture dest)
        {
            if (vignetteMaterial == null)
            {
                Graphics.Blit(src, dest);
                return;
            }

            Graphics.Blit(src, dest, vignetteMaterial);
        }
    }
}