using UnityEngine;

namespace Labirint.Generation
{
    /// <summary>
    /// Автоматически настраивает освещение и туман для создания атмосферы джунглей.
    /// </summary>
    public class EnvironmentStyler : MonoBehaviour
    {
        [Header("Jungle Atmosphere Settings")]
        public Color fogColor = new Color(0.1f, 0.2f, 0.1f);
        public float fogDensity = 0.05f;
        public Color ambientLightColor = new Color(0.2f, 0.3f, 0.2f);

        [Header("Procedural Textures")]
        public bool autoApplyTextures = true;
        
        void Start()
        {
            ApplySettings();
            if (autoApplyTextures) ApplyProceduralTextures();
        }

        public void ApplySettings()
        {
            RenderSettings.fog = true;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = fogDensity;
            
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambientLightColor;
        }

        public void ApplyProceduralTextures()
        {
            // Определяем шейдер в зависимости от пайплайна (URP или Standard)
            string shaderName = "Standard";
            if (UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline != null)
            {
                shaderName = "Universal Render Pipeline/Lit";
            }
            
            Shader shader = Shader.Find(shaderName);
            if (shader == null) shader = Shader.Find("Standard");

            if (shader == null)
            {
                Debug.LogError("EnvironmentStyler: Could not find a valid shader!");
                return;
            }

            // Создаем материалы
            Material grassMat = new Material(shader);
            SetMaterialTexture(grassMat, ProceduralTextureGenerator.CreateGrassTexture(), new Vector2(10, 10));

            Material bushMat = new Material(shader);
            SetMaterialTexture(bushMat, ProceduralTextureGenerator.CreateBushTexture(), new Vector2(2, 2));

            // 1. Ищем пол
            GameObject floorObj = GameObject.Find("floor");
            if (floorObj == null) floorObj = GameObject.Find("Plane");
            
            if (floorObj != null && floorObj.TryGetComponent<Renderer>(out var floorRenderer))
            {
                floorRenderer.sharedMaterial = grassMat;
            }

            // 2. Ищем все стены
            Renderer[] allRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            foreach (var r in allRenderers)
            {
                if (r.gameObject.name.ToLower().Contains("wall"))
                {
                    r.sharedMaterial = bushMat;
                }
            }
            Debug.Log("Jungle Design: Grass and Bush textures generated and applied!");
        }

        private void SetMaterialTexture(Material mat, Texture2D tex, Vector2 scale)
        {
            // Пытаемся установить для стандартного шейдера
            if (mat.HasProperty("_MainTex"))
            {
                mat.SetTexture("_MainTex", tex);
                mat.SetTextureScale("_MainTex", scale);
            }
            // Пытаемся установить для URP
            if (mat.HasProperty("_BaseMap"))
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetTextureScale("_BaseMap", scale);
            }
        }
    }
}
