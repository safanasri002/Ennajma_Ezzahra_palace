using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Détails de l'extérieur relevés sur les photos complémentaires (Reference_Photos/21_exterieur_complements) :
    /// ferronneries à volutes, porte et auvent du jardin persan, kiosque à faïences, façade à étage en retrait,
    /// maisons de Sidi Bou Saïd, végétation (lantanas, bougainvilliers, lavandes, palmiers des Canaries, pins).
    /// </summary>
    public static partial class Pal
    {
        /// <summary>Matériau à découpe alpha (ferronneries ajourées), visible des deux côtés.</summary>
        static Material Cutout(Material m)
        {
            m.SetFloat("_AlphaClip", 1f);
            m.SetFloat("_Cutoff", 0.5f);
            m.EnableKeyword("_ALPHATEST_ON");
            if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);
            m.SetOverrideTag("RenderType", "TransparentCutout");
            m.renderQueue = 2450;
            m.doubleSidedGI = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        // Grilles basses à volutes des carrés (motif de 0,5 m × 0,4 m) et grille bombée de l'étage (motif de 0,45 × 0,45 m)
        public static Material GrilleVolutes => Cutout(BuildKit.TexMat("Fer_Volutes_Bleu", () => TexDet.Volutes, new Vector2(1f / 0.5f, 1f / 0.4f), 0.6f, Color.white));
        public static Material GrilleBombee => Cutout(BuildKit.TexMat("Fer_Volutes_Bombe", () => TexDet.Volutes, new Vector2(1f / 0.45f, 1f / 0.45f), 0.6f, Color.white));
        // Grille carrée sombre des fenêtres du rez-de-chaussée (maille 0,12 m)
        public static Material GrilleCarree => Cutout(BuildKit.TexMat("Fer_Grille_Carree", () => TexDet.GrilleCarree, Vector2.one / 0.24f, 0.4f, Color.white));
        // Grille de fer forgé des fenêtres de la galerie (photo W69) : volutes en C et en S, barreaux et losanges,
        // bleu clair ; motif de 0,31 m × 0,38 m (environ 3,5 motifs sur la largeur, comme sur la photo)
        public static Material GrilleArabesques => Cutout(BuildKit.TexMat("Fer_Arabesques_Galerie", () => TexDet.Arabesques, new Vector2(1f / 0.31f, 1f / 0.38f), 0.5f, Color.white));
        // Marbre crème des colonnes de la galerie (photos W58, W75 : marbre légèrement ocré, pas blanc pur)
        // Bois des fenêtres de la galerie (photo W69) : cadre bleu franc, volets intérieurs plus sombres
        public static Material BleuCadreGalerie => BuildKit.Mat("Bleu_Cadre_Galerie", new Color(0.1f, 0.4f, 0.7f), 0.35f);
        public static Material BleuVoletGalerie => BuildKit.Mat("Bleu_Volet_Galerie", new Color(0.05f, 0.24f, 0.46f), 0.25f);
        // Dallage de la galerie (photo W58) : grandes dalles de marbre blanc-gris veiné de gris, tailles inégales, en rangs
        public static Material DallesGalerie => BuildKit.TexMat("Dalles_Marbre_Galerie", () => TexDet.DallesGalerie, Vector2.one / 2f, 0.55f, Color.white);
        // Lanternes de la galerie (photo W75) : verre dépoli, couronne de bronze
        public static Material VerreDepoli => BuildKit.Mat("Verre_Depoli", new Color(0.86f, 0.86f, 0.84f), 0.55f);
        public static Material MarbreCremeGalerie => BuildKit.Mat("Marbre_Creme_Colonnes", new Color(0.88f, 0.83f, 0.74f), 0.5f);
        // Treillis bleu de l'auvent demi-cercle (losanges de 8 cm)
        public static Material TreillisBleu => BuildKit.TexMat("Treillis_Bleu", () => TexDet.Treillis, Vector2.one / 0.32f, 0.3f, Color.white);
        // Tuiles vernissées vertes en écailles (kiosque, auvents, chebbeks)
        public static Material TuilesEcailles => BuildKit.TexMat("Tuiles_Vertes_Ecailles", () => TexDet.Tuiles, Vector2.one / 0.6f, 0.65f, Color.white);
        public static Material FaienceKiosque => BuildKit.TexMat("Photo_Faience_Kiosque", () => Photo("Photo_Faience_Kiosque"), new Vector2(1f / 3.6f, 1f / 1.35f), 0.6f, Color.white);
        public static Material PorteBleueFer => BuildKit.TexMat("Photo_Porte_Bleue_Fer", () => Photo("Photo_Porte_Bleue_Fer"), Vector2.one, 0.45f, Color.white);

        public static Material Lantana => BuildKit.Mat("Lantana_Fleurs", new Color(0.92f, 0.38f, 0.1f), 0.2f);
        public static Material Calendula => BuildKit.Mat("Soucis_Fleurs", new Color(0.95f, 0.62f, 0.08f), 0.2f);
        public static Material Lavande => BuildKit.Mat("Lavande_Grise", new Color(0.55f, 0.6f, 0.55f), 0.1f);
        public static Material Marguerite => BuildKit.Mat("Marguerite", new Color(0.88f, 0.88f, 0.84f), 0.2f);
        public static Material FeuilleBougainvillier => BuildKit.Mat("Feuille_Bougainvillier", new Color(0.16f, 0.3f, 0.12f), 0.15f);
        public static Material ToitTerreCuite => BuildKit.Mat("Toit_Terre_Cuite", new Color(0.52f, 0.33f, 0.24f), 0.2f);
        public static Material Pin => BuildKit.Mat("Feuillage_Pin", new Color(0.12f, 0.2f, 0.12f), 0.05f);
        public static Material TroncPin => BuildKit.Mat("Tronc_Pin", new Color(0.32f, 0.24f, 0.2f), 0.05f);
        public static Material Projecteur => BuildKit.Mat("Projecteur_Gris", new Color(0.25f, 0.26f, 0.27f), 0.5f, 0.6f);
    }

    /// <summary>Textures procédurales des détails (ferronneries, treillis, tuiles).</summary>
    public static class TexDet
    {
        static readonly Color Bleu = new Color(0.05f, 0.27f, 0.6f, 1f);

        static float Ring(float u, float v, float cu, float cv, float r)
        {
            float d = Mathf.Sqrt((u - cu) * (u - cu) + (v - cv) * (v - cv));
            return Mathf.Abs(d - r);
        }

        /// <summary>Volutes en S de fer forgé (photos 130, 142 à 145) : deux crosses opposées, lisses haute et basse, alpha = fer.</summary>
        public static Texture2D Volutes => BuildKit.ProcTexture("Fer_Volutes", 256, 256, (u, v) =>
        {
            const float t = 0.03f;
            bool fer = v < 0.05f || v > 0.95f || u < 0.025f || u > 0.975f;
            // Grandes crosses
            fer |= Ring(u, v, 0.3f, 0.6f, 0.2f) < t && !(u > 0.3f && v < 0.6f);
            fer |= Ring(u, v, 0.7f, 0.4f, 0.2f) < t && !(u < 0.7f && v > 0.4f);
            // Enroulements intérieurs
            fer |= Ring(u, v, 0.3f, 0.6f, 0.08f) < t * 0.8f && v > 0.55f;
            fer |= Ring(u, v, 0.7f, 0.4f, 0.08f) < t * 0.8f && v < 0.45f;
            // Tige centrale qui relie les deux crosses
            fer |= Mathf.Abs(u - 0.5f) < t * 0.7f && v > 0.38f && v < 0.62f;
            // Petites crosses de bord
            fer |= Ring(u, v, 0.1f, 0.2f, 0.09f) < t * 0.8f && u > 0.05f;
            fer |= Ring(u, v, 0.9f, 0.8f, 0.09f) < t * 0.8f && u < 0.95f;
            return fer ? Bleu : new Color(0f, 0f, 0f, 0f);
        });

        /// <summary>
        /// Arabesques de fer forgé des fenêtres de la galerie (photo W69) : barreau vertical à chaque bord, losange de plats,
        /// deux crosses en C affrontées en haut (cœur), deux plus petites en bas, enroulements intérieurs, fleuron central.
        /// </summary>
        public static Texture2D Arabesques => BuildKit.ProcTexture("Fer_Arabesques_Galerie_v2", 256, 256, (u, v) =>
        {
            const float t = 0.036f;
            bool fer = u < t || u > 1f - t;                                                   // barreaux
            fer |= Mathf.Abs(Mathf.Abs(u - 0.5f) * 2f + Mathf.Abs(v - 0.5f) * 2f - 1f) < t * 1.4f;   // losange
            // crosses du haut : ouvertes vers le bas et vers l'axe
            fer |= Ring(u, v, 0.34f, 0.68f, 0.13f) < t && !(u > 0.34f && v < 0.68f);
            fer |= Ring(u, v, 0.66f, 0.68f, 0.13f) < t && !(u < 0.66f && v < 0.68f);
            fer |= Ring(u, v, 0.34f, 0.68f, 0.05f) < t * 0.8f && v > 0.64f;
            fer |= Ring(u, v, 0.66f, 0.68f, 0.05f) < t * 0.8f && v > 0.64f;
            // crosses du bas : ouvertes vers le haut
            fer |= Ring(u, v, 0.36f, 0.3f, 0.1f) < t && !(u > 0.36f && v > 0.3f);
            fer |= Ring(u, v, 0.64f, 0.3f, 0.1f) < t && !(u < 0.64f && v > 0.3f);
            fer |= Ring(u, v, 0.36f, 0.3f, 0.04f) < t * 0.8f && v < 0.34f;
            fer |= Ring(u, v, 0.64f, 0.3f, 0.04f) < t * 0.8f && v < 0.34f;
            // fleuron central et tige
            fer |= Ring(u, v, 0.5f, 0.5f, 0.045f) < t * 0.8f;
            fer |= Mathf.Abs(u - 0.5f) < t * 0.7f && (v > 0.55f && v < 0.82f || v < 0.45f && v > 0.18f);
            // demi-crosses des bords (se complètent avec le motif voisin)
            fer |= Ring(u, v, 0f, 0.5f, 0.09f) < t * 0.8f;
            fer |= Ring(u, v, 1f, 0.5f, 0.09f) < t * 0.8f;
            return fer ? new Color(0.22f, 0.5f, 0.76f, 1f) : new Color(0f, 0f, 0f, 0f);
        });

        /// <summary>
        /// Dallage de la galerie (photo W58), motif de 2 m × 2 m : 4 rangs de 0,5 m, dalles de 0,45 à 0,95 m décalées d'un rang
        /// à l'autre, marbre blanc-gris à nuages et veines grises obliques propres à chaque dalle, joints fins gris.
        /// </summary>
        public static Texture2D DallesGalerie => BuildKit.ProcTexture("Dalles_Marbre_Galerie", 1024, 1024, (u, v) =>
        {
            int row = Mathf.FloorToInt(v * 4f);
            float fv = v * 4f - row;
            // découpe du rang en dalles (longueurs pseudo-aléatoires, total = 2 m)
            float x = u * 2f, start = 0f;
            int k = 0;
            float[] l = new float[8];
            float tot = 0f;
            for (int i = 0; i < 8; i++) { l[i] = 0.45f + 0.5f * TexMusee.Hash(row, i, 71); tot += l[i]; if (tot >= 2f) { l[i] -= tot - 2f; break; } }
            float off = TexMusee.Hash(row, 9, 73) * 0.6f;                 // décalage du rang
            float xs = Mathf.Repeat(x + off, 2f);
            for (k = 0; k < 8; k++) { if (xs < start + l[k] || k == 7) break; start += l[k]; }
            float fu = (xs - start) / Mathf.Max(0.01f, l[k]);
            float ju = (xs - start), ju2 = start + l[k] - xs;
            bool joint = fv < 0.008f || fv > 0.992f || ju < 0.004f || ju2 < 0.004f;
            int seed = row * 31 + k * 7 + 5;
            float ang = TexMusee.Hash(row, k, 75) * Mathf.PI;
            float px = u * Mathf.Cos(ang) + v * Mathf.Sin(ang);
            float w = TexMusee.Fbm(u + TexMusee.Hash(row, k, 77), v, 4, 5, seed);
            float vein = Mathf.Pow(1f - Mathf.Abs(Mathf.Sin((px * 6f + w * 3f) * Mathf.PI)), 14f);
            float fine = Mathf.Pow(1f - Mathf.Abs(Mathf.Sin((px * 17f + w * 5f) * Mathf.PI)), 30f) * 0.5f;
            float cloud = TexMusee.Fbm(u, v, 6, 4, seed + 3);
            Color c = Color.Lerp(new Color(0.9f, 0.91f, 0.9f), new Color(0.74f, 0.76f, 0.77f), cloud * 0.8f);
            c = Color.Lerp(c, new Color(0.5f, 0.53f, 0.55f), Mathf.Clamp01((vein + fine) * (0.5f + 0.5f * TexMusee.Fbm(u, v, 12, 3, seed + 9))));
            c *= 0.97f + 0.06f * TexMusee.Hash(row, k, 79);              // chaque dalle un peu différente
            if (joint) c = new Color(0.55f, 0.55f, 0.53f);
            c.a = 1f;
            return c;
        });

        public static Texture2D GrilleCarree => BuildKit.ProcTexture("Fer_Grille_Carree", 128, 128, (u, v) =>
        {
            float fu = Mathf.Repeat(u * 2f, 1f), fv = Mathf.Repeat(v * 2f, 1f);
            bool fer = fu < 0.1f || fv < 0.1f || Mathf.Abs(fu - fv) < 0.05f && fu > 0.35f && fu < 0.65f;
            return fer ? new Color(0.1f, 0.12f, 0.14f, 1f) : new Color(0f, 0f, 0f, 0f);
        });

        public static Texture2D Treillis => BuildKit.ProcTexture("Treillis_Bleu", 256, 256, (u, v) =>
        {
            float fu = Mathf.Repeat(u * 4f, 1f), fv = Mathf.Repeat(v * 4f, 1f);
            bool trou = Mathf.Abs(fu - 0.5f) + Mathf.Abs(fv - 0.5f) < 0.33f;
            return trou ? new Color(0.04f, 0.09f, 0.16f) : new Color(0.08f, 0.33f, 0.66f);
        });

        /// <summary>Tuiles vernissées vertes en écailles, rangs décalés, teintes variées (photos 125, 129, 130).</summary>
        public static Texture2D Tuiles => BuildKit.ProcTexture("Tuiles_Vertes_Ecailles", 256, 256, (u, v) =>
        {
            float rows = 6f, cols = 5f;
            float rv = v * rows;
            int row = Mathf.FloorToInt(rv);
            float cu = u * cols + (row % 2) * 0.5f;
            float fu = Mathf.Repeat(cu, 1f) - 0.5f, fv = rv - row;
            float k = Mathf.Repeat(Mathf.Floor(cu) * 0.731f + row * 0.377f, 1f);
            var c = Color.Lerp(new Color(0.24f, 0.4f, 0.3f), new Color(0.42f, 0.52f, 0.36f), k);
            if (fu * fu * 3.2f + (1f - fv) * (1f - fv) * 0.35f > 0.25f && fv < 0.22f) c *= 0.55f;   // bord arrondi de l'écaille
            c *= 0.85f + 0.3f * fv;
            c.a = 1f;
            return c;
        });
    }

    /// <summary>Accessoires détaillés de l'extérieur (d'après les photos complémentaires).</summary>
    public static class PropsDetails
    {
        // ================================================================ Ferronneries
        /// <summary>Grille basse à volutes entre deux points (pommeaux sur les poteaux), photos 130, 142 à 145.</summary>
        public static void GrilleVolutes(Transform parent, Vector3 a, Vector3 b, float h = 0.42f)
        {
            Vector3 d = b - a; d.y = 0f;
            float len = d.magnitude;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            var g = BuildKit.Group("Grille_Volutes", parent, a, new Vector3(0f, yaw, 0f));
            int n = Mathf.Max(1, Mathf.CeilToInt(len / 1.2f));
            for (int i = 0; i <= n; i++)
            {
                float z = len * i / n;
                BuildKit.Box("Poteau", g, new Vector3(0f, h * 0.5f + 0.02f, z), new Vector3(0.05f, h + 0.04f, 0.05f), Pal.BleuFer, 0f, false);
                BuildKit.Sph("Pommeau", g, new Vector3(0f, h + 0.08f, z), new Vector3(0.08f, 0.1f, 0.08f), Pal.BleuFer);
            }
            MeshKit.WBox("Volutes", g, new Vector3(0f, h * 0.5f, len * 0.5f), new Vector3(0.012f, h, len), Pal.GrilleVolutes, 0f, false);
            BuildKit.Box("Main_Courante", g, new Vector3(0f, h + 0.01f, len * 0.5f), new Vector3(0.04f, 0.03f, len), Pal.BleuFer, 0f, false);
        }

        // ================================================================ Jardin persan
        /// <summary>
        /// Carré de plantation : bordure de marbre, filet de zellige au sol, grille à volutes, plantes.
        /// kind 0 = géraniums et bigaradier ; 1 = géraniums, soucis orange et jaunes ; 2 = lavandes grises.
        /// </summary>
        public static void Carre(Transform parent, Vector3 center, float sx, float sz, int kind, bool arbre)
        {
            var g = BuildKit.Group("Carre_Persan", parent, center);
            float hx = sx * 0.5f, hz = sz * 0.5f;
            MeshKit.WBox("Filet_Zellige_N", g, new Vector3(0f, 0.005f, hz + 0.08f), new Vector3(sx + 0.32f, 0.01f, 0.12f), Pal.FriseZellige, 0f, false);
            MeshKit.WBox("Filet_Zellige_S", g, new Vector3(0f, 0.005f, -hz - 0.08f), new Vector3(sx + 0.32f, 0.01f, 0.12f), Pal.FriseZellige, 0f, false);
            MeshKit.WBox("Filet_Zellige_E", g, new Vector3(hx + 0.08f, 0.005f, 0f), new Vector3(0.12f, 0.01f, sz), Pal.FriseZelligeZ, 0f, false);
            MeshKit.WBox("Filet_Zellige_O", g, new Vector3(-hx - 0.08f, 0.005f, 0f), new Vector3(0.12f, 0.01f, sz), Pal.FriseZelligeZ, 0f, false);
            BuildKit.Box("Bordure", g, new Vector3(0f, 0.12f, 0f), new Vector3(sx, 0.24f, sz), Pal.Marbre);
            BuildKit.Box("Terre", g, new Vector3(0f, 0.245f, 0f), new Vector3(sx - 0.3f, 0.01f, sz - 0.3f), Pal.Terre, 0f, false);
            float ex = hx - 0.08f, ez = hz - 0.08f;
            var p = new[] { new Vector3(-ex, 0.24f, -ez), new Vector3(ex, 0.24f, -ez), new Vector3(ex, 0.24f, ez), new Vector3(-ex, 0.24f, ez) };
            for (int i = 0; i < 4; i++) GrilleVolutes(g, p[i], p[(i + 1) % 4]);

            if (arbre) PropsExterieur.Bigaradier(g, new Vector3(BuildKit.R(-0.3f, 0.3f), 0.25f, BuildKit.R(-0.3f, 0.3f)));
            var plantes = kind == 2 ? Pal.CarteLavande : kind == 1 ? Pal.CarteSoucis : Pal.CarteGeranium;
            Veg.Massif(g, new Vector3(0f, 0.25f, 0f), sx - 0.45f, sz - 0.45f, 0.5f, plantes, 5f);
        }

        /// <summary>Vasque de grès sur fût cannelé, dans un bassin octogonal à gradin (photos 142 à 145).</summary>
        public static void Vasque(Transform parent, Vector3 pos)
        {
            var g = BuildKit.Group("Vasque_Persane", parent, pos);
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f, ar = a * Mathf.Deg2Rad;
                BuildKit.Box("Gradin", g, new Vector3(Mathf.Cos(ar) * 0.95f, 0.05f, Mathf.Sin(ar) * 0.95f), new Vector3(0.82f, 0.1f, 0.3f), Pal.Marbre, -(a + 90f));
                BuildKit.Box("Margelle", g, new Vector3(Mathf.Cos(ar) * 0.72f, 0.07f, Mathf.Sin(ar) * 0.72f), new Vector3(0.6f, 0.14f, 0.1f), Pal.Gres, -(a + 90f), false);
            }
            BuildKit.Cyl("Eau", g, new Vector3(0f, 0.06f, 0f), 0.7f, 0.01f, Pal.Eau);
            BuildKit.Cyl("Socle", g, new Vector3(0f, 0.12f, 0f), 0.24f, 0.2f, Pal.Gres, Vector3.zero, true);
            BuildKit.Cyl("Fut", g, new Vector3(0f, 0.5f, 0f), 0.13f, 0.6f, Pal.Gres);
            for (int i = 0; i < 12; i++)
            {
                float a = i * 30f * Mathf.Deg2Rad;
                BuildKit.Box("Cannelure", g, new Vector3(Mathf.Cos(a) * 0.13f, 0.5f, Mathf.Sin(a) * 0.13f), new Vector3(0.03f, 0.5f, 0.03f), Pal.Gres, -i * 30f, false);
            }
            BuildKit.Cyl("Bague", g, new Vector3(0f, 0.42f, 0f), 0.17f, 0.06f, Pal.Gres);
            BuildKit.Sph("Bulbe", g, new Vector3(0f, 0.82f, 0f), new Vector3(0.34f, 0.18f, 0.34f), Pal.Gres);
            BuildKit.Cyl("Coupe", g, new Vector3(0f, 0.95f, 0f), 0.4f, 0.12f, Pal.Gres);
            BuildKit.Cyl("Levre", g, new Vector3(0f, 1.02f, 0f), 0.43f, 0.03f, Pal.Gres);
            BuildKit.Cyl("Eau_Coupe", g, new Vector3(0f, 1.03f, 0f), 0.37f, 0.01f, Pal.Eau);
            BuildKit.Cyl("Jet", g, new Vector3(0f, 1.12f, 0f), 0.008f, 0.16f, Pal.Eau);
        }

        /// <summary>
        /// Porte du jardin persan (photos 134 à 146) : portes de fer forgé bleu (texture photo), encadrement de marbre,
        /// deux marches, colonnes, auvent demi-cercle en treillis avec ajour central, petit auvent latéral, lions.
        /// pos = au pied du mur, face vers −Z local.
        /// </summary>
        public static void PortePersane(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Porte_Persane", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Marche_1", g, new Vector3(0f, 0.08f, -0.95f), new Vector3(3.6f, 0.16f, 0.5f), Pal.Marbre);
            BuildKit.Box("Marche_2", g, new Vector3(0f, 0.16f, -0.4f), new Vector3(3.6f, 0.32f, 0.8f), Pal.Marbre);
            BuildKit.Box("Encadrement", g, new Vector3(0f, 1.62f, -0.03f), new Vector3(1.9f, 2.65f, 0.06f), Pal.Marbre, 0f, false);
            BuildKit.Box("Linteau_Sculpte", g, new Vector3(0f, 2.86f, -0.05f), new Vector3(1.9f, 0.18f, 0.08f), Pal.Marbre, 0f, false);
            BuildKit.Box("Porte_Fer", g, new Vector3(0f, 1.52f, -0.07f), new Vector3(1.45f, 2.4f, 0.04f), Pal.PorteBleueFer, 0f, false);
            BuildKit.Box("Applique", g, new Vector3(0f, 3.05f, -0.12f), new Vector3(0.14f, 0.22f, 0.14f), Pal.Fer, 0f, false);

            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Box("Base", g, new Vector3(s * 1.55f, 0.24f, -0.85f), new Vector3(0.3f, 0.16f, 0.3f), Pal.Marbre, 0f, false);
                BuildKit.Cyl("Colonne", g, new Vector3(s * 1.55f, 1.62f, -0.85f), 0.1f, 2.6f, Pal.Marbre, Vector3.zero, true);
                BuildKit.Box("Chapiteau", g, new Vector3(s * 1.55f, 3.0f, -0.85f), new Vector3(0.28f, 0.16f, 0.28f), Pal.Marbre, 0f, false);
                PropsExterieur.Lion(g, new Vector3(s * 1.15f, 0.32f, -0.45f), s * 20f + 180f);
            }
            var hood = BuildKit.Group("Auvent", g, new Vector3(0f, 3.08f, 0f));
            MeshKit.QuarterDome("Demi_Coupole_Treillis", hood, Vector3.zero, 1.75f, 1.0f, Pal.TreillisBleu);
            MeshKit.QuarterDome("Ajour_Central", hood, new Vector3(0f, 0f, -0.01f), 0.8f, 1.02f, Pal.GrilleBombee);
            BuildKit.Box("Bandeau", hood, new Vector3(0f, 0.03f, -0.5f), new Vector3(3.5f, 0.07f, 1.0f), Pal.BleuBois, 0f, false);
            // Petit auvent latéral (demi-coupole réduite, à gauche de la porte)
            MeshKit.QuarterDome("Auvent_Lateral", g, new Vector3(-2.9f, 2.3f, 0f), 0.45f, 0.35f, Pal.TreillisBleu);
        }

        /// <summary>Fenêtre de l'étage à grille de fer bombée (photos 134, 141, 146) : pilastres de marbre, auvent bleu à denticules.</summary>
        public static void FenetreBombee(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Fenetre_Bombee", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Fond", g, new Vector3(0f, 1.15f, -0.02f), new Vector3(1.9f, 2.3f, 0.04f), Pal.VitreSombre, 0f, false);
            BuildKit.Box("Volets_Ouverts", g, new Vector3(0f, 1.6f, -0.05f), new Vector3(1.6f, 1.0f, 0.03f), Pal.BleuBois, 0f, false);
            MeshKit.Bombe("Grille_Bombee", g, new Vector3(0f, 0f, -0.08f), 1.95f, 2.3f, 0.55f, Pal.GrilleBombee);
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Box("Cadre_Montant", g, new Vector3(s * 1.0f, 1.15f, -0.07f), new Vector3(0.08f, 2.4f, 0.04f), Pal.BleuBois, 0f, false);
                BuildKit.Box("Cadre_Traverse", g, new Vector3(0f, s < 0 ? 0.0f : 2.32f, -0.07f), new Vector3(2.05f, 0.08f, 0.04f), Pal.BleuBois, 0f, false);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Box("Pilastre", g, new Vector3(s * 1.35f, 1.25f, -0.1f), new Vector3(0.22f, 2.5f, 0.18f), Pal.Marbre, 0f, false);
                BuildKit.Box("Chapiteau", g, new Vector3(s * 1.35f, 2.58f, -0.12f), new Vector3(0.3f, 0.16f, 0.24f), Pal.Marbre, 0f, false);
            }
            Auvent(g, new Vector3(0f, 2.75f, 0f), 2.6f, 0.7f, Pal.ToitTerreCuite);
        }

        /// <summary>Auvent de bois bleu à denticules et toit de tuiles (au-dessus des fenêtres et des chebbeks).</summary>
        public static void Auvent(Transform parent, Vector3 pos, float w, float d, Material toit)
        {
            var g = BuildKit.Group("Auvent", parent, pos);
            BuildKit.Box("Corniche", g, new Vector3(0f, 0.06f, -d * 0.5f), new Vector3(w, 0.12f, d), Pal.BleuBois, 0f, false);
            int n = Mathf.RoundToInt(w / 0.12f);
            for (int i = 0; i < n; i++)
                BuildKit.Box("Denticule", g, new Vector3(-w * 0.5f + (i + 0.5f) * w / n, -0.04f, -d + 0.03f), new Vector3(0.05f, 0.08f, 0.05f), Pal.BleuBois, 0f, false);
            BuildKit.BoxE("Toit", g, new Vector3(0f, 0.2f, -d * 0.45f), new Vector3(w - 0.05f, 0.05f, d * 0.95f), toit, new Vector3(-14f, 0f, 0f), false);
        }

        /// <summary>Fenêtre à persiennes bleues sous petit auvent de tuiles vertes (étage de la façade, photos 122, 126).</summary>
        public static void FenetreAuvent(Transform parent, Vector3 pos, float yaw, float w = 1.1f, float h = 1.6f)
        {
            PropsExterieur.FenetrePersiennes(parent, pos, yaw, w, h);
            var g = BuildKit.Group("Auvent_Fenetre", parent, pos, new Vector3(0f, yaw, 0f));
            Auvent(g, new Vector3(0f, h + 0.12f, -0.05f), w + 0.4f, 0.45f, Pal.TuilesEcailles);
        }

        /// <summary>Fenêtre du rez-de-chaussée : encadrement de marbre, grille carrée sombre devant la vitre (photos 122, 126).</summary>
        public static void FenetreGrille(Transform parent, Vector3 pos, float yaw, float w = 1.1f, float h = 1.7f)
        {
            var g = BuildKit.Group("Fenetre_Grille", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Encadrement", g, new Vector3(0f, h * 0.5f, -0.03f), new Vector3(w + 0.36f, h + 0.36f, 0.06f), Pal.Marbre, 0f, false);
            BuildKit.Box("Vitre", g, new Vector3(0f, h * 0.5f, -0.065f), new Vector3(w, h, 0.01f), Pal.VitreSombre, 0f, false);
            MeshKit.WBox("Grille", g, new Vector3(0f, h * 0.5f, -0.1f), new Vector3(w, h, 0.012f), Pal.GrilleCarree, 0f, false);
            BuildKit.Box("Appui", g, new Vector3(0f, -0.2f, -0.1f), new Vector3(w + 0.5f, 0.06f, 0.2f), Pal.Marbre, 0f, false);
        }

        /// <summary>
        /// Fenêtre de la galerie (photo W69) : épais cadre de bois bleu en saillie, chanfreiné ; derrière, vitrage sombre à
        /// petits bois bleus ; devant, grille de fer forgé bleu clair à arabesques ; appui de marbre.
        /// </summary>
        public static void FenetreArabesques(Transform parent, Vector3 pos, float yaw, float w = 1.1f, float h = 1.8f)
        {
            var g = BuildKit.Group("Fenetre_Arabesques", parent, pos, new Vector3(0f, yaw, 0f));
            const float c = 0.13f, e = 0.14f;   // largeur et saillie du cadre
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Box("Cadre_Montant", g, new Vector3(s * (w + c) * 0.5f, h * 0.5f, -e * 0.5f), new Vector3(c, h + 2f * c, e), Pal.BleuCadreGalerie, 0f, false);
                BuildKit.Box("Cadre_Traverse", g, new Vector3(0f, s < 0 ? -c * 0.5f : h + c * 0.5f, -e * 0.5f), new Vector3(w, c, e), Pal.BleuCadreGalerie, 0f, false);
            }
            // volets de bois bleu à panneaux derrière la grille (vides sombres entre les panneaux)
            BuildKit.Box("Fond", g, new Vector3(0f, h * 0.5f, -0.01f), new Vector3(w, h, 0.01f), Pal.VitreSombre, 0f, false);
            for (int col = 0; col < 2; col++)
                for (int row = 0; row < 3; row++)
                {
                    float px = (col - 0.5f) * w * 0.5f, py = (row + 0.5f) * h / 3f;
                    BuildKit.Box("Panneau_Volet", g, new Vector3(px, py, -0.03f), new Vector3(w * 0.5f - 0.05f, h / 3f - 0.05f, 0.03f), Pal.BleuVoletGalerie, 0f, false);
                }
            MeshKit.WBox("Grille", g, new Vector3(0f, h * 0.5f, -e + 0.03f), new Vector3(w, h, 0.014f), Pal.GrilleArabesques, 0f, false);
            BuildKit.Box("Appui", g, new Vector3(0f, -c - 0.03f, -0.12f), new Vector3(w + 0.5f, 0.06f, 0.24f), Pal.Marbre, 0f, false);
        }

        static Mesh _colonneGalerie;
        /// <summary>
        /// Colonne de la galerie (photos W58, W75) : plinthe carrée, base à tore, fût de marbre crème légèrement galbé,
        /// astragale, chapiteau cylindrique à quatre rosaces à huit pétales, couronne de festons, tailloir carré mouluré.
        /// sol = niveau du dallage, top = naissance des arcs.
        /// </summary>
        public static void ColonneGalerie(Transform parent, Vector3 pos, float sol, float top)
        {
            var g = BuildKit.Group("Colonne_Galerie", parent, pos);
            float y0 = sol, yA = top - 0.36f, yC = top - 0.1f;   // pied (sur le dallage, sans plinthe : photo W58), astragale, couronne
            if (_colonneGalerie == null)
                _colonneGalerie = PropsInstruments.Lathe("Colonne_Galerie", new[]
                {
                    new Vector2(0f, 0f), new Vector2(0.178f, 0f), new Vector2(0.184f, 0.025f), new Vector2(0.176f, 0.05f),
                    new Vector2(0.155f, 0.06f), new Vector2(0.148f, 0.075f), new Vector2(0.158f, 0.092f), new Vector2(0.15f, 0.108f),
                    new Vector2(0.132f, 0.118f), new Vector2(0.13f, 0.14f),
                    new Vector2(0.128f, (yA - y0) * 0.35f), new Vector2(0.12f, yA - y0 - 0.03f),          // fût galbé
                    new Vector2(0.118f, yA - y0 - 0.01f), new Vector2(0.138f, yA - y0), new Vector2(0.142f, yA - y0 + 0.02f),
                    new Vector2(0.138f, yA - y0 + 0.04f), new Vector2(0.124f, yA - y0 + 0.05f),          // astragale
                    new Vector2(0.13f, yA - y0 + 0.06f), new Vector2(0.132f, yC - y0 - 0.075f),         // tambour du chapiteau
                    new Vector2(0.15f, yC - y0 - 0.068f), new Vector2(0.152f, yC - y0),                  // bandeau à oves
                    new Vector2(0f, yC - y0)
                }, 28);
            var col = MeshKit.MeshObject("Fut", g, _colonneGalerie, Pal.MarbreCremeGalerie, new Vector3(0f, y0, 0f), Vector3.zero);
            var cc = col.AddComponent<CapsuleCollider>();
            cc.radius = 0.15f; cc.height = top - y0; cc.center = new Vector3(0f, (top - y0) * 0.5f, 0f);

            // quatre rosaces à huit pétales pointus sur le tambour
            float yR = (yA + 0.06f + yC - 0.075f) * 0.5f;
            for (int k = 0; k < 4; k++)
            {
                float a = k * 90f + 45f, ar = a * Mathf.Deg2Rad;
                Vector3 d = new Vector3(Mathf.Cos(ar), 0f, Mathf.Sin(ar));
                var ros = BuildKit.Group("Rosace", g, new Vector3(0f, yR, 0f) + d * 0.128f, new Vector3(0f, 90f - a, 0f));
                BuildKit.Cyl("Disque", ros, Vector3.zero, 0.058f, 0.008f, Pal.MarbreCremeGalerie, new Vector3(90f, 0f, 0f));
                BuildKit.Sph("Bouton", ros, new Vector3(0f, 0f, 0.01f), Vector3.one * 0.018f, Pal.MarbreCremeGalerie);
                for (int p = 0; p < 8; p++)
                {
                    var pet = BuildKit.Group("Petale", ros, Vector3.zero, new Vector3(0f, 0f, p * 45f));
                    BuildKit.Sph("Petale", pet, new Vector3(0.032f, 0f, 0.007f), new Vector3(0.042f, 0.019f, 0.012f), Pal.MarbreCremeGalerie);
                }
            }
            // oves du bandeau sous le tailloir
            for (int k = 0; k < 18; k++)
            {
                float b = k * 20f * Mathf.Deg2Rad;
                BuildKit.Sph("Ove", g, new Vector3(Mathf.Cos(b) * 0.142f, yC - 0.034f, Mathf.Sin(b) * 0.142f), new Vector3(0.03f, 0.042f, 0.03f), Pal.MarbreCremeGalerie);
            }
            // tailloir carré à deux ressauts
            BuildKit.Box("Tailloir_Bas", g, new Vector3(0f, yC + 0.02f, 0f), new Vector3(0.36f, 0.04f, 0.36f), Pal.MarbreCremeGalerie, 0f, false);
            BuildKit.Box("Tailloir_Haut", g, new Vector3(0f, top - 0.03f, 0f), new Vector3(0.42f, 0.06f, 0.42f), Pal.MarbreCremeGalerie, 0f, false);
        }

        /// <summary>
        /// Voûte d'arêtes d'une travée de la galerie (photo W75), en repère local : x = profondeur [0, D] (mur → arcade),
        /// z = longueur de la travée [0, B], y = au-dessus des naissances. Intersection de deux berceaux de même flèche R :
        /// sous-face = max(h1(z), h2(x)) ; les arêtes suivent les diagonales (grille carrée n × n).
        /// </summary>
        public static Mesh VouteAretes(float D, float B, float R, int n = 24)
        {
            var vs = new System.Collections.Generic.List<Vector3>();
            var ns = new System.Collections.Generic.List<Vector3>();
            var uv = new System.Collections.Generic.List<Vector2>();
            var tr = new System.Collections.Generic.List<int>();
            float H(float x, float z)
            {
                float a = 2f * x / D - 1f, b = 2f * z / B - 1f;
                return Mathf.Max(R * Mathf.Sqrt(Mathf.Max(0f, 1f - a * a)), R * Mathf.Sqrt(Mathf.Max(0f, 1f - b * b)));
            }
            for (int side = 0; side < 2; side++)          // deux faces (dessous visible depuis la galerie, dessus pour les ombres)
            {
                int b0 = vs.Count;
                for (int i = 0; i <= n; i++)
                    for (int j = 0; j <= n; j++)
                    {
                        float x = D * i / n, z = B * j / n, e = 0.002f;
                        float y = H(x, z);
                        float dx = (H(Mathf.Min(D, x + e), z) - H(Mathf.Max(0f, x - e), z)) / (2f * e);
                        float dz = (H(x, Mathf.Min(B, z + e)) - H(x, Mathf.Max(0f, z - e))) / (2f * e);
                        var nr = new Vector3(dx, -1f, dz).normalized;
                        vs.Add(new Vector3(x, y, z)); ns.Add(side == 0 ? -nr : nr);   // face 0 tournée vers le haut, face 1 vers le bas uv.Add(new Vector2(z, x));
                    }
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                    {
                        int a = b0 + i * (n + 1) + j, b = a + n + 1;
                        if (side == 0) { tr.Add(a); tr.Add(a + 1); tr.Add(b); tr.Add(b); tr.Add(a + 1); tr.Add(b + 1); }
                        else { tr.Add(a); tr.Add(b); tr.Add(a + 1); tr.Add(b); tr.Add(b + 1); tr.Add(a + 1); }
                    }
            }
            var m = new Mesh { name = "Voute_Aretes" };
            m.SetVertices(vs); m.SetNormals(ns); m.SetUVs(0, uv); m.SetTriangles(tr, 0);
            m.RecalculateBounds();
            return m;
        }

        /// <summary>Arc doubleau entre deux travées : bandeau de largeur w qui descend de t sous l'arc de flèche R (portée D).</summary>
        public static Mesh Doubleau(float D, float R, float w, float t, int n = 24)
        {
            var vs = new System.Collections.Generic.List<Vector3>();
            var tr = new System.Collections.Generic.List<int>();
            float Y(float x) { float a = 2f * x / D - 1f; return R * Mathf.Sqrt(Mathf.Max(0f, 1f - a * a)); }
            void Quad(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, bool inverse)
            {
                int k = vs.Count; vs.Add(p0); vs.Add(p1); vs.Add(p2); vs.Add(p3);
                if (!inverse) tr.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
                else tr.AddRange(new[] { k, k + 2, k + 1, k, k + 3, k + 2 });
            }
            for (int i = 0; i < n; i++)
            {
                float x0 = D * i / n, x1 = D * (i + 1) / n;
                // le bandeau garde une épaisseur verticale t ; aux naissances il descend jusqu'au tailloir
                float a0 = Y(x0) - t, a1 = Y(x1) - t;
                Quad(new Vector3(x0, a0, -w * 0.5f), new Vector3(x1, a1, -w * 0.5f), new Vector3(x1, a1, w * 0.5f), new Vector3(x0, a0, w * 0.5f), false);   // dessous
                for (int s2 = -1; s2 <= 1; s2 += 2)
                    Quad(new Vector3(x0, a0, s2 * w * 0.5f), new Vector3(x1, a1, s2 * w * 0.5f), new Vector3(x1, Y(x1), s2 * w * 0.5f), new Vector3(x0, Y(x0), s2 * w * 0.5f), s2 < 0);   // joues
            }
            var m = new Mesh { name = "Doubleau" };
            m.SetVertices(vs); m.SetTriangles(tr, 0);
            m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        /// <summary>
        /// Lanterne suspendue de la galerie (photo W75) : longue tige, coupelle, trois chaînettes, couronne de bronze ajourée,
        /// cloche de verre dépoli, petit fleuron. pos = point d'accroche au plafond ; bas = hauteur du bas de la cloche.
        /// </summary>
        static Mesh _cloche;
        public static void LanterneGalerie(Transform parent, Vector3 pos, float bas)
        {
            var g = BuildKit.Group("Lanterne_Galerie", parent, pos);
            float yCour = bas + 0.24f - pos.y;              // couronne (repère local)
            float yCoup = yCour + 0.32f;                     // coupelle
            BuildKit.Cyl("Tige", g, new Vector3(0f, yCoup * 0.5f, 0f), 0.006f, -yCoup, Pal.Fer);
            BuildKit.Cyl("Coupelle", g, new Vector3(0f, yCoup, 0f), 0.07f, 0.012f, Pal.Bronze);
            for (int k = 0; k < 3; k++)
            {
                float a = k * 120f * Mathf.Deg2Rad;
                Vector3 h = new Vector3(0f, yCoup, 0f), b = new Vector3(Mathf.Cos(a) * 0.075f, yCour + 0.02f, Mathf.Sin(a) * 0.075f);
                var ch = BuildKit.Cyl("Chainette", g, (h + b) * 0.5f, 0.003f, (b - h).magnitude, Pal.Fer);
                ch.transform.localRotation = Quaternion.FromToRotation(Vector3.up, (b - h).normalized);
            }
            BuildKit.Cyl("Couronne", g, new Vector3(0f, yCour, 0f), 0.08f, 0.035f, Pal.Bronze);
            for (int k = 0; k < 12; k++)
            {
                float a = k * 30f * Mathf.Deg2Rad;
                BuildKit.Sph("Fleuron_Couronne", g, new Vector3(Mathf.Cos(a) * 0.08f, yCour + 0.026f, Mathf.Sin(a) * 0.08f), Vector3.one * 0.016f, Pal.Bronze);
            }
            if (_cloche == null)
                _cloche = PropsInstruments.Lathe("Cloche_Lanterne", new[]
                {
                    new Vector2(0f, -0.23f), new Vector2(0.025f, -0.228f), new Vector2(0.045f, -0.21f), new Vector2(0.062f, -0.17f),
                    new Vector2(0.07f, -0.11f), new Vector2(0.068f, -0.05f), new Vector2(0.06f, -0.02f), new Vector2(0.066f, 0f), new Vector2(0f, 0f)
                }, 20);
            MeshKit.MeshObject("Cloche_Verre", g, _cloche, Pal.VerreDepoli, new Vector3(0f, yCour - 0.015f, 0f), Vector3.zero);
            BuildKit.Sph("Fleuron_Bas", g, new Vector3(0f, yCour - 0.255f, 0f), new Vector3(0.025f, 0.04f, 0.025f), Pal.Bronze);
        }

        /// <summary>Kiosque à tuiles vertes (photos 125, 127, 129, 130) : panneaux de faïence (texture photo), bandeau bleu à denticules.</summary>
        public static void Kiosque(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Kiosque_Faience", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Sol", g, new Vector3(0f, 0.12f, 0.75f), new Vector3(5.2f, 0.24f, 2.9f), Pal.Marbre);
            BuildKit.Box("Fond", g, new Vector3(0f, 1.7f, 2.3f), new Vector3(5.2f, 3.4f, 0.3f), Pal.Chaux);
            MeshKit.WBox("Faiences", g, new Vector3(-0.35f, 1.0f, 2.13f), new Vector3(3.6f, 1.35f, 0.03f), Pal.FaienceKiosque, 0f, false);
            BuildKit.Box("Porte_Bleue", g, new Vector3(1.85f, 1.3f, 2.13f), new Vector3(0.8f, 2.1f, 0.04f), Pal.BleuBois, 0f, false);
            BuildKit.Box("Banquette", g, new Vector3(-0.35f, 0.42f, 1.9f), new Vector3(3.6f, 0.36f, 0.45f), Pal.Marbre, 0f, false);
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Box("Joue", g, new Vector3(s * 2.45f, 1.7f, 0.75f), new Vector3(0.3f, 3.4f, 2.9f), Pal.Chaux);
                BuildKit.Cyl("Colonne", g, new Vector3(s * 1.3f, 1.5f, -0.5f), 0.1f, 2.5f, Pal.Marbre, Vector3.zero, true);
                BuildKit.Box("Chapiteau", g, new Vector3(s * 1.3f, 2.8f, -0.5f), new Vector3(0.28f, 0.14f, 0.28f), Pal.Marbre, 0f, false);
            }
            BuildKit.Box("Bandeau_Bleu", g, new Vector3(0f, 3.0f, -0.62f), new Vector3(5.4f, 0.32f, 0.12f), Pal.BleuBois, 0f, false);
            int n = 44;
            for (int i = 0; i < n; i++)
                BuildKit.Box("Denticule", g, new Vector3(-2.65f + (i + 0.5f) * 5.3f / n, 3.2f, -0.68f), new Vector3(0.06f, 0.08f, 0.06f), Pal.BleuBois, 0f, false);
            BuildKit.Box("Plafond", g, new Vector3(0f, 3.12f, 0.8f), new Vector3(5.4f, 0.12f, 3.0f), Pal.BleuBois, 0f, false);
            MeshKit.Pyramid("Toit_Tuiles_Vertes", g, new Vector3(0f, 3.18f, 0.8f), 5.8f, 3.4f, 1.3f, Pal.TuilesEcailles);
        }

        /// <summary>Escalier blanc extérieur adossé au mur, avec le vieux tronc tordu qui grimpe (photos 125, 127, 129). Monte vers +Z local.</summary>
        public static void EscalierTronc(Transform parent, Vector3 pos, float yaw, float hauteur, float longueur)
        {
            var g = BuildKit.Group("Escalier_Exterieur", parent, pos, new Vector3(0f, yaw, 0f));
            int n = Mathf.RoundToInt(hauteur / 0.17f);
            float rise = hauteur / n, tread = longueur / n;
            for (int i = 0; i < n; i++)
                BuildKit.Box("Marche", g, new Vector3(0f, (i + 1) * rise * 0.5f, (i + 0.5f) * tread), new Vector3(1.2f, (i + 1) * rise, tread), Pal.Chaux, 0f, false);
            float slope = Mathf.Atan2(hauteur, longueur) * Mathf.Rad2Deg;
            float diag = Mathf.Sqrt(hauteur * hauteur + longueur * longueur);
            BuildKit.BoxE("Garde_Corps", g, new Vector3(0.65f, hauteur * 0.5f + 0.5f, longueur * 0.5f), new Vector3(0.15f, 0.9f, diag), Pal.Chaux, new Vector3(-slope, 0f, 0f), false);
            BuildKit.Box("Palier", g, new Vector3(0f, hauteur * 0.5f, longueur + 0.7f), new Vector3(1.2f, hauteur, 1.4f), Pal.Chaux, 0f, false);

            // Tronc tordu (bougainvillier ancien) : segments qui serpentent le long du garde-corps
            var tordu = new MeshKit.Vegetal();
            var axe = new System.Collections.Generic.List<Vector3> { new Vector3(1.0f, -0.1f, 0.4f) };
            var rayons = new System.Collections.Generic.List<float> { 0.14f };
            for (int i = 1; i <= 16; i++)
            {
                float t = i / 16f;
                axe.Add(new Vector3(1.0f + Mathf.Sin(t * 9f) * 0.25f, hauteur * t + 0.9f * t, longueur * t * 0.9f + Mathf.Cos(t * 7f) * 0.3f));
                rayons.Add(0.11f - t * 0.05f);
            }
            tordu.Tube(axe, rayons, 0.18f);
            tordu.Build("Tronc_Tordu", g, Pal.EcorceGriseTex);
            Bougainvillier(g, new Vector3(0.8f, hauteur + 1.6f, longueur * 0.85f), 2.2f);
        }

        /// <summary>
        /// Vasque de marbre (vase Médicis) sur socle carré bas, plantée de feuillage retombant
        /// (photos W58, W69, W75 de la galerie : pas de fleurs, des tiges qui pendent sur la panse).
        /// </summary>
        public static void Urne(Transform parent, Vector3 pos, bool plante)
        {
            var g = BuildKit.Group("Urne", parent, pos);
            BuildKit.Box("Socle", g, new Vector3(0f, 0.13f, 0f), new Vector3(0.36f, 0.26f, 0.36f), Pal.Marbre);
            BuildKit.Box("Socle_Moulure", g, new Vector3(0f, 0.27f, 0f), new Vector3(0.4f, 0.03f, 0.4f), Pal.Marbre, 0f, false);
            // profil (rayon, hauteur) : pied mouluré, piédouche étroit, panse en cloche, lèvre évasée
            var prof = new[]
            {
                new Vector2(0f, 0.285f), new Vector2(0.15f, 0.285f), new Vector2(0.15f, 0.32f), new Vector2(0.12f, 0.34f),
                new Vector2(0.065f, 0.37f), new Vector2(0.055f, 0.43f), new Vector2(0.075f, 0.455f), new Vector2(0.1f, 0.47f),
                new Vector2(0.17f, 0.51f), new Vector2(0.205f, 0.58f), new Vector2(0.21f, 0.65f), new Vector2(0.2f, 0.69f),
                new Vector2(0.225f, 0.74f), new Vector2(0.26f, 0.81f), new Vector2(0.285f, 0.85f), new Vector2(0.29f, 0.875f),
                new Vector2(0.265f, 0.88f), new Vector2(0.25f, 0.86f), new Vector2(0f, 0.86f)
            };
            MeshKit.MeshObject("Vase", g, PropsInstruments.Lathe("Urne_Vase", prof, 28), Pal.Marbre, Vector3.zero, Vector3.zero);
            if (!plante) return;

            BuildKit.Cyl("Terre", g, new Vector3(0f, 0.865f, 0f), 0.25f, 0.01f, Pal.Terre);
            Veg.Couronne(g, new Vector3(0f, 0.97f, 0f), new Vector3(0.24f, 0.1f, 0.24f), 9, 0.26f, Pal.CarteMaquis, null);
            // tiges retombantes : bouquets de feuilles qui descendent le long de la panse, plus ou moins bas
            var pts = new System.Collections.Generic.List<Vector3>();
            var sz = new System.Collections.Generic.List<float>();
            int brins = BuildKit.RI(6, 9);
            for (int i = 0; i < brins; i++)
            {
                float a = (i + BuildKit.R(-0.3f, 0.3f)) / brins * Mathf.PI * 2f;
                float bas = BuildKit.R(0.35f, 0.7f);                    // hauteur où s'arrête le brin
                for (float y = 0.86f; y > bas; y -= 0.07f)
                {
                    float t = Mathf.InverseLerp(0.86f, 0.5f, y);
                    float r = 0.31f + 0.06f * Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI) - 0.05f * Mathf.Clamp01(t - 0.6f);
                    pts.Add(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r));
                    sz.Add(BuildKit.R(0.13f, 0.18f));
                }
            }
            MeshKit.Cards("Feuillage_Retombant", g, Vector3.zero, pts.ToArray(), sz.ToArray(), new Vector3(0f, 0.7f, 0f), Pal.CarteMaquis);
        }

        /// <summary>Buste sur gaine (jardin persan, photos 125, 129).</summary>
        public static void Buste(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Buste", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Gaine", g, new Vector3(0f, 0.6f, 0f), new Vector3(0.38f, 1.2f, 0.38f), Pal.Marbre);
            BuildKit.Box("Epaules", g, new Vector3(0f, 1.35f, 0f), new Vector3(0.42f, 0.28f, 0.22f), Pal.Bronze);
            BuildKit.Sph("Tete", g, new Vector3(0f, 1.62f, 0f), new Vector3(0.2f, 0.26f, 0.22f), Pal.Bronze);
        }

        // ================================================================ Végétation
        /// <summary>Bougainvillier : masse de bractées magenta sur un feuillage sombre.</summary>
        public static void Bougainvillier(Transform parent, Vector3 pos, float size)
        {
            var g = BuildKit.Group("Bougainvillier", parent, pos);
            Veg.Couronne(g, Vector3.zero, new Vector3(size, size * 0.6f, size * 0.55f), Mathf.RoundToInt(14 * size), 1.0f, Pal.CarteBougainvillier, Pal.CoeurSombre, 0.5f);
        }

        /// <summary>Haie taillée fleurie de lantanas orange (derrière la balustrade de l'esplanade, photo 138).</summary>
        public static void HaieLantana(Transform parent, Vector3 a, Vector3 b, float h)
        {
            Veg.Haie(parent, a, b, h, 1.2f, Pal.CarteLantana, Pal.CoeurSombre);
        }

        /// <summary>Touffe de graminée ou de yucca (jardinières devant la porte jaune, photo 128).</summary>
        public static void Graminee(Transform parent, Vector3 pos, float size)
        {
            var g = BuildKit.Group("Graminee", parent, pos);
            var m = new MeshKit.Vegetal();
            for (int i = 0; i < 36; i++)
            {
                var dir = Quaternion.Euler(0f, BuildKit.R(0f, 360f), 0f) * Quaternion.Euler(-BuildKit.R(45f, 82f), 0f, 0f) * Vector3.forward;
                m.Lame(Vector3.zero, dir, size * BuildKit.R(0.5f, 0.9f), 0.035f * size, BuildKit.R(0.3f, 0.6f), 0.3f, 0f, 6);
            }
            m.Build("Brins", g, Pal.BrinGraminee);
        }

        /// <summary>
        /// Palmier des Canaries (photos 09, 14, 121) : stipe épais à bases de palmes en losanges, évasé au pied, renflé en « ananas »
        /// sous la couronne ; palmes arquées pliées en V, une couronne basse de palmes plus anciennes qui retombent.
        /// </summary>
        public static void PalmierCanaries(Transform parent, Vector3 pos, float height)
        {
            var g = BuildKit.Group("Palmier_Canaries", parent, pos, new Vector3(0f, BuildKit.R(0f, 360f), 0f));
            var stipe = new MeshKit.Vegetal { MotifL = 0.6f, MotifH = 0.6f };
            var axe = new System.Collections.Generic.List<Vector3>();
            var rayons = new System.Collections.Generic.List<float>();
            var penche = new Vector3(BuildKit.R(-0.5f, 0.5f), 0f, BuildKit.R(-0.5f, 0.5f));
            int n = Mathf.Max(4, Mathf.RoundToInt(height / 0.6f));
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n;
                axe.Add(new Vector3(0f, -0.2f + (height + 0.2f) * t, 0f) + penche * (t * t));
                rayons.Add(0.4f * (1f + 0.35f * Mathf.Exp(-t * height * 1.5f)) * (0.95f + 0.1f * t));
            }
            Vector3 top = axe[n];
            // Ananas : bases des palmes vivantes, plus large que le stipe
            float[] bulbe = { 0.42f, 0.55f, 0.62f, 0.58f, 0.45f, 0.22f };
            for (int i = 0; i < bulbe.Length; i++)
            {
                axe.Add(top + Vector3.up * (0.18f * (i + 1)));
                rayons.Add(bulbe[i]);
            }
            stipe.Tube(axe, rayons, 0.04f, 16);
            stipe.Build("Stipe", g, Pal.StipePalmier);
            Veg.ColliderTronc(g, 0.45f, 3f);
            MeshKit.Fronds("Palmes_Basses", g, top + Vector3.up * 0.35f, 16, 4.2f, 1.2f, Pal.Ombre(Pal.PalmeCanaries), -0.1f, 0.1f, 0.9f, 1.3f, 0.3f);
            MeshKit.Fronds("Palmes", g, top + Vector3.up * 0.55f, 28, 4.6f, 1.3f, Pal.PalmeCanaries);
            MeshKit.Fronds("Palmes_Hautes", g, top + Vector3.up * 0.8f, 12, 3.2f, 1.0f, Pal.PalmeCanaries, 0.8f, 1.3f, 0.6f, 0.9f, 0.45f);
        }

        /// <summary>
        /// Grand conifère étalé (pin ou cyprès de Lambert, photos 124, 126) : fût roux à plaques, charpentières obliques
        /// qui portent des plateaux de feuillage sombre étagés.
        /// </summary>
        public static void GrandConifere(Transform parent, Vector3 pos, float height)
        {
            var g = BuildKit.Group("Grand_Conifere", parent, pos, new Vector3(0f, BuildKit.R(0f, 360f), 0f));
            var bois = new MeshKit.Vegetal();
            var fut = new Port { Sinuosite = 0.06f, Montee = 0.3f, Evase = 0.5f, Bosses = 0.08f };
            var axe = Veg.Branche(bois, null, new Vector3(0f, -0.2f, 0f), Veg.Devier(Vector3.up, BuildKit.R(0f, 6f), BuildKit.R(0f, 360f)), height * 0.78f, 0.42f, 0, fut, true);
            var charp = new Port { EnfantsMin = 2, EnfantsMax = 3, Angle = 35f, Montee = 0.15f, Sinuosite = 0.15f, RatioL = 0.6f, RatioR = 0.6f, Depart = 0.5f, Evase = 0f, Bosses = 0.05f };
            var tips = new System.Collections.Generic.List<Vector3>();
            int nb = BuildKit.RI(9, 13);
            for (int i = 0; i < nb; i++)
            {
                float t = BuildKit.R(0.4f, 1f);
                int idx = Mathf.Clamp(Mathf.RoundToInt(t * (axe.Count - 1)), 1, axe.Count - 1);
                var dir = Veg.Devier(Vector3.up, Mathf.Lerp(82f, 45f, (t - 0.4f) / 0.6f), i * 137.5f + BuildKit.R(-20f, 20f));   // charpentières étalées
                Veg.Branche(bois, tips, axe[idx], dir, (1f - t) * height * 0.3f + BuildKit.R(1.5f, 3f), 0.14f * (1.3f - t), 1, charp);
            }
            bois.Build("Bois", g, Pal.EcorcePinTex);
            Veg.ColliderTronc(g, 0.42f, 3f);
            // Plateaux : aiguilles en surface, rameaux serrés à l'intérieur (densité sans volume opaque visible)
            var fr = new Veg.Frondaison();
            var dense = new Veg.Frondaison();
            foreach (var p in tips)
            {
                float s = BuildKit.R(1.5f, 2.3f);
                fr.Grappe(p + Vector3.up * 0.2f, new Vector3(s, s * 0.4f, s), Mathf.RoundToInt(s * 11f), 1.5f);
                dense.Grappe(p + Vector3.up * 0.15f, new Vector3(s, s * 0.32f, s) * 0.75f, Mathf.RoundToInt(s * 7f), 1.3f);
            }
            fr.Build(g, Pal.CartePin);
            dense.Build(g, Pal.Ombre(Pal.CarteCypres));
        }

        // ================================================================ Maisons de Sidi Bou Saïd (vues du palais)
        /// <summary>
        /// Maison ou petit immeuble blanc à toit plat (photos 03, 149, 121) : volumes empilés en retrait, terrasses
        /// à garde-corps bleus, fenêtres bleues, parfois une petite coupole ou un bougainvillier. Face vers −Z local.
        /// </summary>
        public static void Maison(Transform parent, Vector3 pos, float yaw, int etagesMax = 3)
        {
            var g = BuildKit.Group("Maison_SBS", parent, pos, new Vector3(0f, yaw, 0f));
            float w = BuildKit.R(6f, 12f), d = BuildKit.R(6f, 10f);
            int etages = BuildKit.RI(1, etagesMax + 1);
            float y = 0f;
            for (int e = 0; e < etages; e++)
            {
                float h = 3.1f;
                BuildKit.Box("Niveau", g, new Vector3(0f, y + h * 0.5f, 0f), new Vector3(w, h, d), Pal.Chaux, 0f, false);
                int nw = Mathf.Max(1, Mathf.RoundToInt(w / 2.6f));
                for (int k = 0; k < nw; k++)
                {
                    float x = -w * 0.5f + (k + 0.5f) * w / nw;
                    bool arc = BuildKit.Chance(0.25f);
                    BuildKit.Box("Fenetre", g, new Vector3(x, y + 1.5f, -d * 0.5f - 0.03f), new Vector3(0.9f, arc ? 1.3f : 1.2f, 0.06f), Pal.BleuBois, 0f, false);
                    if (arc) BuildKit.Cyl("Arc", g, new Vector3(x, y + 2.15f, -d * 0.5f - 0.03f), 0.45f, 0.06f, Pal.BleuBois, new Vector3(90f, 0f, 0f));
                }
                y += h;
                // Terrasse sur le niveau suivant, en retrait : garde-corps bleu
                float nd = d * BuildKit.R(0.55f, 0.85f);
                BuildKit.Box("Acrotere", g, new Vector3(0f, y + 0.45f, -d * 0.5f + 0.06f), new Vector3(w, 0.9f, 0.12f), BuildKit.Chance(0.5f) ? Pal.Chaux : Pal.BleuFer, 0f, false);
                if (e < etages - 1)
                {
                    g = BuildKit.Group("Retrait", g, new Vector3(BuildKit.R(-1f, 1f), 0f, (d - nd) * 0.5f));
                    w *= BuildKit.R(0.7f, 0.95f);
                    d = nd;
                }
            }
            if (BuildKit.Chance(0.2f))
                BuildKit.Sph("Coupole", g, new Vector3(BuildKit.R(-w * 0.2f, w * 0.2f), y, BuildKit.R(-d * 0.1f, d * 0.2f)), new Vector3(2.4f, 1.8f, 2.4f), Pal.Chaux);
            if (BuildKit.Chance(0.3f))
                Bougainvillier(g, new Vector3(BuildKit.R(-w * 0.4f, w * 0.4f), y - 0.5f, -d * 0.5f - 0.3f), 1.0f);
        }
    }
}
