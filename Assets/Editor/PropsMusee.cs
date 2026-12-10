using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Matériaux du musée des instruments (salles Mannoubi Snoussi et Ahmed Elwafi), d'après les panoramas de la visite
    /// virtuelle du CMAM : enduit gris granuleux, plafond gris-noir, marbre blanc veiné en dalles de 50 cm, estrade de marbre
    /// gris-noir, vitrines à socle noir et fond de tissu gris-bleu, verre, portes bleues, équipements (alarmes, clim…).
    /// </summary>
    public static partial class Pal
    {
        /// <summary>Matériau transparent (verre des vitrines, taches d'humidité) : URP Lit en mode « Transparent ».</summary>
        static Material Transparent(Material m, float alpha)
        {
            var c = m.color; c.a = alpha; m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (m.HasProperty("_SrcBlendAlpha")) m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            if (m.HasProperty("_DstBlendAlpha")) m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.DisableKeyword("_ALPHATEST_ON");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetShaderPassEnabled("DepthOnly", false);
            m.SetShaderPassEnabled("ShadowCaster", false);
            EditorUtility.SetDirty(m);
            return m;
        }

        // ---------------------------------------------------------------- Architecture
        // Enduit granuleux (motif de 1 m) : gris des murs, gris-bleu clair des piliers et du vestibule
        public static Material EnduitGris => BuildKit.TexMat("Musee_Enduit_Gris", () => TexMusee.Enduit, Vector2.one / 2f, 0.08f, new Color(0.47f, 0.51f, 0.5f));
        public static Material EnduitPilier => BuildKit.TexMat("Musee_Enduit_Pilier", () => TexMusee.Enduit, Vector2.one / 2f, 0.08f, new Color(0.62f, 0.68f, 0.7f));
        public static Material EnduitVestibule => BuildKit.TexMat("Musee_Enduit_Vestibule", () => TexMusee.Enduit, Vector2.one / 2f, 0.1f, new Color(0.72f, 0.8f, 0.85f));
        public static Material PlafondNoir => BuildKit.Mat("Musee_Plafond_Gris_Noir", new Color(0.14f, 0.135f, 0.125f), 0.05f);
        // Dalles de marbre blanc veiné de 50 cm, posées droit (motif de 2 m = 4 × 4 dalles)
        public static Material MarbreDalles => BuildKit.TexMat("Musee_Marbre_Blanc_Dalles", () => TexMusee.MarbreDalles, Vector2.one / 2f, 0.55f, Color.white);
        public static Material MarbreDallesVestibule => BuildKit.TexMat("Musee_Marbre_Blanc_Vestibule", () => TexMusee.MarbreDalles, Vector2.one / 2f, 0.6f, new Color(0.93f, 0.96f, 1f));
        public static Material Plinthe => BuildKit.Mat("Musee_Plinthe_Marbre", new Color(0.82f, 0.8f, 0.76f), 0.5f);
        // Couloir d'accès (ajout de jeu, hypothèse 34) : même enduit et même marbre que le musée, assombris
        public static Material EnduitCouloir => BuildKit.TexMat("Musee_Enduit_Couloir", () => TexMusee.Enduit, Vector2.one / 2f, 0.06f, new Color(0.27f, 0.28f, 0.27f));
        public static Material MarbreCouloir => BuildKit.TexMat("Musee_Marbre_Couloir", () => TexMusee.MarbreDalles, Vector2.one / 2f, 0.45f, new Color(0.5f, 0.49f, 0.46f));
        public static Material VerreLanterneAmbre => BuildKit.Emissive("Musee_Verre_Lanterne_Ambre", new Color(0.78f, 0.52f, 0.26f), new Color(1f, 0.58f, 0.24f) * 0.75f);
        public static Material BoisPorteAncienne => BuildKit.TexMat("Musee_Bois_Porte_Ancienne", () => TexInstr.BoisFil, Vector2.one, 0.25f, new Color(0.24f, 0.15f, 0.09f));
        public static Material TacheHumidite => Transparent(BuildKit.TexMat("Musee_Tache_Humidite", () => TexMusee.Tache, new Vector2(1f / 4f, 1f), 0.05f, Color.white), 1f);

        // ---------------------------------------------------------------- Portes
        public static Material BleuPorte => BuildKit.Mat("Musee_Bleu_Porte", new Color(0.12f, 0.36f, 0.5f), 0.4f);
        public static Material BleuPoutre => BuildKit.Mat("Musee_Bleu_Poutre", new Color(0.06f, 0.16f, 0.48f), 0.3f);
        public static Material VertSombrePorte => BuildKit.Mat("Musee_Vert_Sombre_Porte", new Color(0.09f, 0.25f, 0.27f), 0.35f);
        public static Material FerNoir => BuildKit.Mat("Musee_Fer_Noir", new Color(0.05f, 0.05f, 0.05f), 0.5f, 0.6f);

        // ---------------------------------------------------------------- Vitrines
        public static Material SocleNoir => BuildKit.TexMat("Musee_Socle_Bois_Sombre", () => TexInstr.BoisFil, Vector2.one, 0.3f, new Color(0.2f, 0.13f, 0.09f));   // panoramas : bois brun très sombre
        public static Material FondVitrine => BuildKit.TexMat("Musee_Fond_Vitrine_Gris_Bleu", () => TexMusee.Tissu, Vector2.one / 0.5f, 0.05f, new Color(0.58f, 0.66f, 0.68f));
        public static Material FondVitrineVert => BuildKit.TexMat("Musee_Fond_Vitrine_Vert", () => TexMusee.Tissu, Vector2.one / 0.5f, 0.05f, new Color(0.46f, 0.58f, 0.57f));
        public static Material VerreVitrine => Transparent(BuildKit.Mat("Musee_Verre_Vitrine", new Color(0.82f, 0.9f, 0.88f), 0.96f), 0.1f);
        public static Material ChantVerre => Transparent(BuildKit.Mat("Musee_Chant_Verre_Vert", new Color(0.3f, 0.55f, 0.48f), 0.9f), 0.55f);
        public static Material MontantVert => BuildKit.Mat("Musee_Montant_Vert", new Color(0.1f, 0.3f, 0.27f), 0.55f, 0.3f);
        public static Material RampeLumineuse => BuildKit.Emissive("Musee_Rampe_Lumineuse", new Color(0.95f, 0.95f, 0.9f), new Color(1f, 0.97f, 0.9f) * 0.5f);
        public static Material EtiquetteJaune => BuildKit.Mat("Musee_Etiquette_Jaune", new Color(0.92f, 0.78f, 0.25f), 0.2f);
        public static Material PanneauBlanc => BuildKit.Mat("Musee_Panneau_Blanc", new Color(0.93f, 0.93f, 0.9f), 0.15f);

        // ---------------------------------------------------------------- Cadres et photographies
        public static Material CadreNoir => BuildKit.Mat("Musee_Cadre_Noir", new Color(0.04f, 0.04f, 0.04f), 0.35f);
        public static Material PassePartout => BuildKit.Mat("Musee_Passe_Partout", new Color(0.4f, 0.48f, 0.5f), 0.05f);
        public static Material PhotoNB => BuildKit.TexMat("Musee_Photo_NB", () => TexMusee.PhotoNB, Vector2.one, 0.2f, Color.white, 0.06f);
        public static Material GrillageFin => Cutout(BuildKit.TexMat("Musee_Grillage_Fin", () => TexMusee.Grillage, Vector2.one / 0.1f, 0.4f, Color.white));

        // ---------------------------------------------------------------- Équipements visibles sur les panoramas
        public static Material RougeAlarme => BuildKit.Mat("Musee_Rouge_Alarme", new Color(0.75f, 0.06f, 0.04f), 0.6f);
        public static Material PlastiqueBlanc => BuildKit.Mat("Musee_Plastique_Blanc", new Color(0.9f, 0.9f, 0.88f), 0.4f);
        public static Material GrilleClim => BuildKit.Mat("Musee_Grille_Clim", new Color(0.06f, 0.06f, 0.06f), 0.3f, 0.3f);
        public static Material SpotEncastre => BuildKit.Emissive("Musee_Spot_Encastre", new Color(1f, 0.95f, 0.85f), new Color(1f, 0.9f, 0.75f) * 6f);
        public static Material PuitsLumiere => BuildKit.Emissive("Musee_Puits_Lumiere", new Color(0.72f, 0.86f, 0.95f), new Color(0.62f, 0.82f, 0.95f) * 0.55f);
        public static Material SortieVert => BuildKit.Emissive("Musee_Bloc_Sortie", new Color(0.1f, 0.6f, 0.3f), new Color(0.1f, 0.8f, 0.35f) * 1.2f);
        public static Material BoisMeuble => BuildKit.TexMat("Musee_Bois_Meuble", () => TexInstr.BoisFil, Vector2.one, 0.35f, new Color(0.6f, 0.36f, 0.2f));   // panorama : banc et meuble à fil droit
    }

    /// <summary>Textures procédurales du musée (toutes raccordables, UV en mètres).</summary>
    public static class TexMusee
    {
        public static Texture2D Enduit => BuildKit.ProcTexture("Tex_Musee_Enduit_v2", 512, 512, EnduitPx);
        public static Texture2D MarbreDalles => BuildKit.ProcTexture("Tex_Musee_Marbre_Dalles_v4", 1024, 1024, MarbrePx);
        public static Texture2D Tissu => BuildKit.ProcTexture("Tex_Musee_Tissu_v1", 128, 128, TissuPx);
        public static Texture2D Tache => BuildKit.ProcTexture("Tex_Musee_Tache_Humidite_v1", 512, 128, TachePx);
        public static Texture2D PhotoNB => BuildKit.ProcTexture("Tex_Musee_Photo_NB_v2", 256, 256, PhotoPx);
        public static Texture2D Grillage => BuildKit.ProcTexture("Tex_Musee_Grillage_v1", 128, 128, GrillagePx);

        // ---------------------------------------------------------------- Bruit déterministe et raccordable
        public static float Hash(int x, int y, int s)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + s * 982451653);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xffffff) / 16777216f;
            }
        }

        /// <summary>Bruit de valeur périodique (période = freq cellules sur [0,1[), dans [0,1].</summary>
        public static float Noise(float u, float v, int freq, int seed)
        {
            float x = u * freq, y = v * freq;
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            int M(int a) => ((a % freq) + freq) % freq;
            float a00 = Hash(M(x0), M(y0), seed), a10 = Hash(M(x0 + 1), M(y0), seed);
            float a01 = Hash(M(x0), M(y0 + 1), seed), a11 = Hash(M(x0 + 1), M(y0 + 1), seed);
            return Mathf.Lerp(Mathf.Lerp(a00, a10, fx), Mathf.Lerp(a01, a11, fx), fy);
        }

        public static float Fbm(float u, float v, int baseFreq, int octaves, int seed)
        {
            float s = 0f, a = 0.5f, n = 0f;
            int f = baseFreq;
            for (int i = 0; i < octaves; i++) { s += a * Noise(u, v, f, seed + i * 17); n += a; a *= 0.5f; f *= 2; }
            return s / n;
        }

        /// <summary>smoothstep(e0, e1, x) (Mathf.SmoothStep est une interpolation, pas un seuil).</summary>
        public static float SS(float e0, float e1, float x)
        {
            float t = Mathf.Clamp01((x - e0) / (e1 - e0));
            return t * t * (3f - 2f * t);
        }

        // ---------------------------------------------------------------- Motifs
        static Color EnduitPx(float u, float v)
        {
            // panoramas : enduit taloché, nuages clairs et sombres de 20 à 60 cm, grain fin
            float big = Fbm(u, v, 3, 3, 3), mid = Fbm(u, v, 10, 3, 5);
            float g = 0.8f + 0.22f * (big - 0.5f) + 0.1f * (mid - 0.5f) + 0.08f * (Hash((int)(u * 512), (int)(v * 512), 7) - 0.5f);
            float t = Fbm(u, v, 6, 2, 9);   // légère dérive vert-brun
            return new Color(g * (0.98f + 0.04f * t), g, g * (1.02f - 0.05f * t));
        }

        // 4 × 4 dalles de 50 cm par motif de 2 m ; panoramas : marbre crème « nuageux » (type Calacatta),
        // larges plages beige-gris, veines diffuses et ramifiées, joints presque invisibles
        static Color MarbrePx(float u, float v)
        {
            float tu = u * 4f, tv = v * 4f;
            int ti = Mathf.FloorToInt(tu), tj = Mathf.FloorToInt(tv);
            float fu = tu - ti, fv = tv - tj;
            float joint = Mathf.Min(Mathf.Min(fu, 1f - fu), Mathf.Min(fv, 1f - fv));
            int seed = ti * 7 + tj * 13 + 101;
            // chaque dalle est une coupe décalée du même bloc
            float ou = Hash(ti, tj, 9) * 3f, ov = Hash(ti, tj, 11) * 3f;
            float x = fu + ou, y = fv + ov;
            float wu = Fbm(x * 0.25f, y * 0.25f, 3, 4, seed) - 0.5f, wv = Fbm(x * 0.25f, y * 0.25f, 3, 4, seed + 7) - 0.5f;
            float n1 = Fbm((x + wu * 1.6f) * 0.25f, (y + wv * 1.6f) * 0.25f, 4, 5, 61);
            float n2 = Fbm((x + wv) * 0.25f, (y + wu) * 0.25f, 8, 4, 67);
            float ridge = 1f - Mathf.Abs(n1 - 0.5f) * 2f;          // 1 sur la veine
            float ridgeF = 1f - Mathf.Abs(n2 - 0.5f) * 2f;
            float vein = Mathf.Pow(ridge, 9f) * (0.55f + 0.45f * Fbm(x * 0.25f, y * 0.25f, 6, 3, seed + 3));
            float fine = Mathf.Pow(ridgeF, 22f) * 0.6f;
            float halo = Mathf.Pow(ridge, 3f) * 0.35f;              // brume beige autour des veines
            float cloud = Fbm(x * 0.25f, y * 0.25f, 2, 4, seed + 5);
            Color baseC = Color.Lerp(new Color(0.96f, 0.94f, 0.9f), new Color(0.9f, 0.86f, 0.79f), cloud);
            baseC = Color.Lerp(baseC, new Color(0.82f, 0.76f, 0.67f), halo);
            Color veinC = Color.Lerp(new Color(0.62f, 0.5f, 0.38f), new Color(0.56f, 0.5f, 0.44f), Hash(ti, tj, 13));   // panoramas : veines brun-beige
            Color c = Color.Lerp(baseC, veinC, Mathf.Clamp01((vein + fine) * 0.85f));
            if (joint < 0.004f) c *= 0.88f;                         // joint serré
            return c;
        }

        static Color TissuPx(float u, float v)
        {
            int x = (int)(u * 128), y = (int)(v * 128);
            float weave = ((x + y) % 2 == 0) ? 0.04f : -0.04f;
            float g = 0.85f + weave + 0.08f * (Fbm(u, v, 8, 3, 21) - 0.5f);
            return new Color(g, g, g);
        }

        // Tache d'humidité brune au pied du mur (texture de 4 m × 1 m, transparente au-dessus)
        static Color TachePx(float u, float v)
        {
            float edge = 0.35f + 0.45f * Fbm(u, 0.37f, 6, 4, 31) + 0.15f * Mathf.Sin(u * Mathf.PI * 2f * 3f);
            float n = Fbm(u, v, 8, 4, 41);
            float a = 1f - SS(edge - 0.08f, edge + 0.04f, v + (n - 0.5f) * 0.15f);
            a *= 0.55f + 0.45f * n;
            float rim = Mathf.Exp(-Mathf.Pow((v - edge) / 0.03f, 2f)) * 0.5f;
            Color c = Color.Lerp(new Color(0.36f, 0.28f, 0.18f), new Color(0.22f, 0.16f, 0.1f), rim + n * 0.3f);
            c.a = Mathf.Clamp01(a * 0.85f + rim * 0.4f);
            return c;
        }

        // Tirage noir et blanc indistinct (les photos réelles ne sont pas reproduites : voir MUSEE_HYPOTHESES.md)
        static Color PhotoPx(float u, float v)
        {
            // marge blanche du tirage (panoramas : bord clair autour de chaque photo)
            if (u < 0.04f || u > 0.96f || v < 0.04f || v > 0.96f) return new Color(0.88f, 0.87f, 0.84f);
            float x = (u - 0.04f) / 0.92f, y = (v - 0.04f) / 0.92f;
            float vign = 1f - 0.5f * Mathf.Pow(Mathf.Max(Mathf.Abs(x - 0.5f), Mathf.Abs(y - 0.5f)) * 2f, 4f);
            // fond moyen, masses sombres floues, grain argentique (rien d'identifiable)
            float masses = SS(0.42f, 0.62f, Fbm(x, y * 0.7f, 3, 4, 51));
            float g = Mathf.Lerp(0.62f, 0.16f, masses) + 0.1f * (Fbm(x, y, 12, 3, 53) - 0.5f);
            g = g * vign + 0.05f * (Hash((int)(u * 256), (int)(v * 256), 57) - 0.5f);
            return new Color(g, g * 0.99f, g * 0.96f);
        }

        // Grillage à mailles carrées (4 mailles de 2,5 cm par motif de 10 cm), fils noirs
        static Color GrillagePx(float u, float v)
        {
            float a = u * 4f - Mathf.Floor(u * 4f), b = v * 4f - Mathf.Floor(v * 4f);
            bool fil = a < 0.08f || b < 0.08f;
            return fil ? new Color(0.08f, 0.08f, 0.08f, 1f) : new Color(0f, 0f, 0f, 0f);
        }
    }

    /// <summary>Accessoires du musée : vitrines, cadres, portes, estrade, équipements, éclairage muséal.</summary>
    public static class PropsMusee
    {
        public const float HautPlateau = 0.9f;      // hauteur du plateau d'exposition des vitrines

        // ---------------------------------------------------------------- Lumières
        public static Light Spot(string name, Transform parent, Vector3 pos, Vector3 target, Color color, float intensity,
                                 float range, float angle, bool shadows = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.rotation = Quaternion.LookRotation((parent.TransformPoint(target) - parent.TransformPoint(pos)).normalized);
            var l = go.AddComponent<Light>();
            l.type = LightType.Spot;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.spotAngle = angle;
            l.innerSpotAngle = angle * 0.55f;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            l.lightmapBakeType = LightmapBakeType.Realtime;
            return l;
        }

        public static readonly Color BlancChaud = new Color(1f, 0.86f, 0.68f);
        public static readonly Color BlancVitrine = new Color(0.95f, 0.97f, 1f);

        /// <summary>Spot encastré au plafond (disque lumineux) ; light = true ajoute une vraie lumière dirigée vers le bas.</summary>
        public static void Downlight(Transform parent, Vector3 ceilingPos, bool light, float intensity = 4.5f, float range = 5f)
        {
            BuildKit.Cyl("Spot_Encastre", parent, ceilingPos + Vector3.down * 0.005f, 0.05f, 0.01f, Pal.SpotEncastre);
            BuildKit.Cyl("Collerette", parent, ceilingPos + Vector3.down * 0.002f, 0.075f, 0.006f, Pal.PlastiqueBlanc);
            if (light) Spot("Lumiere_Spot", parent, ceilingPos + Vector3.down * 0.05f, ceilingPos + Vector3.down * 3f, BlancChaud, intensity, range, 85f);
        }

        /// <summary>Rail électrique au plafond avec projecteurs orientables (noirs).</summary>
        public static void RailProjecteurs(Transform parent, Vector3 a, Vector3 b, Vector3[] targets, float intensity = 3f)
        {
            Vector3 d = b - a;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            BuildKit.Box("Rail", parent, (a + b) * 0.5f, new Vector3(0.035f, 0.03f, d.magnitude), Pal.FerNoir, yaw, false);
            for (int i = 0; i < targets.Length; i++)
            {
                Vector3 p = Vector3.Lerp(a, b, (i + 0.5f) / targets.Length) + Vector3.down * 0.12f;
                var g = BuildKit.Group("Projecteur", parent, p);
                g.rotation = Quaternion.LookRotation((parent.TransformPoint(targets[i]) - parent.TransformPoint(p)).normalized);
                BuildKit.Cyl("Corps", g, Vector3.zero, 0.045f, 0.16f, Pal.FerNoir, new Vector3(90f, 0f, 0f));
                BuildKit.Cyl("Lentille", g, new Vector3(0f, 0f, 0.081f), 0.035f, 0.004f, Pal.SpotEncastre, new Vector3(90f, 0f, 0f));
                BuildKit.Box("Tige", parent, p + Vector3.up * 0.06f, new Vector3(0.015f, 0.1f, 0.015f), Pal.FerNoir, 0f, false);
                Spot("Lumiere_Projecteur", parent, p, targets[i], BlancChaud, intensity, 7f, 38f);
            }
        }

        // ---------------------------------------------------------------- Équipements
        public static void SonnerieIncendie(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Sonnerie_Incendie", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Cyl("Socle", g, new Vector3(0f, 0f, -0.02f), 0.085f, 0.04f, Pal.RougeAlarme, new Vector3(90f, 0f, 0f));
            BuildKit.Sph("Timbre", g, new Vector3(0f, 0f, -0.05f), new Vector3(0.15f, 0.15f, 0.06f), Pal.RougeAlarme);
        }

        public static void Detecteur(Transform parent, Vector3 ceilingPos)
        {
            BuildKit.Cyl("Detecteur_Fumee", parent, ceilingPos + Vector3.down * 0.02f, 0.055f, 0.04f, Pal.PlastiqueBlanc);
        }

        /// <summary>Diffuseur de climatisation carré (à ailettes concentriques) au plafond.</summary>
        public static void DiffuseurClim(Transform parent, Vector3 ceilingPos, float size = 0.6f)
        {
            var g = BuildKit.Group("Diffuseur_Clim", parent, ceilingPos);
            for (int i = 0; i < 4; i++)
            {
                float s = size * (1f - i * 0.22f);
                BuildKit.Box("Cadre_" + i, g, new Vector3(0f, -0.01f - i * 0.012f, 0f), new Vector3(s, 0.012f, s), i % 2 == 0 ? Pal.GrilleClim : Pal.PlafondNoir, 0f, false);
            }
        }

        /// <summary>Grille de reprise d'air linéaire (au plafond ou en haut de mur).</summary>
        public static void GrilleLineaire(Transform parent, Vector3 pos, Vector3 size, float yaw = 0f)
        {
            BuildKit.Box("Grille_Air", parent, pos, size, Pal.GrilleClim, yaw, false);
        }

        public static void BlocSortie(Transform parent, Vector3 pos, float yaw)
        {
            BuildKit.Box("Bloc_Sortie", parent, pos, new Vector3(0.34f, 0.13f, 0.06f), Pal.SortieVert, yaw, false);
        }

        public static void Prise(Transform parent, Vector3 pos, float yaw, int n = 2)
        {
            var g = BuildKit.Group("Prises", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Plaque", g, new Vector3(0f, 0f, -0.006f), new Vector3(0.085f * n, 0.085f, 0.012f), Pal.PlastiqueBlanc, 0f, false);
        }

        // ---------------------------------------------------------------- Portes
        /// <summary>Porte à panneaux (un ou deux battants). pos = milieu du seuil ; face avant vers -Z local. open = angle d'ouverture des battants.</summary>
        public static Transform PortePanneaux(Transform parent, string name, Vector3 pos, float yaw, float w, float h,
                                              Material peinture, int battants, float open, bool collider)
        {
            var g = BuildKit.Group(name, parent, pos, new Vector3(0f, yaw, 0f));
            // chambranle
            BuildKit.Box("Chambranle_G", g, new Vector3(-w * 0.5f - 0.05f, h * 0.5f, 0f), new Vector3(0.1f, h, 0.42f), peinture, 0f, false);
            BuildKit.Box("Chambranle_D", g, new Vector3(w * 0.5f + 0.05f, h * 0.5f, 0f), new Vector3(0.1f, h, 0.42f), peinture, 0f, false);
            BuildKit.Box("Chambranle_Haut", g, new Vector3(0f, h + 0.05f, 0f), new Vector3(w + 0.2f, 0.1f, 0.42f), peinture, 0f, false);
            float bw = w / battants;
            for (int i = 0; i < battants; i++)
            {
                float side = battants == 1 ? -1f : (i == 0 ? -1f : 1f);
                var hinge = BuildKit.Group("Gond_" + i, g, new Vector3(side * w * 0.5f, 0f, 0.05f), new Vector3(0f, -side * open, 0f));
                var leaf = BuildKit.Group("Battant_" + i, hinge, new Vector3(-side * bw * 0.5f, 0f, 0f));
                BuildKit.Box("Vantail", leaf, new Vector3(0f, h * 0.5f, 0f), new Vector3(bw - 0.01f, h - 0.01f, 0.045f), peinture, 0f, collider);
                // trois panneaux moulurés par face
                float[] ys = { 0.22f, 0.5f, 0.8f };
                float[] hs = { 0.26f, 0.22f, 0.3f };
                for (int k = 0; k < 3; k++)
                    for (int f = -1; f <= 1; f += 2)
                        BuildKit.Box("Panneau", leaf, new Vector3(0f, h * ys[k], f * 0.026f), new Vector3(bw * 0.68f, h * hs[k], 0.012f), peinture, 0f, false);
                BuildKit.Box("Poignee", leaf, new Vector3(side * (bw * 0.5f - 0.08f) * -1f, 1.05f, -0.045f), new Vector3(0.12f, 0.02f, 0.02f), Pal.FerNoir, 0f, false);
            }
            return g;
        }

        // ---------------------------------------------------------------- Vitrines
        /// <summary>
        /// Vitrine murale entre a et b (le long du mur, face avant vers le côté gauche de a→b), d'après la salle Snoussi
        /// et la salle Elwafi : socle noir en retrait, plateau tendu de tissu gris-bleu, fond de tissu, verre devant et
        /// sur les côtés, auvent noir avec rampe lumineuse. Renvoie le repère du plateau (x le long, z vers l'intérieur).
        /// </summary>
        public static Transform VitrineMurale(Transform parent, string name, Vector3 a, Vector3 b, float depth, Material fond,
                                              float glassH = 0.95f, float plateau = HautPlateau, bool lumiere = true)
        {
            Vector3 d = b - a; d.y = 0f;
            float L = d.magnitude;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg - 90f;   // x local le long du mur
            var g = BuildKit.Group(name, parent, (a + b) * 0.5f, new Vector3(0f, yaw, 0f));
            // le z local positif pointe vers l'intérieur de la pièce (côté gauche de a→b)
            float zc = depth * 0.5f;
            BuildKit.Box("Socle", g, new Vector3(0f, (plateau - 0.05f) * 0.5f, zc - 0.08f), new Vector3(L - 0.2f, plateau - 0.05f, depth - 0.16f), Pal.SocleNoir);
            BuildKit.Box("Plateau", g, new Vector3(0f, plateau - 0.025f, zc), new Vector3(L, 0.05f, depth), fond, 0f, false);
            // faces jamais coplanaires (sinon scintillement selon l'angle) : bandeau 1 cm sous le plateau, verre enfoncé de 5 mm
            BuildKit.Box("Bandeau_Plateau", g, new Vector3(0f, plateau - 0.07f, depth - 0.01f), new Vector3(L, 0.12f, 0.03f), Pal.SocleNoir, 0f, false);
            BuildKit.Box("Fond", g, new Vector3(0f, plateau + glassH * 0.5f, 0.015f), new Vector3(L, glassH + 0.1f, 0.03f), fond, 0f, false);
            float gy = plateau + (glassH - 0.005f) * 0.5f, gH = glassH + 0.005f;
            BuildKit.Box("Verre_Face", g, new Vector3(0f, gy, depth - 0.01f), new Vector3(L - 0.022f, gH, 0.01f), Pal.VerreVitrine);
            BuildKit.Box("Verre_Cote_G", g, new Vector3(-L * 0.5f + 0.005f, gy, zc), new Vector3(0.01f, gH, depth - 0.002f), Pal.VerreVitrine);
            BuildKit.Box("Verre_Cote_D", g, new Vector3(L * 0.5f - 0.005f, gy, zc), new Vector3(0.01f, gH, depth - 0.002f), Pal.VerreVitrine);
            float top = plateau + glassH;
            BuildKit.Box("Auvent", g, new Vector3(0f, top + 0.2f, zc), new Vector3(L, 0.4f, depth + 0.02f), Pal.SocleNoir, 0f, false);
            Rampe(g, new Vector3(0f, top - 0.012f, depth * 0.7f), L - 0.1f, false);
            if (lumiere)
                for (float x = -L * 0.5f + 0.9f; x < L * 0.5f; x += Mathf.Max(1.6f, L / 3f))
                    LampeVitrine(g, new Vector3(x, top - 0.03f, depth * 0.7f), 0.7f, 1.6f);
            return BuildKit.Group("Plateau_Repere", g, new Vector3(0f, plateau, 0f));
        }

        /// <summary>
        /// Rampe lumineuse dans un profilé noir : des lèvres la cachent au regard du visiteur (sur les panoramas, on voit
        /// la lumière sur les objets, jamais le tube). deuxCotes : vitrine vue des deux côtés ; sinon lèvre côté visiteur (+z).
        /// </summary>
        static void Rampe(Transform g, Vector3 pos, float L, bool deuxCotes)
        {
            BuildKit.Box("Rampe_Lumineuse", g, pos, new Vector3(L, 0.008f, 0.03f), Pal.RampeLumineuse, 0f, false);
            BuildKit.Box("Profile_Rampe", g, pos + new Vector3(0f, 0.012f, 0f), new Vector3(L + 0.02f, 0.012f, 0.07f), Pal.SocleNoir, 0f, false);
            for (int s = deuxCotes ? -1 : 1; s <= 1; s += 2)
                BuildKit.Box("Levre_Rampe", g, pos + new Vector3(0f, -0.02f, s * 0.035f), new Vector3(L + 0.02f, 0.055f, 0.006f), Pal.SocleNoir, 0f, false);
        }

        /// <summary>
        /// Éclairage intérieur de vitrine : spot large tourné vers le bas (une lampe ponctuelle sous l'auvent brûlait
        /// le dessous de celui-ci, ce qu'on ne voit pas sur les panoramas).
        /// </summary>
        static void LampeVitrine(Transform g, Vector3 pos, float intensity, float range)
            => Spot("Lumiere_Vitrine", g, pos, pos + Vector3.down, BlancVitrine, intensity, range, 130f);

        /// <summary>Gradin de présentation tendu de tissu, posé sur le plateau d'une vitrine (blocs gris des panoramas). pos = centre au sol du gradin.</summary>
        public static Transform Gradin(Transform plateau, Vector3 pos, Vector3 size)
        {
            BuildKit.Box("Gradin", plateau, pos + new Vector3(0f, size.y * 0.5f, 0f), size, Pal.FondVitrine, 0f, false);
            return BuildKit.Group("Dessus_Gradin", plateau, pos + new Vector3(0f, size.y, 0f));
        }

        /// <summary>Vitrine centrale haute de la salle Snoussi : verre teinté vert, montants verts, auvent noir à 2,2 m. pos = centre au sol.</summary>
        public static Transform VitrineHaute(Transform parent, string name, Vector3 pos, float yaw, float L, float w)
        {
            var g = BuildKit.Group(name, parent, pos, new Vector3(0f, yaw, 0f));
            float p = 0.85f, top = 2.05f;
            BuildKit.Box("Socle", g, new Vector3(0f, p * 0.5f, 0f), new Vector3(L - 0.3f, p, w - 0.25f), Pal.SocleNoir);
            BuildKit.Box("Plateau", g, new Vector3(0f, p + 0.02f, 0f), new Vector3(L, 0.04f, w), Pal.FondVitrineVert, 0f, false);
            BuildKit.Box("Cadre_Bas", g, new Vector3(0f, p - 0.05f, 0f), new Vector3(L + 0.04f, 0.1f, w + 0.04f), Pal.MontantVert, 0f, false);
            BuildKit.Box("Verre", g, new Vector3(0f, (p + top) * 0.5f, 0f), new Vector3(L + 0.006f, top - p, w + 0.006f), Pal.VerreVitrine);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    BuildKit.Box("Montant", g, new Vector3(sx * L * 0.5f, (p + top) * 0.5f, sz * w * 0.5f), new Vector3(0.035f, top - p, 0.035f), Pal.ChantVerre, 0f, false);
            // montants intermédiaires verts (visibles sur les panoramas)
            for (int i = 1; i < 3; i++)
                BuildKit.Box("Montant_Int", g, new Vector3(-L * 0.5f + i * L / 3f, (p + top) * 0.5f, -w * 0.5f), new Vector3(0.03f, top - p, 0.03f), Pal.MontantVert, 0f, false);
            BuildKit.Box("Etagere_Verre", g, new Vector3(0f, p + 0.55f, 0f), new Vector3(L - 0.1f, 0.012f, w - 0.1f), Pal.VerreVitrine, 0f, false);
            BuildKit.Box("Auvent", g, new Vector3(0f, top + 0.2f, 0f), new Vector3(L + 0.06f, 0.4f, w + 0.06f), Pal.SocleNoir, 0f, false);
            Rampe(g, new Vector3(0f, top - 0.012f, 0f), L - 0.1f, true);
            LampeVitrine(g, new Vector3(0f, top - 0.03f, 0f), 1.2f, 2.2f);
            return BuildKit.Group("Plateau_Repere", g, new Vector3(0f, p + 0.04f, 0f));
        }

        /// <summary>Vitrine-îlot basse (plateau à 0,9 m, verre de 0,95 m), auvent noir suspendu. pos = centre au sol.</summary>
        public static Transform VitrineIlot(Transform parent, string name, Vector3 pos, float yaw, float L, float w, Material fond)
        {
            var g = BuildKit.Group(name, parent, pos, new Vector3(0f, yaw, 0f));
            float p = HautPlateau, gh = 0.95f;
            // faces jamais coplanaires (sinon scintillement selon l'angle) : socle et bandeau sous le plateau,
            // verre un peu plus large que le plateau et enfoncé de 5 mm
            BuildKit.Box("Socle", g, new Vector3(0f, (p - 0.05f) * 0.5f, 0f), new Vector3(L - 0.2f, p - 0.05f, w - 0.2f), Pal.SocleNoir);
            BuildKit.Box("Plateau", g, new Vector3(0f, p - 0.025f, 0f), new Vector3(L, 0.05f, w), fond, 0f, false);
            BuildKit.Box("Bandeau", g, new Vector3(0f, p - 0.07f, 0f), new Vector3(L + 0.02f, 0.12f, w + 0.02f), Pal.SocleNoir, 0f, false);
            BuildKit.Box("Verre", g, new Vector3(0f, p + (gh - 0.005f) * 0.5f, 0f), new Vector3(L + 0.006f, gh + 0.005f, w + 0.006f), Pal.VerreVitrine);
            BuildKit.Box("Auvent", g, new Vector3(0f, p + gh + 0.35f, 0f), new Vector3(L + 0.04f, 0.5f, w + 0.04f), Pal.SocleNoir, 0f, false);
            Rampe(g, new Vector3(0f, p + gh - 0.012f, 0f), L - 0.1f, true);
            LampeVitrine(g, new Vector3(0f, p + gh - 0.03f, 0f), 1.1f, 1.8f);
            return BuildKit.Group("Plateau_Repere", g, new Vector3(0f, p, 0f));
        }

        /// <summary>Cube de verre sur socle noir en croix (darboukas de la salle Elwafi). pos = centre au sol.</summary>
        public static Transform CubeVerre(Transform parent, string name, Vector3 pos, float yaw, float size = 0.75f, float glassH = 0.6f)
        {
            var g = BuildKit.Group(name, parent, pos, new Vector3(0f, yaw, 0f));
            float p = 0.86f;
            BuildKit.Box("Pied_1", g, new Vector3(0f, p * 0.5f, 0f), new Vector3(0.5f, p, 0.12f), Pal.SocleNoir);
            BuildKit.Box("Pied_2", g, new Vector3(0f, p * 0.5f, 0f), new Vector3(0.12f, p, 0.5f), Pal.SocleNoir);
            BuildKit.Box("Plateau", g, new Vector3(0f, p + 0.02f, 0f), new Vector3(size + 0.06f, 0.04f, size + 0.06f), Pal.SocleNoir);
            BuildKit.Box("Tissu", g, new Vector3(0f, p + 0.041f, 0f), new Vector3(size, 0.002f, size), Pal.FondVitrine, 0f, false);
            BuildKit.Box("Verre", g, new Vector3(0f, p + 0.04f + glassH * 0.5f, 0f), new Vector3(size + 0.006f, glassH, size + 0.006f), Pal.VerreVitrine);
            return BuildKit.Group("Plateau_Repere", g, new Vector3(0f, p + 0.042f, 0f));
        }

        /// <summary>Petite étiquette jaune posée devant un objet (texte illisible sur les références : pas de texte).</summary>
        public static void Etiquette(Transform plateau, Vector3 localPos, float yaw = 0f)
        {
            BuildKit.BoxE("Etiquette_Jaune", plateau, localPos + new Vector3(0f, 0.012f, 0f), new Vector3(0.07f, 0.045f, 0.003f), Pal.EtiquetteJaune,
                          new Vector3(-60f, yaw, 0f), false);
        }

        // ---------------------------------------------------------------- Cadres, photos, panneaux
        /// <summary>Cadre noir avec tirage noir et blanc (et grillage optionnel). pos = centre ; face avant vers -Z local.</summary>
        public static void Cadre(Transform parent, Vector3 pos, float yaw, float w, float h, bool grillage = false, float profondeur = 0.05f)
        {
            var g = BuildKit.Group("Cadre_Photo", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Fond", g, new Vector3(0f, 0f, 0.01f), new Vector3(w, h, 0.02f), Pal.PassePartout, 0f, false);
            BuildKit.Box("Tirage", g, new Vector3(0f, 0f, -0.002f), new Vector3(w * 0.62f, h * 0.72f, 0.004f), Pal.PhotoNB, 0f, false);
            float t = 0.045f;
            BuildKit.Box("Bord_H", g, new Vector3(0f, h * 0.5f - t * 0.5f, -profondeur * 0.5f), new Vector3(w, t, profondeur), Pal.CadreNoir, 0f, false);
            BuildKit.Box("Bord_B", g, new Vector3(0f, -h * 0.5f + t * 0.5f, -profondeur * 0.5f), new Vector3(w, t, profondeur), Pal.CadreNoir, 0f, false);
            BuildKit.Box("Bord_G", g, new Vector3(-w * 0.5f + t * 0.5f, 0f, -profondeur * 0.5f), new Vector3(t, h, profondeur), Pal.CadreNoir, 0f, false);
            BuildKit.Box("Bord_D", g, new Vector3(w * 0.5f - t * 0.5f, 0f, -profondeur * 0.5f), new Vector3(t, h, profondeur), Pal.CadreNoir, 0f, false);
            if (grillage)
                MeshKit.WBox("Grillage", g, new Vector3(0f, 0f, -profondeur + 0.005f), new Vector3(w - 2 * t, h - 2 * t, 0.002f), Pal.GrillageFin, 0f, false);
        }

        /// <summary>Panneau de texte blanc (texte illisible sur les références : laissé vierge).</summary>
        public static void PanneauTexte(Transform parent, Vector3 pos, float yaw, float w, float h)
        {
            BuildKit.BoxE("Panneau_Texte", parent, pos, new Vector3(w, h, 0.01f), Pal.PanneauBlanc, new Vector3(0f, yaw, 0f), false);
        }

        // ---------------------------------------------------------------- Lanterne du couloir d'accès
        static Mesh _domeLanterne, _verreLanterne, _culotLanterne;

        /// <summary>
        /// Lanterne murale du couloir d'accès (ajout de jeu, hypothèse 34) : potence de fer forgé à volute, lanterne
        /// octogonale en verre dépoli ambré dans une armature de fer, dôme à fleuron, culot et goutte pendante.
        /// pos = point d'appui au mur, à la hauteur du bras ; le -Z local sort du mur. La lanterne descend de 0,5 m
        /// sous le bras et s'écarte de 0,22 m du mur (assez haut et assez près pour ne pas gêner la tête du visiteur).
        /// </summary>
        public static void LanterneCouloir(Transform parent, Vector3 pos, float yaw, float intensity, float range)
        {
            var g = BuildKit.Group("Lanterne_Couloir", parent, pos, new Vector3(0f, yaw, 0f));
            const float bras = 0.22f;

            // potence : platine murale, bras, volute de soutien
            BuildKit.Box("Platine", g, new Vector3(0f, -0.07f, -0.008f), new Vector3(0.07f, 0.2f, 0.016f), Pal.FerNoir, 0f, false);
            for (int s = -1; s <= 1; s += 2)
                BuildKit.Sph("Rivet", g, new Vector3(0f, -0.07f + s * 0.075f, -0.018f), Vector3.one * 0.016f, Pal.FerNoir);
            BuildKit.Box("Bras", g, new Vector3(0f, 0f, -bras * 0.5f - 0.01f), new Vector3(0.016f, 0.016f, bras + 0.02f), Pal.FerNoir, 0f, false);
            const float r = 0.12f;          // volute en quart de cercle, du mur (y = -r) au bras (z = -r)
            Vector3 Arc(float a) => new Vector3(0f, -r + r * Mathf.Sin(a), -r + r * Mathf.Cos(a));
            const int nSeg = 7;
            for (int k = 0; k < nSeg; k++)
            {
                Vector3 p0 = Arc(k * Mathf.PI * 0.5f / nSeg), p1 = Arc((k + 1) * Mathf.PI * 0.5f / nSeg), d = p1 - p0;
                BuildKit.BoxE("Volute", g, (p0 + p1) * 0.5f, new Vector3(0.011f, 0.011f, d.magnitude + 0.004f), Pal.FerNoir,
                              new Vector3(Mathf.Atan2(-d.y, d.z) * Mathf.Rad2Deg, 0f, 0f), false);
            }
            BuildKit.Sph("Enroulement", g, new Vector3(0f, -r - 0.012f, -0.022f), Vector3.one * 0.026f, Pal.FerNoir);
            BuildKit.Sph("Bouton_Bras", g, new Vector3(0f, 0.004f, -bras - 0.016f), Vector3.one * 0.024f, Pal.FerNoir);

            // lanterne suspendue au bout du bras
            var L = BuildKit.Group("Lanterne", g, new Vector3(0f, -0.012f, -bras + 0.01f));
            BuildKit.Cyl("Crochet", L, new Vector3(0f, -0.018f, 0f), 0.005f, 0.036f, Pal.FerNoir);
            BuildKit.Sph("Fleuron", L, new Vector3(0f, -0.04f, 0f), new Vector3(0.026f, 0.034f, 0.026f), Pal.FerNoir);
            if (_domeLanterne == null)
                _domeLanterne = PropsInstruments.Lathe("Dome_Lanterne_Couloir", new[]
                {
                    new Vector2(0f, -0.13f), new Vector2(0.094f, -0.13f), new Vector2(0.094f, -0.118f), new Vector2(0.072f, -0.095f),
                    new Vector2(0.044f, -0.072f), new Vector2(0.02f, -0.056f), new Vector2(0f, -0.05f)
                }, 8);
            if (_verreLanterne == null)
                _verreLanterne = PropsInstruments.Lathe("Verre_Lanterne_Couloir", new[]
                {
                    new Vector2(0f, -0.38f), new Vector2(0.062f, -0.38f), new Vector2(0.078f, -0.26f), new Vector2(0.082f, -0.13f), new Vector2(0f, -0.13f)
                }, 8);
            if (_culotLanterne == null)
                _culotLanterne = PropsInstruments.Lathe("Culot_Lanterne_Couloir", new[]
                {
                    new Vector2(0f, -0.45f), new Vector2(0.012f, -0.44f), new Vector2(0.03f, -0.41f), new Vector2(0.064f, -0.386f),
                    new Vector2(0.07f, -0.378f), new Vector2(0f, -0.378f)
                }, 8);
            MeshKit.MeshObject("Dome", L, _domeLanterne, Pal.FerNoir, Vector3.zero, new Vector3(0f, 22.5f, 0f));
            MeshKit.MeshObject("Verre_Ambre", L, _verreLanterne, Pal.VerreLanterneAmbre, Vector3.zero, new Vector3(0f, 22.5f, 0f));
            MeshKit.MeshObject("Culot", L, _culotLanterne, Pal.FerNoir, Vector3.zero, new Vector3(0f, 22.5f, 0f));
            BuildKit.Sph("Goutte", L, new Vector3(0f, -0.462f, 0f), new Vector3(0.022f, 0.03f, 0.022f), Pal.FerNoir);
            // armature : huit montants sur les arêtes du verre, deux bagues et une bague médiane
            for (int k = 0; k < 8; k++)
            {
                float a = (k * 45f + 22.5f) * Mathf.Deg2Rad;
                Vector3 bas = new Vector3(Mathf.Cos(a) * 0.065f, -0.38f, -Mathf.Sin(a) * 0.065f);
                Vector3 haut = new Vector3(Mathf.Cos(a) * 0.085f, -0.13f, -Mathf.Sin(a) * 0.085f);
                var m = BuildKit.Cyl("Montant", L, (bas + haut) * 0.5f, 0.0045f, (haut - bas).magnitude, Pal.FerNoir);
                m.transform.localRotation = Quaternion.FromToRotation(Vector3.up, (haut - bas).normalized);
            }
            BuildKit.Cyl("Bague_Haute", L, new Vector3(0f, -0.134f, 0f), 0.088f, 0.012f, Pal.FerNoir);
            BuildKit.Cyl("Bague_Mediane", L, new Vector3(0f, -0.26f, 0f), 0.081f, 0.006f, Pal.FerNoir);
            BuildKit.Cyl("Bague_Basse", L, new Vector3(0f, -0.378f, 0f), 0.066f, 0.01f, Pal.FerNoir);
            if (intensity > 0f)
                BuildKit.PointLight("Lumiere_Lanterne", L, new Vector3(0f, -0.25f, -0.02f), new Color(1f, 0.72f, 0.42f), intensity, range);
        }

        // ---------------------------------------------------------------- Mobilier
        /// <summary>Banc (table basse) en bois tourné sous la vitrine des qanuns. pos = centre au sol.</summary>
        public static void Banc(Transform parent, Vector3 pos, float yaw, float L = 1.6f, float w = 0.38f, float h = 0.58f)
        {
            var g = BuildKit.Group("Banc_Bois", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Plateau", g, new Vector3(0f, h - 0.025f, 0f), new Vector3(L, 0.05f, w), Pal.BoisMeuble);
            BuildKit.Box("Ceinture", g, new Vector3(0f, h - 0.09f, 0f), new Vector3(L - 0.1f, 0.08f, w - 0.06f), Pal.BoisMeuble, 0f, false);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    BuildKit.Cyl("Pied", g, new Vector3(sx * (L * 0.5f - 0.08f), (h - 0.1f) * 0.5f, sz * (w * 0.5f - 0.05f)), 0.022f, h - 0.1f, Pal.BoisMeuble);
            BuildKit.Box("Entretoise", g, new Vector3(0f, 0.12f, 0f), new Vector3(L - 0.16f, 0.03f, 0.04f), Pal.BoisMeuble, 0f, false);
        }

        /// <summary>Meuble bas en bois à porte et tiroir (vestibule). pos = centre au sol ; face avant vers -Z local.</summary>
        public static void MeubleBois(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Meuble_Bois", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Caisse", g, new Vector3(0f, 0.5f, 0f), new Vector3(0.55f, 0.82f, 0.42f), Pal.BoisMeuble);
            BuildKit.Box("Dessus", g, new Vector3(0f, 0.93f, 0f), new Vector3(0.6f, 0.04f, 0.46f), Pal.BoisMeuble, 0f, false);
            BuildKit.Box("Fronton", g, new Vector3(0f, 1.0f, 0.17f), new Vector3(0.6f, 0.12f, 0.04f), Pal.BoisMeuble, 0f, false);
            for (int sx = -1; sx <= 1; sx += 2)
                BuildKit.Box("Pied", g, new Vector3(sx * 0.24f, 0.05f, 0f), new Vector3(0.04f, 0.1f, 0.4f), Pal.BoisMeuble, 0f, false);
            BuildKit.Box("Porte", g, new Vector3(0f, 0.42f, -0.215f), new Vector3(0.46f, 0.5f, 0.015f), Pal.BoisMeuble, 0f, false);
            BuildKit.Box("Tiroir", g, new Vector3(0f, 0.78f, -0.215f), new Vector3(0.46f, 0.12f, 0.015f), Pal.BoisMeuble, 0f, false);
        }

        /// <summary>Estrade de marbre gris-noir à bordure de marbre blanc (salle Elwafi). pos = centre au sol.</summary>
        public static void Estrade(Transform parent, Vector3 pos, float sx, float sz)
        {
            var g = BuildKit.Group("Estrade_Marbre_Noir", parent, pos);
            MeshKit.WBox("Bordure_Blanche", g, new Vector3(0f, 0.006f, 0f), new Vector3(sx, 0.012f, sz), Pal.MarbreBlancPanneau, 0f, false);
            MeshKit.WBox("Marbre_Noir", g, new Vector3(0f, 0.008f, 0f), new Vector3(sx - 0.16f, 0.014f, sz - 0.16f), Pal.MarbreNoir, 0f, false);
        }

        /// <summary>Bandeau de plafond abaissé à bord courbe (salle Snoussi), en segments le long d'un arc.</summary>
        public static void BandeauCourbe(Transform parent, Vector3 center, float radius, float width, float a0, float a1,
                                         float ceilingY, float drop, int segments = 14)
        {
            var g = BuildKit.Group("Bandeau_Courbe", parent);
            float step = (a1 - a0) / segments;
            for (int i = 0; i < segments; i++)
            {
                float a = (a0 + (i + 0.5f) * step) * Mathf.Deg2Rad;
                Vector3 p = center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius;
                float len = radius * Mathf.Abs(step) * Mathf.Deg2Rad * 1.06f;
                float yaw = -a * Mathf.Rad2Deg;
                BuildKit.Box("Segment", g, new Vector3(p.x, ceilingY - drop * 0.5f, p.z), new Vector3(width, drop, len), Pal.PlafondNoir, yaw, false);
            }
        }
    }
}
