using UnityEngine;
using AerialNav.Navigation;

namespace AerialNav.Comfort
{
    [RequireComponent(typeof(Camera))]
    public class LocomotionComfortFilter : MonoBehaviour
    {
        [SerializeField] private Material             vignetteMaterial;
        [SerializeField] private float                comfortSpeed   = 100f;
        [SerializeField] private float                maxEffectSpeed = 400f;
        [SerializeField] private ViltrumiteController viltrumiteController;
        [SerializeField] private PinchToMoveController pinchToMoveController;

        private static readonly int ShaderIntensity = Shader.PropertyToID("_Intensity");

        private void Update()
        {
            float speed = 0f;

            if (viltrumiteController != null)
                speed = viltrumiteController.SpeedMetersPerSecond;
            else if (pinchToMoveController != null)
                speed = pinchToMoveController.SpeedMetersPerSecond;

            float t = Mathf.Clamp01((speed - comfortSpeed) / (maxEffectSpeed - comfortSpeed));

            if (vignetteMaterial != null)
                vignetteMaterial.SetFloat(ShaderIntensity, t);
        }

        private void OnRenderImage(RenderTexture src, RenderTexture dest)
        {
            if (vignetteMaterial == null) { Graphics.Blit(src, dest); return; }
            Graphics.Blit(src, dest, vignetteMaterial);
        }
    }
}