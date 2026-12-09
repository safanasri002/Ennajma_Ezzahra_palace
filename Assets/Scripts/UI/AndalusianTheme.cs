using System.IO;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Thème visuel authentique arabo-andalou inspiré des manuscrits et parchemins d'Ennejma Ezzahra.
    /// Utilise les textures réelles de stuc ciselé, de zellige, de plafonds dorés et de papier parchemin ancien.
    /// </summary>
    public static class AndalusianTheme
    {
        public static Texture2D TexZelligeBassin { get; private set; }
        public static Texture2D TexStucCalligraphie { get; private set; }
        public static Texture2D TexPlafondDore { get; private set; }
        public static Texture2D TexRosaceStuc { get; private set; }
        public static Texture2D TexParchment { get; private set; }

        static bool isInitialized;

        // Palette de couleurs andalouses & parchemin
        public static readonly Color OrAndalou = new Color(0.85f, 0.68f, 0.22f);         // Or patiné
        public static readonly Color OrEnluminure = new Color(0.96f, 0.82f, 0.35f);     // Or éclatant
        public static readonly Color VertZellige = new Color(0.08f, 0.38f, 0.25f);       // Vert émeraude
        public static readonly Color BleuSidiBouSaid = new Color(0.08f, 0.36f, 0.68f);   // Bleu Sidi Bou Saïd
        public static readonly Color PierreKadhal = new Color(0.88f, 0.82f, 0.72f);      // Calcaire de Kadhal
        public static readonly Color RougeCachet = new Color(0.72f, 0.18f, 0.15f);       // Cire rouge beylicale
        public static readonly Color EncreSepia = new Color(0.18f, 0.12f, 0.08f);        // Encre brune manuscrit
        public static readonly Color PapierParchemin = new Color(0.96f, 0.93f, 0.86f);   // Fond papier ivoire vieilli
        public static readonly Color BordureParchemin = new Color(0.86f, 0.78f, 0.64f);  // Bords patinés
        public static readonly Color FondCuirNuit = new Color(0.08f, 0.12f, 0.18f, 0.96f);// Fond nuit sombre
        public static readonly Color FondNuitFeutre = new Color(0.06f, 0.08f, 0.12f, 0.94f);

        public static void EnsureLoaded()
        {
            if (isInitialized) return;
            isInitialized = true;

            TexZelligeBassin = LoadPhotoTexture("Photo_Frise_Zellige_Bassin.jpg");
            TexStucCalligraphie = LoadPhotoTexture("Photo_Frise_Stuc_Calligraphie.jpg");
            TexPlafondDore = LoadPhotoTexture("Photo_Plafond_Dore.jpg");
            TexRosaceStuc = LoadPhotoTexture("Photo_Rosace_Stuc.jpg");
            TexParchment = LoadPhotoTexture("Tex_Andalusian_Parchment.png");

            if (TexParchment == null || TexParchment == Texture2D.whiteTexture)
            {
                TexParchment = Resources.Load<Texture2D>("Textures/Tex_Andalusian_Parchment");
            }
        }

        static Texture2D LoadPhotoTexture(string filename)
        {
            string path = Path.Combine(Application.dataPath, "Art/Textures/Photos", filename);
            if (File.Exists(path))
            {
                try
                {
                    byte[] bytes = File.ReadAllBytes(path);
                    var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (tex.LoadImage(bytes))
                    {
                        tex.name = filename;
                        tex.wrapMode = TextureWrapMode.Repeat;
                        return tex;
                    }
                }
                catch { }
            }
            return Texture2D.whiteTexture;
        }

        /// <summary>
        /// Dessine une boîte sur authentique PAPIER PARCHEMIN ARABO-ANDALOU (ورق المخطوط الأندلسي)
        /// avec frises ornementales, cadre doré ciselé et sceau de cire beylicale.
        /// </summary>
        public static void DrawAndalusianParchment(Rect rect, string titleFR, string titleAR)
        {
            EnsureLoaded();

            var oldColor = GUI.color;

            // 1. FOND DE PAPIER PARCHEMIN (Ivoire vieilli avec grain doux)
            if (TexParchment != null && TexParchment != Texture2D.whiteTexture)
            {
                GUI.color = Color.white;
                GUI.DrawTexture(rect, TexParchment, ScaleMode.StretchToFill);
            }
            else
            {
                GUI.color = PapierParchemin;
                GUI.DrawTexture(rect, Texture2D.whiteTexture);
            }

            // 2. CADRE DOUBLE EN OR ET VERT ÉMERAUDE ANDALOU
            float pad = 6f;
            Rect inner = new Rect(rect.x + pad, rect.y + pad, rect.width - pad * 2, rect.height - pad * 2);

            // Filet or extérieur
            GUI.color = OrAndalou;
            DrawOutline(rect, 3f);

            // Filet vert émeraude intérieur
            GUI.color = VertZellige;
            DrawOutline(inner, 1.5f);

            // 3. MOTIFS GÉOMÉTRIQUES AUX 4 COINS (Étoiles andalouses à 8 branches)
            var cornerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = OrAndalou }
            };
            GUI.Label(new Rect(rect.x + 8, rect.y + 6, 24, 24), "✦", cornerStyle);
            GUI.Label(new Rect(rect.x + rect.width - 32, rect.y + 6, 24, 24), "✦", cornerStyle);
            GUI.Label(new Rect(rect.x + 8, rect.y + rect.height - 30, 24, 24), "✦", cornerStyle);
            GUI.Label(new Rect(rect.x + rect.width - 32, rect.y + rect.height - 30, 24, 24), "✦", cornerStyle);

            // 4. EN-TÊTE EN FORME D'ARC OUTREPASSÉ (Mihrab)
            float bannerH = 12f;
            if (TexZelligeBassin != null && TexZelligeBassin != Texture2D.whiteTexture)
            {
                GUI.color = new Color(1f, 1f, 1f, 0.85f);
                GUI.DrawTexture(new Rect(inner.x + 10, inner.y + 2, inner.width - 20, bannerH), TexZelligeBassin, ScaleMode.StretchToFill);
            }
            else
            {
                GUI.color = OrAndalou;
                GUI.DrawTexture(new Rect(inner.x + 20, inner.y + 4, inner.width - 40, 2.5f), Texture2D.whiteTexture);
            }

            // 5. TITRES CALLIGRAPHIÉS BILINGUES EN ENCRES NOBLES
            if (!string.IsNullOrEmpty(titleFR))
            {
                float titleY = rect.y + bannerH + 8f;
                var styleTitle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 18,
                    alignment = TextAnchor.MiddleCenter,
                    richText = true,
                    normal = { textColor = new Color(0.48f, 0.12f, 0.10f) } // Encre vermillon
                };
                GUI.Label(new Rect(rect.x, titleY, rect.width, 24f), $"<b>{titleFR}</b>", styleTitle);

                if (!string.IsNullOrEmpty(titleAR))
                {
                    var styleAR = new GUIStyle(GUI.skin.label)
                    {
                        fontSize = 15,
                        alignment = TextAnchor.MiddleCenter,
                        richText = true,
                        normal = { textColor = new Color(0.12f, 0.32f, 0.22f) } // Vert calligraphie
                    };
                    GUI.Label(new Rect(rect.x, titleY + 22f, rect.width, 20f), $"<b>{titleAR}</b>", styleAR);
                }
            }

            // 6. SCEAU BEYLICAL EN CIRE ROUGE EN BAS À DROITE
            var sealStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                alignment = TextAnchor.MiddleRight,
                richText = true,
                normal = { textColor = RougeCachet }
            };
            GUI.Label(new Rect(rect.x, rect.y + rect.height - 24, rect.width - 18, 18), "<i>📜 Sceau d'Ennejma Ezzahra 1922 — طابع القصر</i>", sealStyle);

            GUI.color = oldColor;
        }

        static void DrawOutline(Rect r, float thickness)
        {
            GUI.DrawTexture(new Rect(r.x, r.y, r.width, thickness), Texture2D.whiteTexture); // Haut
            GUI.DrawTexture(new Rect(r.x, r.y + r.height - thickness, r.width, thickness), Texture2D.whiteTexture); // Bas
            GUI.DrawTexture(new Rect(r.x, r.y, thickness, r.height), Texture2D.whiteTexture); // Gauche
            GUI.DrawTexture(new Rect(r.x + r.width - thickness, r.y, thickness, r.height), Texture2D.whiteTexture); // Droite
        }

        /// <summary>Rétrocompatibilité : redirige vers le rendu Parchemin Andalou.</summary>
        public static void DrawAndalusianBox(Rect rect, string titleFR, string titleAR)
        {
            DrawAndalusianParchment(rect, titleFR, titleAR);
        }
    }
}