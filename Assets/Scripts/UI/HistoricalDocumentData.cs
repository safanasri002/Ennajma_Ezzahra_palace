using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    public enum HistoricalDocumentType
    {
        Principal,
        Illustree,
        Manuscrite,
        Chronologique
    }

    [Serializable]
    public class HistoricalSheetSpec
    {
        public HistoricalDocumentType documentType = HistoricalDocumentType.Principal;
        public string sheetNumber = "01";
        public string title;
        public string subtitle;
        [TextArea(3, 10)]
        public string bodyText;
        public string annotation;
        public string dateHighlight;
        public string imageResourcePath;
        public string imageCaption;
        public string bottomMention;
    }

    [Serializable]
    public class DiscoveryDocumentSet
    {
        public string discoveryId;
        public string collectionHeader = "ENNEJMA EZZAHRA · ARCHIVES";
        public string closingPrompt    = "Poursuivre votre promenade";
        public CulturalEntryData culturalEntry;
        public List<HistoricalSheetSpec> sheets = new List<HistoricalSheetSpec>();
    }

    /// <summary>
    /// Fabrique partagée de textures papier ancien haute résolution (ivoire, fibres fines, patine douce)
    /// pour l'ensemble des documents historiques flottants du jeu.
    /// </summary>
    public static class HistoricalPaperAssets
    {
        static Texture2D cachedPaperTex;
        static Texture2D cachedCornerTex;
        static Material  cachedPaperMat;

        public static Texture2D GetAgedPaperTexture()
        {
            if (cachedPaperTex != null) return cachedPaperTex;

            var baseTex = Resources.Load<Texture2D>("Textures/Tex_Andalusian_Parchment");
            bool canReadBase = baseTex != null && baseTex.isReadable;
            const int size = 512;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);

            for (int y = 0; y < size; y++)
            {
                float v = (float)y / (size - 1);
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / (size - 1);

                    // Teinte ivoire/crème chaleureuse de base
                    Color baseCol = canReadBase
                        ? baseTex.GetPixelBilinear(u, v)
                        : new Color(0.962f, 0.934f, 0.868f, 1f);

                    // Adoucir vers un ivoire lumineux et lisible (#F5EFE0)
                    Color ivory = Color.Lerp(baseCol, new Color(0.965f, 0.938f, 0.875f, 1f), 0.62f);

                    // Fibres fines de papier coton/lin
                    float fiber1 = Mathf.Sin(u * 210f + Mathf.Sin(v * 35f) * 3f) * 0.010f;
                    float fiber2 = Mathf.Cos(v * 185f + Mathf.Cos(u * 40f) * 2.5f) * 0.008f;
                    float grain  = (Mathf.PerlinNoise(u * 18f, v * 18f) - 0.5f) * 0.024f;

                    // Patine très douce sur les bords
                    float edgeDist = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
                    float edgeWarm = Mathf.SmoothStep(0.14f, 0.0f, edgeDist) * 0.055f;

                    float r = Mathf.Clamp01(ivory.r + fiber1 + grain - edgeWarm * 0.6f);
                    float g = Mathf.Clamp01(ivory.g + fiber2 + grain - edgeWarm * 0.9f);
                    float b = Mathf.Clamp01(ivory.b + grain * 0.8f - edgeWarm * 1.4f);

                    tex.SetPixel(x, y, new Color(r, g, b, 1f));
                }
            }

            tex.Apply(true);
            tex.anisoLevel = 8;
            cachedPaperTex = tex;
            return cachedPaperTex;
        }

        public static Material GetAgedPaperMaterial()
        {
            if (cachedPaperMat != null) return cachedPaperMat;
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(sh) { name = "Mat_Historical_Document_Paper" };
            mat.mainTexture = GetAgedPaperTexture();
            mat.color       = Color.white;
            if (mat.HasProperty("_Metallic"))   mat.SetFloat("_Metallic", 0.0f);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.06f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.06f);
            cachedPaperMat = mat;
            return cachedPaperMat;
        }

        public static Sprite GetCornerOrnamentSprite()
        {
            if (cachedCornerTex == null)
            {
                const int size = 64;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float u = (float)x / (size - 1);
                        float v = 1f - (float)y / (size - 1);
                        float lineH = (v < 0.07f && u < 0.86f) ? 1f : 0f;
                        float lineV = (u < 0.07f && v < 0.86f) ? 1f : 0f;
                        float diag  = (Mathf.Abs(u - v) < 0.04f && u < 0.42f) ? 0.75f : 0f;
                        float starD = Vector2.Distance(new Vector2(u, v), new Vector2(0.26f, 0.26f));
                        float star  = starD < 0.11f ? (1f - starD / 0.11f) : 0f;
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Max(Mathf.Max(lineH, lineV), Mathf.Max(diag, star)))));
                    }
                }
                tex.Apply();
                cachedCornerTex = tex;
            }
            return Sprite.Create(cachedCornerTex, new Rect(0, 0, cachedCornerTex.width, cachedCornerTex.height), new Vector2(0.5f, 0.5f));
        }
    }
}
