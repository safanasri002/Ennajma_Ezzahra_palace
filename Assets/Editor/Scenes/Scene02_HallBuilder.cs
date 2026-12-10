using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// SCÈNE 2 — LE HALL D'ENTRÉE DU PALAIS ENNEJMA EZZAHRA (version 2, d'après les photos de la visite)
    ///
    /// Même repère que la scène 1 (+Z = nord, +X = vers la mer). Parcours :
    ///   Porte (x = −36,3) → Vestibule (y = 0) → Descente de 8 marches de marbre rose
    ///   → GRANDE NEF (sol y = −1,28) : damier beige et blanc, grandes dalles diagonales
    ///     à l'ouest, rigole d'eau bordée de marbre courant vers l'est depuis la vasque,
    ///     écran de colonnes portant trois grands arcs, arcades sur colonnes jumelées,
    ///     stuc ciselé ; galerie haute à balustrades de bois tourné, plafond doré (y = 9,6)
    ///      ├─ bas-côtés nord et sud : lambris d'onyx, divans rouges, niche de marbre noir, lampes de bronze
    ///      │   et les deux escaliers de marbre rose → transition vers l'étage (scène 3)
    ///      └─ au fond (ouest) : porte du salon « bit gaâd », rosaces de stuc ; au-dessus, la galerie de moucharabiehs rouges
    ///
    ///   x : nef −43,3 → −55,3 (12 m) ; transept sous la loge −55,3 → −58,9 ; bit gaâd −59,4 → −65,0
    ///   z : nef 74,25 → 81,75 (7,5 m) ; bas-côtés 70,25 → 73,75 et 82,25 → 85,75
    /// </summary>
    public static class Scene02_HallBuilder
    {
        public const string SceneName = "02_Hall_Entree";
        public const string ScenePath = "Assets/Scenes/02_Hall_Entree.unity";
        public const string PrevScene = "01_Exterieur";
        public const string NextScene = "03_Etage_Chambres";

        const float YH = -1.28f;            // sol de la nef, des bas-côtés et du bit gaâd
        const float YG = YH + 5.2f;         // sol de la galerie haute (+3,92)
        const float YGc = YG + 3.4f;        // plafond des galeries (+7,32)
        const float YC = 9.6f;              // plafond doré de la nef
        const float YV = 4.5f;              // plafond du vestibule et de la descente
        const float YB = YH + 4.6f;         // plafond du bit gaâd (+3,32)
        const float ZA = 78f;               // axe de la visite
        const float XE = -43.3f, XW = -55.3f;
        const float XT = -58.9f;            // limite ouest du transept devant le bit gaâd (sous la loge Ecran_G)
        const float Rise = 0.16f, Tread = 0.30f;
        const int AisleSteps = 12;
        const float YL = YH + AisleSteps * Rise;   // palier des escaliers (+0,64)

        [MenuItem("Ennejma/Phase 1/Scène 2 - Hall d'entrée", priority = 2)]
        public static void Build()
        {
            var scene = BuildKit.NewScene();
            if (!scene.IsValid()) return;
            BuildKit.BeginBuild(1913);

            BuildKit.SetupInterior(new Color(0.6f, 0.55f, 0.48f), new Color(0.45f, 0.38f, 0.32f), new Color(0.28f, 0.22f, 0.18f), 0.3f);

            var root = new GameObject("=== HALL D'ENTREE ===").transform;
            BuildVestibule(root, false);
            BuildNef(root);
            BuildGalerieEtPlafond(root);
            BuildBasCote(root, true);
            BuildBasCote(root, false);
            BuildTranseptOuest(root, true);
            BuildFondOuestBas(root);
            BuildFondOuestHaut(root);
            BuildBitGaad(root);

            var gameplay = new GameObject("=== GAMEPLAY ===").transform;
            var spawnPos = new Vector3(-38.2f, 0.05f, ZA);
            BuildKit.Spawn(gameplay, spawnPos, -90f, "FromExterior");
            BuildKit.Spawn(gameplay, new Vector3(-45.6f, YH + 0.05f, 84.95f), 180f, "FromEtage");
            BuildKit.Transition(gameplay, new Vector3(-36.85f, 1.5f, ZA), new Vector3(0.5f, 3f, 2.8f), PrevScene, "FromInterior");
            BuildKit.CreatePlayer(spawnPos, -90f);

            BuildKit.SaveScene(scene, SceneName);
            if (!Application.isBatchMode)
                EditorUtility.DisplayDialog("Ennejma Ezzahra",
                    "Scène 2 (hall d'entrée) construite !\n\nAppuyez sur Play : descendez les marches de marbre rose vers la grande nef.", "OK");
        }

        /// <summary>
        /// Rez-de-chaussée complet du hall (vestibule + descente, grande nef, bas-côtés,
        /// fond ouest, bit gaâd) — SANS gameplay ni transitions, et avec le mur est de la
        /// nef laissé à la charge de l'appelant. La scène 3 l'appelle avec les mêmes
        /// coordonnées monde pour que la vue depuis la galerie et la mashrabiya montre
        /// exactement le même hall que la scène 2.
        /// </summary>
        public static void BuildHallRezDeChaussee(Transform root)
        {
            BuildVestibule(root, true);
            BuildNef(root, false);
            BuildBasCote(root, true, false);
            BuildBasCote(root, false, false);
            BuildTranseptOuest(root, false);
            BuildFondOuestBas(root);
            BuildBitGaad(root);
        }

        /// <summary>Génère la scène puis enregistre les captures de contrôle dans Screenshots/ (mode batch).</summary>
        public static void BuildAndCapture()
        {
            Build();
            CaptureTool.Capture(ScenePath, "scene02", CapturePoses);
        }

        public static readonly CaptureTool.Pose[] CapturePoses =
        {
            new CaptureTool.Pose("01_nef_depuis_descente", new Vector3(-43.6f, YH + 1.65f, ZA), new Vector3(-4f, -90f, 0f)),
            new CaptureTool.Pose("02_plafond_dore_galerie", new Vector3(-46f, YH + 1.65f, ZA), new Vector3(-48f, -90f, 0f)),
            new CaptureTool.Pose("03_moucharabieh_et_rosaces", new Vector3(-47.5f, YH + 1.65f, ZA), new Vector3(-22f, -90f, 0f)),
            new CaptureTool.Pose("04_bas_cote_nord_escalier", new Vector3(-43.9f, YH + 1.65f, 84.3f), new Vector3(2f, -100f, 0f)),
            new CaptureTool.Pose("05_bit_gaad", new Vector3(-59.8f, YH + 1.65f, ZA), new Vector3(4f, -90f, 0f)),
            new CaptureTool.Pose("06_vers_l_entree", new Vector3(-53.5f, YH + 1.65f, ZA - 1.5f), new Vector3(-8f, 80f, 0f)),
            new CaptureTool.Pose("07_vestibule", new Vector3(-37.1f, 1.65f, ZA), new Vector3(8f, -90f, 0f)),
            new CaptureTool.Pose("08_loge_depuis_nef_ouest", new Vector3(-53.5f, YH + 1.65f, ZA), new Vector3(-42f, -90f, 0f)),
            new CaptureTool.Pose("09_porte_bit_gaad_rosaces", new Vector3(-56.3f, YH + 1.65f, ZA), new Vector3(6f, -90f, 0f)),
            new CaptureTool.Pose("10_cordon_alcove_nord", new Vector3(-54.1f, YH + 1.65f, 75.8f), new Vector3(9f, -34f, 0f)),
            new CaptureTool.Pose("11_cordon_alcove_sud", new Vector3(-54.1f, YH + 1.65f, 80.2f), new Vector3(9f, -146f, 0f)),
            new CaptureTool.Pose("12_salon_nord_banc_divan", new Vector3(-57.0f, YH + 1.55f, 82.4f), new Vector3(12f, 16f, 0f)),
            new CaptureTool.Pose("13_plafond_loge_ciel_check", new Vector3(-52.5f, YH + 1.65f, 80.5f), new Vector3(-34f, -125f, 0f)),
        };

        // =====================================================================  VESTIBULE ET DESCENTE
        static void BuildVestibule(Transform root, bool trouPlafondNiche = false)
        {
            var g = BuildKit.Group("Vestibule", root);
            float hV = YV - YH + 0.2f;

            BuildKit.Box("Sol_Vestibule", g, new Vector3(-38.6f, YH * 0.5f, ZA), new Vector3(4f, -YH, 6.8f), Pal.SolDamierNoir(4f, 6.8f));
            BuildKit.Box("Sol_Descente", g, new Vector3(-41.8f, YH - 0.1f, ZA), new Vector3(3f, 0.2f, 3.2f), Pal.MarbreRose);
            MeshKit.WBox("Mur_Vestibule_Sud", g, new Vector3(-38.8f, YH + hV * 0.5f, 74.8f), new Vector3(4.6f, hV, 0.4f), Pal.Chaux);
            MeshKit.WBox("Mur_Vestibule_Nord", g, new Vector3(-38.8f, YH + hV * 0.5f, 81.2f), new Vector3(4.6f, hV, 0.4f), Pal.Chaux);
            MeshKit.WBox("Mur_Vestibule_Ouest_S", g, new Vector3(-40.8f, YH + hV * 0.5f, 75.45f), new Vector3(0.4f, hV, 1.7f), Pal.Chaux);
            MeshKit.WBox("Mur_Vestibule_Ouest_N", g, new Vector3(-40.8f, YH + hV * 0.5f, 80.55f), new Vector3(0.4f, hV, 1.7f), Pal.Chaux);
            MeshKit.WBox("Facade_Est_Interieur", g, new Vector3(-36.3f, YH + hV * 0.5f, ZA), new Vector3(0.6f, hV, 6.8f), Pal.Chaux);
            // Murs de la descente : leur extrémité ouest s'arrête à x = -43,26 et non plus
            // à -43,30. À -43,30 leur face de bout était EXACTEMENT dans le plan de la face
            // ouest du mur est de la nef (Mur_Est_Nef : x -43,30..-42,70) : les deux faces
            // se disputaient la même profondeur et les piédroits de l'arc de la descente
            // scintillaient (bandes verticales dans l'embrasure). 4 cm de retrait suffisent.
            MeshKit.WBox("Mur_Descente_Sud", g, new Vector3(-41.93f, YH + hV * 0.5f, 76.5f), new Vector3(2.66f, hV, 0.4f), Pal.Chaux);
            MeshKit.WBox("Mur_Descente_Nord", g, new Vector3(-41.93f, YH + hV * 0.5f, 79.5f), new Vector3(2.66f, hV, 0.4f), Pal.Chaux);
            // Plafond du vestibule. Dans la scène 3, la niche Z8 (balcon au-dessus de la
            // descente) occupe x -43,3..-41,5 / z 77,1..78,9 et monte jusqu'à y 6,92 : on
            // découpe le plafond autour d'elle et du mur est de la nef (x -43,3..-42,9)
            // pour ne traverser aucun des deux volumes.
            if (!trouPlafondNiche)
                // Même règle : la dalle ne s'arrête pas à x = -43,30 (plan de la face du mur),
                // sinon le chant du plafond et le mur scintillent au-dessus de l'arc.
                BuildKit.Box("Plafond_Vestibule", g, new Vector3(-39.88f, YV + 0.1f, ZA), new Vector3(6.76f, 0.2f, 7f), Pal.Chaux, 0f, false);
            else
            {
                BuildKit.Box("Plafond_Vestibule_Est", g, new Vector3(-39.0f, YV + 0.1f, ZA), new Vector3(5.0f, 0.2f, 7f), Pal.Chaux, 0f, false);
                BuildKit.Box("Plafond_Vestibule_NO", g, new Vector3(-42.2f, YV + 0.1f, 75.8f), new Vector3(1.4f, 0.2f, 2.6f), Pal.Chaux, 0f, false);
                BuildKit.Box("Plafond_Vestibule_SO", g, new Vector3(-42.2f, YV + 0.1f, 80.2f), new Vector3(1.4f, 0.2f, 2.6f), Pal.Chaux, 0f, false);
            }

            PropsHall.PorteCloutee(g, new Vector3(-36.6f, 0f, ZA), 90f, 2.6f, 3.4f);
            // Vestibule d'après les frames 052-055 : lambris de marbre brèche rouge avec
            // bandeau de marbre vert sombre (même langage que les bas-côtés), arcatures de
            // stuc au-dessus, niche sombre à encadrement doré au mur nord, divan rouge
            // adossé au mur sud. La géométrie (murs, descente, transitions) est inchangée.
            MeshKit.WBox("Lambris_Sud", g, new Vector3(-38.6f, 1.25f, 75.02f), new Vector3(4f, 2.5f, 0.04f), Pal.OnyxRouge, 0f, false);
            MeshKit.WBox("Lambris_Nord", g, new Vector3(-38.6f, 1.25f, 80.98f), new Vector3(4f, 2.5f, 0.04f), Pal.OnyxRouge, 0f, false);
            MeshKit.WBox("Bandeau_Vestibule_S", g, new Vector3(-38.6f, 2.62f, 75.01f), new Vector3(4f, 0.24f, 0.06f), Pal.MarbreVert, 0f, false);
            MeshKit.WBox("Bandeau_Vestibule_N", g, new Vector3(-38.6f, 2.62f, 80.99f), new Vector3(4f, 0.24f, 0.06f), Pal.MarbreVert, 0f, false);
            for (int k = 0; k < 5; k++)
            {
                float ax = -40.1f + k * 0.8f;
                BuildKit.Arch("Arcature_Stuc", g, new Vector3(ax, 3.3f, 75.02f), 0f, 0.6f, 0.95f, 0.05f, 0.06f, Pal.Stuc, 20f, 12, true);
                BuildKit.Arch("Arcature_Stuc", g, new Vector3(ax, 3.3f, 80.98f), 0f, 0.6f, 0.95f, 0.05f, 0.06f, Pal.Stuc, 20f, 12, true);
            }
            PropsHall.NicheMarbreNoir(g, new Vector3(-38.4f, 0f, 81.02f), 0f);
            PropsInterieur.Divan(g, new Vector3(-37.9f, 0f, 75.45f), 180f, 2.2f, 0.8f, Pal.VeloursRouge);
            BuildKit.Arch("Arc_Vestibule", g, new Vector3(-39.2f, 0f, ZA), 90f, 5.4f, 1.6f, 0.4f, 0.25f, Pal.Chaux, 0f, 18, true);
            PropsHall.LanterneSuspendue(g, new Vector3(-38.4f, YV, ZA), 0.9f, 0.45f, 1.4f, 7f);

            // Descente : 8 marches de marbre rose, lambris rose à filet noir
            BuildKit.Stairs("Descente_Marbre_Rose", g, new Vector3(-43f, YH, ZA), 90f, 2.6f, 8, Rise, Tread, Pal.MarbreRose);
            // Lambris et filets de la descente reculés comme les murs (x = -43,26) : leur chant
            // ouest ne doit pas tomber dans le plan de la face du mur est de la nef.
            PropsInterieur.Panneau(g, "Lambris_Descente_Sud", new Vector3(-41.93f, (YH + 1.2f) * 0.5f, 76.72f), 2.66f, 1.2f - YH, 0f, Pal.MarbreRose, true);
            PropsInterieur.Panneau(g, "Lambris_Descente_Nord", new Vector3(-41.93f, (YH + 1.2f) * 0.5f, 79.28f), 2.66f, 1.2f - YH, 0f, Pal.MarbreRose, true);
            // Bandeaux de marbre vert sombre au sommet des lambris de la descente
            MeshKit.WBox("Filet_Descente_S", g, new Vector3(-41.93f, 1.28f, 76.72f), new Vector3(2.66f, 0.16f, 0.06f), Pal.MarbreVert, 0f, false);
            MeshKit.WBox("Filet_Descente_N", g, new Vector3(-41.93f, 1.28f, 79.28f), new Vector3(2.66f, 0.16f, 0.06f), Pal.MarbreVert, 0f, false);
            // Pas d'arcs sous le plafond de la descente (les deux doubleaux blancs ont été retirés
            // à la demande du porteur du projet ; le grand arc du vestibule, plus haut, est conservé).

            BuildKit.Info(g, new Vector3(-38.6f, 1.2f, ZA), new Vector3(3.5f, 2.4f, 5.5f), "Le vestibule",
                "Bienvenue dans le palais Ennejma Ezzahra, construit de 1912 à 1922 par le baron Rodolphe d'Erlanger, " +
                "peintre et musicologue.\nDescendez les marches de marbre rose vers la grande nef.");
        }

        // =====================================================================  GRANDE NEF (rez-de-chaussée)
        static void BuildNef(Transform root, bool murEstComplet = true)
        {
            var g = BuildKit.Group("Grande_Nef", root);

            // Moitié EST de la nef en damier beige et blanc avancée jusqu'au bord ouest de la vasque (x = -50,05) ;
            // la moitié ouest du dallage (x = -58,9..-50,05) est posée par BuildTranseptOuest.
            MeshKit.WBox("Sol_Nef_Est", g, new Vector3(-46.675f, YH - 0.1f, ZA), new Vector3(6.75f, 0.2f, 7.5f), Pal.SolDamier);
            // Bandeau continu de marbre blanc sur toute la largeur (muret escalier sud z = 71,95 -> muret escalier nord z = 84,05),
            // bord est affleurant exactement la margelle ouest de la vasque (x = -50,05)
            MeshKit.WBox("Joint_Sol", g, new Vector3(-50.12f, YH + 0.008f, ZA), new Vector3(0.14f, 0.016f, 12.10f), Pal.Marbre, 0f, false);

            // Mur est : grand pan percé de l'arc de la descente (de z = 86 à z = 70).
            // La scène 3 le construit en deux tronçons (bas jusqu'à la galerie + mur haut
            // percé de la porte de la niche Z8) : elle passe murEstComplet = false.
            // Frames 068 & 069 : l'arc est flanqué de colonnes jumelées de marbre rose, plus
            // fortes que celles des arcades. Sa naissance est au sommet des chapiteaux et sa
            // hauteur s'arrête sous la passerelle est (y = 3,62) : 3,1 m de large, sommet 4,85 m.
            if (murEstComplet)
            {
                // Mur est complet (de YH jusqu'au plafond doré) + porte sculptée flush sur la galerie est
                // (côté hall x <= -43,30 uniquement, sans aucun volume dépassant dans le plafond du vestibule)
                MeshKit.ArcadeWall("Mur_Est_Nef", g, new Vector3(-43f, YH, 86f), 90f, 16f, YC - YH + 0.3f, 0.6f, 1, 3.1f, 2.9f, 15f,
                                   Pal.StucTreillis, Pal.Stuc, 0.3f);
                foreach (float zs in new[] { ZA - 1.92f, ZA + 1.92f })
                    PropsHall.ColonnesJumelees(g, new Vector3(-43.6f, YH, zs), 90f, 2.9f, 0.16f, Pal.MarbreColonne, 0.42f);

                // Habillage du mur est d'après la frame 066 : grands panneaux de brèche brun-marron
                // flanquant l'arc de la descente, bandeau de marbre vert sombre, stuc ciselé au-dessus
                // (déjà porté par le mur). Pans z 70,3..76,35 et 79,65..85,7.
                // Les deux pans sont des plaques PLEINES qui traversent la face du mur (face visible
                // à x = -43,405 pour le lambris, -43,465 pour le bandeau) au lieu de s'arrêter pile au
                // ras du mur : avant, la face avant de l'habillage était exactement à x = -43,30,
                // c'est-à-dire dans le même plan que la face ouest du mur -> z-fighting (le mur
                // scintillait entre l'onyx et le stuc dès qu'on bougeait). Les deux pans sont le
                // miroir exact l'un de l'autre et portent le MÊME matériau marron.
                for (int s = -1; s <= 1; s += 2)
                {
                    float zs = ZA + s * 4.675f;
                    MeshKit.WBox("Habillage_Est_Onyx", g, new Vector3(-43.355f, YH + 1.25f, zs), new Vector3(0.10f, 2.5f, 6.05f), Pal.OnyxRouge, 0f, false);
                    MeshKit.WBox("Habillage_Est_Bandeau", g, new Vector3(-43.425f, YH + 2.62f, zs), new Vector3(0.08f, 0.24f, 6.05f), Pal.MarbreVert, 0f, false);
                }

                // Porte sculptée en applique côté galerie (cohérente visuellement depuis la nef, sans creuser le vestibule)
                foreach (float zp in new[] { 73.62f, 82.38f })
                {
                    BuildKit.Box("Lambris_Est", g, new Vector3(-43.33f, YG + 0.425f, zp), new Vector3(0.06f, 0.85f, 6.84f), Pal.BoisSculpte, 0f, false);
                    BuildKit.Box("Chapiteau_Est", g, new Vector3(-43.33f, YG + 0.88f, zp), new Vector3(0.08f, 0.06f, 6.84f), Pal.BoisDore, 0f, false);
                }
                PropsInterieur.PorteSculptee(g, new Vector3(-43.30f, YG, ZA), 90f, 1.3f, 2.4f);
                BuildKit.Box("Linteau_Dore_B", g, new Vector3(-43.36f, YG + 2.52f, ZA), new Vector3(0.08f, 0.24f, 2.2f), Pal.BoisDore, 0f, false);
                BuildKit.Box("Frise_Est", g, new Vector3(-43.33f, YG + 4.9f, ZA), new Vector3(0.06f, 0.08f, 15.6f), Pal.BoisDore, 0f, false);
            }

            // Arcades basses nord et sud : 4 arcs outrepassés sur colonnes jumelées de marbre rose
            for (int s = -1; s <= 1; s += 2)
            {
                float z = ZA + s * 4f;
                var piers = MeshKit.ArcadeWall(s < 0 ? "Arcade_Basse_Sud" : "Arcade_Basse_Nord", g, new Vector3(XE, YH, z), 180f,
                                               12f, YG - YH - 0.02f, 0.5f, 4, 2.0f, 3.0f, 12f, Pal.StucTreillis, Pal.Stuc, 0.28f);
                foreach (float px in piers)
                {
                    float x = XE - px;
                    PropsHall.ColonnesJumelees(g, new Vector3(x, YH, z - s * 0.42f), 0f, 3.0f, 0.1f, Pal.MarbreColonne);
                }
            }

            // Rigole d'eau et vasque : la vasque d'origine du hall (margelles de marbre rose,
            // coupe sur piédouche, veilleuse — restaurée à la demande du porteur du projet) est
            // au centre de la nef, sur l'axe ; la rigole naît au bord est de ses margelles et
            // court vers l'arc de la descente. Pas de potelets ni de cordons autour du bassin
            // et de la rigole (visibles sur les frames 069 & 070, mais retirés à la demande
            // du porteur du projet).
            BuildRigoleEtVasque(g);

            // Lanterne de bronze dans la partie est de la nef, au-dessus de la rigole
            PropsHall.LanterneSuspendue(g, new Vector3(-46.5f, YC, ZA), 4.2f, 0.9f, 2.2f, 16f, true);

            BuildKit.Info(g, new Vector3(-46.3f, YH + 1.2f, ZA), new Vector3(3f, 2.4f, 6f), "La grande nef",
                "Arcs outrepassés sur colonnes jumelées de marbre, murs couverts de stuc ciselé (naqch hadida), " +
                "lambris d'onyx et de marbre : le décor a été réalisé par des artisans venus du Maroc et de Tunisie. " +
                "Levez les yeux vers la galerie et le plafond de bois doré.");
        }

        /// <summary>Rigole d'eau et vasque d'origine du hall : margelles de marbre rose (1,5 m
        /// de côté, comme dans la première version du hall), coupe et veilleuse au centre ;
        /// la rigole naît au bord est des margelles et court vers l'est jusqu'à l'arc de la
        /// descente, flanquée de bandes de « dents de scie » brun et blanc. Publique : le
        /// remplacement ponctuel dans les scènes déjà construites appelle la même méthode,
        /// pour que scènes et builder restent identiques.</summary>
        public static void BuildRigoleEtVasque(Transform g)
        {
            const float XV = -49.3f;            // vasque au centre de la nef (portée 12 m)
            const float rigW = 0.26f;           // largeur du plan d'eau
            const float bordH = 0.06f;          // hauteur des filets de marbre
            const float demiVasque = 0.75f;     // demi-emprise des margelles (1,5 m de côté)
            float xEau0 = XV + demiVasque;      // bord est des margelles : -48,55
            float eauLen = XE - xEau0;          // 5,25 m jusqu'à l'arc est
            float xEau = (xEau0 + XE) * 0.5f;
            BuildKit.Box("Rigole_Eau", g, new Vector3(xEau, YH + 0.02f, ZA), new Vector3(eauLen, 0.04f, rigW), Pal.EauSombre, 0f, false);
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Box("Rigole_Bord", g, new Vector3(xEau, YH + bordH * 0.5f, ZA + s * (rigW * 0.5f + 0.07f)), new Vector3(eauLen, bordH, 0.14f), Pal.Marbre, 0f, false);
                MeshKit.WBox("Bordure_Chevrons", g, new Vector3(xEau, YH + 0.006f, ZA + s * (rigW * 0.5f + 0.14f + 0.25f)), new Vector3(eauLen, 0.012f, 0.5f), Pal.BordureChevrons, 0f, false);
            }
            PropsHall.Vasque(g, new Vector3(XV, YH, ZA));
        }

        // =====================================================================  GALERIE HAUTE ET PLAFOND DORÉ
        static void BuildGalerieEtPlafond(Transform root)
        {
            var g = BuildKit.Group("Galerie_Haute", root);

            for (int s = -1; s <= 1; s += 2)
            {
                float zArc = ZA + s * 4f;
                float zOut = ZA + s * 8f;
                // Plancher de la galerie (plafond des bas-côtés)
                MeshKit.WBox("Plancher_Galerie", g, new Vector3(-49.3f, YG - 0.15f, ZA + s * 6f), new Vector3(12f, 0.3f, 4f), Pal.Chaux, 0f, false);
                BuildKit.Box("Bandeau_Galerie", g, new Vector3(-49.3f, YG - 0.15f, zArc - s * 0.27f), new Vector3(12f, 0.34f, 0.04f), Pal.FriseCalligraphie(12f, 0.34f), 0f, false);
                // Arcade haute : 6 arcs sur colonnettes blanches, balustrades de bois tourné
                var piers = MeshKit.ArcadeWall(s < 0 ? "Arcade_Haute_Sud" : "Arcade_Haute_Nord", g, new Vector3(XE, YG, zArc), 180f,
                                               12f, YC - YG + 0.3f, 0.4f, 6, 1.3f, 2.3f, 0f, Pal.StucTreillis, Pal.Stuc, 0.16f, false);
                for (int i = 0; i < piers.Length; i++)
                {
                    float x = XE - piers[i];
                    PropsHall.ColonnesJumelees(g, new Vector3(x, YG, zArc - s * 0.3f), 0f, 2.3f, 0.06f, Pal.Marbre, 0.2f);
                    if (i < piers.Length - 1)
                    {
                        float x2 = XE - piers[i + 1];
                        PropsHall.Balustrade(g, new Vector3(x - 0.32f, YG, zArc), new Vector3(x2 + 0.32f, YG, zArc));
                    }
                }
                // Portes du fond de la galerie (le mur est celui des bas-côtés), plafond à lattes
                foreach (float x in new[] { -46.3f, -52.3f })
                    PropsInterieur.PorteSculptee(g, new Vector3(x, YG, zOut - s * 0.25f), s < 0 ? 180f : 0f, 1.5f, 2.4f);
                MeshKit.WBox("Plafond_Galerie", g, new Vector3(-49.3f, YGc + 0.1f, ZA + s * 6f), new Vector3(12f, 0.2f, 4f), Pal.Lattes, 0f, false);
                // Fenêtres hautes de la nef (claire-voie)
                for (int i = 0; i < 5; i++)
                    PropsHall.FenetreHaute(g, new Vector3(-45.3f - i * 2f, YGc + 0.45f, zArc - s * 0.2f), s < 0 ? 180f : 0f, 0.55f, 1.05f);
            }

            // Passerelle est, au-dessus de la descente
            MeshKit.WBox("Passerelle_Est", g, new Vector3(-44.1f, YG - 0.15f, ZA), new Vector3(1.6f, 0.3f, 7.5f), Pal.Chaux, 0f, false);
            BuildKit.Box("Bandeau_Passerelle", g, new Vector3(-44.92f, YG - 0.15f, ZA), new Vector3(0.04f, 0.34f, 7.5f), Pal.FriseCalligraphie(7.5f, 0.34f), 0f, false);
            PropsHall.Balustrade(g, new Vector3(-44.85f, YG, 74.4f), new Vector3(-44.85f, YG, 81.6f));

            // Plafond doré de la nef, frise dorée et frise de stuc calligraphiée sous le plafond
            BuildKit.Box("Plafond_Dore", g, new Vector3(-49.3f, YC + 0.05f, ZA), new Vector3(12f, 0.1f, 7.5f), Pal.PlafondDore(new Vector2(1.5f, 2.5f)), 0f, false);
            const float hf = 0.7f, hc = 0.34f;
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Box("Frise_Doree", g, new Vector3(-49.3f, YC - hf * 0.5f, ZA + s * 3.72f), new Vector3(12f, hf, 0.04f), Pal.FriseDoree(12f, hf), 0f, false);
                BuildKit.Box("Frise_Calligraphie", g, new Vector3(-49.3f, YC - hf - hc * 0.5f, ZA + s * 3.72f), new Vector3(12f, hc, 0.04f), Pal.FriseCalligraphie(12f, hc), 0f, false);
                float x = s < 0 ? XE - 0.02f : XW + 0.02f;
                BuildKit.Box("Frise_Doree", g, new Vector3(x, YC - hf * 0.5f, ZA), new Vector3(0.04f, hf, 7.5f), Pal.FriseDoree(7.5f, hf), 0f, false);
                BuildKit.Box("Frise_Calligraphie", g, new Vector3(x, YC - hf - hc * 0.5f, ZA), new Vector3(0.04f, hc, 7.5f), Pal.FriseCalligraphie(7.5f, hc), 0f, false);
            }
            BuildKit.PointLight("Jour_Claire_Voie_Nord", g, new Vector3(-49.3f, 8.4f, 80.6f), new Color(1f, 0.93f, 0.8f), 1.4f, 12f);
            BuildKit.PointLight("Jour_Claire_Voie_Sud", g, new Vector3(-49.3f, 8.4f, 75.4f), new Color(1f, 0.93f, 0.8f), 1.4f, 12f);
        }

        // =====================================================================  BAS-CÔTÉS (nord / sud) ET ESCALIERS
        static void BuildBasCote(Transform root, bool nord, bool avecTransition = true)
        {
            float s = nord ? 1f : -1f;
            var g = BuildKit.Group(nord ? "Bas_Cote_Nord" : "Bas_Cote_Sud", root);
            float zc = ZA + s * 6f;              // milieu du bas-côté
            float zWall = ZA + s * 8f;           // axe du mur extérieur
            float zFace = zWall - s * 0.25f;     // face intérieure du mur
            float zStair = zFace - s * 0.8f;     // axe de l'escalier (1,5 m de large)
            float hWall = YGc + 0.2f - YH;
            const float xs0 = -46.6f;            // pied de l'escalier
            float xs1 = xs0 - AisleSteps * Tread;   // −50,2 : haut de l'escalier
            const float xd0 = -50.3f, xd1 = -51.6f; // baie vers la cage d'escalier

            // Moitié EST du bas-côté en damier avancée jusqu'en x = -50,05 (bord ouest de la vasque) ;
            // le dallage ouest commun (x = -58,9..-50,05) est posé par BuildTranseptOuest.
            float zEdge = ZA + s * 4f - s * 0.25f;
            MeshKit.WBox("Sol_Bas_Cote_E", g, new Vector3(-46.675f, YH - 0.1f, (zFace + zEdge) * 0.5f),
                         new Vector3(6.75f, 0.2f, (zEdge - zFace) * -s), Pal.SolDamier);

            // Mur extérieur percé d'une baie au niveau du palier
            MeshKit.WBox("Mur_Exterieur_E", g, new Vector3((XE + xd0) * 0.5f, YH + hWall * 0.5f, zWall), new Vector3(XE - xd0, hWall, 0.5f), Pal.Stuc);
            MeshKit.WBox("Mur_Exterieur_O", g, new Vector3((xd1 + XW) * 0.5f, YH + hWall * 0.5f, zWall), new Vector3(xd1 - XW, hWall, 0.5f), Pal.Stuc);
            MeshKit.WBox("Mur_Sous_Baie", g, new Vector3((xd0 + xd1) * 0.5f, (YH + YL) * 0.5f, zWall), new Vector3(xd0 - xd1, YL - YH, 0.5f), Pal.Stuc);
            float yLintel = YL + 2.5f;
            MeshKit.WBox("Linteau_Baie", g, new Vector3((xd0 + xd1) * 0.5f, (yLintel + YH + hWall) * 0.5f, zWall), new Vector3(xd0 - xd1, YH + hWall - yLintel, 0.5f), Pal.Stuc);

            // Lambris d'onyx rouge, bandeau de marbre vert sombre
            foreach (var (a, b) in new[] { (XE, xd0), (xd1, XW) })
            {
                float len = a - b, xm = (a + b) * 0.5f;
                MeshKit.WBox("Lambris_Onyx", g, new Vector3(xm, YH + 1.25f, zFace - s * 0.03f), new Vector3(len, 2.5f, 0.06f), Pal.OnyxRouge, 0f, false);
                MeshKit.WBox("Bandeau_Marbre_Vert", g, new Vector3(xm, YH + 2.62f, zFace - s * 0.035f), new Vector3(len, 0.24f, 0.07f), Pal.MarbreVert, 0f, false);
            }

            // Escalier de marbre rose (12 marches) et palier
            BuildKit.Stairs("Escalier_Marbre_Rose", g, new Vector3(xs0, YH, zStair), -90f, 1.5f, AisleSteps, Rise, Tread, Pal.MarbreRose);
            BuildKit.Box("Palier", g, new Vector3((xs1 + xd1 - 0.15f) * 0.5f, (YH + YL) * 0.5f, zStair), new Vector3(xs1 - xd1 + 0.15f, YL - YH, 1.5f), Pal.MarbreRose);
            float zPar = zStair - s * 0.82f;
            const int seg = 9;
            float runEnd = xd1 - 0.15f;
            float segLen = (xs0 - runEnd) / seg;
            for (int k = 0; k < seg; k++)
            {
                float xm = xs0 - (k + 0.5f) * segLen;
                float steps = Mathf.Clamp((xs0 - xm) / Tread, 0f, AisleSteps);
                float top = YH + steps * Rise + 0.95f;
                BuildKit.Box("Muret", g, new Vector3(xm, (YH + top) * 0.5f, zPar), new Vector3(segLen + 0.01f, top - YH, 0.16f), Pal.Marbre);
            }
            BuildKit.Box("Muret_Palier", g, new Vector3(runEnd - 0.08f, (YH + YL + 0.95f) * 0.5f, zStair), new Vector3(0.16f, YL + 0.95f - YH, 1.6f), Pal.Marbre);

            // Cage d'escalier derrière la baie (la suite de la montée), et transition vers l'étage
            float zCage = zWall + s * 1.1f;
            BuildKit.Box("Sol_Cage", g, new Vector3((xd0 + xd1) * 0.5f, (YH + YL) * 0.5f, zCage), new Vector3(xd0 - xd1 + 0.4f, YL - YH, 1.8f), Pal.MarbreRose);
            BuildKit.Stairs("Escalier_Suite", g, new Vector3((xd0 + xd1) * 0.5f, YL, zWall + s * 1.0f), nord ? 0f : 180f, 1.2f, 4, Rise, Tread, Pal.MarbreRose, false);
            MeshKit.WBox("Cage_Mur_E", g, new Vector3(xd0 + 0.2f, YL + 1.6f, zCage), new Vector3(0.4f, 3.2f, 2f), Pal.Chaux);
            MeshKit.WBox("Cage_Mur_O", g, new Vector3(xd1 - 0.2f, YL + 1.6f, zCage), new Vector3(0.4f, 3.2f, 2f), Pal.Chaux);
            MeshKit.WBox("Cage_Fond", g, new Vector3((xd0 + xd1) * 0.5f, YL + 1.6f, zWall + s * 2.2f), new Vector3(2.1f, 3.2f, 0.4f), Pal.Chaux);
            BuildKit.Box("Cage_Plafond", g, new Vector3((xd0 + xd1) * 0.5f, YL + 3.3f, zCage), new Vector3(2.1f, 0.2f, 2.2f), Pal.Chaux, 0f, false);
            PropsInterieur.LanterneMurale(g, new Vector3((xd0 + xd1) * 0.5f, YL + 2.4f, zWall + s * 2.0f), nord ? 0f : 180f, 1.2f, 5f);
            if (avecTransition)
                BuildKit.Transition(g, new Vector3((xd0 + xd1) * 0.5f, YL + 1.2f, zWall + s * 0.55f), new Vector3(1.2f, 2.4f, 0.5f), NextScene, nord ? "FromHall" : "FromHallSud");

            // Mobilier : divans rouges, tapis, niche de marbre noir (nord), lampes de bronze
            float yawWall = nord ? 0f : 180f;
            PropsInterieur.Divan(g, new Vector3(-45.3f, YH, zFace - s * 0.45f), yawWall, 2.4f, 0.8f, Pal.VeloursRouge);
            PropsInterieur.Tapis(g, new Vector3(-45f, YH, zc - s * 0.2f), 90f, 1.6f, 2.6f);
            if (nord)
                PropsHall.NicheMarbreNoir(g, new Vector3(-53.6f, YH, zFace), 0f);
            else
            {
                PropsInterieur.Divan(g, new Vector3(-53.5f, YH, zFace - s * 0.45f), yawWall, 2.8f, 0.8f, Pal.VeloursRouge);
                PropsInterieur.TableHexagonale(g, new Vector3(-53.2f, YH, zFace - s * 1.25f));
            }
            PropsInterieur.TableHexagonale(g, new Vector3(-43.75f, YH, zFace - s * 1.2f));
            foreach (float x in new[] { -45.2f, -53.6f })
                PropsInterieur.LustreDisque(g, new Vector3(x, YG - 0.3f, zc - s * 0.4f), 1.2f, 0.55f, 1.3f, 7f, false, Pal.Bronze);

            if (nord)
                BuildKit.Info(g, new Vector3(-45.8f, YH + 1.2f, zStair), new Vector3(1.4f, 2.4f, 1.5f), "Le baron d'Erlanger et la musique",
                    "Rodolphe d'Erlanger (1872-1932) a consacré sa vie à l'étude de la musique arabe : son grand ouvrage, " +
                    "« La Musique arabe », compte six volumes. Aujourd'hui, le palais abrite le Centre des musiques arabes " +
                    "et méditerranéennes.\nMontez l'escalier vers l'étage.");
        }

        // =====================================================================  TRANSEPT OUEST (DEVANT LE BIT GAÂD, SOUS LA LOGE)
        static void BuildTranseptOuest(Transform root, bool avecPlafond)
        {
            var g = BuildKit.Group("Transept_Ouest", root);
            float xc = (XW + XT) * 0.5f;   // -57,1
            float w = XW - XT;             // 3,6 m
            float h = YG - YH;             // 5,2 m

            // Grandes dalles rose-crème posées en diagonale à l'ouest du bord ouest de la vasque (x = -58,9..-50,05) ; damier à l'est
            MeshKit.WBox("Sol_Dalles_Ouest", g, new Vector3(-54.475f, YH - 0.105f, ZA), new Vector3(8.85f, 0.21f, 16f), Pal.SolDalles);

            // Murs nord et sud du transept, raccordés jusqu'au mur du bit gaâd (x -59,4)
            for (int s = -1; s <= 1; s += 2)
            {
                float zWall = ZA + s * 8f;
                float zFace = zWall - s * 0.25f;
                MeshKit.WBox(s > 0 ? "Mur_Transept_N" : "Mur_Transept_S", g,
                             new Vector3(-57.35f, YH + h * 0.5f, zWall), new Vector3(4.1f, h, 0.5f), Pal.StucTreillis);
                MeshKit.WBox("Lambris_Marbre", g, new Vector3(xc, YH + 1.2f, zFace - s * 0.02f), new Vector3(w, 2.4f, 0.04f), Pal.MarbreBlancPanneau, 0f, false);
                BuildKit.Box("Filet_Vert", g, new Vector3(xc, YH + 2.46f, zFace - s * 0.025f), new Vector3(w, 0.12f, 0.05f), Pal.MarbreVert, 0f, false);

                // Pas de cloison : les arcades basses (prolongées ci-dessous jusqu'au mur ouest)
                // séparent seules les salles latérales de l'espace central (frames 069-075)

                // Plafonds des salles latérales (le centre z 76..80 reste 100 % ouvert sous la loge)
                if (avecPlafond)
                {
                    BuildKit.Box("Plafond_Alcove", g, new Vector3(xc, YG - 0.1f, ZA + s * 5f), new Vector3(w, 0.2f, 6f), Pal.Chaux, 0f, false);
                }
                else
                {
                    // En scène 3, Z3 couvre z 74,25..76 et 80..81,75 ; on ferme les bandes externes 70..74,25 et 81,75..86
                    BuildKit.Box("Plafond_Alcove_Ext", g, new Vector3(xc, YG - 0.1f, ZA + s * 5.875f), new Vector3(w, 0.2f, 4.25f), Pal.Chaux, 0f, false);
                }
            }

            // ---------------------------------------------------------------- Arcades basses ouest
            // (frames 072 & 075 : les arcades des bas-côtés se PROLONGENT d'une baie jusqu'au
            // mur ouest et ouvrent sur la salle à manger (sud) et le salon (nord). AUCUN écran
            // de colonnes devant la porte du bit gaâd — l'espace central y reste ouvert)
            for (int s = -1; s <= 1; s += 2)
            {
                float z = ZA + s * 4f;
                var piers = MeshKit.ArcadeWall(s < 0 ? "Arcade_Ouest_Sud" : "Arcade_Ouest_Nord", g, new Vector3(XW, YH, z), 180f,
                                               3.6f, YG - YH - 0.02f, 0.5f, 1, 2.0f, 3.0f, 12f, Pal.StucTreillis, Pal.Stuc, 0.28f);
                foreach (float px in piers)
                {
                    float x = XW - px;
                    PropsHall.ColonnesJumelees(g, new Vector3(x, YH, z - s * 0.42f), 0f, 3.0f, 0.1f, Pal.MarbreColonne);
                }
            }

            // ---------------------------------------------------------------- Salle latérale nord : petit salon
            // (frames 080 & 086 : divans jaunes, fenêtre à coussins avec banc tourné sur le
            // mur nord, lampe à abat-jour crème, table ronde et fauteuils sombres)
            Material veloursJaune = BuildKit.Mat("Velours_Jaune", new Color(0.82f, 0.63f, 0.24f), 0.2f);
            PropsInterieur.Tapis(g, new Vector3(-56.8f, YH, 83.6f), 90f, 2.0f, 2.8f);
            PropsInterieur.Divan(g, new Vector3(-55.35f, YH, 85.22f), 0f, 1.65f, 0.8f, veloursJaune);
            PropsInterieur.Divan(g, new Vector3(-58.4f, YH, 83.6f), -90f, 2.0f, 0.8f, veloursJaune);
            PropsInterieur.FenetreInterieure(g, new Vector3(xc, YH + 0.44f, 85.72f), 0f, 1.5f, 1.88f);
            BuildKit.PointLight("Lumiere_Fenetre_Nord", g, new Vector3(xc, YH + 1.65f, 85.15f), new Color(0.95f, 0.97f, 1.0f), 0.95f, 6f, false);
            var banc = BuildKit.Group("Banc_Tourne", g, new Vector3(xc, YH, 85.28f), new Vector3(0f, 0f, 0f));
            BuildKit.Box("Assise", banc, new Vector3(0f, 0.42f, 0f), new Vector3(1.5f, 0.14f, 0.44f), Pal.BoisSombre, 0f, false);
            BuildKit.Box("Matelas_Banc", banc, new Vector3(0f, 0.51f, 0.02f), new Vector3(1.38f, 0.05f, 0.38f), veloursJaune, 0f, false);
            foreach (float cx in new[] { -0.42f, 0.42f })
                BuildKit.BoxE("Coussin_Banc", banc, new Vector3(cx, 0.65f, -0.05f), new Vector3(0.32f, 0.24f, 0.11f), Pal.Coussin(cx < 0f ? 0 : 1), new Vector3(-14f, 0f, 0f), false);
            for (int i = 0; i <= 9; i++)
                BuildKit.Cyl("Barreau", banc, new Vector3(-0.7f + i * 0.156f, 0.72f, -0.16f), 0.02f, 0.56f, Pal.BoisTourne);
            BuildKit.Box("Dossier", banc, new Vector3(0f, 1.01f, -0.16f), new Vector3(1.5f, 0.06f, 0.05f), Pal.BoisSombre, 0f, false);
            foreach (float bx in new[] { -0.72f, 0.72f })
                BuildKit.Box("Montant", banc, new Vector3(bx, 0.75f, -0.08f), new Vector3(0.06f, 0.72f, 0.28f), Pal.BoisSombre, 0f, false);
            PropsInterieur.PlateauCuivre(g, new Vector3(-56.9f, YH, 83.4f), 0.48f, 0.4f);
            PropsInterieur.LanterneMurale(g, new Vector3(-58.86f, YH + 2.1f, 82.9f), -90f, 1.1f, 6f);
            PropsHall.LigneCordons(g, "Cordons_Alcove_N", new[] { new Vector3(-56.26f, YH, 81.95f), new Vector3(-57.10f, YH, 81.95f), new Vector3(-57.94f, YH, 81.95f) });
            PropsInterieur.LustreDisque(g, new Vector3(xc, YG - 0.25f, 83.4f), 1.1f, 0.55f, 1.4f, 8f, false, Pal.Bronze);

            // ---------------------------------------------------------------- Salle latérale sud : salle à manger
            // (photo 145406 : table le long du mur sud, chaises cannées, fourneau en alcôve
            // arquée au vase vert sur le mur sud, grande porte sculptée sombre au mur ouest)
            Material faience = BuildKit.Mat("Faience_Bleue", new Color(0.22f, 0.4f, 0.62f), 0.4f);
            Material vaseVert = BuildKit.Mat("Vase_Vert", new Color(0.3f, 0.55f, 0.3f), 0.5f);
            PropsInterieur.Tapis(g, new Vector3(-56.3f, YH, 71.6f), 0f, 2.6f, 2.6f);
            PropsInterieur.TableSalleAManger(g, new Vector3(-56.3f, YH, 71.3f), 0f, 2.55f, 0.9f);
            for (int v = -1; v <= 1; v += 2)
            {
                var vp = new Vector3(-56.3f + v * 0.85f, YH + 0.8f, 71.3f + v * 0.18f);
                BuildKit.Cyl("Vase_Panse", g, vp + Vector3.up * 0.17f, 0.075f, 0.2f, faience);
                BuildKit.Cyl("Vase_Col", g, vp + Vector3.up * 0.31f, 0.04f, 0.1f, faience);
                BuildKit.Sph("Vase_Couvercle", g, vp + Vector3.up * 0.38f, Vector3.one * 0.07f, faience);
            }
            // Fourneau de la salle à manger : alcôve arquée de marbre, foyer noir,
            // vase de verre vert et poterie bleue sur le manteau (photo 145406)
            var cheminee = BuildKit.Group("Fourneau_Sud", g, new Vector3(-58.0f, YH, 70.45f), new Vector3(0f, 180f, 0f));
            BuildKit.Box("Traverse", cheminee, new Vector3(0f, 1.42f, 0f), new Vector3(1.5f, 0.12f, 0.38f), Pal.Marbre, 0f, false);
            BuildKit.Box("Manteau", cheminee, new Vector3(0f, 1.53f, 0f), new Vector3(1.6f, 0.08f, 0.44f), Pal.Marbre, 0f, false);
            foreach (float cxs in new[] { -0.62f, 0.62f })
                BuildKit.Box("Montant", cheminee, new Vector3(cxs, 0.87f, 0f), new Vector3(0.26f, 1.15f, 0.4f), Pal.Marbre, 0f, false);
            BuildKit.Box("Foyer", cheminee, new Vector3(0f, 0.3f, 0.03f), new Vector3(0.98f, 0.6f, 0.3f), Pal.Noir, 0f, false);
            BuildKit.Arch("Arc_Fourneau", cheminee, new Vector3(0f, 0.5f, 0.06f), 0f, 1.05f, 0.1f, 0.28f, 0.12f, Pal.Marbre, 25f, 12, false);
            BuildKit.Cyl("Vase_Vert", cheminee, new Vector3(-0.45f, 1.70f, 0f), 0.07f, 0.26f, vaseVert);
            BuildKit.Sph("Vase_Vert_Col", cheminee, new Vector3(-0.45f, 1.88f, 0f), new Vector3(0.05f, 0.08f, 0.05f), vaseVert);
            BuildKit.Cyl("Poterie", cheminee, new Vector3(0.42f, 1.67f, 0f), 0.06f, 0.2f, faience);
            // Grande porte sculptée sombre sur le mur ouest (photo 145406)
            PropsInterieur.PorteSculptee(g, new Vector3(XT - 0.05f, YH, 72.0f), -90f, 1.5f, 2.8f);
            PropsHall.LigneCordons(g, "Cordons_Alcove_S", new[] { new Vector3(-56.26f, YH, 74.05f), new Vector3(-57.10f, YH, 74.05f), new Vector3(-57.94f, YH, 74.05f) });
            PropsInterieur.LustreDisque(g, new Vector3(xc, YG - 0.25f, 71.8f), 1.1f, 0.55f, 1.4f, 8f, false, Pal.Bronze);

            // Divans pourpres à dossier tourné de part et d'autre de la porte du bit gaâd
            // (photo 145353 : adossés au mur ouest, près de la porte), tables et tapis sombres
            PropsInterieur.Divan(g, new Vector3(XT + 0.52f, YH, 76.2f), -90f, 1.7f, 0.8f, Pal.VeloursPourpre);
            PropsInterieur.Divan(g, new Vector3(XT + 0.52f, YH, 79.8f), -90f, 1.7f, 0.8f, Pal.VeloursPourpre);
            PropsInterieur.TableHexagonale(g, new Vector3(XT + 0.55f, YH, 75.05f), 0.17f, 0.5f);
            PropsInterieur.TableHexagonale(g, new Vector3(XT + 0.55f, YH, 80.95f), 0.17f, 0.5f);
            // Tapis avancés de 45 cm : à x = -57,50 ils s'enfonçaient de 32 cm sous l'assise
            // des divans (le divan occupe x -58,78..-57,98). Le bord est du tapis arrive
            // maintenant à x = -57,85, soit 13 cm devant le divan ; largeur inchangée (1,60 m).
            PropsInterieur.Tapis(g, new Vector3(-57.05f, YH, 76.2f), 0f, 1.6f, 1.2f);
            PropsInterieur.Tapis(g, new Vector3(-57.05f, YH, 79.8f), 0f, 1.6f, 1.2f);
            // Guéridons traditionnels au centre de chaque tapis (tapis x -57,85..-56,25, soit un
            // centre à -57,05 ; plateau de la table x -57,33..-56,77 : 65 cm devant l'assise).
            PropsInterieur.TableBasseIncrustee(g, new Vector3(-57.05f, YH, 76.2f));
            PropsInterieur.TableBasseIncrustee(g, new Vector3(-57.05f, YH, 79.8f));
        }

        // =====================================================================  FOND DE LA NEF : PORTE DU BIT GAÂD, ROSACES, MOUCHARABIEHS
        /// <summary>Rez-de-chaussée du fond ouest : murs bas en x = -59,15 (à l'ouest de la loge),
        /// porte du bit gaâd, encadrement de marbre, panneaux et rosaces de stuc.</summary>
        static void BuildFondOuestBas(Transform root)
        {
            var g = BuildKit.Group("Fond_Ouest", root);
            const float xw = XT - 0.25f;   // -59,15 : face est en x = -58,9 (bord ouest de la loge)
            const float xf = XT + 0.03f;
            const float dw = 1.5f, dh = 2.9f;   // photos officielles : porte rectangulaire ≈ 1,5 × 2,9 m

            // Mur bas (rez-de-chaussée), percé de la porte du bit gaâd
            MeshKit.WBox("Mur_Bas_S", g, new Vector3(xw, YH + (YG - YH - 0.02f) * 0.5f, (70f + ZA - dw * 0.5f) * 0.5f), new Vector3(0.5f, YG - YH - 0.02f, ZA - dw * 0.5f - 70f), Pal.StucTreillis);
            MeshKit.WBox("Mur_Bas_N", g, new Vector3(xw, YH + (YG - YH - 0.02f) * 0.5f, (86f + ZA + dw * 0.5f) * 0.5f), new Vector3(0.5f, YG - YH - 0.02f, 86f - ZA - dw * 0.5f), Pal.StucTreillis);
            MeshKit.WBox("Linteau", g, new Vector3(xw, (YH + dh + YG - 0.02f) * 0.5f, ZA), new Vector3(0.5f, YG - YH - dh - 0.02f, dw), Pal.StucTreillis);

            // Encadrement de marbre, panneaux de marbre blanc, rosaces de stuc
            BuildKit.Box("Encadrement_G", g, new Vector3(xf - 0.03f, YH + dh * 0.5f, ZA - dw * 0.5f - 0.1f), new Vector3(0.08f, dh, 0.2f), Pal.Marbre, 0f, false);
            BuildKit.Box("Encadrement_D", g, new Vector3(xf - 0.03f, YH + dh * 0.5f, ZA + dw * 0.5f + 0.1f), new Vector3(0.08f, dh, 0.2f), Pal.Marbre, 0f, false);
            BuildKit.Box("Encadrement_H", g, new Vector3(xf - 0.03f, YH + dh + 0.1f, ZA), new Vector3(0.08f, 0.2f, dw + 0.4f), Pal.Marbre, 0f, false);
            for (int s = -1; s <= 1; s += 2)
            {
                float zp = ZA + s * (dw * 0.5f + 0.2f + 1.27f);
                MeshKit.WBox("Panneaux_Marbre", g, new Vector3(xf, YH + 1.2f, zp), new Vector3(0.04f, 2.4f, 2.55f), Pal.MarbreBlancPanneau, 0f, false);
                // Bandeau de marbre vert sombre et rosaces sur fond de marbre blanc uni (frame_075).
                // Décor volontairement dépouillé : plus aucune applique de stuc devant le lambris.
                MeshKit.WBox("Bandeau_Marbre_Vert", g, new Vector3(xf + 0.005f, YH + 1.85f, zp), new Vector3(0.05f, 0.22f, 2.55f), Pal.MarbreVert, 0f, false);
                // Grande rosace ronde de stuc dans son panneau carré, au-dessus du bandeau
                // (photos officielles : un panneau à rosace de chaque côté de la porte)
                BuildKit.Box("Fond_Rosace", g, new Vector3(xf + 0.012f, YH + 3.05f, zp), new Vector3(0.03f, 1.7f, 1.7f), Pal.MarbreBlancPanneau, 0f, false);
                BuildKit.Box("Rosace", g, new Vector3(xf + 0.032f, YH + 3.05f, zp), new Vector3(1.5f, 1.5f, 0.03f), Pal.RosaceStuc, -90f, false);
                // (Les deux arcatures aveugles qui flanquaient la rosace et la frise de petits
                // arcs sous la corniche ont été retirées : plaques de stuc de 5 cm posées devant
                // le lambris, elles « flottaient » devant le mur et le desservaient.)
            }
            // (Les 5 petits arcs lobés au-dessus du linteau de la porte ont aussi été retirés :
            // même défaut que les arcatures des rosaces, ils flottaient devant le stuc du mur.)

            // Couronnement du mur (photos) : corniche de stuc saillante, puis plafond de
            // cèdre sombre qui entoure la loge (pas de colonnes engagées devant la porte)
            BuildKit.Box("Corniche_Fond", g, new Vector3(xf + 0.025f, YH + 4.62f, ZA), new Vector3(0.09f, 0.18f, 16f), Pal.Stuc, 0f, false);
            MeshKit.WBox("Bois_Sombre_Fond", g, new Vector3(xf + 0.02f, YH + 4.905f, ZA), new Vector3(0.05f, 0.37f, 16f), Pal.BoisSombre, 0f, false);
        }

        /// <summary>Partie galerie du fond ouest (Scène 2 uniquement) : murs hauts du couloir Z3 entourant
        /// la loge sur ses 4 côtés (nord, sud, ouest, retours coursive), passerelle et arcade des 3 arcs,
        /// puis la vraie loge de moucharabiehs en cèdre (aucune ouverture vers le ciel).</summary>
        static void BuildFondOuestHaut(Transform root)
        {
            var g = BuildKit.Group("Fond_Ouest_Haut", root);
            float hTour = YC - YG + 0.2f;
            float yMid = YG + hTour * 0.5f;

            // Enveloppe complète du couloir haut Z3 autour de la loge (comme en Scène 3) :
            // empêche toute percée vers le ciel lorsqu'on regarde la loge depuis le hall d'entrée
            MeshKit.WBox("Mur_Tour_Ouest_Fond", g, new Vector3(-61.4f, yMid, ZA), new Vector3(0.4f, hTour, 8.2f), Pal.Chaux, 0f, false);
            MeshKit.WBox("Mur_Tour_Ouest_Sud", g, new Vector3(-58.4f, yMid, 74.15f), new Vector3(6.2f, hTour, 0.2f), Pal.Chaux, 0f, false);
            MeshKit.WBox("Mur_Tour_Ouest_Nord", g, new Vector3(-58.4f, yMid, 81.80f), new Vector3(6.2f, hTour, 0.2f), Pal.Chaux, 0f, false);
            MeshKit.WBox("Mur_Coursive_Sud_O", g, new Vector3(-55.5f, yMid, 72.125f), new Vector3(0.4f, hTour, 4.25f), Pal.Chaux, 0f, false);
            MeshKit.WBox("Mur_Coursive_Nord_O", g, new Vector3(-55.5f, yMid, 83.875f), new Vector3(0.4f, hTour, 4.25f), Pal.Chaux, 0f, false);

            // Sol du passage ouest (x -61,4..-58,9) et plafond complet au-dessus du tour ouest + loge
            MeshKit.WBox("Sol_Passage_Ouest_Haut", g, new Vector3(-60.15f, YG - 0.1f, ZA), new Vector3(2.5f, 0.2f, 8.0f), Pal.Chaux, 0f, false);
            BuildKit.Box("Plafond_Ouest_Sombre", g, new Vector3(-58.3f, YC + 0.05f, ZA), new Vector3(6.4f, 0.1f, 8.2f), Pal.Lattes, 0f, false);
            BuildKit.PointLight("Lumiere_Tour_Ouest_Nord", g, new Vector3(-57.1f, YG + 2.4f, 80.9f), new Color(1f, 0.85f, 0.62f), 0.7f, 6f, false);
            BuildKit.PointLight("Lumiere_Tour_Ouest_Sud", g, new Vector3(-57.1f, YG + 2.4f, 75.1f), new Color(1f, 0.85f, 0.62f), 0.7f, 6f, false);

            // Passerelle ouest, balustrade et arcade des 3 grands arcs (mêmes positions que
            // l'étage, scène 3) : depuis devant le bit gaâd, le regard monte à travers l'arcade
            // jusqu'aux 5 travées de la loge (frame_220)
            MeshKit.WBox("Plancher_Passerelle_Ouest", g, new Vector3(-54.5f, YG - 0.15f, ZA), new Vector3(1.56f, 0.3f, 7.5f), Pal.Chaux, 0f, false);
            BuildKit.Box("Bandeau_Passerelle_Ouest", g, new Vector3(-53.48f, YG - 0.15f, ZA), new Vector3(0.04f, 0.34f, 7.5f), Pal.FriseCalligraphie(7.5f, 0.34f), 0f, false);
            PropsHall.Balustrade(g, new Vector3(-53.95f, YG, 74f), new Vector3(-53.95f, YG, 82f));
            MeshKit.WBox("Plafond_Passerelle_Ouest", g, new Vector3(-54.5f, YGc + 0.1f, ZA), new Vector3(1.56f, 0.2f, 7.5f), Pal.Lattes, 0f, false);
            var piers = MeshKit.ArcadeWall("Arcade_Ouest_Haute", g, new Vector3(-53.7f, YG, 74.25f), -90f, 7.5f, YC - YG + 0.3f, 0.4f,
                                           3, 1.5f, 2.9f, 12f, Pal.StucTreillis, Pal.Stuc, 0.16f);
            foreach (float pz in piers)
                PropsHall.ColonnesJumelees(g, new Vector3(-53.4f, YG, 74.25f + pz), 90f, 2.9f, 0.13f, Pal.Marbre, 0.4f);

            // La loge en cèdre rouge, identique à celle de la scène 3 : vide total en dessous,
            // 5 travées à l'est et à l'ouest, 3 au nord et au sud, plafond lumineux orangé
            PropsEtage2.BuildEcranG(g);
        }

        // =====================================================================  SALON « BIT GAÂD »
        static void BuildBitGaad(Transform root)
        {
            var g = BuildKit.Group("Bit_Gaad", root);
            const float x0 = XT - 0.5f, x1 = XT - 6.1f, z0 = 74.5f, z1 = 81.5f;   // -59,4..-65,0 (derrière la loge)
            float xc = (x0 + x1) * 0.5f, w = x0 - x1, d = z1 - z0;
            float h = YB - YH;

            BuildKit.Box("Sol", g, new Vector3(xc, YH - 0.1f, ZA), new Vector3(w, 0.2f, d), Pal.SolHexagones(w, d));
            MeshKit.WBox("Mur_Nord", g, new Vector3(xc, YH + (h + 0.58f) * 0.5f, z1 + 0.25f), new Vector3(w + 1f, h + 0.58f, 0.5f), Pal.StucTreillis);
            MeshKit.WBox("Mur_Sud", g, new Vector3(xc, YH + (h + 0.58f) * 0.5f, z0 - 0.25f), new Vector3(w + 1f, h + 0.58f, 0.5f), Pal.StucTreillis);
            MeshKit.WBox("Mur_Ouest", g, new Vector3(x1 - 0.3f, YH + (h + 0.58f) * 0.5f, ZA), new Vector3(0.6f, h + 0.58f, d + 1f), Pal.StucTreillis);
            PropsInterieur.PlafondCaissons(g, new Vector3(xc, YB, ZA), w, d, 1.4f);

            // Lambris de marbre blanc (panneaux) et filet sombre
            MeshKit.WBox("Lambris_N", g, new Vector3(xc, YH + 1.3f, z1 - 0.02f), new Vector3(w, 2.6f, 0.04f), Pal.MarbreBlancPanneau, 0f, false);
            MeshKit.WBox("Lambris_S", g, new Vector3(xc, YH + 1.3f, z0 + 0.02f), new Vector3(w, 2.6f, 0.04f), Pal.MarbreBlancPanneau, 0f, false);
            MeshKit.WBox("Lambris_O", g, new Vector3(x1 + 0.02f, YH + 1.3f, ZA), new Vector3(0.04f, 2.6f, d), Pal.MarbreBlancPanneau, 0f, false);
            BuildKit.Box("Filet_N", g, new Vector3(xc, YH + 2.63f, z1 - 0.03f), new Vector3(w, 0.06f, 0.05f), Pal.BoisSombre, 0f, false);
            BuildKit.Box("Filet_S", g, new Vector3(xc, YH + 2.63f, z0 + 0.03f), new Vector3(w, 0.06f, 0.05f), Pal.BoisSombre, 0f, false);
            BuildKit.Box("Filet_O", g, new Vector3(x1 + 0.03f, YH + 2.63f, ZA), new Vector3(0.05f, 0.06f, d), Pal.BoisSombre, 0f, false);

            // Fenêtre sur le jardin, vitrail en arc (qamariya) au-dessus
            PropsInterieur.FenetreInterieure(g, new Vector3(x1 + 0.01f, YH + 0.75f, ZA), -90f, 1.8f, 1.75f);
            PropsInterieur.Qamariya(g, new Vector3(x1 + 0.02f, YH + 2.7f, ZA), -90f, 1.6f, 0.8f);
            BuildKit.PointLight("Jour_Fenetre", g, new Vector3(x1 + 0.8f, YH + 1.8f, ZA), new Color(0.88f, 0.92f, 1f), 1.3f, 7f);

            // Colonnettes d'entrée, divans le long des murs, plateau de cuivre
            for (int s = -1; s <= 1; s += 2)
                PropsInterieur.ColonneMarbre(g, new Vector3(x0 - 0.35f, YH, ZA + s * 1.25f), 3.0f, 0.1f, Pal.Marbre);
            PropsInterieur.Divan(g, new Vector3(xc - 0.3f, YH, z1 - 0.45f), 0f, 4.4f, 0.85f);
            PropsInterieur.Divan(g, new Vector3(xc - 0.3f, YH, z0 + 0.45f), 180f, 4.4f, 0.85f);
            PropsInterieur.Divan(g, new Vector3(x1 + 0.45f, YH, ZA), -90f, 2.0f, 0.85f);
            PropsInterieur.TableHexagonale(g, new Vector3(x1 + 0.45f, YH, ZA - 1.45f));
            PropsInterieur.TableHexagonale(g, new Vector3(x1 + 0.45f, YH, ZA + 1.45f));
            PropsInterieur.Tapis(g, new Vector3(xc - 0.3f, YH, ZA), 90f, 2.4f, 3.4f);
            PropsInterieur.PlateauCuivre(g, new Vector3(xc - 0.4f, YH, ZA), 0.7f);
            PropsInterieur.LustreDisque(g, new Vector3(xc - 0.4f, YB, ZA), 1.2f, 0.6f, 1.6f, 8f);

            BuildKit.Info(g, new Vector3(xc + 1f, YH + 1.2f, ZA), new Vector3(2.5f, 2.4f, 5f), "Le bit gaâd",
                "Le « bit gaâd » est la pièce où l'on s'assoit pour recevoir : divans bas couverts de coussins, " +
                "grand plateau de cuivre ciselé, petites tables incrustées de nacre, lambris de marbre et vitrail en arc.");
        }

    }
}
