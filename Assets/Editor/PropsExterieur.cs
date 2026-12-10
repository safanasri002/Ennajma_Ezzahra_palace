using System.Collections.Generic;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Matériaux de l'extérieur calibrés sur les photos de la visite (Reference_Photos/01 à 04) :
    /// teintes relevées à la pipette en zone éclairée puis ramenées à un albédo physique
    /// (chaux ≈ 0,85, jamais 1). Textures « photo » : Tools/make_photo_textures.py.
    /// </summary>
    public static partial class Pal
    {
        // Béton rose des allées et de l'esplanade, joints sciés tous les 2,5 m (photos 01, 24, 32)
        public static Material BetonRose => BuildKit.TexMat("Beton_Rose_Joints", () => TexExt.BetonRose, Vector2.one / 2.5f, 0.18f, Color.white);
        public static Material BordureBlanche => BuildKit.Mat("Bordure_Blanche", new Color(0.82f, 0.81f, 0.77f), 0.2f);
        // Bleus de Sidi Bou Saïd : bois peint mat (volets, chebbeks) et fer forgé laqué (grilles, balustrades)
        public static Material BleuBois => BuildKit.Mat("Bleu_Bois_Mat", new Color(0.06f, 0.29f, 0.58f), 0.25f);
        public static Material BleuFer => BuildKit.Mat("Bleu_Fer_Laque", new Color(0.05f, 0.27f, 0.6f), 0.62f, 0.25f);
        public static Material Brique => BuildKit.TexMat("Brique_Voute", () => TexExt.Brique, new Vector2(1f / 0.9f, 1f / 0.6f), 0.1f, Color.white);
        public static Material Gres => BuildKit.Mat("Gres_Ocre", new Color(0.72f, 0.6f, 0.43f), 0.15f);
        public static Material PierreSeche => BuildKit.TexMat("Pierre_Seche", () => TexExt.PierreSeche, Vector2.one / 1.2f, 0.08f, Color.white);
        public static Material EauVerte => BuildKit.Mat("Eau_Bassin_Verte", new Color(0.13f, 0.27f, 0.17f), 0.96f);
        public static Material CarreauTurquoise => BuildKit.Mat("Carreau_Turquoise", new Color(0.18f, 0.55f, 0.55f), 0.8f);
        public static Material Sable => BuildKit.Mat("Sable_Plage", new Color(0.78f, 0.7f, 0.55f), 0.05f);
        public static Material Maquis => BuildKit.Mat("Maquis_Pente", new Color(0.24f, 0.29f, 0.17f), 0.04f);
        public static Material FeuillageMaquis => BuildKit.Mat("Feuillage_Maquis", new Color(0.2f, 0.3f, 0.15f), 0.05f);
        public static Material EcorceEucalyptus => BuildKit.Mat("Ecorce_Eucalyptus", new Color(0.72f, 0.69f, 0.62f), 0.12f);
        public static Material FeuillageEucalyptus => BuildKit.Mat("Feuillage_Eucalyptus", new Color(0.36f, 0.45f, 0.31f), 0.1f);
        public static Material TroncCypres => BuildKit.Mat("Tronc_Cypres", new Color(0.33f, 0.29f, 0.25f), 0.05f);
        public static Material Agave => BuildKit.Mat("Agave", new Color(0.42f, 0.53f, 0.48f), 0.25f);
        public static Material Geranium => BuildKit.Mat("Geranium_Feuilles", new Color(0.22f, 0.4f, 0.17f), 0.1f);
        public static Material BrancheNue => BuildKit.Mat("Branche_Nue", new Color(0.3f, 0.26f, 0.22f), 0.05f);
        public static Material RougeDrapeau => BuildKit.Mat("Rouge_Drapeau", new Color(0.78f, 0.05f, 0.09f), 0.2f);
        public static Material BlancDrapeau => BuildKit.Mat("Blanc_Drapeau", new Color(0.9f, 0.9f, 0.88f), 0.2f);
        public static Material CoqueBateau => BuildKit.Mat("Coque_Bateau", new Color(0.86f, 0.86f, 0.84f), 0.4f);

        // Textures tirées des photos de la visite
        public static Material PorteJaunePhoto => BuildKit.TexMat("Photo_Porte_Jaune", () => Photo("Photo_Porte_Jaune"), Vector2.one, 0.3f, Color.white);
        public static Material PortailBandeau => BuildKit.TexMat("Photo_Portail_Bandeau", () => Photo("Photo_Portail_Bandeau"), Vector2.one, 0.15f, Color.white);
        public static Material PortailMontant => BuildKit.TexMat("Photo_Portail_Montant", () => Photo("Photo_Portail_Montant"), Vector2.one, 0.15f, Color.white);
        public static Material DallesRue => BuildKit.TexMat("Photo_Dalles_Rue", () => Photo("Photo_Dalles_Rue"), new Vector2(1f / 9f, 1f / 4f), 0.12f, Color.white);
        public static Material DallesCalcaire => BuildKit.TexMat("Photo_Dalles_Calcaire", () => Photo("Photo_Dalles_Calcaire"), new Vector2(1f / 8f, 1f / 3f), 0.25f, Color.white);
        // Frise de zellige vert et jaune du bassin : 0,20 m de haut, motif de 8,8 m (miroir compris)
        public static Material FriseZellige => BuildKit.TexMat("Photo_Frise_Zellige_Bassin", () => Photo("Photo_Frise_Zellige_Bassin"), new Vector2(1f / 8.8f, 1f / 0.2f), 0.7f, Color.white);
        public static Material FriseZelligeZ => BuildKit.TexMat("Photo_Frise_Zellige_Bassin_Z", () => Photo("Photo_Frise_Zellige_Bassin"), new Vector2(1f / 0.2f, 1f / 8.8f), 0.7f, Color.white);
    }

    /// <summary>Textures procédurales de l'extérieur (une texture = un motif de taille réelle).</summary>
    public static class TexExt
    {
        static float N(float u, float v, float s, float seed) => Mathf.PerlinNoise(u * s + seed, v * s + seed * 1.7f);

        /// <summary>Béton rose teinté dans la masse, 2,5 m × 2,5 m, joint scié sur deux bords.</summary>
        public static Texture2D BetonRose => BuildKit.ProcTexture("Beton_Rose_Joints", 512, 512, (u, v) =>
        {
            var c = new Color(0.56f, 0.4f, 0.38f);
            float n = 0.88f + 0.16f * N(u, v, 6f, 3.1f) + 0.06f * N(u, v, 40f, 7.3f);
            c *= n;
            float j = Mathf.Min(u, v) * 2.5f;                 // distance au joint, en mètres
            if (j < 0.012f) c *= 0.55f;
            else if (j < 0.03f) c *= 0.85f;
            c.a = 1f;
            return c;
        });

        /// <summary>Brique de la voûte de la skifa : rangs de 6 cm, briques de 22 cm, motif de 0,9 × 0,6 m.</summary>
        public static Texture2D Brique => BuildKit.ProcTexture("Brique_Voute", 512, 512, (u, v) =>
        {
            float y = v * 0.6f, x = u * 0.9f;
            int row = Mathf.FloorToInt(y / 0.06f);
            float xo = x + (row % 2) * 0.11f;
            float bx = xo % 0.225f, by = y % 0.06f;
            bool joint = bx < 0.012f || by < 0.01f;
            float k = Mathf.Repeat(Mathf.Floor(xo / 0.225f) * 0.618f + row * 0.37f, 1f);
            var c = joint ? new Color(0.7f, 0.64f, 0.55f) : Color.Lerp(new Color(0.5f, 0.28f, 0.2f), new Color(0.64f, 0.38f, 0.27f), k);
            c *= 0.9f + 0.15f * N(u, v, 30f, 1.3f);
            c.a = 1f;
            return c;
        });

        /// <summary>Murets de pierre sèche : moellons calcaires irréguliers, motif de 1,2 m.</summary>
        public static Texture2D PierreSeche => BuildKit.ProcTexture("Pierre_Seche", 512, 512, (u, v) =>
        {
            float cells = 6f;
            float bu = u * cells + 0.5f * Mathf.Floor(v * cells * 1.6f);
            float fu = Mathf.Repeat(bu, 1f), fv = Mathf.Repeat(v * cells * 1.6f, 1f);
            float edge = Mathf.Min(Mathf.Min(fu, 1f - fu), Mathf.Min(fv, 1f - fv) * 0.8f);
            float k = N(Mathf.Floor(bu), Mathf.Floor(v * cells * 1.6f), 0.37f, 2.2f);
            var c = Color.Lerp(new Color(0.55f, 0.5f, 0.42f), new Color(0.72f, 0.66f, 0.55f), k);
            c *= 0.85f + 0.2f * N(u, v, 25f, 5.5f);
            if (edge < 0.06f) c *= 0.45f;
            c.a = 1f;
            return c;
        });
    }

    /// <summary>Accessoires de l'extérieur relevés sur les photos (végétation réelle, ferronneries, jardin persan…).</summary>
    public static class PropsExterieur
    {
        // ================================================================ Végétation
        /// <summary>
        /// Eucalyptus à tronc pâle. tetard = taillé en têtard : tronc court et repousses en boules (photos 12, 21) ;
        /// sinon port libre, grandes branches obliques et feuillage clair et aéré (photos 01, 32).
        /// </summary>
        public static void Eucalyptus(Transform parent, Vector3 pos, float height, bool tetard)
        {
            var g = BuildKit.Group(tetard ? "Eucalyptus_Tetard" : "Eucalyptus", parent, pos, new Vector3(0f, BuildKit.R(0f, 360f), 0f));
            var bois = new MeshKit.Vegetal();
            var fr = new Veg.Frondaison();
            var feuilles = Pal.Nuance(Pal.CarteEucalyptus, BuildKit.RI(0, 3));
            var lean = Veg.Devier(Vector3.up, BuildKit.R(0f, 7f), BuildKit.R(0f, 360f));
            if (tetard)
            {
                // Têtard : fût pâle tortueux étêté, deux ou trois moignons noueux d'où partent des repousses droites
                // portant de petites touffes (photos 01, 12, 21, 147)
                float h = height * BuildKit.R(0.5f, 0.6f);
                float r0 = BuildKit.R(0.2f, 0.28f);
                var fut = new Port { Sinuosite = 0.12f, Montee = 0.3f, Bosses = 0.1f, Evase = 0.7f };
                var axe = Veg.Branche(bois, null, new Vector3(0f, -0.2f, 0f), lean, h, r0, 0, fut, true);
                Vector3 top = axe[axe.Count - 1];
                var repousse = new Port { EnfantsMin = 1, EnfantsMax = 2, Angle = 25f, Montee = 0.6f, Sinuosite = 0.08f, RatioL = 0.6f,
                                          RatioR = 0.7f, Depart = 0.5f, Evase = 0f, Bosses = 0.02f };
                int nm = BuildKit.RI(2, 4);
                for (int i = 0; i < nm; i++)
                {
                    var md = Veg.Devier(lean, BuildKit.R(20f, 45f), i * 360f / nm + BuildKit.R(-30f, 30f));
                    var moignon = Veg.Branche(bois, null, top, md, BuildKit.R(0.5f, 1.4f), r0 * 0.6f, 0, fut);
                    Vector3 bout = moignon[moignon.Count - 1];
                    BuildKit.Sph("Noeud", g, bout, Vector3.one * r0 * 0.85f, Pal.EcorceEucalyptusTex);
                    int nr = BuildKit.RI(3, 6);
                    for (int k = 0; k < nr; k++)
                    {
                        var tips = new List<Vector3>();
                        var axeR = Veg.Branche(bois, tips, bout, Veg.Devier(Vector3.up, BuildKit.R(5f, 35f), BuildKit.R(0f, 360f)),
                                               BuildKit.R(1.0f, height * 0.25f), 0.045f, 1, repousse);
                        fr.Grappe(axeR[axeR.Count * 2 / 3], new Vector3(0.5f, 0.6f, 0.5f), 4, 0.8f);
                        foreach (var t in tips) fr.Grappe(t, new Vector3(0.7f, 0.8f, 0.7f) * BuildKit.R(0.8f, 1.2f), 7, 0.9f);
                    }
                }
                bois.Build("Bois", g, Pal.EcorceEucalyptusTex);
                fr.Build(g, feuilles);
                Veg.ColliderTronc(g, r0, 3f);
                return;
            }
            // Port libre : fût élancé qui se divise en charpentières obliques, feuillage clair et aéré qui retombe (photos 01, 32, 138)
            {
                float r0 = BuildKit.R(0.24f, 0.34f);
                var port = new Port { EnfantsMin = 2, EnfantsMax = 3, Angle = 28f, Montee = 0.5f, Sinuosite = 0.16f, RatioL = 0.68f,
                                      RatioR = 0.65f, Depart = 0.55f, Evase = 0.6f, Bosses = 0.06f };
                var tips = new List<Vector3>();
                Veg.Branche(bois, tips, new Vector3(0f, -0.2f, 0f), lean, height * 0.42f, r0, 3, port, true);
                foreach (var t in tips) fr.Grappe(t + Vector3.down * 0.3f, new Vector3(1.3f, 0.9f, 1.3f) * BuildKit.R(0.8f, 1.15f), 9, 1.3f);
                bois.Build("Bois", g, Pal.EcorceEucalyptusTex);
                fr.Build(g, feuilles);
                Veg.ColliderTronc(g, r0, 3f);
            }
        }

        /// <summary>
        /// Cyprès méditerranéen ancien (photos 10, 13, 16) : tronc gris clair fibreux visible sur 3 à 5 m, parfois doublé,
        /// flamme haute et irrégulière qui suit un axe légèrement courbé, renflée au tiers bas et effilée en pointe.
        /// </summary>
        public static void CypresAncien(Transform parent, Vector3 pos, float height)
        {
            var g = BuildKit.Group("Cypres_Ancien", parent, pos, new Vector3(0f, BuildKit.R(0f, 360f), 0f));
            float R0 = BuildKit.R(0.9f, 1.3f);
            float bottom = BuildKit.R(2.2f, 4.2f);   // la flamme descend bas sur le tronc (photo 10)
            float body = height - bottom;
            var bois = new MeshKit.Vegetal();
            var port = new Port { Sinuosite = 0.1f, Montee = 0.35f, Evase = 0.45f, Bosses = 0.1f };
            var lean = Veg.Devier(Vector3.up, BuildKit.R(0f, 5f), BuildKit.R(0f, 360f));
            float r0 = BuildKit.R(0.15f, 0.22f);
            var axe = Veg.Branche(bois, null, new Vector3(0f, -0.2f, 0f), lean, bottom + body * 0.35f, r0, 0, port, true);
            Vector3 pied = axe[axe.Count * 2 / 5];   // point de l'axe vers le bas de la flamme
            if (BuildKit.Chance(0.4f))
            {
                // Second tronc qui rejoint la flamme (photo 10, à gauche)
                var off = new Vector3(BuildKit.R(-0.45f, 0.45f), -0.2f, BuildKit.R(-0.45f, 0.45f));
                var cible = pied + Vector3.up * 0.8f;
                Veg.Branche(bois, null, off, cible - off, (cible - off).magnitude, r0 * 0.7f, 0, port, true);
            }
            bois.Build("Tronc", g, Pal.EcorceCypresTex);
            Veg.ColliderTronc(g, r0, 3f);

            Vector3 axe0 = new Vector3(pied.x, bottom, pied.z);
            Vector3 courbe = new Vector3(BuildKit.R(-0.8f, 0.8f), 0f, BuildKit.R(-0.8f, 0.8f));
            float ox = BuildKit.R(0f, 100f);
            Vector3 Axe(float t) => axe0 + Vector3.up * (body * t) + courbe * (t * t);
            float Profil(float t) => R0 * (t < 0.3f ? Mathf.Lerp(0.7f, 1f, Mathf.SmoothStep(0f, 1f, t / 0.3f)) : Mathf.Pow(1f - (t - 0.3f) / 0.7f, 0.75f))
                                     * (0.8f + 0.4f * Mathf.PerlinNoise(ox, t * 5f)) + 0.05f;

            // Cœur sombre qui épouse la flamme (empêche de voir à travers sans former de boule)
            var coeur = new MeshKit.Vegetal();
            var cp = new List<Vector3> { Axe(0f) - Vector3.up * 0.35f };   // fond fermé en pointe
            var cr = new List<float> { 0.04f };
            for (int i = 0; i <= 12; i++)
            {
                float t = i / 12f;
                cp.Add(Axe(t * 0.97f));
                cr.Add(Profil(t) * 0.6f);
            }
            coeur.Tube(cp, cr, 0.15f, 8);
            coeur.Build("Coeur", g, Pal.CoeurCypres);

            var fr = new Veg.Frondaison();
            int n = Mathf.RoundToInt(body * R0 * 9f);
            for (int i = 0; i < n; i++)
            {
                float t = BuildKit.R(0f, 1f);
                float a = BuildKit.R(0f, Mathf.PI * 2f);
                bool interieur = BuildKit.Chance(0.25f);
                float k = interieur ? BuildKit.R(0.45f, 0.7f) : BuildKit.R(0.75f, 1.05f);
                Vector3 c = Axe(t);
                Vector3 p = c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (Profil(t) * k) + Vector3.up * BuildKit.R(-0.2f, 0.2f);
                fr.Carte(p, BuildKit.R(0.8f, 1.2f) * Mathf.Lerp(1.2f, 0.7f, t), interieur, c - Vector3.up * 0.4f);
            }
            // Dessous de la flamme : rameaux qui retombent (sinon on voit le cœur sombre par en dessous)
            int nb = Mathf.RoundToInt(R0 * 14f);
            for (int i = 0; i < nb; i++)
            {
                float a = BuildKit.R(0f, Mathf.PI * 2f);
                Vector3 c = Axe(0f);
                Vector3 p = c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (Profil(0f) * BuildKit.R(0.1f, 0.85f)) - Vector3.up * BuildKit.R(0.1f, 0.45f);
                fr.Carte(p, BuildKit.R(0.9f, 1.3f), BuildKit.Chance(0.5f), c + Vector3.up * 0.8f);
            }
            fr.Build(g, Pal.Nuance(Pal.CarteCypres, BuildKit.RI(0, 3)));
        }

        /// <summary>Agave : rosette de feuilles charnues en gouttière, bleu-gris, bords épineux ; les feuilles extérieures s'étalent et retombent.</summary>
        public static void Agave(Transform parent, Vector3 pos, float size = 1f)
        {
            var g = BuildKit.Group("Agave", parent, pos, new Vector3(0f, BuildKit.R(0f, 360f), 0f));
            var m = new MeshKit.Vegetal();
            int n = BuildKit.RI(14, 21);
            for (int i = 0; i < n; i++)
            {
                float k = i / (float)n;   // 0 = feuilles extérieures, 1 = cœur
                float elev = Mathf.Lerp(12f, 72f, k) + BuildKit.R(-6f, 6f);
                var dir = Quaternion.Euler(0f, i * 137.5f, 0f) * Quaternion.Euler(-elev, 0f, 0f) * Vector3.forward;
                m.Lame(Vector3.up * 0.05f, dir, size * Mathf.Lerp(1f, 0.7f, k) * BuildKit.R(0.9f, 1.1f), size * 0.17f * Mathf.Lerp(1f, 0.8f, k),
                       Mathf.Lerp(0.3f, 0.05f, k), 0.4f, size * 0.05f, 8);
            }
            m.Build("Rosette", g, Pal.AgaveFeuille);
        }

        /// <summary>Arbuste bas (pittosporum, laurier-rose, lentisque) en touffes.</summary>
        public static void Arbuste(Transform parent, Vector3 pos, float size, Material m = null)
        {
            var g = BuildKit.Group("Arbuste", parent, pos);
            var feuilles = Pal.Nuance(Pal.CarteMaquis, BuildKit.RI(0, 3));
            // Pas de cœur opaque (il se voyait comme une boule sombre) : plus de cartes, celles du centre à l'ombre
            Veg.Couronne(g, new Vector3(0f, size * 0.42f, 0f), new Vector3(size * 0.55f, size * 0.42f, size * 0.55f), Mathf.Max(10, Mathf.RoundToInt(size * 12f)), Mathf.Max(0.5f, size * 0.5f), feuilles, null);
        }

        /// <summary>Jeune bigaradier (oranger amer) des carrés du jardin persan : tige fine, trois charpentières, boule dense.</summary>
        public static void Bigaradier(Transform parent, Vector3 pos)
        {
            var g = BuildKit.Group("Bigaradier", parent, pos, new Vector3(0f, BuildKit.R(0f, 360f), 0f));
            var bois = new MeshKit.Vegetal();
            var port = new Port { EnfantsMin = 3, EnfantsMax = 4, Angle = 38f, Montee = 0.4f, Sinuosite = 0.15f, RatioL = 0.55f, Depart = 0.85f, Evase = 0.4f, Bosses = 0.03f };
            Veg.Branche(bois, null, new Vector3(0f, -0.1f, 0f), Vector3.up, 1.3f, 0.05f, 1, port, true);
            bois.Build("Bois", g, Pal.EcorceGriseTex);
            Veg.Couronne(g, new Vector3(0f, 1.75f, 0f), new Vector3(0.62f, 0.68f, 0.62f), 16, 0.75f, Pal.CarteBigaradier, null);
        }

        /// <summary>Arbre caduc dénudé (photos d'hiver 28 à 35) : tronc et ramure fine qui se divise quatre fois.</summary>
        public static void ArbreNu(Transform parent, Vector3 pos, float height)
        {
            var g = BuildKit.Group("Arbre_Caduc_Nu", parent, pos, new Vector3(0f, BuildKit.R(0f, 360f), 0f));
            var bois = new MeshKit.Vegetal();
            var port = new Port { EnfantsMin = 2, EnfantsMax = 3, Angle = 32f, Montee = 0.45f, Sinuosite = 0.2f, RatioL = 0.7f, RatioR = 0.6f,
                                  Depart = 0.5f, Evase = 0.5f, Bosses = 0.05f };
            Veg.Branche(bois, null, new Vector3(0f, -0.2f, 0f), Veg.Devier(Vector3.up, BuildKit.R(0f, 6f), BuildKit.R(0f, 360f)), height * 0.38f, 0.2f, 4, port, true);
            bois.Build("Bois", g, Pal.EcorceGriseTex);
            Veg.ColliderTronc(g, 0.2f, 3f);
        }

        // ================================================================ Esplanade
        /// <summary>Pilier blanc carré à chaperon (photos 32, 41).</summary>
        public static void PilierBlanc(Transform parent, Vector3 pos, float h = 0.95f, float w = 0.45f)
        {
            var g = BuildKit.Group("Pilier", parent, pos);
            BuildKit.Box("Fut", g, new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, w), Pal.Chaux);
            BuildKit.Box("Chaperon", g, new Vector3(0f, h + 0.04f, 0f), new Vector3(w + 0.08f, 0.08f, w + 0.08f), Pal.Chaux, 0f, false);
        }

        /// <summary>
        /// Balustrade bleue à barreaux entre piliers blancs (photo 32), de a à b (au sol).
        /// Piliers tous les ≈ 3 m ; une barrière invisible empêche de l'enjamber.
        /// </summary>
        public static void BalustradeBleue(Transform parent, Vector3 a, Vector3 b, float spacing = 3f)
        {
            var g = BuildKit.Group("Balustrade_Bleue", parent);
            Vector3 d = b - a; d.y = 0f;
            float len = d.magnitude;
            Vector3 dir = d / len;
            float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            int n = Mathf.Max(1, Mathf.RoundToInt(len / spacing));
            float step = len / n;
            for (int i = 0; i <= n; i++) PilierBlanc(g, a + dir * (i * step));
            for (int i = 0; i < n; i++)
            {
                Vector3 s0 = a + dir * (i * step + 0.25f), s1 = a + dir * ((i + 1) * step - 0.25f);
                Vector3 mid = (s0 + s1) * 0.5f;
                float l = (s1 - s0).magnitude;
                BuildKit.Box("Lisse_Haute", g, mid + Vector3.up * 0.78f, new Vector3(0.07f, 0.06f, l), Pal.BleuFer, yaw, false);
                BuildKit.Box("Lisse_Basse", g, mid + Vector3.up * 0.12f, new Vector3(0.06f, 0.05f, l), Pal.BleuFer, yaw, false);
                int bars = Mathf.RoundToInt(l / 0.13f);
                for (int k = 1; k < bars; k++)
                    BuildKit.Box("Barreau", g, Vector3.Lerp(s0, s1, k / (float)bars) + Vector3.up * 0.45f, new Vector3(0.035f, 0.66f, 0.035f), Pal.BleuFer, yaw, false);
            }
            BuildKit.InvisibleWall("Limite_Balustrade", g, (a + b) * 0.5f + Vector3.up * 1.5f, (Quaternion.Euler(0f, yaw, 0f) * new Vector3(0.3f, 3f, len)).Abs());
        }

        public static Vector3 Abs(this Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        /// <summary>Pilier blanc à chapeau pyramidal portant une lanterne de fer (photos 22, 25, 27).</summary>
        public static void PilierLanterne(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Pilier_Lanterne", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Fut", g, new Vector3(0f, 0.65f, 0f), new Vector3(0.55f, 1.3f, 0.55f), Pal.Chaux);
            BuildKit.Box("Corniche", g, new Vector3(0f, 1.34f, 0f), new Vector3(0.66f, 0.08f, 0.66f), Pal.Chaux, 0f, false);
            MeshKit.Pyramid("Chapeau", g, new Vector3(0f, 1.38f, 0f), 0.62f, 0.62f, 0.35f, Pal.Chaux);
            BuildKit.Box("Potence", g, new Vector3(0f, 1.05f, -0.36f), new Vector3(0.03f, 0.03f, 0.18f), Pal.Fer, 0f, false);
            BuildKit.Box("Lanterne", g, new Vector3(0f, 0.9f, -0.44f), new Vector3(0.16f, 0.26f, 0.16f), Pal.LanterneVerre, 0f, false);
            BuildKit.Box("Toit_Lanterne", g, new Vector3(0f, 1.05f, -0.44f), new Vector3(0.2f, 0.04f, 0.2f), Pal.Fer, 0f, false);
        }

        // ================================================================ Jardin persan
        /// <summary>Petit lion couché en marbre blanc, sur socle (photos 36, 45).</summary>
        public static void Lion(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Lion_Marbre", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Socle", g, new Vector3(0f, 0.12f, 0f), new Vector3(0.36f, 0.24f, 0.6f), Pal.Marbre);
            BuildKit.Box("Corps", g, new Vector3(0f, 0.38f, 0.05f), new Vector3(0.26f, 0.28f, 0.48f), Pal.Marbre, 0f, false);
            BuildKit.Sph("Criniere", g, new Vector3(0f, 0.6f, -0.17f), new Vector3(0.3f, 0.32f, 0.26f), Pal.Marbre);
            BuildKit.Sph("Museau", g, new Vector3(0f, 0.56f, -0.31f), new Vector3(0.14f, 0.12f, 0.12f), Pal.Marbre);
            for (int s = -1; s <= 1; s += 2)
                BuildKit.Box("Patte", g, new Vector3(s * 0.08f, 0.29f, -0.26f), new Vector3(0.07f, 0.1f, 0.18f), Pal.Marbre, 0f, false);
        }

        // ================================================================ Façades
        /// <summary>Fenêtre à volets persiennés bleus fermés (étage de la façade, W94, W98). pos = bas-centre, face vers -Z local.</summary>
        public static void FenetrePersiennes(Transform parent, Vector3 pos, float yaw, float w = 1.1f, float h = 1.6f)
        {
            var g = BuildKit.Group("Fenetre_Persiennes", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Tableau", g, new Vector3(0f, h * 0.5f, -0.02f), new Vector3(w + 0.24f, h + 0.24f, 0.05f), Pal.Chaux, 0f, false);
            BuildKit.Box("Volets", g, new Vector3(0f, h * 0.5f, -0.06f), new Vector3(w, h, 0.04f), Pal.BleuBois, 0f, false);
            int n = Mathf.RoundToInt(h / 0.07f);
            for (int i = 1; i < n; i++)
                BuildKit.Box("Lame", g, new Vector3(0f, i * h / n, -0.09f), new Vector3(w - 0.08f, 0.018f, 0.03f), Pal.BleuBois, 0f, false);
            BuildKit.Box("Battement", g, new Vector3(0f, h * 0.5f, -0.1f), new Vector3(0.04f, h, 0.03f), Pal.BleuBois, 0f, false);
            BuildKit.Box("Appui", g, new Vector3(0f, -0.05f, -0.1f), new Vector3(w + 0.3f, 0.08f, 0.22f), Pal.Marbre, 0f, false);
        }

        /// <summary>Drapeau tunisien sur hampe (photo 23, W94, W95, W98).</summary>
        public static void DrapeauTunisien(Transform parent, Vector3 pos)
        {
            var g = BuildKit.Group("Drapeau_Tunisien", parent, pos);
            BuildKit.Cyl("Hampe", g, new Vector3(0f, 2.5f, 0f), 0.04f, 5f, Pal.BlancDrapeau);
            var f = BuildKit.Group("Drapeau", g, new Vector3(0.95f, 4.3f, 0f));
            BuildKit.Box("Fond_Rouge", f, Vector3.zero, new Vector3(1.8f, 1.2f, 0.02f), Pal.RougeDrapeau, 0f, false);
            for (int s = -1; s <= 1; s += 2)
            {
                float z = s * 0.012f;
                BuildKit.Cyl("Disque_Blanc", f, new Vector3(0f, 0f, z), 0.3f, 0.004f, Pal.BlancDrapeau, new Vector3(90f, 0f, 0f));
                BuildKit.Cyl("Croissant", f, new Vector3(-0.03f, 0f, z * 1.25f), 0.22f, 0.004f, Pal.RougeDrapeau, new Vector3(90f, 0f, 0f));
                BuildKit.Cyl("Croissant_Creux", f, new Vector3(0.03f, 0f, z * 1.5f), 0.18f, 0.004f, Pal.BlancDrapeau, new Vector3(90f, 0f, 0f));
                BuildKit.Cyl("Etoile", f, new Vector3(0.08f, 0f, z * 1.75f), 0.07f, 0.004f, Pal.RougeDrapeau, new Vector3(90f, 0f, 0f));
            }
        }

        // ================================================================ Lointain
        /// <summary>Voilier ou bateau de plaisance au mouillage (port de Sidi Bou Saïd).</summary>
        public static void Bateau(Transform parent, Vector3 pos, float yaw, float len)
        {
            var g = BuildKit.Group("Bateau", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Coque", g, new Vector3(0f, 0.3f, 0f), new Vector3(len * 0.32f, 0.8f, len), Pal.CoqueBateau, 0f, false);
            BuildKit.Box("Cabine", g, new Vector3(0f, 0.9f, -len * 0.1f), new Vector3(len * 0.2f, 0.5f, len * 0.35f), Pal.CoqueBateau, 0f, false);
            if (BuildKit.Chance(0.7f))
                BuildKit.Cyl("Mat", g, new Vector3(0f, len * 0.7f, len * 0.08f), 0.06f, len * 1.3f, Pal.CoqueBateau);
        }
    }
}
