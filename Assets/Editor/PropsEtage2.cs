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
        public static Material BoisRouge => Get("Bois_Cedre_Loge", new Color(0.52f, 0.21f, 0.09f), 0.4f);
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
            new CaptureTool.Pose("13_z3_porte_atelier", new Vector3(-59.4f, YE + 1.55f, 78.6f), new Vector3(0f, -100f, 0f)),
            new CaptureTool.Pose("14_z3_loge_mashrabiya_vue_hall", new Vector3(-56.4f, YE + 1.55f, ZA), new Vector3(-18f, 90f, 0f)),
            new CaptureTool.Pose("15_loge_baie_sud", new Vector3(-55.9f, YE + 1.65f, 77.5f), new Vector3(-25f, 90f, 0f)),
            // passage secret vers le musée (niche ouverte de l'atelier) : depuis l'entrée de l'atelier, puis dans le passage
            new CaptureTool.Pose("27_atelier_niche_ouverte", new Vector3(-62.15f, YE + 1.6f, 75.47f), new Vector3(4f, -165f, 0f)),
            new CaptureTool.Pose("28_passage_secret_musee", new Vector3(-62.5f, YE + 1.6f, 74.6f), new Vector3(0f, 180f, 0f)),
            new CaptureTool.Pose("16_loge_baie_centrale", new Vector3(-55.9f, YE + 1.65f, 78.5f), new Vector3(-25f, 90f, 0f)),
            new CaptureTool.Pose("17_loge_baie_nord", new Vector3(-55.9f, YE + 1.65f, 79.5f), new Vector3(-25f, 90f, 0f)),
            new CaptureTool.Pose("18_loge_plongee_rdc", new Vector3(-57.1f, YE + 1.55f, 80.9f), new Vector3(42f, 175f, 0f)),
            new CaptureTool.Pose("19_loge_plongee_ouest", new Vector3(-59.8f, YE + 1.55f, 78f), new Vector3(24f, 90f, 0f)),
            new CaptureTool.Pose("20_loge_plongee_salon", new Vector3(-57.1f, YE + 1.55f, 75.1f), new Vector3(36f, 0f, 0f)),
            new CaptureTool.Pose("21_atelier_couloir_porte", new Vector3(-59.3f, YE + 1.55f, 77.6f), new Vector3(2f, -80f, 0f)),
            new CaptureTool.Pose("22_atelier_entree_vitrine", new Vector3(-62.35f, YE + 1.55f, 76.6f), new Vector3(10f, -96f, 0f)),
            new CaptureTool.Pose("23_atelier_interieur_chevalets", new Vector3(-64.35f, YE + 1.55f, 76.3f), new Vector3(7f, -85f, 0f)),
            new CaptureTool.Pose("24_atelier_mur_droit_cheminee", new Vector3(-63.05f, YE + 1.55f, 75.5f), new Vector3(4f, -28f, 0f)),
            new CaptureTool.Pose("25_atelier_mur_gauche_tableaux", new Vector3(-63.2f, YE + 1.55f, 77.3f), new Vector3(4f, -148f, 0f)),
            new CaptureTool.Pose("26_atelier_vue_retour_couloir", new Vector3(-63.6f, YE + 1.55f, 75.9f), new Vector3(3f, 72f, 0f)),
            // Salle 10 — Petite Chambre Bleue (frames 413-431)
            new CaptureTool.Pose("27_z2_porte_depuis_galerie", new Vector3(-45.2f, YE + 1.60f, ChambreBleueBuilder.DoorZ), new Vector3(0f, 90f, 0f)),
            new CaptureTool.Pose("28_z2_vestibule", new Vector3(-42.62f, YE + 1.58f, 81.98f), new Vector3(1f, 50f, 0f)),
            new CaptureTool.Pose("29_z2_chambre_fenetre", new Vector3(-39.50f, YE + 1.58f, 82.45f), new Vector3(0f, 90f, 0f)),
            new CaptureTool.Pose("30_z2_armoire_vestibule", new Vector3(-41.42f, YE + 1.52f, 84.02f), new Vector3(-2f, 180f, 0f)),
            new CaptureTool.Pose("31_z2_chambre_ensemble", new Vector3(-37.60f, YE + 1.60f, 81.70f), new Vector3(-2f, -42f, 0f)),
            new CaptureTool.Pose("32_z2_retour_vestibule", new Vector3(-37.90f, YE + 1.56f, 83.35f), new Vector3(2f, -148f, 0f)),
            new CaptureTool.Pose("33_z2_lanterne", new Vector3(-39.50f, YE + 1.60f, 82.05f), new Vector3(-22f, 82f, 0f)),
            new CaptureTool.Pose("34_z2_panneau_nabeul", new Vector3(-39.10f, YE + 1.52f, 81.95f), new Vector3(5f, 37f, 0f)),
            new CaptureTool.Pose("35_z2_panneau_face", new Vector3(-37.72f, YE + 1.58f, 82.30f), new Vector3(9f, 0f, 0f)),
            new CaptureTool.Pose("36_z2_plafond_bandeau", new Vector3(-38.10f, YE + 1.60f, 82.40f), new Vector3(-34f, 148f, 0f)),
            new CaptureTool.Pose("37_z2_bouquet", new Vector3(-36.10f, YE + 1.32f, 83.10f), new Vector3(-14f, -50f, 0f)),
            new CaptureTool.Pose("38_z2_bouquet_detail", new Vector3(-36.40f, YE + 1.30f, 83.30f), new Vector3(4f, -46f, 0f)),
            new CaptureTool.Pose("39_z2_rideau", new Vector3(-38.40f, YE + 1.55f, 82.05f), new Vector3(2f, 84f, 0f)),
            new CaptureTool.Pose("40_z2_rideau_large", new Vector3(-38.20f, YE + 1.62f, 83.30f), new Vector3(4f, 48f, 0f)),
            new CaptureTool.Pose("41_z2_banquette", new Vector3(-38.06f, YE + 1.05f, 82.35f), new Vector3(-6f, 0f, 0f)),
            new CaptureTool.Pose("42_z2_banquette_detail", new Vector3(-38.60f, YE + 0.95f, 82.85f), new Vector3(-14f, 22f, 0f)),
            new CaptureTool.Pose("43_z2_banquette_angle", new Vector3(-37.10f, YE + 0.85f, 82.60f), new Vector3(-10f, -28f, 0f)),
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
            var atelier = BuildKit.Group("Z6_Atelier_Baron", root);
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
            AtelierBaronBuilder.Build(atelier, game);
            // Salle 10 — Petite Chambre Bleue : vestibule + chambre à l'est de la galerie (porte Z2).
            ChambreBleueBuilder.Build(root);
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
            // Pas de tapis sur les passerelles : vues à travers le mashrabiya de la loge,
            // elles doivent laisser plonger le regard vers le hall (f501-f502).
        }

        static void BuildHallBas(Transform parent)
        {
            var g = BuildKit.Group("Hall_Bas", parent);

            // Rez-de-chaussée du hall IDENTIQUE à la scène 2 : même code (Scene02_HallBuilder),
            // mêmes coordonnées monde. Vu depuis la galerie et la mashrabiya de la loge, on
            // retrouve exactement le hall d'entrée : nef avec rigole et vasque, arcs outrepassés
            // sur colonnes jumelées, bas-côtés lambris d'onyx avec divans et niche de marbre noir,
            // escaliers de marbre rose, porte du bit gaâd, vestibule et descente.
            // Pas de gameplay ni de transitions ici ; le plafond du vestibule est percé au droit
            // de la niche Z8 (balcon au-dessus de la descente).
            Scene02_HallBuilder.BuildHallRezDeChaussee(g);

            // Mur est de la nef, partie basse : la scène 3 le coupe au niveau de la galerie
            // (le tronçon haut, percé de la porte de la niche, est construit par BuildMurs).
            // Ouverture identique à la scène 2 (arc de la descente) : 3,1 m de large,
            // naissance à 2,9 m, colonnes jumelées à ±1,92 de l'axe.
            // 2 cm sous YE pour ne pas coïncider avec Sol_Z2_Hex au seuil de la Petite Chambre Bleue (y = YE)
            MeshKit.ArcadeWall("Mur_Est_Bas", g, new Vector3(-43f, YH, 86f), 90f, 16f, YE - YH - 0.02f, 0.6f, 1, 3.1f, 2.9f, 15f,
                               PalEtage2.StucTreillis, PalEtage2.Stuc, 0.3f);
            for (int s = -1; s <= 1; s += 2)
                ColonnesJumelees(g, new Vector3(-43.6f, YH, ZA + s * 1.92f), 90f, 2.9f, 0.16f, PalEtage2.MarbreColonne, 0.42f);
            // Habillage du mur est identique à la scène 2 (frame 066) : panneaux d'onyx marron
            // et bandeau de marbre vert de part et d'autre de l'arc. Comme en scène 2, les pans
            // traversent la face du mur (face visible en x = -43,405 / -43,465) : aucune face
            // de l'habillage n'est coplanaire avec la face ouest du mur (z-fighting).
            for (int s = -1; s <= 1; s += 2)
            {
                float zm = ZA + s * 4.675f;
                MeshKit.WBox("Habillage_Est_Onyx", g, new Vector3(-43.355f, YH + 1.25f, zm), new Vector3(0.10f, 2.5f, 6.05f), PalEtage2.OnyxRouge, 0f, false);
                MeshKit.WBox("Habillage_Est_Bandeau", g, new Vector3(-43.425f, YH + 2.62f, zm), new Vector3(0.08f, 0.24f, 6.05f), PalEtage2.MarbreVert, 0f, false);
            }
        }

        static void BuildMurs(Transform parent)
        {
            var nord = new[]
            {
                new Opening(-53.4f, 1.4f, 2.4f, "N1", "Z2", false, true),
                new Opening(-50.95f, 1.2f, 2.4f, "N_STAIR", "Z0", true, false),
                new Opening(-48.2f, 1.4f, 2.4f, "N2", "Z2", false, true),
                new Opening(-45.6f, 1.4f, 2.4f, "N3", "Z3", true, true),
            };
            // Stuc (et non Chaux) : le mur de fond de la galerie prolonge le mur Stuc du
            // bas-côté RDC (Scene02, Mur_Exterieur) — sinon bande et patchs de teinte.
            BuildWallX(parent, "Mur_Haut_Nord", 86f, XW, XE, YE, YC - YE, 0.4f, Pal.Stuc, 85.8f, 0f, nord);
            // La baie N_STAIR n'est qu'un passage d'escalier, pas une porte : le lambris
            // continue dessus (sinon lacune de bandeau au pied du mur de fond de la galerie).
            WainscotX(parent, "Lambris_Nord", 85.77f, XW, XE,
                System.Array.FindAll(nord, o => o.Id != "N_STAIR"));
            BuildKit.Box("Frise_Nord", parent, new Vector3(-49.3f, YE + 4.9f, 85.77f), new Vector3(12f, 0.08f, 0.06f), PalEtage2.BoisDore, 0f, false);

            var sud = new[]
            {
                new Opening(-53.4f, 1.4f, 2.4f, "S1", "Z7", false, true),
                new Opening(-48.2f, 1.4f, 2.4f, "S2", "Z7", false, true),
                new Opening(-45.6f, 1.4f, 2.4f, "S3", "Z7", false, true), // porte décorative, passage gardé (voir BuildWallX)
            };
            BuildWallX(parent, "Mur_Haut_Sud", 70f, XW, XE, YE, YC - YE, 0.4f, Pal.Stuc, 70.2f, 180f, sud);
            WainscotX(parent, "Lambris_Sud", 70.23f, XW, XE, sud);
            BuildKit.Box("Frise_Sud", parent, new Vector3(-49.3f, YE + 4.9f, 70.23f), new Vector3(12f, 0.08f, 0.06f), PalEtage2.BoisDore, 0f, false);

            // Le passage B ouvre sur la niche Z8 ; la porte Z2 dessert la Petite Chambre Bleue
            // (salle 10, frames 413-431), aménagée à l'est du mur, face à l'extrémité G.
            var est = new[]
            {
                new Opening(ZA, 1.6f, 2.4f, "B", "Z8", true, false),
                new Opening(ChambreBleueBuilder.DoorZ, ChambreBleueBuilder.DoorW, ChambreBleueBuilder.DoorH, "Z2_Vestibule", "Z2", true, false),
            };
            BuildWallZ(parent, "Mur_Haut_Est", -43.1f, 70f, 86f, YE, YC - YE, 0.4f, PalEtage2.Stuc, -43.3f, 90f, est);
            // Le passage B donne sur la niche Z8 ouverte : le lambris s'interrompt de part et d'autre.
            WainscotZ(parent, "Lambris_Est", -43.33f, 70.2f, 85.8f, est);
            BuildKit.Box("Frise_Est", parent, new Vector3(-43.33f, YE + 4.9f, ZA), new Vector3(0.06f, 0.08f, 15.6f), PalEtage2.BoisDore, 0f, false);

            // Mur ouest reculé derrière la loge (visite) : la loge devient un bloc libre que l'on
            // contourne par le nord, l'ouest et le sud. Ce mur porte la frise peinte et une seule
            // porte : celle de l'Atelier du Baron (salle 12 — frames 456, 514, panneau 12), juste à
            // côté de la grande double porte « armoire » du fond ; l'atelier s'étend derrière le mur.
            var ouest = new[]
            {
                new Opening(AtelierBaronBuilder.DoorTargetZ, AtelierBaronBuilder.DoorW, AtelierBaronBuilder.DoorH, "Z6_Atelier", "Z6", true, false),
            };
            BuildWallZ(parent, "Mur_Haut_Ouest", -61.5f, 70f, 90f, YE, YC - YE, 0.4f, PalEtage2.Stuc, -61.3f, -90f, ouest);
            WainscotZ(parent, "Lambris_Ouest", -61.27f, 70.2f, 85.8f, ouest);
            BuildKit.Box("Frise_Ouest", parent, new Vector3(-61.27f, YE + 4.9f, ZA), new Vector3(0.06f, 0.08f, 15.6f), PalEtage2.BoisDore, 0f, false);
            // Bande de bois sculpté au-dessus de la loge supprimée (n'existe pas dans la réalité) :
            // le mur reste nu (stuc) entre le lambris et la frise fine.
            // Retours fermant les vides de part et d'autre du tour ouest (bord des coursives)
            MeshKit.WBox("Mur_Ouest_Coursive_Sud", parent, new Vector3(-55.5f, YE + 2.84f, 72.125f), new Vector3(0.4f, YC - YE, 4.25f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Ouest_Coursive_Nord", parent, new Vector3(-55.5f, YE + 2.84f, 83.875f), new Vector3(0.4f, YC - YE, 4.25f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Ouest_Tour_Sud", parent, new Vector3(-57.3f, YE + 2.84f, 74.15f), new Vector3(3.2f, 5.68f, 0.2f), PalEtage2.Stuc);
            // Fermeture du côté sud du tour (derrière la loge) : mur plein de x -61,5 à -58,9,
            // raccordé au mur bas — plus aucune ouverture sur l'extérieur
            MeshKit.WBox("Mur_Ouest_Tour_Sud_Ouest", parent, new Vector3(-60.2f, YE + 2.84f, 74.15f), new Vector3(2.6f, 5.68f, 0.2f), PalEtage2.Stuc);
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
                    if (!op.Passable)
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
                    if (!op.Passable)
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
                                               8.8f, YC - YE, 0.4f, 6, 0.9f, 2.9f, 12f, PalEtage2.Stuc, PalEtage2.StucTreillis, 0.16f, false);
                foreach (float px in piers)
                    ColonnesJumelees(g, new Vector3(-44.9f - px, YE, zArc - s * 0.3f), 0f, 2.9f, 0.13f, PalEtage2.Marbre, 0.4f);
            }

            var est = MeshKit.ArcadeWall("Arcades_Hautes_Est", g, new Vector3(-44.9f, YE, ZS), -90f,
                                          7.5f, YC - YE, 0.4f, 3, 1.5f, 2.9f, 12f, PalEtage2.Stuc, PalEtage2.StucTreillis, 0.16f, false);
            foreach (float pz in est)
                ColonnesJumelees(g, new Vector3(-45.2f, YE, ZS + pz), 90f, 2.9f, 0.13f, PalEtage2.Marbre, 0.4f);

            var ouest = MeshKit.ArcadeWall("Arcades_Hautes_Ouest", g, new Vector3(-53.7f, YE, ZS), -90f,
                                            7.5f, YC - YE, 0.4f, 3, 1.5f, 2.9f, 12f, PalEtage2.Stuc, PalEtage2.StucTreillis, 0.16f, false);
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
            // Lanterne centrale de la nef : fournie par le hall partagé (BuildHallRezDeChaussee),
            // identique à la scène 2 — ne pas en ajouter une seconde ici.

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

        /// <summary>Loge des moucharabiehs en cèdre, publique : la scène 2 l'appelle aussi pour
        /// afficher la même loge au-dessus du transept (au lieu d'un simple panneau plaqué).</summary>
        public static void BuildEcranG(Transform parent)
        {
            var g = BuildKit.Group("Ecran_G", parent);
            const float w = 4f;      // z 76..80 (5 travées sur Est/Ouest)
            const float h = 3.2f;    // YE..YE+3.2
            const float xFront = -55.28f;
            const float xBack = -58.9f;   // 3,62 m de profondeur (3 travées sur Nord/Sud)
            float depth = xFront - xBack;
            float xm = (xFront + xBack) * 0.5f;

            // Vide central total jusqu'au transept RDC (y = -1,28) : aucun plancher ni plafond en dessous.
            // Poutre porteuse périmétrique en bois sombre sous les 4 façades de la loge (frames 502, 568).
            // Face supérieure à YE + 0,02 : au-dessus des sols des passages (YE) pour éviter tout
            // z-fighting sur la bande de 0,22 m qui dépasse de la loge (scintillement au déplacement).
            BuildKit.Box("Ceinture_Est", g, new Vector3(xFront, YE - 0.18f, ZA), new Vector3(0.22f, 0.32f, w + 0.22f), PalEtage2.BoisSombre, 0f, false);
            BuildKit.Box("Ceinture_Ouest", g, new Vector3(xBack, YE - 0.18f, ZA), new Vector3(0.22f, 0.32f, w + 0.22f), PalEtage2.BoisSombre, 0f, false);
            BuildKit.Box("Ceinture_Nord", g, new Vector3(xm, YE - 0.18f, ZA + w * 0.5f), new Vector3(depth, 0.32f, 0.22f), PalEtage2.BoisSombre, 0f, false);
            BuildKit.Box("Ceinture_Sud", g, new Vector3(xm, YE - 0.18f, ZA - w * 0.5f), new Vector3(depth, 0.32f, 0.22f), PalEtage2.BoisSombre, 0f, false);

            // Plafond : claire-voie quadrillée sur panneaux lumineux orangés (frame 564)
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

            // Les 4 façades ajourées : 5 travées alternées sur Est/Ouest, 3 travées alternées sur Nord/Sud
            BuildLogeFace(g, "Moucharabieh_Est", new Vector3(xFront, YE, ZA), -90f, w, h, 5, true);
            BuildLogeFace(g, "Moucharabieh_Ouest", new Vector3(xBack, YE, ZA), 90f, w, h, 5, false);
            BuildLogeFace(g, "Moucharabieh_Nord", new Vector3(xm, YE, ZA + w * 0.5f), 180f, depth, h, 3, false);
            BuildLogeFace(g, "Moucharabieh_Sud", new Vector3(xm, YE, ZA - w * 0.5f), 0f, depth, h, 3, false);

            // Garde-corps continus sur les 4 faces (sécurité autour du vide central)
            BuildKit.InvisibleWall("Garde_Loge_Est", g, new Vector3(xFront, YE + h * 0.5f, ZA), new Vector3(0.14f, h, w));
            BuildKit.InvisibleWall("Garde_Loge_Ouest", g, new Vector3(xBack, YE + h * 0.5f, ZA), new Vector3(0.14f, h, w));
            BuildKit.InvisibleWall("Garde_Loge_Nord", g, new Vector3(xm, YE + h * 0.5f, ZA + w * 0.5f), new Vector3(depth, h, 0.14f));
            BuildKit.InvisibleWall("Garde_Loge_Sud", g, new Vector3(xm, YE + h * 0.5f, ZA - w * 0.5f), new Vector3(depth, h, 0.14f));

            // Éclairage orangé de la loge et puits vers le transept RDC
            foreach (float z in new[] { 77f, 79f })
                BuildKit.PointLight("Lueur_Patio_Loge", g, new Vector3(-59.15f, YE + 1.5f, z), new Color(1f, 0.42f, 0.18f), 0.55f, 3f);
            for (int s = -1; s <= 1; s += 2)
                BuildKit.PointLight("Lueur_Rouge_Coursive", g, new Vector3(-54.8f, YE + 0.9f, ZA + s * 1.4f), new Color(1f, 0.32f, 0.2f), 0.22f, 2f);
            BuildKit.PointLight("Lumiere_Loge", g, new Vector3(-57.1f, YE + 2.2f, ZA), new Color(1f, 0.75f, 0.5f), 0.65f, 5f);
            BuildKit.PointLight("Lumiere_Loge_Descente", g, new Vector3(-57.1f, YE - 0.6f, ZA), new Color(1f, 0.85f, 0.68f), 0.9f, 8f);
            BuildKit.PointLight("Lueur_Caisson", g, new Vector3(-55.6f, YE + 1.4f, ZA), new Color(1f, 0.55f, 0.25f), 0.3f, 2.2f);
            LanterneMurale(g, new Vector3(-55.28f, YE + 2.2f, 75.9f), -90f, 0.6f, 5f);
        }

        // Façade en cèdre rouge de la loge : travées impaires à balustres ouverts + arc libre,
        // travées paires à panneau mouluré + treillis en losange (frames 105, 456, 498, 506, 568).
        static void BuildLogeFace(Transform parent, string name, Vector3 pos, float yaw, float faceW, float h, int baysCount, bool withClerestory)
        {
            var f = BuildKit.Group(name, parent, pos, new Vector3(0f, yaw, 0f));
            float bayW = faceW / baysCount;

            BuildKit.Box("Rail_Bas", f, new Vector3(0f, 0.05f, 0f), new Vector3(faceW, 0.1f, 0.12f), PalEtage2.BoisRouge, 0f, false);
            BuildKit.Box("Traverse_Rail", f, new Vector3(0f, 0.95f, 0f), new Vector3(faceW, 0.1f, 0.1f), PalEtage2.BoisRouge, 0f, false);
            BuildKit.Box("Lisse_Doree", f, new Vector3(0f, 1.02f, -0.01f), new Vector3(faceW, 0.04f, 0.12f), PalEtage2.BoisDore, 0f, false);
            BuildKit.Box("Traverse_Arcs", f, new Vector3(0f, 1.94f, 0f), new Vector3(faceW, 0.08f, 0.1f), PalEtage2.BoisRouge, 0f, false);

            for (int i = 0; i <= baysCount; i++)
            {
                float mx = -faceW * 0.5f + i * bayW;
                bool corner = i == 0 || i == baysCount;
                BuildKit.Box(corner ? "Poteau_Exterieur" : "Montant", f,
                             new Vector3(mx, corner ? h * 0.5f : 1.0f, 0f),
                             new Vector3(corner ? 0.12f : 0.13f, corner ? h : 2.0f, 0.12f), PalEtage2.BoisRouge, 0f, false);
                if (!corner && withClerestory)
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        BuildKit.Cyl("Colonnette", f, new Vector3(mx + s * 0.075f, 1.5f, -0.065f), 0.018f, 0.9f, PalEtage2.BoisTourne);
                        BuildKit.Sph("Noeud_Colonnette", f, new Vector3(mx + s * 0.075f, 1.35f, -0.065f), Vector3.one * 0.042f, PalEtage2.BoisTourne);
                    }
                    BuildKit.BoxE("Panneau_Montant", f, new Vector3(mx, 1.02f, -0.07f), new Vector3(0.07f, 1.72f, 0.015f), PalEtage2.BoisSculpte, Vector3.zero, false);
                    BuildKit.BoxE("Pointe_Montant", f, new Vector3(mx, 1.93f, -0.07f), new Vector3(0.06f, 0.06f, 0.015f), PalEtage2.BoisDore, new Vector3(0f, 0f, 45f), false);
                }
            }

            for (int i = 0; i < baysCount; i++)
            {
                float bx = -faceW * 0.5f + (i + 0.5f) * bayW;
                bool isLattice = (i % 2) == 1;

                BuildKit.Arch("Arc_Travee", f, new Vector3(bx, 1.0f, 0.01f), 0f, bayW - 0.14f, 0.02f, 0.055f, 0.06f, PalEtage2.BoisRouge, 30f, 12, false);

                if (isLattice)
                {
                    // Travée fermée : panneau mouluré double face en bas + treillis en losange en haut
                    BuildKit.Box("Allege_Panneau", f, new Vector3(bx, 0.5f, 0.01f), new Vector3(bayW - 0.12f, 0.82f, 0.06f), PalEtage2.BoisRouge, 0f, false);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        BuildKit.Box("Cadre_Panneau", f, new Vector3(bx, 0.5f, 0.01f + s * 0.035f), new Vector3(bayW - 0.24f, 0.64f, 0.02f), PalEtage2.BoisSombre, 0f, false);
                        BuildKit.Box("Moulure_Panneau", f, new Vector3(bx, 0.5f, 0.01f + s * 0.048f), new Vector3(bayW - 0.34f, 0.52f, 0.015f), PalEtage2.BoisSculpte, 0f, false);
                    }
                    Treillage(f, new Vector3(bx, 1.45f, 0.03f), bayW - 0.12f, 0.84f, 0.016f, 0.095f, PalEtage2.BoisRouge);
                }
                else
                {
                    // Travée ouverte : balustres tournés ajourés (vue vers le RDC) + arc supérieur libre
                    int balCount = Mathf.Max(5, Mathf.RoundToInt((bayW - 0.16f) / 0.105f));
                    float span = bayW - 0.18f;
                    for (int b = 0; b < balCount; b++)
                    {
                        float px = bx - span * 0.5f + (b + 0.5f) * (span / balCount);
                        BuildKit.Cyl("Balustre_Bas", f, new Vector3(px, 0.5f, 0.01f), 0.016f, 0.82f, PalEtage2.BoisTourne);
                        BuildKit.Cyl("Collerette_Basse", f, new Vector3(px, 0.32f, 0.01f), 0.024f, 0.025f, PalEtage2.BoisTourne);
                        BuildKit.Cyl("Collerette_Haute", f, new Vector3(px, 0.66f, 0.01f), 0.024f, 0.025f, PalEtage2.BoisTourne);
                        BuildKit.Sph("Noeud_Balustre", f, new Vector3(px, 0.49f, 0.01f), Vector3.one * 0.04f, PalEtage2.BoisTourne);
                    }
                }
            }

            // Frise haute : vitraux et tympans dorés côté nef, frise de bois ajourée/moulurée sur les 3 autres faces
            BuildKit.Box("Frise_Peinte", f, new Vector3(0f, 2.3f, 0.02f), new Vector3(faceW, 0.68f, 0.08f), PalEtage2.BoisSombre, 0f, false);
            if (withClerestory)
            {
                for (int i = 0; i < baysCount; i++)
                {
                    float bx = -faceW * 0.5f + (i + 0.5f) * bayW;
                    BuildKit.Arch("Fronton_Travee", f, new Vector3(bx, 2.06f, -0.03f), 0f, 0.44f, 0.18f, 0.02f, 0.05f, PalEtage2.BoisDore, 20f, 10, false);
                    BuildKit.BoxE("Rosette_Travee", f, new Vector3(bx, 2.3f, -0.03f), new Vector3(0.14f, 0.14f, 0.02f), PalEtage2.BoisDore, new Vector3(0f, 0f, 45f), false);
                }
                for (int i = 1; i < baysCount; i++)
                {
                    float mx = -faceW * 0.5f + i * bayW;
                    BuildKit.BoxE("Medaillon_Intercalaire", f, new Vector3(mx, 2.3f, -0.03f), new Vector3(0.16f, 0.16f, 0.02f), PalEtage2.BoisDore, new Vector3(0f, 0f, 45f), false);
                }
                BuildKit.Box("Corniche_Frise", f, new Vector3(0f, 2.68f, 0f), new Vector3(faceW + 0.1f, 0.08f, 0.14f), PalEtage2.BoisDore, 0f, false);
                BuildKit.Box("Bande_Fenestrelles", f, new Vector3(0f, 2.92f, 0.02f), new Vector3(faceW, 0.44f, 0.06f), PalEtage2.BoisSombre, 0f, false);
                for (int i = 0; i < 7; i++)
                {
                    float fx = -1.65f + i * 0.55f;
                    BuildKit.Box("Fenestrelle", f, new Vector3(fx, 2.92f, -0.02f), new Vector3(0.34f, 0.3f, 0.03f), PalEtage2.Vitrail, 0f, false);
                    BuildKit.Box("Croisillon_V", f, new Vector3(fx, 2.92f, -0.04f), new Vector3(0.03f, 0.3f, 0.02f), PalEtage2.BoisRouge, 0f, false);
                    BuildKit.Box("Croisillon_H", f, new Vector3(fx, 2.92f, -0.04f), new Vector3(0.34f, 0.03f, 0.02f), PalEtage2.BoisRouge, 0f, false);
                }
            }
            else
            {
                BuildKit.Box("Bande_Haute", f, new Vector3(0f, 2.92f, 0.02f), new Vector3(faceW, 0.44f, 0.08f), PalEtage2.BoisRouge, 0f, false);
                BuildKit.Box("Corniche_Frise", f, new Vector3(0f, 2.68f, 0f), new Vector3(faceW + 0.1f, 0.08f, 0.14f), PalEtage2.BoisDore, 0f, false);
            }
            BuildKit.Box("Corniche_Haute", f, new Vector3(0f, 3.16f, 0f), new Vector3(faceW + 0.1f, 0.08f, 0.16f), PalEtage2.BoisDore, 0f, false);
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
            MeshKit.WBox("Mur_Cage_Nord_Ouest", g, new Vector3(-51.75f, YE + 1.4f, 86.6f), new Vector3(0.3f, 2.8f, 1.2f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Cage_Nord_Est", g, new Vector3(-50.15f, YE + 1.4f, 86.6f), new Vector3(0.3f, 2.8f, 1.2f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Cage_Nord_Fond", g, new Vector3(-50.95f, YE + 1.4f, 87.3f), new Vector3(1.6f, 2.8f, 0.2f), PalEtage2.Stuc);
            BuildKit.Box("Plafond_Cage_Nord", g, new Vector3(-50.95f, YE + 2.8f, 86.6f), new Vector3(1.6f, 0.2f, 1.2f), PalEtage2.Stuc, 0f, false);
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
            // SOL LOGE RETIRÉ : vide sur le RDC (photos réelles)
            //MeshKit.WBox("Sol_Z3_Loge", g, new Vector3(-57.09f, YE + 0.004f, ZA), new Vector3(3.6f, 0.008f, 3.9f), PalEtage2.SolHex);
            // Passage ouest : le sol est prolongé sous le mur ouest (x = -61,7) pour boucher la fente
            // visible au seuil de la porte de l'Atelier (l'ouverture traverse le mur de 0,4 m).
            MeshKit.WBox("Sol_Z3_Passage_Ouest", g, new Vector3(-60.3f, YE - 0.1f, 78f), new Vector3(2.8f, 0.2f, 7.5f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Z3_Passage_Nord", g, new Vector3(-57.1f, YE - 0.1f, 80.875f), new Vector3(3.6f, 0.2f, 1.75f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Z3_Passage_Sud", g, new Vector3(-57.1f, YE - 0.1f, 75.125f), new Vector3(3.6f, 0.2f, 1.75f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Z3_Leg_Est", g, new Vector3(-53.05f, YE - 0.1f, 89.2f), new Vector3(16.5f, 0.2f, 1.6f), PalEtage2.SolHex);
            MeshKit.WBox("Sol_Z3_Vestibule", g, new Vector3(-45.7f, YE - 0.1f, 87.3f), new Vector3(1.8f, 0.2f, 2.2f), PalEtage2.SolHex);

            // La façade nord de la loge (3 travées alternées) est construite dans BuildEcranG.

            // ---- Murs de la tour ouest et du couloir : tous en Stuc, comme la galerie ----
            // (la chaux blanche 0,96/0,95/0,91 voisinait le stuc 0,93/0,90/0,82 et faisait
            //  des panneaux plus clairs et plus froids en plein milieu des murs).
            // Mur nord du passage plein : l'Atelier du Baron est derrière la porte du mur ouest du
            // couloir (AtelierBaronBuilder.DoorTargetZ, frames 456/514, panneau 12), à côté de la
            // grande double porte « armoire ». L'ancien emplacement (x -60,4 à -55,7 ; z 81,9 à 88,3)
            // reste fermé et réservé pour la future chambre à alcôve.
            MeshKit.WBox("Mur_Z3_LegOuest_Nord", g, new Vector3(-57.3f, YE + 2.84f, 81.8f), new Vector3(3.2f, 5.68f, 0.2f), PalEtage2.Stuc);
            // Fermeture de l'ancienne branche ouest (couloir z <= 81,8) ; la face est ensuite
            // fermée par le mur est de l'ancien emplacement de l'Atelier (Mur_Ancien_Atelier_Ouest)
            MeshKit.WBox("Mur_Fond_Aile_Nord", g, new Vector3(-60.2f, YE + 2.84f, 81.8f), new Vector3(2.6f, 5.68f, 0.2f), PalEtage2.Stuc);
            // Cloisons nord de l'ancien emplacement de l'Atelier (z = 88,4 ; sud de la branche du couloir)
            MeshKit.WBox("Mur_Fermeture_Aile_Nord", g, new Vector3(-60.2f, YE + 2.84f, 88.4f), new Vector3(2.6f, 5.68f, 0.2f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Fermeture_Aile_Nord2", g, new Vector3(-57.3f, YE + 2.84f, 88.4f), new Vector3(3.2f, 5.68f, 0.2f), PalEtage2.Stuc);
            // Ancien emplacement de l'Atelier : fermeture ouest/est, sol et plafond (salle scellée en réserve)
            MeshKit.WBox("Mur_Ancien_Atelier_Ouest", g, new Vector3(-60.5f, YE + 2.84f, 85.15f), new Vector3(0.2f, 5.68f, 6.5f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Ancien_Atelier_Est", g, new Vector3(-55.6f, YE + 2.84f, 87.2f), new Vector3(0.2f, 5.68f, 2.4f), PalEtage2.Stuc);
            MeshKit.WBox("Sol_Ancien_Atelier", g, new Vector3(-58.05f, YE - 0.1f, 85.1f), new Vector3(4.7f, 0.2f, 6.4f), PalEtage2.SolHex);
            BuildKit.Box("Plafond_Ancien_Atelier", g, new Vector3(-58.05f, YE + 3.7f, 85.1f), new Vector3(4.9f, 0.1f, 6.6f), PalEtage2.Stuc, 0f, false);
            MeshKit.WBox("Mur_Z3_LegEst_Sud", g, new Vector3(-51.15f, YE + 2.84f, 88.4f), new Vector3(9.1f, 5.68f, 0.2f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Z3_Est", g, new Vector3(-44.9f, YE + 2.84f, 88.1f), new Vector3(0.2f, 5.68f, 3.8f), PalEtage2.Stuc);
            MeshKit.WBox("Mur_Z3_Vestibule_Ouest", g, new Vector3(-46.5f, YE + 2.84f, 87.3f), new Vector3(0.2f, 5.68f, 2.2f), PalEtage2.Stuc);

            // Mur nord de la branche : porte brune vers Z4 au fond du couloir (f464) —
            // vantail + blocage temporaires jusqu'à la construction de Z4 (étape 6)
            BuildWallX(g, "Mur_Z3_Nord", 90f, -61.5f, -44.8f, YE, 5.68f, 0.2f, PalEtage2.Stuc, 89.8f, 0f,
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
            // Battement : montants/traverse avancés de 1 cm pour ne pas être coplanaires
            // avec la face du corps (bandes scintillantes sur le cadre).
            MeshKit.WBox("Montant_G_PorteFond", pd, new Vector3(0.41f, 1.15f, -0.665f), new Vector3(0.06f, 2.3f, 0.09f), PalEtage2.BoisSombre);
            MeshKit.WBox("Montant_D_PorteFond", pd, new Vector3(0.41f, 1.15f, 0.665f), new Vector3(0.06f, 2.3f, 0.09f), PalEtage2.BoisSombre);
            MeshKit.WBox("Montant_C_PorteFond", pd, new Vector3(0.41f, 1.15f, 0f), new Vector3(0.06f, 2.3f, 0.05f), PalEtage2.BoisSombre);
            MeshKit.WBox("Traverse_PorteFond", pd, new Vector3(0.41f, 2.13f, 0f), new Vector3(0.06f, 0.08f, 1.42f), PalEtage2.BoisSombre);
            for (int v = -1; v <= 1; v += 2)
            {
                float zv = v * 0.32f;
                MeshKit.WBox("Vantail_PorteFond", pd, new Vector3(0.38f, 1.13f, zv), new Vector3(0.12f, 2.26f, 0.6f), PalEtage2.BoisSombre);
                MeshKit.WBox("Fond_Panneau_Haut", pd, new Vector3(0.44f, 1.6f, zv), new Vector3(0.02f, 0.8f, 0.52f), PalEtage2.BoisSombre);
                MeshKit.WBox("Panneau_Haut_PorteFond", pd, new Vector3(0.465f, 1.6f, zv), new Vector3(0.03f, 0.72f, 0.42f), PalEtage2.BoisSculpte);
                MeshKit.WBox("Fond_Panneau_Bas", pd, new Vector3(0.44f, 0.72f, zv), new Vector3(0.02f, 0.72f, 0.52f), PalEtage2.BoisSombre);
                MeshKit.WBox("Panneau_Bas_PorteFond", pd, new Vector3(0.465f, 0.72f, zv), new Vector3(0.03f, 0.62f, 0.42f), PalEtage2.BoisSculpte);
                for (int c = 0; c < 5; c++)
                {
                    float cy = 0.32f + c * 0.4f;
                    BuildKit.Cyl("Clou_PorteFond", pd, new Vector3(0.44f, cy, zv - v * 0.27f), 0.012f, 0.02f, PalEtage2.Noir);
                    BuildKit.Cyl("Clou_PorteFond", pd, new Vector3(0.44f, cy, zv + v * 0.27f), 0.012f, 0.02f, PalEtage2.Noir);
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
