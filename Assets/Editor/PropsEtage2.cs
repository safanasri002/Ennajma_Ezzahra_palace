using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    public static class PalEtage2
    {
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

        public static void Reset()
        {
            cache.Clear();
        }

        public static Material Get(string name, Color fallback, float smoothness = 0.2f, float metallic = 0f)
        {
            if (cache.TryGetValue(name, out var cached) && cached != null) return cached;
            var m = AssetDatabase.LoadAssetAtPath<Material>($"{BuildKit.MaterialFolder}/{name}.mat");
            if (m == null) m = BuildKit.Mat(name, fallback, smoothness, metallic);
            cache[name] = m;
            return m;
        }

        public static Material SolHex => BuildKit.TexMat("Etage_SolHex_Metric", () => Tex.Hexagones, new Vector2(1f / 0.97f, 1f / 0.84f), 0.55f, new Color(0.88f, 0.82f, 0.72f));
        public static Material Chaux => Get("Chaux_Blanche", new Color(0.96f, 0.95f, 0.91f), 0.08f);
        public static Material Marbre => Get("Marbre_Blanc", new Color(0.93f, 0.93f, 0.95f), 0.75f);
        public static Material MarbreRose => Get("Marbre_Rose", new Color(0.82f, 0.68f, 0.64f), 0.75f);
        public static Material MarbreColonne => Get("Marbre_Colonne_Rose", new Color(0.82f, 0.68f, 0.64f), 0.75f);
        public static Material MarbreBlancPanneau => Get("Marbre_Blanc_Panneau", new Color(0.9f, 0.9f, 0.9f), 0.75f);
        public static Material MarbreVert => Get("Marbre_Vert_Sombre", new Color(0.07f, 0.15f, 0.12f), 0.8f);
        public static Material Stuc => Get("Stuc", new Color(0.93f, 0.9f, 0.82f), 0.1f);
        public static Material StucTreillis => Get("Photo_Stuc_Treillis", new Color(0.93f, 0.9f, 0.82f), 0.15f);
        public static Material StucCisele => Get("Stuc_Cisele_1,7x1,7", new Color(0.9f, 0.87f, 0.8f), 0.15f);
        public static Material OnyxRouge => Get("Photo_Onyx_Rouge", new Color(0.45f, 0.1f, 0.08f), 0.8f);
        public static Material RosaceStuc => Get("Photo_Rosace_Stuc", new Color(0.9f, 0.87f, 0.8f), 0.15f);
        public static Material BoisRouge => Get("Bois_Rouge_Sculpte", new Color(0.4f, 0.12f, 0.06f), 0.35f);
        public static Material BoisSculpte => Get("Bois_Sculpte", new Color(0.55f, 0.3f, 0.15f), 0.35f);
        public static Material BoisTourne => Get("Bois_Tourne_Brun", new Color(0.3f, 0.14f, 0.07f), 0.4f);
        public static Material BoisSombre => Get("Bois_Sombre", new Color(0.28f, 0.16f, 0.08f), 0.3f);
        public static Material BoisDore => Get("Bois_Dore", new Color(0.72f, 0.5f, 0.22f), 0.45f, 0.2f);
        public static Material Laiton => Get("Laiton", new Color(0.83f, 0.68f, 0.35f), 0.65f, 0.8f);
        public static Material Bronze => Get("Bronze", new Color(0.33f, 0.24f, 0.12f), 0.65f, 0.8f);
        public static Material LanterneVerre => Get("Lanterne_Verre", new Color(1f, 0.86f, 0.6f), 0.3f);
        public static Material VeloursRouge => Get("Velours_Rouge", new Color(0.62f, 0.13f, 0.1f), 0.12f);
        public static Material VeloursPourpre => Get("Velours_Pourpre", new Color(0.42f, 0.12f, 0.35f), 0.2f);
        public static Material Tapis => Get("Tapis_Rouge", new Color(0.45f, 0.12f, 0.1f), 0.05f);
        public static Material SolDamier => Get("Sol_Damier_Rose_Blanc", new Color(0.8f, 0.75f, 0.7f), 0.7f);
        public static Material PlafondLattes => Get("Plafond_Lattes", new Color(0.4f, 0.25f, 0.12f), 0.3f);
        /// <summary>Panneau lumineux du plafond de la loge (claire-voie rétroéclairée, photo de la visite).</summary>
        public static Material PlafondLumineux
        {
            get
            {
                var m = Get("Plafond_Loge_Lumineux", new Color(1f, 0.6f, 0.35f), 0.1f);
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", new Color(1f, 0.52f, 0.3f) * 1.3f);
                return m;
            }
        }
        public static Material PlafondDore => Get("Photo_Plafond_Dore_1,5x2,5", new Color(0.72f, 0.5f, 0.22f), 0.55f, 0.2f);
        public static Material PlafondChambre => Get("Photo_Plafond_Chambre", new Color(0.7f, 0.5f, 0.25f), 0.5f);
        public static Material EauSombre => Get("Eau_Rigole", new Color(0.12f, 0.2f, 0.2f), 0.97f);
        public static Material BleuSBS => Get("Bleu_SidiBouSaid", new Color(0.05f, 0.36f, 0.68f), 0.35f);
        public static Material VitreJour => Get("Vitre_Jour", new Color(0.8f, 0.88f, 0.95f), 0.3f);
        public static Material Vitrail => Get("Vitrail_Qamariya", new Color(0.3f, 0.5f, 0.6f), 0.6f);
        public static Material VerreBleuPale => Get("Verre_Bleu_Pale", new Color(0.55f, 0.72f, 0.92f), 0.7f);
        public static Material Noir => Get("Noir_Brillant", new Color(0.03f, 0.03f, 0.03f), 0.7f);
        public static Material Fer => Get("Fer_Forge", new Color(0.15f, 0.15f, 0.16f), 0.5f, 0.6f);
        public static Material Flamme => Get("Flamme_Vasque", new Color(1f, 0.8f, 0.5f), 0.3f);
        public static Material LustreVerre => Get("Lustre_Verre", new Color(0.7f, 0.8f, 0.88f), 0.6f);
        public static Material Verre => Get("Verre", new Color(0.85f, 0.9f, 0.92f), 0.95f);
    }

    public static class PropsEtage2
    {
        public const float YH = -1.28f;
        public const float YE = 3.92f;
        public const float YGc = 7.32f;
        public const float YC = 9.60f;
        public const float ZA = 78f;
        public const float XE = -43.3f;
        public const float XW = -55.3f;
        public const float ZS = 74.25f;
        public const float ZN = 81.75f;
        public const float Z9North = 67.23f;
        public const float Z9South = 51.23f;
        public const float Z10CenterZ = 56.23f;
        public const float Z12CenterZ = 66.5f;
        public const float Z5CenterX = -50f;

        public static readonly CaptureTool.Pose[] Z1Poses =
        {
            new CaptureTool.Pose("01_vers_G", new Vector3(-44.6f, YE + 1.65f, ZA), new Vector3(0f, -90f, 0f)),
            new CaptureTool.Pose("02_vers_B", new Vector3(-54.2f, YE + 1.65f, ZA), new Vector3(0f, 90f, 0f)),
            new CaptureTool.Pose("03_plafond", new Vector3(-49.3f, YE + 1.65f, ZA), new Vector3(-30f, 0f, 0f)),
            new CaptureTool.Pose("04_galerie_nord", new Vector3(-49.3f, YE + 1.65f, 83.5f), new Vector3(0f, 0f, 0f)),
            new CaptureTool.Pose("05_vide_bas", new Vector3(-49.3f, YE + 1.65f, ZA), new Vector3(35f, 0f, 0f)),
            new CaptureTool.Pose("06_ecran_G", new Vector3(-51.5f, YE + 1.55f, ZA), new Vector3(0f, -90f, 0f)),
            new CaptureTool.Pose("07_ecran_G_profil", new Vector3(-53.9f, YE + 1.55f, 75.9f), new Vector3(0f, -31f, 0f)),
            new CaptureTool.Pose("08_ecran_G_proche", new Vector3(-53.9f, YE + 1.55f, ZA), new Vector3(0f, -90f, 0f)),
            new CaptureTool.Pose("09_z3_loge_vue_patio", new Vector3(-56.8f, YE + 1.5f, 78.5f), new Vector3(0f, -100f, 0f)),
            new CaptureTool.Pose("10_z3_couloir_claustra", new Vector3(-56.2f, YE + 1.55f, 80.9f), new Vector3(0f, -90f, 0f)),
            new CaptureTool.Pose("11_z3_couloir_porte", new Vector3(-53f, YE + 1.55f, 89.2f), new Vector3(0f, 90f, 0f)),
            new CaptureTool.Pose("12_z3_porte_loge", new Vector3(-54.55f, YE + 1.55f, 77.9f), new Vector3(0f, -115f, 0f)),
            new CaptureTool.Pose("13_z3_branche_nord", new Vector3(-59.7f, YE + 1.55f, 82.3f), new Vector3(0f, 0f, 0f)),
        };

        struct Opening
        {
            public float Center;
            public float Width;
            public float Height;
            public string Id;
            public string Target;
            public bool Passable;
            public bool Leaf;

            public Opening(float center, float width, float height, string id, string target, bool passable, bool leaf)
            {
                Center = center;
                Width = width;
                Height = height;
                Id = id;
                Target = target;
                Passable = passable;
                Leaf = leaf;
            }
        }

        public static void BuildZ1(Transform root, Transform gameplay)
        {
            PalEtage2.Reset();

            var sols = BuildKit.Group("Z1_Sols", root);
            var hall = BuildKit.Group("Z1_Hall_Bas", root);
            var murs = BuildKit.Group("Z1_Murs", root);
            var bal = BuildKit.Group("Z1_Balustrades", root);
            var arc = BuildKit.Group("Z1_Arcades_Hautes", root);
            var plaf = BuildKit.Group("Z1_Plafonds", root);
            var fen = BuildKit.Group("Z1_Fenetres_Hautes", root);
            var lum = BuildKit.Group("Z1_Eclairage", root);
            var niche = BuildKit.Group("Z1_Niche_Z8", root);
            var ecran = BuildKit.Group("Z1_Ecran_G", root);
            var cage = BuildKit.Group("Z1_Escalier_Nord", root);
            var z3 = BuildKit.Group("Z3_Couloir_Mashrabiya", root);
            var game = BuildKit.Group("Z1_Gameplay", gameplay);

            BuildFloors(sols);
            BuildHallBas(hall);
            BuildMurs(murs);
            BuildBalustrades(bal);
            BuildArcadesHautes(arc);
            BuildPlafonds(plaf);
            BuildFenetresHautes(fen);
            BuildEclairage(lum);
            BuildNicheZ8(niche);
            BuildEcranG(ecran);
            BuildEscalierNord(cage);
            BuildZ3(z3);
            BuildGameplay(game);
        }

        static void BuildFloors(Transform parent)
        {
            var g = BuildKit.Group("Sols_Z1", parent);
            MeshKit.WBox("Sol_Galerie_Nord", g, new Vector3(-49.3f, YE - 0.1f, 83.875f), new Vector3(12f, 0.2f, 4.25f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Galerie_Sud", g, new Vector3(-49.3f, YE - 0.1f, 72.125f), new Vector3(12f, 0.2f, 4.25f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Passerelle_Est", g, new Vector3(-44.1f, YE - 0.1f, ZA), new Vector3(1.6f, 0.2f, 7.5f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Passerelle_Ouest", g, new Vector3(-54.5f, YE - 0.1f, ZA), new Vector3(1.6f, 0.2f, 7.5f), PalEtage2.SolHex);

            Tapis(g, new Vector3(-49.3f, YE, 83.875f), 90f, 1.4f, 10.5f);
            Tapis(g, new Vector3(-49.3f, YE, 72.125f), 90f, 1.4f, 10.5f);
            Tapis(g, new Vector3(-44.1f, YE, ZA), 0f, 1.2f, 7.2f);
            Tapis(g, new Vector3(-54.5f, YE, ZA), 0f, 1.2f, 7.2f);
        }

        static void BuildHallBas(Transform parent)
        {
            var g = BuildKit.Group("Hall_Bas", parent);

            MeshKit.WBox("Sol_Nef_Bas", g, new Vector3(-49.3f, YH - 0.1f, ZA), new Vector3(12f, 0.2f, 7.5f), PalEtage2.SolDamier);
            MeshKit.WBox("Sol_BasCote_Nord", g, new Vector3(-49.3f, YH - 0.1f, 83.875f), new Vector3(12f, 0.2f, 4.25f), PalEtage2.SolDamier);
            MeshKit.WBox("Sol_BasCote_Sud", g, new Vector3(-49.3f, YH - 0.1f, 72.125f), new Vector3(12f, 0.2f, 4.25f), PalEtage2.SolDamier);

            MeshKit.WBox("Mur_Bas_Nord", g, new Vector3(-49.3f, YH + (YE - YH) * 0.5f, 86f), new Vector3(12f, YE - YH, 0.4f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Bas_Sud", g, new Vector3(-49.3f, YH + (YE - YH) * 0.5f, 70f), new Vector3(12f, YE - YH, 0.4f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Bas_Ouest", g, new Vector3(-55.5f, YH + (YE - YH) * 0.5f, ZA), new Vector3(0.4f, YE - YH, 16f), PalEtage2.Stuc);

            MeshKit.ArcadeWall("Mur_Est_Bas", g, new Vector3(-43f, YH, 86f), 90f, 16f, YE - YH, 0.6f, 1, 2.6f, 2.2f, 15f,
                               PalEtage2.StucTreillis, PalEtage2.Stuc, 0.3f);
            for (int s = -1; s <= 1; s += 2)
                ColonnesJumelees(g, new Vector3(-43.5f, YH, ZA + s * 1.6f), 90f, 3.6f, 0.1f, PalEtage2.MarbreColonne, 0.3f);

            for (int s = -1; s <= 1; s += 2)
            {
                float zArc = ZA + s * 4f;
                var piers = MeshKit.ArcadeWall(s < 0 ? "Arcade_Basse_Sud" : "Arcade_Basse_Nord", g, new Vector3(XE, YH, zArc), 180f,
                                               12f, YE - YH, 0.5f, 4, 2f, 3f, 12f, PalEtage2.StucTreillis, PalEtage2.Stuc, 0.28f);
                foreach (float px in piers)
                    ColonnesJumelees(g, new Vector3(XE - px, YH, zArc - s * 0.42f), 0f, 3f, 0.1f, PalEtage2.MarbreColonne);
            }

            MeshKit.WBox("Lambris_Onyx_Nord", g, new Vector3(-49.3f, YH + 1.25f, 85.77f), new Vector3(12f, 2.5f, 0.06f), PalEtage2.OnyxRouge, 0f, false);
            MeshKit.WBox("Lambris_Onyx_Sud", g, new Vector3(-49.3f, YH + 1.25f, 70.23f), new Vector3(12f, 2.5f, 0.06f), PalEtage2.OnyxRouge, 0f, false);
            MeshKit.WBox("Bandeau_Vert_Nord", g, new Vector3(-49.3f, YH + 2.62f, 85.77f), new Vector3(12f, 0.24f, 0.07f), PalEtage2.MarbreVert, 0f, false);
            MeshKit.WBox("Bandeau_Vert_Sud", g, new Vector3(-49.3f, YH + 2.62f, 70.23f), new Vector3(12f, 0.24f, 0.07f), PalEtage2.MarbreVert, 0f, false);

            for (int s = -1; s <= 1; s += 2)
                BuildKit.Box("Rosace_Stuc_Bas", g, new Vector3(-55.28f, YH + 3.5f, ZA + s * 2.3f), new Vector3(1.7f, 1.7f, 0.03f), PalEtage2.RosaceStuc, -90f, false);

            BuildKit.Box("Rigole_Bas", g, new Vector3(-47.7f, YH + 0.004f, ZA), new Vector3(7.5f, 0.008f, 0.22f), PalEtage2.EauSombre, 0f, false);
            for (int s = -1; s <= 1; s += 2)
                BuildKit.Box("Rigole_Bordure", g, new Vector3(-47.7f, YH + 0.005f, ZA + s * 0.17f), new Vector3(7.5f, 0.01f, 0.12f), PalEtage2.Marbre, 0f, false);
            Vasque(g, new Vector3(-52.2f, YH, ZA));

            MeshKit.WBox("Sol_Recess_Est", g, new Vector3(-42.7f, YH - 0.1f, ZA), new Vector3(1.2f, 0.2f, 2.6f), PalEtage2.SolDamier);
            MeshKit.WBox("Fond_Recess_Est", g, new Vector3(-42.1f, YH + (3.75f - YH) * 0.5f, ZA), new Vector3(0.1f, 3.75f - YH, 2.6f), PalEtage2.Stuc);
            MeshKit.WBox("Cote_Recess_Est_Nord", g, new Vector3(-42.7f, YH + (3.75f - YH) * 0.5f, 79.3f), new Vector3(1.2f, 3.75f - YH, 0.1f), PalEtage2.Stuc);
            MeshKit.WBox("Cote_Recess_Est_Sud", g, new Vector3(-42.7f, YH + (3.75f - YH) * 0.5f, 76.7f), new Vector3(1.2f, 3.75f - YH, 0.1f), PalEtage2.Stuc);
            MeshKit.WBox("Plafond_Recess_Est", g, new Vector3(-42.7f, 3.75f, ZA), new Vector3(1.2f, 0.1f, 2.6f), PalEtage2.Stuc, 0f, false);

            BuildKit.PointLight("Lumiere_Bas_Nord", g, new Vector3(-45.5f, YH + 2.4f, 83.5f), new Color(1f, 0.78f, 0.52f), 0.6f, 7f);
            BuildKit.PointLight("Lumiere_Bas_Sud", g, new Vector3(-53f, YH + 2.4f, 72.5f), new Color(1f, 0.78f, 0.52f), 0.6f, 7f);
        }

        static void BuildMurs(Transform parent)
        {
            var nord = new[]
            {
                new Opening(-53.4f, 1.4f, 2.4f, "N1", "Z2", false, true),
                new Opening(-50.95f, 1.2f, 2.4f, "N_STAIR", "Z0", true, false),
                new Opening(-48.2f, 1.4f, 2.4f, "N2", "Z2", false, true),
                new Opening(-45.6f, 1.4f, 2.4f, "N3", "Z3", true, false),
            };
            BuildWallX(parent, "Mur_Haut_Nord", 86f, XW, XE, YE, YC - YE, 0.4f, PalEtage2.Chaux, 85.8f, 0f, nord);
            WainscotX(parent, "Lambris_Nord", 85.77f, XW, XE, nord);
            BuildKit.Box("Frise_Nord", parent, new Vector3(-49.3f, YE + 4.9f, 85.77f), new Vector3(12f, 0.08f, 0.06f), PalEtage2.BoisDore, 0f, false);

            var sud = new[]
            {
                new Opening(-53.4f, 1.4f, 2.4f, "S1", "Z7", false, true),
                new Opening(-48.2f, 1.4f, 2.4f, "S2", "Z7", false, true),
                new Opening(-45.6f, 1.4f, 2.4f, "S3", "Z7", false, true),
            };
            BuildWallX(parent, "Mur_Haut_Sud", 70f, XW, XE, YE, YC - YE, 0.4f, PalEtage2.Chaux, 70.2f, 180f, sud);
            WainscotX(parent, "Lambris_Sud", 70.23f, XW, XE, sud);
            BuildKit.Box("Frise_Sud", parent, new Vector3(-49.3f, YE + 4.9f, 70.23f), new Vector3(12f, 0.08f, 0.06f), PalEtage2.BoisDore, 0f, false);

            var est = new[]
            {
                new Opening(ZA, 1.6f, 2.4f, "B", "Z8", true, false),
            };
            BuildWallZ(parent, "Mur_Haut_Est", -43.1f, 70f, 86f, YE, YC - YE, 0.4f, PalEtage2.Chaux, -43.3f, 90f, est);
            WainscotZ(parent, "Lambris_Est", -43.33f, 70.2f, 85.8f, est);
            BuildKit.Box("Frise_Est", parent, new Vector3(-43.33f, YE + 4.9f, ZA), new Vector3(0.06f, 0.08f, 15.6f), PalEtage2.BoisDore, 0f, false);

            // Mur ouest reculé derrière la loge (visite) : la loge devient un bloc libre que l'on
            // contourne par le nord, l'ouest et le sud. Ce mur porte la frise peinte et une seule
            // porte (la porte du couloir O2, sculptée) ; le reste du mur est plein et continu.
            var ouest = new[]
            {
                new Opening(76.6f, 1.1f, 2.4f, "O2", "", false, true),
            };
            BuildWallZ(parent, "Mur_Haut_Ouest", -61.5f, 70f, 90f, YE, YC - YE, 0.4f, PalEtage2.Chaux, -61.3f, -90f, ouest);
            WainscotZ(parent, "Lambris_Ouest", -61.27f, 70.2f, 85.8f, ouest);
            BuildKit.Box("Frise_Ouest", parent, new Vector3(-61.27f, YE + 4.9f, ZA), new Vector3(0.06f, 0.08f, 15.6f), PalEtage2.BoisDore, 0f, false);
            // Bande de bois sculpté au-dessus de la loge supprimée (n'existe pas dans la réalité) :
            // le mur reste chaux nu entre le lambris et la frise fine.
            // Retours fermant les vides de part et d'autre du tour ouest (bord des coursives)
            MeshKit.WBox("Mur_Ouest_Coursive_Sud", parent, new Vector3(-55.5f, YE + 2.84f, 72.125f), new Vector3(0.4f, YC - YE, 4.25f), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Ouest_Coursive_Nord", parent, new Vector3(-55.5f, YE + 2.84f, 83.875f), new Vector3(0.4f, YC - YE, 4.25f), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Ouest_Tour_Sud", parent, new Vector3(-57.1f, YE + 2.84f, 74.15f), new Vector3(3.6f, 5.68f, 0.2f), PalEtage2.Chaux);
            // Fermeture du côté sud du tour (derrière la loge) : mur plein de x -61,5 à -58,9,
            // raccordé au mur bas — plus aucune ouverture sur l'extérieur
            MeshKit.WBox("Mur_Ouest_Tour_Sud_Ouest", parent, new Vector3(-60.2f, YE + 2.84f, 74.15f), new Vector3(2.6f, 5.68f, 0.2f), PalEtage2.Chaux);
            BuildKit.Box("Linteau_Dore_B", parent, new Vector3(-43.34f, YE + 2.52f, ZA), new Vector3(0.08f, 0.24f, 2.2f), PalEtage2.BoisDore, 0f, false);
        }

        static void BuildWallX(Transform parent, string name, float z, float x0, float x1, float yBase, float height,
                               float thickness, Material mat, float innerZ, float yaw, Opening[] openings)
        {
            System.Array.Sort(openings, (a, b) => a.Center.CompareTo(b.Center));
            float cursor = x0;
            foreach (var op in openings)
            {
                float left = op.Center - op.Width * 0.5f;
                float right = op.Center + op.Width * 0.5f;
                if (left > cursor + 0.001f)
                    MeshKit.WBox(name + "_Segment", parent, new Vector3((cursor + left) * 0.5f, yBase + height * 0.5f, z), new Vector3(left - cursor, height, thickness), mat);
                if (op.Height < height)
                    MeshKit.WBox(name + "_Linteau_" + op.Id, parent, new Vector3(op.Center, yBase + (op.Height + height) * 0.5f, z), new Vector3(op.Width, height - op.Height, thickness), mat);
                AddDoorMarker(parent, op.Id, new Vector3(op.Center, yBase, innerZ), yaw, op.Width, op.Height, op.Target, op.Passable);
                if (op.Leaf)
                {
                    PorteSculptee(parent, new Vector3(op.Center, yBase, innerZ), yaw, op.Width - 0.1f, op.Height - 0.1f);
                    BuildKit.InvisibleWall("Blocage_" + op.Id, parent, new Vector3(op.Center, yBase + op.Height * 0.5f, innerZ), new Vector3(op.Width, op.Height, 0.1f));
                }
                cursor = right;
            }
            if (cursor < x1 - 0.001f)
                MeshKit.WBox(name + "_Segment", parent, new Vector3((cursor + x1) * 0.5f, yBase + height * 0.5f, z), new Vector3(x1 - cursor, height, thickness), mat);
        }

        static void BuildWallZ(Transform parent, string name, float x, float z0, float z1, float yBase, float height,
                               float thickness, Material mat, float innerX, float yaw, Opening[] openings)
        {
            System.Array.Sort(openings, (a, b) => a.Center.CompareTo(b.Center));
            float cursor = z0;
            foreach (var op in openings)
            {
                float left = op.Center - op.Width * 0.5f;
                float right = op.Center + op.Width * 0.5f;
                if (left > cursor + 0.001f)
                    MeshKit.WBox(name + "_Segment", parent, new Vector3(x, yBase + height * 0.5f, (cursor + left) * 0.5f), new Vector3(thickness, height, left - cursor), mat);
                if (op.Height < height)
                    MeshKit.WBox(name + "_Linteau_" + op.Id, parent, new Vector3(x, yBase + (op.Height + height) * 0.5f, op.Center), new Vector3(thickness, height - op.Height, op.Width), mat);
                AddDoorMarker(parent, op.Id, new Vector3(innerX, yBase, op.Center), yaw, op.Width, op.Height, op.Target, op.Passable);
                if (op.Leaf)
                {
                    PorteSculptee(parent, new Vector3(innerX, yBase, op.Center), yaw, op.Width - 0.1f, op.Height - 0.1f);
                    BuildKit.InvisibleWall("Blocage_" + op.Id, parent, new Vector3(innerX, yBase + op.Height * 0.5f, op.Center), new Vector3(0.1f, op.Height, op.Width));
                }
                cursor = right;
            }
            if (cursor < z1 - 0.001f)
                MeshKit.WBox(name + "_Segment", parent, new Vector3(x, yBase + height * 0.5f, (cursor + z1) * 0.5f), new Vector3(thickness, height, z1 - cursor), mat);
        }

        static void WainscotX(Transform parent, string name, float zFace, float x0, float x1, Opening[] openings)
        {
            System.Array.Sort(openings, (a, b) => a.Center.CompareTo(b.Center));
            float cursor = x0;
            foreach (var op in openings)
            {
                float left = Mathf.Max(cursor, op.Center - op.Width * 0.5f - 0.16f);
                if (left > cursor + 0.001f)
                    SegmentX(parent, name, zFace, cursor, left);
                cursor = Mathf.Max(cursor, Mathf.Min(x1, op.Center + op.Width * 0.5f + 0.16f));
            }
            if (cursor < x1 - 0.001f)
                SegmentX(parent, name, zFace, cursor, x1);
        }

        static void SegmentX(Transform parent, string name, float zFace, float a, float b)
        {
            if (b - a < 0.02f) return;
            BuildKit.Box(name + "_Lambris", parent, new Vector3((a + b) * 0.5f, YE + 0.425f, zFace), new Vector3(b - a, 0.85f, 0.06f), PalEtage2.BoisSculpte, 0f, false);
            BuildKit.Box(name + "_Chapiteau", parent, new Vector3((a + b) * 0.5f, YE + 0.88f, zFace), new Vector3(b - a, 0.06f, 0.08f), PalEtage2.BoisDore, 0f, false);
        }

        static void WainscotZ(Transform parent, string name, float xFace, float z0, float z1, Opening[] openings)
        {
            System.Array.Sort(openings, (a, b) => a.Center.CompareTo(b.Center));
            float cursor = z0;
            foreach (var op in openings)
            {
                float left = Mathf.Max(cursor, op.Center - op.Width * 0.5f - 0.16f);
                if (left > cursor + 0.001f)
                    SegmentZ(parent, name, xFace, cursor, left);
                cursor = Mathf.Max(cursor, Mathf.Min(z1, op.Center + op.Width * 0.5f + 0.16f));
            }
            if (cursor < z1 - 0.001f)
                SegmentZ(parent, name, xFace, cursor, z1);
        }

        static void SegmentZ(Transform parent, string name, float xFace, float a, float b)
        {
            if (b - a < 0.02f) return;
            BuildKit.Box(name + "_Lambris", parent, new Vector3(xFace, YE + 0.425f, (a + b) * 0.5f), new Vector3(0.06f, 0.85f, b - a), PalEtage2.BoisSculpte, 0f, false);
            BuildKit.Box(name + "_Chapiteau", parent, new Vector3(xFace, YE + 0.88f, (a + b) * 0.5f), new Vector3(0.08f, 0.06f, b - a), PalEtage2.BoisDore, 0f, false);
        }

        static void AddDoorMarker(Transform parent, string id, Vector3 pos, float yaw, float width, float height, string target, bool passable)
        {
            var go = new GameObject("DoorMarker_" + id);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = new Vector3(0f, yaw, 0f);
            var m = go.AddComponent<DoorMarker>();
            m.doorId = id;
            m.targetZone = target;
            m.width = width;
            m.height = height;
            m.passable = passable;
        }

        static void BuildBalustrades(Transform parent)
        {
            var g = BuildKit.Group("Balustrades_Z1", parent);
            // Anneau continu autour du vide central (x -53.95..-44.65, z 74..82).
            // Les portes G (bout ouest de la passerelle) et N3 (mur nord) ne traversent pas ce rail.
            Balustrade(g, new Vector3(-44.65f, YE, 82f), new Vector3(-53.95f, YE, 82f), 1.1f);
            Balustrade(g, new Vector3(-44.65f, YE, 74f), new Vector3(-53.95f, YE, 74f), 1.1f);
            Balustrade(g, new Vector3(-44.65f, YE, 74f), new Vector3(-44.65f, YE, 82f), 1.1f);
            Balustrade(g, new Vector3(-53.95f, YE, 74f), new Vector3(-53.95f, YE, 82f), 1.1f);

            BuildKit.InvisibleWall("Garde_Nord", g, new Vector3(-49.3f, YE + 0.55f, 82f), new Vector3(9.3f, 1.1f, 0.1f));
            BuildKit.InvisibleWall("Garde_Sud", g, new Vector3(-49.3f, YE + 0.55f, 74f), new Vector3(9.3f, 1.1f, 0.1f));
            BuildKit.InvisibleWall("Garde_Est", g, new Vector3(-44.65f, YE + 0.55f, ZA), new Vector3(0.1f, 1.1f, 8f));
            BuildKit.InvisibleWall("Garde_Ouest", g, new Vector3(-53.95f, YE + 0.55f, ZA), new Vector3(0.1f, 1.1f, 8f));
        }

        static void BuildArcadesHautes(Transform parent)
        {
            var g = BuildKit.Group("Arcades_Hautes_Z1", parent);
            for (int s = -1; s <= 1; s += 2)
            {
                float zArc = ZA + s * 3.75f;
                var piers = MeshKit.ArcadeWall(s > 0 ? "Arcades_Hautes_Nord" : "Arcades_Hautes_Sud", g, new Vector3(-44.9f, YE, zArc), 180f,
                                               8.8f, YC - YE, 0.4f, 6, 0.9f, 2.9f, 12f, PalEtage2.Chaux, PalEtage2.StucTreillis, 0.16f, false);
                foreach (float px in piers)
                    ColonnesJumelees(g, new Vector3(-44.9f - px, YE, zArc - s * 0.3f), 0f, 2.9f, 0.13f, PalEtage2.Marbre, 0.4f);
            }

            var est = MeshKit.ArcadeWall("Arcades_Hautes_Est", g, new Vector3(-44.9f, YE, ZS), -90f,
                                          7.5f, YC - YE, 0.4f, 3, 1.5f, 2.9f, 12f, PalEtage2.Chaux, PalEtage2.StucTreillis, 0.16f, false);
            foreach (float pz in est)
                ColonnesJumelees(g, new Vector3(-45.2f, YE, ZS + pz), 90f, 2.9f, 0.13f, PalEtage2.Marbre, 0.4f);

            var ouest = MeshKit.ArcadeWall("Arcades_Hautes_Ouest", g, new Vector3(-53.7f, YE, ZS), -90f,
                                            7.5f, YC - YE, 0.4f, 3, 1.5f, 2.9f, 12f, PalEtage2.Chaux, PalEtage2.StucTreillis, 0.16f, false);
            foreach (float pz in ouest)
                ColonnesJumelees(g, new Vector3(-53.4f, YE, ZS + pz), 90f, 2.9f, 0.13f, PalEtage2.Marbre, 0.4f);
        }

        static void BuildPlafonds(Transform parent)
        {
            var g = BuildKit.Group("Plafonds_Z1", parent);
            MeshKit.WBox("Plafond_Galerie_Nord", g, new Vector3(-49.3f, YC - 0.05f, 83.875f), new Vector3(12f, 0.2f, 4.25f), PalEtage2.PlafondLattes, 0f, false);
            MeshKit.WBox("Plafond_Galerie_Sud", g, new Vector3(-49.3f, YC - 0.05f, 72.125f), new Vector3(12f, 0.2f, 4.25f), PalEtage2.PlafondLattes, 0f, false);

            for (int s = -1; s <= 1; s += 2)
            {
                float zc = ZA + s * 5.875f;
                foreach (float x in new[] { -44f, -46f, -48f, -50f, -52f, -54f })
                    BuildKit.Box("Poutre_Galerie", g, new Vector3(x, 9.35f, zc), new Vector3(0.18f, 0.22f, 4.25f), PalEtage2.BoisSombre, 0f, false);
                BuildKit.Box("Moulure_Doree", g, new Vector3(-49.3f, 9.44f, ZA + s * 3.75f), new Vector3(8.8f, 0.12f, 0.1f), PalEtage2.BoisDore, 0f, false);
            }

            BuildKit.Box("Moulure_Doree_Est", g, new Vector3(-44.9f, 9.44f, ZA), new Vector3(0.1f, 0.12f, 7.5f), PalEtage2.BoisDore, 0f, false);
            // Moulure_Doree_Ouest supprimée : elle traçait une ligne dorée à la jonction du plafond
            // en lattes de la passerelle, donnant une impression de rupture

            BuildKit.Box("Plafond_Dore_Central", g, new Vector3(-49.3f, YC + 0.05f, ZA), new Vector3(12f, 0.1f, 7.5f), PalEtage2.PlafondDore, 0f, false);
            BuildKit.Box("Corniche_Nord", g, new Vector3(-49.3f, 9.5f, 81.75f), new Vector3(12f, 0.12f, 0.1f), PalEtage2.BoisDore, 0f, false);
            BuildKit.Box("Corniche_Sud", g, new Vector3(-49.3f, 9.5f, 74.25f), new Vector3(12f, 0.12f, 0.1f), PalEtage2.BoisDore, 0f, false);
            BuildKit.Box("Corniche_Est", g, new Vector3(-43.3f, 9.5f, ZA), new Vector3(0.1f, 0.12f, 7.9f), PalEtage2.BoisDore, 0f, false);
            BuildKit.Box("Corniche_Ouest", g, new Vector3(-55.3f, 9.5f, ZA), new Vector3(0.1f, 0.12f, 7.9f), PalEtage2.BoisDore, 0f, false);

            // Rallonges du plafond doré au-dessus de la loge et des couloirs de l'aile ouest/nord
            // (sinon on voit le ciel au-dessus de la mashrabiya et des couloirs de l'étage)
            MeshKit.WBox("Plafond_Dore_Ouest", g, new Vector3(-58.4f, YC + 0.05f, 82.225f), new Vector3(6.2f, 0.1f, 16.35f), PalEtage2.PlafondDore, 0f, false);
            MeshKit.WBox("Plafond_Dore_NordEst", g, new Vector3(-49.3f, YC + 0.05f, 88.2f), new Vector3(12f, 0.1f, 4.4f), PalEtage2.PlafondDore, 0f, false);

            // Passerelle ouest : plafond en bois comme le reste du tour (la bande au-dessus reste
            // cachée derrière, le lustre suspendu reste en place)
            MeshKit.WBox("Plafond_Passerelle_Ouest", g, new Vector3(-54.5f, YC - 0.05f, 78f), new Vector3(1.6f, 0.1f, 7.5f), PalEtage2.PlafondLattes, 0f, false);
            MeshKit.WBox("Plafond_Passerelle_Est", g, new Vector3(-44.1f, YC - 0.05f, 78f), new Vector3(1.6f, 0.1f, 7.5f), PalEtage2.PlafondLattes, 0f, false);

        }

        static void BuildFenetresHautes(Transform parent)
        {
            // Fenêtres hautes du mur ouest supprimées (n'existent pas dans la réalité) :
            // le mur reste plein, avec son lambris et sa frise, éclairé par les lanternes du couloir.
        }

        static void BuildEclairage(Transform parent)
        {
            var g = BuildKit.Group("Eclairage_Z1", parent);
            LanterneSuspendue(g, new Vector3(-48.8f, YC, ZA), 2.4f, 0.8f, 5f, 10f, true);

            foreach (float x in new[] { -46f, -52.5f })
                foreach (float z in new[] { 83.875f, 72.125f })
                    LustreDisque(g, new Vector3(x, 9.45f, z), 1f, 0.45f, 0.8f, 6f, false, PalEtage2.Noir);

            foreach (float x in new[] { -44.1f, -54.5f })
                LanterneSuspendue(g, new Vector3(x, YC, ZA), 2f, 0.6f, 3f, 5f, false);

            BuildKit.PointLight("Fill_Nord", g, new Vector3(-49.3f, 6f, 79.5f), new Color(1f, 0.86f, 0.68f), 0.7f, 8f);
            BuildKit.PointLight("Fill_Sud", g, new Vector3(-49.3f, 6f, 76.5f), new Color(1f, 0.86f, 0.68f), 0.7f, 8f);
        }

        static void BuildNicheZ8(Transform parent)
        {
            var g = BuildKit.Group("Niche_Z8", parent);
            MeshKit.WBox("Sol_Niche", g, new Vector3(-42.5f, YE - 0.1f, ZA), new Vector3(1.6f, 0.2f, 1.6f), PalEtage2.SolHex);
            MeshKit.WBox("Mur_Niche_Nord", g, new Vector3(-42.5f, YE + 1.5f, 78.9f), new Vector3(1.6f, 3f, 0.2f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Niche_Sud", g, new Vector3(-42.5f, YE + 1.5f, 77.1f), new Vector3(1.6f, 3f, 0.2f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Niche_Fond", g, new Vector3(-41.6f, YE + 1.5f, ZA), new Vector3(0.2f, 3f, 1.6f), PalEtage2.Stuc);
            BuildKit.Box("Plafond_Niche", g, new Vector3(-42.5f, YE + 3f, ZA), new Vector3(1.6f, 0.1f, 1.6f), PalEtage2.PlafondChambre, 0f, false);
            BuildKit.Cyl("Rosace_Niche", g, new Vector3(-42.5f, YE + 2.94f, ZA), 0.3f, 0.02f, PalEtage2.Laiton);
            BuildKit.PointLight("Lumiere_Niche", g, new Vector3(-42.3f, YE + 2.2f, ZA), new Color(1f, 0.82f, 0.58f), 1f, 4.5f);

            PorteSculptee(g, new Vector3(-41.68f, YE, ZA), 90f, 1.1f, 2.4f);
            BuildKit.InvisibleWall("Blocage_Z9", g, new Vector3(-41.68f, YE + 1.2f, ZA), new Vector3(0.1f, 2.4f, 1.1f));
            AddDoorMarker(g, "Z9", new Vector3(-41.68f, YE, ZA), 90f, 1.1f, 2.4f, "Z9", false);
        }

        static void BuildEcranG(Transform parent)
        {
            var g = BuildKit.Group("Ecran_G", parent);
            const float w = 4f;      // ouverture z 76..80
            const float h = 3.2f;    // YE..YE+3.2
            const float xFront = -55.28f;
            const float xBack = -58.9f;   // la loge est une vraie boîte de 3,6 m de profondeur (f164-181)

            float xm = (xFront + xBack) * 0.5f;
            // Sol de la boîte ; plafond = claire-voie quadrillée sur panneaux lumineux (photo de la visite)
            BuildKit.Box("Sol_Niche", g, new Vector3(xm, YE - 0.03f, ZA), new Vector3(xBack - xFront, 0.06f, w), PalEtage2.BoisSombre, 0f, false);
            Tapis(g, new Vector3(xm, YE, ZA), 0f, 3.2f, 1.4f);
            float yLat = YE + h;
            BuildKit.Box("Panneau_Lumineux", g, new Vector3(xm, yLat, ZA), new Vector3(3.5f, 0.03f, 3.8f), PalEtage2.PlafondLumineux, 0f, false);
            for (float gx = -1.75f; gx <= 1.76f; gx += 0.35f)
                BuildKit.Box("Barre_Plafond_V", g, new Vector3(xm + gx, yLat - 0.03f, ZA), new Vector3(0.05f, 0.05f, 3.8f), PalEtage2.BoisSombre, 0f, false);
            for (float gz = -1.75f; gz <= 1.76f; gz += 0.35f)
                BuildKit.Box("Barre_Plafond_H", g, new Vector3(xm, yLat - 0.03f, ZA + gz), new Vector3(3.5f, 0.05f, 0.05f), PalEtage2.BoisSombre, 0f, false);
            foreach (float rx in new[] { -1.85f, 1.85f })
                BuildKit.Box("Cadre_Plafond_Loge", g, new Vector3(xm + rx, yLat + 0.04f, ZA), new Vector3(0.16f, 0.1f, 4.1f), PalEtage2.BoisSombre, 0f, false);
            foreach (float rz in new[] { -1.95f, 1.95f })
                BuildKit.Box("Cadre_Plafond_Loge", g, new Vector3(xm, yLat + 0.04f, ZA + rz), new Vector3(3.86f, 0.1f, 0.16f), PalEtage2.BoisSombre, 0f, false);
            foreach (float lx in new[] { -0.9f, 0.9f })
                BuildKit.PointLight("Lumiere_Plafond_Loge", g, new Vector3(xm + lx, YE + 2.7f, ZA), new Color(1f, 0.55f, 0.3f), 0.55f, 4.5f);

            // Côté patio (ouest) : balustrade ajourée sur le vide (f175-181) + fond sombre en attendant Z5
            var bp = BuildKit.Group("Balustrade_Patio_Loge", g, new Vector3(xBack, YE, ZA), new Vector3(0f, 90f, 0f));
            BuildKit.Box("Allege_Patio", bp, new Vector3(0f, 0.475f, 0f), new Vector3(w, 0.95f, 0.08f), PalEtage2.BoisRouge, 0f, true);
            for (int b = 0; b < 12; b++)
                BuildKit.Cyl("Balustre_Patio", bp, new Vector3(-w * 0.5f + (b + 0.5f) * (w / 12f), 0.5f, 0f), 0.018f, 0.85f, PalEtage2.BoisTourne);
            BuildKit.Box("Traverse_Patio", bp, new Vector3(0f, 0.95f, 0f), new Vector3(w, 0.08f, 0.08f), PalEtage2.BoisRouge, 0f, false);
            Treillage(bp, new Vector3(0f, 1.65f, 0f), w - 0.02f, 1.1f, 0.016f, 0.105f, PalEtage2.BoisRouge);
            BuildKit.Box("Lisse_Patio", bp, new Vector3(0f, 2.24f, 0f), new Vector3(w, 0.08f, 0.1f), PalEtage2.BoisRouge, 0f, false);
            BuildKit.InvisibleWall("Garde_Patio_Loge", g, new Vector3(xBack, YE + 1.2f, ZA), new Vector3(0.1f, 2.4f, w));
            // Fond sombre supprimé : la balustrade ouest ouvre désormais sur le vrai passage du tour (visite)
            MeshKit.WBox("Retour_Haut_Patio", g, new Vector3(xBack, YE + 2.75f, ZA), new Vector3(0.1f, 0.95f, 4.1f), PalEtage2.BoisSombre, 0f, true);
            foreach (float z in new[] { 77f, 79f })
                BuildKit.PointLight("Lueur_Patio_Loge", g, new Vector3(-59.15f, YE + 1.5f, z), new Color(1f, 0.42f, 0.18f), 0.55f, 3f);

            // Fronton moucharabieh en plan YZ, face vers +X (la coursive)
            var f = BuildKit.Group("Moucharabieh", g, new Vector3(xFront, YE, ZA), new Vector3(0f, -90f, 0f));
            float[] bays = { -1.5f, -0.5f, 0.5f, 1.5f };

            // Cadre extérieur
            BuildKit.Box("Rail_Bas", f, new Vector3(0f, 0.05f, 0f), new Vector3(w, 0.1f, 0.12f), PalEtage2.BoisRouge, 0f, false);
            BuildKit.Box("Traverse_Rail", f, new Vector3(0f, 0.95f, 0f), new Vector3(w, 0.1f, 0.1f), PalEtage2.BoisRouge, 0f, false);
            BuildKit.Box("Lisse_Doree", f, new Vector3(0f, 1.02f, -0.01f), new Vector3(w, 0.04f, 0.12f), PalEtage2.BoisDore, 0f, false);
            BuildKit.Box("Traverse_Arcs", f, new Vector3(0f, 1.92f, 0f), new Vector3(w, 0.08f, 0.1f), PalEtage2.BoisRouge, 0f, false);
            for (int s = -1; s <= 1; s += 2)
                BuildKit.Box("Poteau_Exterieur", f, new Vector3(s * (w * 0.5f - 0.05f), h * 0.5f, 0f), new Vector3(0.1f, h, 0.12f), PalEtage2.BoisRouge, 0f, false);
            foreach (float mx in new[] { -1f, 0f, 1f })
            {
                BuildKit.Box("Montant", f, new Vector3(mx, 1f, 0f), new Vector3(0.16f, 2f, 0.12f), PalEtage2.BoisRouge, 0f, false);
                for (int s = -1; s <= 1; s += 2)
                {
                    BuildKit.Cyl("Colonnette", f, new Vector3(mx + s * 0.09f, 1.5f, -0.07f), 0.022f, 0.9f, PalEtage2.BoisTourne);
                    BuildKit.Sph("Noeud_Colonnette", f, new Vector3(mx + s * 0.09f, 1.35f, -0.07f), Vector3.one * 0.05f, PalEtage2.BoisTourne);
                }

                // Panneau ciselé en léger relief sur le montant (frames 166-168)
                BuildKit.BoxE("Panneau_Montant", f, new Vector3(mx, 1.02f, -0.075f), new Vector3(0.09f, 1.72f, 0.015f), PalEtage2.BoisSculpte, Vector3.zero, false);
                BuildKit.BoxE("Pointe_Montant", f, new Vector3(mx, 1.93f, -0.075f), new Vector3(0.07f, 0.07f, 0.015f), PalEtage2.BoisDore, new Vector3(0f, 0f, 45f), false);
            }

            // Tympan ciselé doré au-dessus de chaque arc + frise peinte sombre (frames 165-169)
            BuildKit.Box("Frise_Peinte", f, new Vector3(0f, 2.3f, 0.02f), new Vector3(w, 0.68f, 0.08f), PalEtage2.BoisSombre, 0f, false);
            foreach (float bx in bays)
            {
                if (Mathf.Approximately(bx, -1.5f)) continue; // baie de porte : pas de balustrade
                BuildKit.Arch("Fronton_Travee", f, new Vector3(bx, 2.06f, -0.03f), 0f, 0.5f, 0.2f, 0.02f, 0.05f, PalEtage2.BoisDore, 20f, 10, false);
                BuildKit.BoxE("Rosette_Travee", f, new Vector3(bx, 2.3f, -0.03f), new Vector3(0.15f, 0.15f, 0.02f), PalEtage2.BoisDore, new Vector3(0f, 0f, 45f), false);
                for (int s = -1; s <= 1; s += 2)
                    BuildKit.Sph("Console_Travee", f, new Vector3(bx + s * 0.33f, 2.16f, -0.03f), Vector3.one * 0.055f, PalEtage2.BoisDore);
            }
            for (int i = 0; i < 3; i++)
                BuildKit.BoxE("Medaillon_Intercalaire", f, new Vector3(-1f + i, 2.3f, -0.03f), new Vector3(0.18f, 0.18f, 0.02f), PalEtage2.BoisDore, new Vector3(0f, 0f, 45f), false);
            BuildKit.Box("Corniche_Frise", f, new Vector3(0f, 2.68f, 0f), new Vector3(w + 0.1f, 0.08f, 0.14f), PalEtage2.BoisDore, 0f, false);

            // Fenestrelles hautes (vitraux bleus)
            BuildKit.Box("Bande_Fenestrelles", f, new Vector3(0f, 2.92f, 0.02f), new Vector3(w, 0.44f, 0.06f), PalEtage2.BoisSombre, 0f, false);
            for (int i = 0; i < 7; i++)
            {
                float fx = -1.65f + i * 0.55f;
                BuildKit.Box("Fenestrelle", f, new Vector3(fx, 2.92f, -0.02f), new Vector3(0.34f, 0.3f, 0.03f), PalEtage2.Vitrail, 0f, false);
                BuildKit.Box("Croisillon_V", f, new Vector3(fx, 2.92f, -0.04f), new Vector3(0.03f, 0.3f, 0.02f), PalEtage2.BoisRouge, 0f, false);
                BuildKit.Box("Croisillon_H", f, new Vector3(fx, 2.92f, -0.04f), new Vector3(0.34f, 0.03f, 0.02f), PalEtage2.BoisRouge, 0f, false);
            }
            BuildKit.Box("Corniche_Haute", f, new Vector3(0f, 3.16f, 0f), new Vector3(w + 0.1f, 0.08f, 0.16f), PalEtage2.BoisDore, 0f, false);

            // Les 4 travées : arcs en fer à cheval + balustres tournés + mashrabiya fin en losange (frames 166-171)
            foreach (float bx in bays)
            {
                bool baieBleue = Mathf.Approximately(bx, -0.5f); // jour bleu du patio derrière une baie (frame 171)

                BuildKit.Arch("Arc_Travee", f, new Vector3(bx, 1.0f, 0.02f), 0f, 0.78f, 0.02f, 0.06f, 0.06f, PalEtage2.BoisRouge, 30f, 12, false);

                for (int i = 0; i < 7; i++)
                {
                    float px = bx - 0.3f + i * 0.1f;
                    BuildKit.Cyl("Balustre_Bas", f, new Vector3(px, 0.5f, 0.02f), 0.016f, 0.8f, PalEtage2.BoisTourne);
                    BuildKit.Cyl("Collerette_Basse", f, new Vector3(px, 0.32f, 0.02f), 0.025f, 0.025f, PalEtage2.BoisTourne);
                    BuildKit.Cyl("Collerette_Haute", f, new Vector3(px, 0.66f, 0.02f), 0.025f, 0.025f, PalEtage2.BoisTourne);
                    BuildKit.Sph("Noeud_Balustre", f, new Vector3(px, 0.49f, 0.02f), Vector3.one * 0.042f, PalEtage2.BoisTourne);
                }

                Treillage(f, new Vector3(bx, 1.44f, 0.06f), 0.74f, 0.8f, 0.018f, 0.095f, PalEtage2.BoisRouge);
                BuildKit.Box("Vitre_Fond_Travee", f, new Vector3(bx, 1.44f, 0.12f), new Vector3(0.74f, 0.8f, 0.02f),
                             baieBleue ? PalEtage2.VerreBleuPale : PalEtage2.VitreJour, 0f, false);
            }

            // Baie de porte sud (z -1.5) du fronton : entrée du couloir Z3 (frames 169-171).
            // Passage libre entre le poteau d'angle sud et le montant nord ; pas de vantail flottant.
            {
                // Linteau au-dessus de la porte
                BuildKit.Box("Linteau_Portail", f, new Vector3(-1.5f, 2.16f, 0.02f), new Vector3(0.94f, 0.32f, 0.1f), PalEtage2.BoisRouge, 0f, false);
                BuildKit.Box("Linteau_Dore_Portail", f, new Vector3(-1.5f, 2.34f, 0.02f), new Vector3(1f, 0.06f, 0.12f), PalEtage2.BoisDore, 0f, false);
                BuildKit.Arch("Fronton_Travee_Portail", f, new Vector3(-1.5f, 2.06f, -0.03f), 0f, 0.5f, 0.2f, 0.02f, 0.05f, PalEtage2.BoisDore, 20f, 10, false);
            }

            // Côté sud : écran festonné continu en bois rouge, identique aux autres côtés (visite —
            // pas un mur) ; le mur plein Fond_Loge_Sud et la claustra intérieure sont supprimés.
            {
                var sud = BuildKit.Group("Ecran_Sud_Loge", g, new Vector3(xBack, YE, ZA - w * 0.5f), Vector3.zero);
                foreach (float px in new[] { 0f, 1.2f, 2.4f, 3.56f })
                    MeshKit.WBox("Pilastre_Sud", sud, new Vector3(px, 1.55f, 0f), new Vector3(0.12f, 3.1f, 0.1f), PalEtage2.BoisRouge);
                BuildKit.Box("Poteau_Coin_Sud", sud, new Vector3(0f, 1.45f, 0f), new Vector3(0.18f, 2.9f, 0.18f), PalEtage2.BoisRouge, 0f, false);
                float[] sudC = { 0.6f, 1.8f, 2.98f };
                float[] sudW = { 1.2f, 1.2f, 1.16f };
                for (int i = 0; i < 3; i++)
                {
                    float cx = sudC[i], cw = sudW[i];
                    BuildKit.Box("Allege_Sud", sud, new Vector3(cx, 0.475f, 0f), new Vector3(cw - 0.05f, 0.95f, 0.08f), PalEtage2.BoisRouge, 0f, true);
                    for (int b = 0; b < 8; b++)
                        BuildKit.Cyl("Balustre_Sud", sud, new Vector3(cx - (cw - 0.12f) * 0.5f + (b + 0.5f) * ((cw - 0.12f) / 8f), 0.5f, 0f), 0.018f, 0.85f, PalEtage2.BoisTourne);
                    BuildKit.Arch("Arc_Sud", sud, new Vector3(cx, 1.0f, 0f), 0f, cw - 0.16f, 0.02f, 0.05f, 0.05f, PalEtage2.BoisRouge, 30f, 14, false);
                    Treillage(sud, new Vector3(cx, 1.85f, 0f), cw, 1.0f, 0.016f, 0.105f, PalEtage2.BoisRouge);
                    BuildKit.Box("Lisse_Sud", sud, new Vector3(cx, 2.66f, 0f), new Vector3(cw + 0.08f, 0.08f, 0.1f), PalEtage2.BoisRouge, 0f, false);
                }
                BuildKit.InvisibleWall("Garde_Sud_Loge", g, new Vector3(xm, YE + 1.3f, ZA - 2f), new Vector3(3.65f, 2.6f, 0.1f));
            }

            // Lueur rouge du cèdre qui déborde sur la coursive (frames 168-170)
            for (int s = -1; s <= 1; s += 2)
                BuildKit.PointLight("Lueur_Rouge_Coursive", g, new Vector3(-54.8f, YE + 0.9f, ZA + s * 1.4f), new Color(1f, 0.32f, 0.2f), 0.22f, 2f);

            // Trompe-l'œil supprimé : le tour ouest est maintenant un vrai passage autour de la loge
            BuildKit.PointLight("Lumiere_Loge", g, new Vector3(-57.3f, YE + 2.2f, ZA), new Color(1f, 0.75f, 0.5f), 0.55f, 4f);

            // Blocage de l'ouverture G : les baies à mashrabiya sont fermées, la baie de porte reste libre
            BuildKit.InvisibleWall("Blocage_G", g, new Vector3(xFront, YE + 2.15f, ZA + 0.5f), new Vector3(0.1f, 2.3f, 2.8f));
            BuildKit.InvisibleWall("Blocage_G_Sud_Haut", g, new Vector3(xFront, YE + 2.9f, ZA - 1.49f), new Vector3(0.1f, 1f, 1.1f));
            BuildKit.PointLight("Lueur_Caisson", g, new Vector3(-55.6f, YE + 1.4f, ZA), new Color(1f, 0.55f, 0.25f), 0.3f, 2.2f);
            LanterneMurale(g, new Vector3(-55.28f, YE + 2.2f, 75.9f), -90f, 0.6f, 5f);
        }

        // Treillis en losange dans le plan XY local, barres découpées au rectangle
        static void Treillage(Transform parent, Vector3 center, float w, float h, float bar, float pitch, Material mat)
        {
            float halfW = w * 0.5f, halfH = h * 0.5f;
            for (int d = 0; d < 2; d++)
            {
                float s = d == 0 ? 1f : -1f;
                for (float off = -halfW - halfH; off <= halfW + halfH; off += pitch)
                {
                    float yA = s * (-halfW - off);
                    float yB = s * (halfW - off);
                    float y0 = Mathf.Max(-halfH, Mathf.Min(yA, yB));
                    float y1 = Mathf.Min(halfH, Mathf.Max(yA, yB));
                    if (y1 - y0 < 0.03f) continue;
                    float yc = (y0 + y1) * 0.5f;
                    float xc = off + s * yc;
                    BuildKit.BoxE("Barreau_Treillis", parent,
                                  new Vector3(center.x + xc, center.y + yc, center.z),
                                  new Vector3((y1 - y0) * 1.4142f, bar, bar), mat,
                                  new Vector3(0f, 0f, s * 45f), false);
                }
            }
        }

        static void BuildEscalierNord(Transform parent)
        {
            var g = BuildKit.Group("Escalier_Nord", parent);
            MeshKit.WBox("Sol_Cage_Nord", g, new Vector3(-50.95f, YE - 0.1f, 86.6f), new Vector3(1.6f, 0.2f, 1.2f), PalEtage2.MarbreRose);
            MeshKit.WBox("Mur_Cage_Nord_Ouest", g, new Vector3(-51.75f, YE + 1.4f, 86.6f), new Vector3(0.3f, 2.8f, 1.2f), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Cage_Nord_Est", g, new Vector3(-50.15f, YE + 1.4f, 86.6f), new Vector3(0.3f, 2.8f, 1.2f), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Cage_Nord_Fond", g, new Vector3(-50.95f, YE + 1.4f, 87.3f), new Vector3(1.6f, 2.8f, 0.2f), PalEtage2.Chaux);
            BuildKit.Box("Plafond_Cage_Nord", g, new Vector3(-50.95f, YE + 2.8f, 86.6f), new Vector3(1.6f, 0.2f, 1.2f), PalEtage2.Chaux, 0f, false);
            LanterneMurale(g, new Vector3(-50.95f, YE + 2.2f, 87.15f), 0f, 0.7f, 4f);
        }

        // =====================================================================  Z3 : LE TOUR DE LA LOGE (f456-f464)
        /// <summary>
        /// D'après la visite, la loge du fronton Ecran_G est un bloc de bois libre posé sur la galerie :
        /// on en fait le tour complet par le nord (façade à arcs f456), l'ouest (balustrade f175-181)
        /// et le sud. Le mur ouest est reculé derrière la loge avec sa frise peinte et ses deux portes ;
        /// au nord-ouest, la claustra à baies (f456/P05) ferme le futur patio Z5 et la branche nord
        /// mène à la porte brune de Z4 (f464). Sol hexagonal, lumière orangée.
        /// </summary>
        static void BuildZ3(Transform parent)
        {
            var g = BuildKit.Group("Couloir_Z3", parent);

            // ---- Sols hexagonaux : loge, tour complète (passages ouest/nord/sud autour de la loge), branche est ----
            MeshKit.WBox("Sol_Z3_Loge", g, new Vector3(-57.09f, YE + 0.004f, ZA), new Vector3(3.6f, 0.008f, 3.9f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Z3_Passage_Ouest", g, new Vector3(-60.2f, YE - 0.1f, 78f), new Vector3(2.6f, 0.2f, 7.5f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Z3_Passage_Nord", g, new Vector3(-57.1f, YE - 0.1f, 80.875f), new Vector3(3.6f, 0.2f, 1.75f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Z3_Passage_Sud", g, new Vector3(-57.1f, YE - 0.1f, 75.125f), new Vector3(3.6f, 0.2f, 1.75f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Z3_Leg_Est", g, new Vector3(-53.05f, YE - 0.1f, 89.2f), new Vector3(16.5f, 0.2f, 1.6f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Z3_Vestibule", g, new Vector3(-45.7f, YE - 0.1f, 87.3f), new Vector3(1.8f, 0.2f, 2.2f), PalEtage2.SolHex);

            // ---- Façade nord de la loge : écran continu à arcs festonnés vu du passage (f456) ----
            // pilastres à x -58,9 / -57,7 / -56,5 / -55,34 ; l'écran va du coin ouest jusqu'au fronton,
            // sans aucune ouverture (l'entrée de la loge = la baie de porte sud du fronton, côté passerelle).
            var fac = BuildKit.Group("Facade_Loge_Z3", g, new Vector3(-58.9f, YE, 80f), Vector3.zero);
            foreach (float px in new[] { 0f, 1.2f, 2.4f, 3.56f })
                MeshKit.WBox("Pilastre_Facade", fac, new Vector3(px, 1.55f, 0f), new Vector3(0.12f, 3.1f, 0.1f), PalEtage2.BoisRouge);
            BuildKit.Box("Poteau_Coin_Loge", fac, new Vector3(0f, 1.45f, 0f), new Vector3(0.18f, 2.9f, 0.18f), PalEtage2.BoisRouge, 0f, false);
            BuildKit.Box("Linteau_Facade", fac, new Vector3(2.98f, 2.16f, 0f), new Vector3(1.2f, 0.32f, 0.1f), PalEtage2.BoisRouge, 0f, false);
            BuildKit.Box("Linteau_Dore_Facade", fac, new Vector3(2.98f, 2.34f, 0f), new Vector3(1.26f, 0.06f, 0.12f), PalEtage2.BoisDore, 0f, false);
            // Écran continu sans ouverture (visite) : trois baies festonnées qui se suivent du coin ouest
            // jusqu'au fronton ; l'entrée de la loge se fait uniquement par la baie de porte sud du fronton.
            float[] bayC = { 0.6f, 1.8f, 2.98f };
            float[] bayW = { 1.2f, 1.2f, 1.16f };
            for (int i = 0; i < 3; i++)
            {
                float cx = bayC[i], cw = bayW[i];
                BuildKit.Box("Allege_Facade", fac, new Vector3(cx, 0.475f, 0f), new Vector3(cw - 0.05f, 0.95f, 0.08f), PalEtage2.BoisRouge, 0f, true);
                for (int b = 0; b < 8; b++)
                    BuildKit.Cyl("Balustre_Facade", fac, new Vector3(cx - (cw - 0.12f) * 0.5f + (b + 0.5f) * ((cw - 0.12f) / 8f), 0.5f, 0f), 0.018f, 0.85f, PalEtage2.BoisTourne);
                BuildKit.Arch("Arc_Facade", fac, new Vector3(cx, 1.0f, 0f), 0f, cw - 0.16f, 0.02f, 0.05f, 0.05f, PalEtage2.BoisRouge, 30f, 14, false);
                Treillage(fac, new Vector3(cx, 1.85f, 0f), cw, 1.0f, 0.016f, 0.105f, PalEtage2.BoisRouge);
                BuildKit.Box("Lisse_Facade", fac, new Vector3(cx, 2.66f, 0f), new Vector3(cw + 0.08f, 0.08f, 0.1f), PalEtage2.BoisRouge, 0f, false);
            }
            BuildKit.InvisibleWall("Garde_Facade_Loge", g, new Vector3(-57.125f, YE + 1.3f, 80f), new Vector3(3.65f, 2.6f, 0.1f));
            BuildKit.InvisibleWall("Blocage_Facade_Haut", g, new Vector3(-56.1f, YE + 2.9f, 80f), new Vector3(1f, 1.2f, 0.1f));

            // ---- Murs blancs de la tour ouest ----
            MeshKit.WBox("Mur_Z3_LegOuest_Nord", g, new Vector3(-57.1f, YE + 2.84f, 81.8f), new Vector3(3.6f, 5.68f, 0.2f), PalEtage2.Chaux);
            // Fermeture de l'ancienne branche nord (zone verte de la photo) : mur plein au fond du
            // couloir, de x -61,5 (mur ouest) à x -58,9 (mur de droite) — aucune ouverture derrière.
            MeshKit.WBox("Mur_Fond_Aile_Nord", g, new Vector3(-60.2f, YE + 2.84f, 81.8f), new Vector3(2.6f, 5.68f, 0.2f), PalEtage2.Chaux);
            // Cloisons de scellement de l'ancienne branche (invisibles depuis les couloirs)
            MeshKit.WBox("Mur_Fermeture_Aile_Est", g, new Vector3(-58.9f, YE + 2.84f, 85.05f), new Vector3(0.2f, 5.68f, 6.5f), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Fermeture_Aile_Nord", g, new Vector3(-60.2f, YE + 2.84f, 88.4f), new Vector3(2.6f, 5.68f, 0.2f), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Fermeture_Aile_Nord2", g, new Vector3(-57.3f, YE + 2.84f, 88.4f), new Vector3(3.2f, 5.68f, 0.2f), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Z3_LegEst_Sud", g, new Vector3(-51.15f, YE + 2.84f, 88.4f), new Vector3(9.1f, 5.68f, 0.2f), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Z3_Est", g, new Vector3(-44.9f, YE + 2.84f, 88.1f), new Vector3(0.2f, 5.68f, 3.8f), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Z3_Vestibule_Ouest", g, new Vector3(-46.5f, YE + 2.84f, 87.3f), new Vector3(0.2f, 5.68f, 2.2f), PalEtage2.Chaux);

            // Mur nord : porte brune vers Z4 au fond du couloir (f464) —
            // vantail + blocage temporaires jusqu'à la construction de Z4 (étape 6)
            BuildWallX(g, "Mur_Z3_Nord", 90f, -61.5f, -44.8f, YE, 5.68f, 0.2f, PalEtage2.Chaux, 89.8f, 0f,
                       new[] { new Opening(-45.6f, 1.4f, 2.4f, "Z3_Z4", "Z4", true, true) });

            // ---- Côté ouest du couloir : fermé par le mur ouest prolongé jusqu'au nord ----
            // (le claustra provisoire — mur sombre + baies à treillage + arcs — est supprimé)

            // ---- Grande porte double en bois sombre, fermée, posée contre le mur du fond ----
            // (moitié droite du mur, près du mur de droite — photo réelle ; purement décorative)
            // Design détaillé : corniche à gradins, socle, montants moulurés, panneaux en creux
            // à cadre, clous décoratifs et poignées en fer.
            var pd = BuildKit.Group("Porte_Double_Fond_Ouest", g, new Vector3(-61.28f, YE, 81.1f), Vector3.zero);
            MeshKit.WBox("Corps_PorteFond", pd, new Vector3(0.08f, 1.15f, 0f), new Vector3(0.7f, 2.3f, 1.35f), PalEtage2.BoisSombre);
            MeshKit.WBox("Socle_PorteFond", pd, new Vector3(0.09f, 0.06f, 0f), new Vector3(0.68f, 0.12f, 1.47f), PalEtage2.BoisSombre);
            MeshKit.WBox("Corniche1_PorteFond", pd, new Vector3(0.09f, 2.4f, 0f), new Vector3(0.68f, 0.07f, 1.47f), PalEtage2.BoisSombre);
            MeshKit.WBox("Corniche2_PorteFond", pd, new Vector3(0.05f, 2.46f, 0f), new Vector3(0.76f, 0.06f, 1.55f), PalEtage2.BoisSombre);
            MeshKit.WBox("Montant_G_PorteFond", pd, new Vector3(0.4f, 1.15f, -0.665f), new Vector3(0.06f, 2.3f, 0.09f), PalEtage2.BoisSombre);
            MeshKit.WBox("Montant_D_PorteFond", pd, new Vector3(0.4f, 1.15f, 0.665f), new Vector3(0.06f, 2.3f, 0.09f), PalEtage2.BoisSombre);
            MeshKit.WBox("Montant_C_PorteFond", pd, new Vector3(0.4f, 1.15f, 0f), new Vector3(0.06f, 2.3f, 0.05f), PalEtage2.BoisSombre);
            MeshKit.WBox("Traverse_PorteFond", pd, new Vector3(0.4f, 2.13f, 0f), new Vector3(0.06f, 0.08f, 1.42f), PalEtage2.BoisSombre);
            for (int v = -1; v <= 1; v += 2)
            {
                float zv = v * 0.32f;
                MeshKit.WBox("Vantail_PorteFond", pd, new Vector3(0.37f, 1.13f, zv), new Vector3(0.12f, 2.26f, 0.6f), PalEtage2.BoisSombre);
                MeshKit.WBox("Fond_Panneau_Haut", pd, new Vector3(0.43f, 1.6f, zv), new Vector3(0.02f, 0.8f, 0.52f), PalEtage2.BoisSombre);
                MeshKit.WBox("Panneau_Haut_PorteFond", pd, new Vector3(0.455f, 1.6f, zv), new Vector3(0.03f, 0.72f, 0.42f), PalEtage2.BoisSculpte);
                MeshKit.WBox("Fond_Panneau_Bas", pd, new Vector3(0.43f, 0.72f, zv), new Vector3(0.02f, 0.72f, 0.52f), PalEtage2.BoisSombre);
                MeshKit.WBox("Panneau_Bas_PorteFond", pd, new Vector3(0.455f, 0.72f, zv), new Vector3(0.03f, 0.62f, 0.42f), PalEtage2.BoisSculpte);
                for (int c = 0; c < 5; c++)
                {
                    float cy = 0.32f + c * 0.4f;
                    BuildKit.Cyl("Clou_PorteFond", pd, new Vector3(0.42f, cy, zv - v * 0.27f), 0.012f, 0.02f, PalEtage2.Noir);
                    BuildKit.Cyl("Clou_PorteFond", pd, new Vector3(0.42f, cy, zv + v * 0.27f), 0.012f, 0.02f, PalEtage2.Noir);
                }
                BuildKit.Cyl("Poignee_PorteFond", pd, new Vector3(0.48f, 1.05f, zv - v * 0.055f), 0.014f, 0.13f, PalEtage2.Noir);
            }

            // ---- Plafonds, lanternes et lumière orangée du couloir ----
            MeshKit.WBox("Plafond_Tour_Ouest", g, new Vector3(-58.4f, YC - 0.05f, 78f), new Vector3(6.2f, 0.1f, 7.5f), PalEtage2.PlafondLattes, 0f, false);
            MeshKit.WBox("Plafond_Z3_LegEst", g, new Vector3(-52.95f, YC - 0.05f, 89.3f), new Vector3(16.7f, 0.1f, 2.2f), PalEtage2.PlafondLattes, 0f, false);
            MeshKit.WBox("Plafond_Z3_Vestibule", g, new Vector3(-45.7f, YC - 0.05f, 87.2f), new Vector3(2f, 0.1f, 2.4f), PalEtage2.PlafondLattes, 0f, false);

            LanterneMurale(g, new Vector3(-57.5f, YE + 2.2f, 81.68f), 0f, 0.35f, 3f);
            LanterneMurale(g, new Vector3(-52.5f, YE + 2.2f, 89.88f), 0f, 0.35f, 3f);
            LanterneMurale(g, new Vector3(-48.6f, YE + 2.2f, 89.88f), 0f, 0.35f, 3f);
            BuildKit.PointLight("Lumiere_Z3_Ouest", g, new Vector3(-58f, YE + 2.4f, 80.9f), new Color(1f, 0.8f, 0.55f), 0.5f, 4.5f);
            BuildKit.PointLight("Lumiere_Z3_Sud", g, new Vector3(-57f, YE + 2.4f, 75.1f), new Color(1f, 0.8f, 0.55f), 0.45f, 4f);
            BuildKit.PointLight("Lumiere_Z3_Est", g, new Vector3(-50.5f, YE + 2.4f, 89.2f), new Color(1f, 0.8f, 0.55f), 0.5f, 5f);

            var marker = new GameObject("Marker_Z03");
            marker.transform.SetParent(g, false);
            marker.transform.localPosition = new Vector3(-51f, YE, 89.2f);
        }

        static void BuildGameplay(Transform parent)
        {
            var g = BuildKit.Group("Gameplay_Z1", parent);
            var spawnNord = new Vector3(-50.95f, YE + 0.05f, 84.8f);
            BuildKit.Spawn(g, spawnNord, 180f, "FromHall");
            BuildKit.Spawn(g, new Vector3(-50.95f, YE + 0.05f, 71.2f), 0f, "FromHallSud");
            BuildKit.CreatePlayer(spawnNord, 180f);
            BuildKit.Transition(g, new Vector3(-50.95f, YE + 1.2f, 86.6f), new Vector3(1.2f, 2.4f, 0.6f), "02_Hall_Entree", "FromEtage");
            BuildKit.Info(g, new Vector3(-49.3f, YE + 1.2f, 83f), new Vector3(2f, 2.2f, 1.5f), "La galerie haute",
                "Depuis cette coursive bordée de balustrades en bois tourné, le visiteur domine la grande nef du rez-de-chaussée. " +
                "Les arcs outrepassés, les colonnettes de marbre et le plafond doré prolongent le décor arabo-andalou du hall.");

            var marker = new GameObject("Marker_Z01");
            marker.transform.SetParent(g, false);
            marker.transform.localPosition = new Vector3(-49.3f, YE, ZA);
        }

        static void Balustrade(Transform parent, Vector3 a, Vector3 b, float height = 1.1f)
        {
            var g = BuildKit.Group("Balustrade", parent, a);
            Vector3 d = b - a;
            float len = d.magnitude;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            g.localEulerAngles = new Vector3(0f, yaw, 0f);
            BuildKit.Box("Main_Courante", g, new Vector3(0f, height, len * 0.5f), new Vector3(0.1f, 0.07f, len), PalEtage2.BoisTourne, 0f, false);
            BuildKit.Box("Lisse_Basse", g, new Vector3(0f, 0.06f, len * 0.5f), new Vector3(0.08f, 0.08f, len), PalEtage2.BoisTourne, 0f, false);
            BuildKit.Box("Lisse_Mediane", g, new Vector3(0f, height * 0.62f, len * 0.5f), new Vector3(0.06f, 0.05f, len), PalEtage2.BoisTourne, 0f, false);
            int n = Mathf.Max(2, Mathf.RoundToInt(len / 0.11f));
            for (int i = 0; i <= n; i++)
            {
                float z = len * i / n;
                BuildKit.Cyl("Balustre", g, new Vector3(0f, height * 0.33f, z), 0.022f, height * 0.54f, PalEtage2.BoisTourne);
                BuildKit.Cyl("Balustre_Haut", g, new Vector3(0f, height * 0.81f, z), 0.018f, height * 0.36f, PalEtage2.BoisTourne);
            }
        }

        static void ColonnesJumelees(Transform parent, Vector3 pos, float yaw, float height, float radius, Material shaft, float gap = 0.36f)
        {
            var g = BuildKit.Group("Colonnes_Jumelees", parent, pos, new Vector3(0f, yaw, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * gap * 0.5f;
                BuildKit.Cyl("Base", g, new Vector3(x, 0.08f, 0f), radius * 1.35f, 0.16f, PalEtage2.Marbre);
                BuildKit.Cyl("Fut", g, new Vector3(x, (height - 0.3f) * 0.5f + 0.16f, 0f), radius, height - 0.46f, shaft, Vector3.zero, true);
                BuildKit.Cyl("Astragale", g, new Vector3(x, height - 0.32f, 0f), radius * 1.15f, 0.05f, PalEtage2.Marbre);
                BuildKit.Box("Chapiteau", g, new Vector3(x, height - 0.2f, 0f), new Vector3(radius * 2.6f, 0.2f, radius * 2.6f), PalEtage2.Stuc, 0f, false);
            }
            BuildKit.Box("Imposte", g, new Vector3(0f, height - 0.05f, 0f), new Vector3(gap + radius * 3.2f, 0.12f, radius * 3f), PalEtage2.Stuc, 0f, false);
        }

        static void Qamariya(Transform parent, Vector3 pos, float yaw, float w, float hRect)
        {
            var g = BuildKit.Group("Qamariya", parent, pos, new Vector3(0f, yaw, 0f));
            float total = hRect + w * 0.5f;
            BuildKit.Box("Cadre_Stuc", g, new Vector3(0f, total * 0.5f, -0.02f), new Vector3(w + 0.3f, total + 0.16f, 0.04f), PalEtage2.Stuc, 0f, false);
            BuildKit.Box("Vitrail", g, new Vector3(0f, hRect * 0.5f, -0.05f), new Vector3(w, hRect, 0.02f), PalEtage2.Vitrail, 0f, false);
            BuildKit.Arch("Vitrail_Arc", g, new Vector3(0f, hRect, -0.05f), 0f, w, 0f, 0.02f, 0.03f, PalEtage2.Vitrail, 0f, 10, false);
            BuildKit.Arch("Bordure", g, new Vector3(0f, 0f, -0.07f), 0f, w, hRect, 0.05f, 0.07f, PalEtage2.Stuc, 0f, 12, false);
            BuildKit.Box("Bordure_G", g, new Vector3(-w * 0.5f - 0.035f, hRect * 0.5f, -0.07f), new Vector3(0.07f, hRect, 0.05f), PalEtage2.Stuc, 0f, false);
            BuildKit.Box("Bordure_D", g, new Vector3(w * 0.5f + 0.035f, hRect * 0.5f, -0.07f), new Vector3(0.07f, hRect, 0.05f), PalEtage2.Stuc, 0f, false);
            BuildKit.Box("Appui", g, new Vector3(0f, -0.03f, -0.07f), new Vector3(w + 0.14f, 0.06f, 0.06f), PalEtage2.Stuc, 0f, false);
        }

        static void LustreDisque(Transform parent, Vector3 attach, float drop, float radius, float lightIntensity, float lightRange,
                                 bool shadows, Material disque)
        {
            var g = BuildKit.Group("Lustre", parent, attach);
            float hook = drop * 0.45f;
            BuildKit.Cyl("Chaine", g, new Vector3(0f, -hook * 0.5f, 0f), 0.012f, hook, PalEtage2.Laiton);
            BuildKit.Sph("Anneau", g, new Vector3(0f, -hook, 0f), Vector3.one * 0.08f, PalEtage2.Laiton);
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                var top = new Vector3(0f, -hook, 0f);
                var bot = new Vector3(Mathf.Cos(a) * radius * 0.92f, -drop, Mathf.Sin(a) * radius * 0.92f);
                var d = bot - top;
                BuildKit.Prim(PrimitiveType.Cube, "Chainette", g, (top + bot) * 0.5f, new Vector3(0.015f, d.magnitude, 0.015f),
                              PalEtage2.Laiton, Quaternion.FromToRotation(Vector3.up, d).eulerAngles, false);
            }
            BuildKit.Cyl("Disque", g, new Vector3(0f, -drop, 0f), radius, 0.06f, disque != null ? disque : PalEtage2.LustreVerre);
            BuildKit.Cyl("Cerclage", g, new Vector3(0f, -drop + 0.03f, 0f), radius + 0.04f, 0.03f, PalEtage2.Laiton);
            BuildKit.PointLight("Lumiere_Lustre", g, new Vector3(0f, -drop - 0.35f, 0f), new Color(1f, 0.85f, 0.65f), lightIntensity, lightRange, shadows);
        }

        static void LanterneSuspendue(Transform parent, Vector3 attach, float drop, float size, float intensity, float range, bool shadows)
        {
            var g = BuildKit.Group("Lanterne_Suspendue", parent, attach);
            BuildKit.Cyl("Chaine", g, new Vector3(0f, -drop * 0.5f, 0f), 0.012f, drop, PalEtage2.Bronze);
            BuildKit.Cyl("Couronne", g, new Vector3(0f, -drop, 0f), size * 0.45f, 0.05f, PalEtage2.Bronze);
            BuildKit.Cyl("Cloche", g, new Vector3(0f, -drop - size * 0.4f, 0f), size * 0.38f, size * 0.75f, PalEtage2.LanterneVerre);
            BuildKit.Cyl("Fond", g, new Vector3(0f, -drop - size * 0.8f, 0f), size * 0.3f, 0.04f, PalEtage2.Bronze);
            BuildKit.Sph("Goutte", g, new Vector3(0f, -drop - size * 0.9f, 0f), Vector3.one * size * 0.15f, PalEtage2.Bronze);
            BuildKit.PointLight("Lumiere_Lanterne", g, new Vector3(0f, -drop - size * 1.1f, 0f), new Color(1f, 0.82f, 0.58f), intensity, range, shadows);
        }

        static void Vasque(Transform parent, Vector3 pos)
        {
            var g = BuildKit.Group("Vasque", parent, pos);
            const float s = 1.5f;
            for (int k = 0; k < 4; k++)
            {
                float a = k * 90f * Mathf.Deg2Rad;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                BuildKit.Box("Margelle", g, dir * (s * 0.5f - 0.08f) + Vector3.up * 0.01f, new Vector3(Mathf.Abs(dir.x) > 0.5f ? 0.16f : s, 0.02f, Mathf.Abs(dir.z) > 0.5f ? 0.16f : s), PalEtage2.MarbreRose, 0f, false);
            }
            BuildKit.Box("Bassin", g, new Vector3(0f, 0.004f, 0f), new Vector3(s - 0.3f, 0.008f, s - 0.3f), PalEtage2.EauSombre, 0f, false);
            BuildKit.Cyl("Pied", g, new Vector3(0f, 0.28f, 0f), 0.11f, 0.56f, PalEtage2.Marbre);
            BuildKit.Cyl("Coupe", g, new Vector3(0f, 0.62f, 0f), 0.42f, 0.16f, PalEtage2.MarbreColonne);
            BuildKit.Cyl("Coupe_Fond", g, new Vector3(0f, 0.55f, 0f), 0.25f, 0.06f, PalEtage2.MarbreColonne);
            BuildKit.Cyl("Veilleuse", g, new Vector3(0f, 0.79f, 0f), 0.08f, 0.18f, PalEtage2.Flamme);
            BuildKit.Cyl("Veilleuse_Cerclage", g, new Vector3(0f, 0.89f, 0f), 0.09f, 0.03f, PalEtage2.Laiton);
            BuildKit.PointLight("Lumiere_Vasque", g, new Vector3(0f, 1.1f, 0f), new Color(1f, 0.72f, 0.42f), 1f, 5f);
            BuildKit.InvisibleWall("Collider", g, new Vector3(0f, 0.5f, 0f), new Vector3(0.95f, 1f, 0.95f));
        }

        static void Tapis(Transform parent, Vector3 pos, float yaw, float w, float l)
        {
            BuildKit.Box("Tapis", parent, pos + new Vector3(0f, 0.006f, 0f), new Vector3(w, 0.012f, l), PalEtage2.Tapis, yaw, false);
        }

        static void LanterneMurale(Transform parent, Vector3 pos, float yaw, float lightIntensity, float lightRange)
        {
            var g = BuildKit.Group("Lanterne_Murale", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Potence", g, new Vector3(0f, 0f, -0.13f), new Vector3(0.03f, 0.03f, 0.26f), PalEtage2.Fer, 0f, false);
            BuildKit.Box("Verre", g, new Vector3(0f, -0.18f, -0.26f), new Vector3(0.18f, 0.3f, 0.18f), PalEtage2.LanterneVerre, 0f, false);
            BuildKit.Box("Chapeau", g, new Vector3(0f, 0f, -0.26f), new Vector3(0.24f, 0.05f, 0.24f), PalEtage2.Fer, 0f, false);
            BuildKit.Box("Fond", g, new Vector3(0f, -0.35f, -0.26f), new Vector3(0.2f, 0.04f, 0.2f), PalEtage2.Fer, 0f, false);
            BuildKit.Sph("Fleuron", g, new Vector3(0f, 0.06f, -0.26f), Vector3.one * 0.07f, PalEtage2.Fer);
            if (lightIntensity > 0f)
                BuildKit.PointLight("Lumiere_Lanterne", g, new Vector3(0f, -0.18f, -0.45f), new Color(1f, 0.8f, 0.55f), lightIntensity, lightRange);
        }

        static void PorteSculptee(Transform parent, Vector3 pos, float yaw, float w, float h)
        {
            var g = BuildKit.Group("Porte_Sculptee", parent, pos, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Encadrement", g, new Vector3(0f, (h + 0.25f) * 0.5f, -0.02f), new Vector3(w + 0.4f, h + 0.25f, 0.04f), PalEtage2.Marbre, 0f, false);
            for (int s = -1; s <= 1; s += 2)
            {
                float cx = s * w * 0.25f;
                BuildKit.Box("Vantail", g, new Vector3(cx, h * 0.5f, -0.07f), new Vector3(w * 0.5f - 0.02f, h, 0.07f), PalEtage2.BoisSculpte, 0f, false);
                for (int k = 0; k < 3; k++)
                {
                    float py = h * (0.2f + 0.3f * k);
                    BuildKit.Box("Panneau", g, new Vector3(cx, py, -0.115f), new Vector3(w * 0.32f, h * 0.22f, 0.03f), PalEtage2.BoisSombre, 0f, false);
                    BuildKit.BoxE("Losange", g, new Vector3(cx, py, -0.135f), new Vector3(w * 0.1f, w * 0.1f, 0.02f), PalEtage2.BoisDore, new Vector3(0f, 0f, 45f), false);
                }
                BuildKit.Studs(g, new Vector3(cx, h * 0.5f, 0f), w * 0.42f, h * 0.92f, 4, 9, -0.11f, PalEtage2.Laiton, 0.035f);
                BuildKit.Sph("Heurtoir", g, new Vector3(cx - s * w * 0.18f, h * 0.5f, -0.13f), Vector3.one * 0.07f, PalEtage2.Laiton);
            }
        }
    }
}
