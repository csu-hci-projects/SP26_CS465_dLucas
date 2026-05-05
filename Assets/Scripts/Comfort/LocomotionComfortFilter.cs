using UnityEngine;
using AerialNav.Navigation;

namespace AerialNav.Comfort
{
    [RequireComponent(typeof(Camera))]
    public class LocomotionComfortFilter : MonoBehaviour
    {
        [SerializeField] private Material              vignetteMaterial;
        [SerializeField] private float                 comfortSpeed   = 100f;
        [SerializeField] private float                 maxEffectSpeed = 400f;
        [SerializeField] private ViltrumiteController  viltrumiteController;

        private static readonly int ShaderIntensity = Shader.PropertyToID("_Intensity");

        private void Update()
        {
            if (viltrumiteController == null) return;

            float speed = viltrumiteController.SpeedMetersPerSecond;
            float t     = Mathf.Clamp01((speed - comfortSpeed) / (maxEffectSpeed - comfortSpeed));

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