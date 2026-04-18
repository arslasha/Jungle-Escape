using UnityEngine;

namespace Labirint.Generation
{
    /// <summary>
    /// Программно создает текстуры травы и кустов, чтобы дизайн работал без внешних ассетов.
    /// </summary>
    public static class ProceduralTextureGenerator
    {
        public static Texture2D CreateGrassTexture()
        {
            Texture2D tex = new Texture2D(256, 256);
            for (int x = 0; x < tex.width; x++)
            {
                for (int y = 0; y < tex.height; y++)
                {
                    float noise = Mathf.PerlinNoise(x * 0.1f, y * 0.1f);
                    Color grassColor = Color.Lerp(new Color(0.1f, 0.4f, 0.1f), new Color(0.2f, 0.6f, 0.2f), noise);
                    
                    // Добавляем "травинки"
                    if (Random.value > 0.95f) grassColor = Color.Lerp(grassColor, Color.black, 0.2f);
                    
                    tex.SetPixel(x, y, grassColor);
                }
            }
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateBushTexture()
        {
            Texture2D tex = new Texture2D(256, 256);
            for (int x = 0; x < tex.width; x++)
            {
                for (int y = 0; y < tex.height; y++)
                {
                    float noise = Mathf.PerlinNoise(x * 0.05f, y * 0.05f);
                    float leafNoise = Mathf.PerlinNoise(x * 0.5f, y * 0.5f);
                    
                    Color bushColor = Color.Lerp(new Color(0.05f, 0.2f, 0.05f), new Color(0.1f, 0.5f, 0.1f), noise);
                    
                    // Эффект отдельных листочков
                    if (leafNoise > 0.7f) bushColor = Color.Lerp(bushColor, new Color(0.3f, 0.7f, 0.3f), 0.3f);
                    
                    tex.SetPixel(x, y, bushColor);
                }
            }
            tex.Apply();
            return tex;
        }
    }
}
