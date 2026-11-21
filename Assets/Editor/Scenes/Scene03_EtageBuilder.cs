using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// SCÈNE 3 — LE 2ÈME ÉTAGE DU PALAIS ENNEJMA EZZAHRA
    ///
    /// Reproduction fidèle d'après les captures vidéos et photographies de la visite :
    /// 1. Galerie haute en U surplombant la grande nef (balustrades en bois tourné,
    ///    colonnes jumelées de marbre blanc, arcs en stuc, vue plongeante sur la nef en bas) ;
    /// 2. Loge des moucharabiehs en cèdre rouge (5 baies ciselées, vue 3D sur le hall et le bit gaâd) ;
    /// 3. Atelier de peinture du Baron Rodolphe d'Erlanger (vitrine d'exposition de la Musique arabe,
    ///    chevalets d'artiste, toiles peintes, table de travail, gramophone d'époque, portrait du Baron) ;
    /// 4. Grande chambre du Baron (lit bas d'alcôve sous tenture, embrasure à volets sculptés ouverts,
    ///    coffre marqueté de nacre, lampe en laiton, triple arcature mauresque, plafond étoilé d'or) ;
    /// 5. Vestibule d'art et couloirs (console drapée pourpre, céramique de Sidi Bou Saïd, miroir andalou à patères).
    ///
    /// Même repère que les scènes 1 et 2 (+Z = nord, +X = vers la mer).
    /// </summary>
    public static class Scene03_EtageBuilder
    {
        public const string SceneName = "03_Etage_Chambres";
        public const string ScenePath = "Assets/Scenes/03_Etage_Chambres.unity";
        public const string PrevScene = "02_Hall_Entree";

        // Altitudes
        const float YH = -1.28f;            // sol de la grande nef en contrebas
        const float YE = 3.92f;             // sol de l'étage, de la galerie haute et des suites
        const float YCeil = YE + 3.80f;     // plafond de l'étage (+7,72)
        const float YC = 9.60f;             // plafond doré de la grande nef
        const float ZA = 78.0f;             // axe central de la visite

        // Limites de la nef centrale
        const float XE = -43.3f, XW = -55.3f;
        const float ZS = 74.25f, ZN = 81.75f;

        [MenuItem("Ennejma/Phase 1/Scène 3 - Étage et Chambres", priority = 3)]
        public static void Build()
        {
            var scene = BuildKit.NewScene();
            if (!scene.IsValid()) return;
            BuildKit.BeginBuild(1922);

            // Éclairage intérieur chaud, raffiné et lumineux
            BuildKit.SetupInterior(new Color(0.72f, 0.68f, 0.62f), new Color(0.55f, 0.48f, 0.42f), new Color(0.35f, 0.28f, 0.22f), 0.45f);

            var root = new GameObject("=== ETAGE DU PALAIS ===").transform;
            var gameplay = new GameObject("=== GAMEPLAY ===").transform;

            BuildNefContrebas(root);
            BuildGalerieHaute(root);
            BuildStairwellsAndLandings(root, gameplay);
            BuildLogeMoucharabiehs(root);
            BuildAtelierPeinture(root);
            BuildChambreBaron(root);
            BuildCouloirArt(root);

            BuildKit.SaveScene(scene, SceneName);
            if (!Application.isBatchMode)
                EditorUtility.DisplayDialog("Ennejma Ezzahra",
                    "Scène 3 (2ème étage du Palais Ennejma Ezzahra) construite avec succès !\n\nAppuyez sur Play pour explorer l'étage.", "OK");
        }

        /// <summary>Génère la scène puis enregistre les captures de contrôle dans Screenshots/ (mode batch).</summary>
        public static void BuildAndCapture()
        {
            Build();
            CaptureTool.Capture(ScenePath, "scene03", CaptureTool.Scene03Poses);
        }

        // ========================================================================= 1. VUE PLONGEANTE SUR LA NEF EN CONTREBAS
        /// <summary>
        /// Reconstruit intégralement le rez-de-chaussée visible depuis la galerie haute :
        /// sol en damier, vasque centrale avec veilleuse, rigole d'eau, arcades basses et murs d'onyx.
        /// </summary>
        static void BuildNefContrebas(Transform root)
        {
            var g = BuildKit.Group("Nef_En_Contrebas", root);

            // Sol damier de la nef centrale en bas
            MeshKit.WBox("Sol_Nef_Bas", g, new Vector3(-49.3f, YH - 0.1f, ZA), new Vector3(12.5f, 0.2f, 7.8f), Pal.SolDamier);

            // Rigole d'eau et vasque de marbre avec veilleuse
            BuildKit.Box("Rigole_Bas", g, new Vector3(-47.7f, YH + 0.005f, ZA), new Vector3(7.5f, 0.01f, 0.22f), Pal.EauSombre, 0f, false);
            for (int s = -1; s <= 1; s += 2)
                BuildKit.Box("Rigole_Bordure", g, new Vector3(-47.7f, YH + 0.006f, ZA + s * 0.17f), new Vector3(7.5f, 0.012f, 0.12f), Pal.Marbre, 0f, false);
            PropsHall.Vasque(g, new Vector3(-52.2f, YH, ZA));

            // Sols et murs des bas-côtés nord et sud en bas
            for (int s = -1; s <= 1; s += 2)
            {
                float zc = ZA + s * 6.0f;
                float zWall = ZA + s * 8.0f;
                float zArc = ZA + s * 3.75f;

                MeshKit.WBox("Sol_BasCote_Bas", g, new Vector3(-49.3f, YH - 0.1f, zc), new Vector3(12.5f, 0.2f, 4.2f), Pal.SolDamier);
                MeshKit.WBox("Mur_BasCote_Bas", g, new Vector3(-49.3f, (YH + YE) * 0.5f, zWall), new Vector3(12.5f, YE - YH, 0.4f), Pal.Stuc);
                MeshKit.WBox("Lambris_Onyx_Bas", g, new Vector3(-49.3f, YH + 1.25f, zWall - s * 0.18f), new Vector3(12.3f, 2.5f, 0.05f), Pal.OnyxRouge, 0f, false);

                // 4 arcades basses sur colonnes jumelées de marbre rose
                var piers = MeshKit.ArcadeWall(s < 0 ? "Arcade_Basse_Sud" : "Arcade_Basse_Nord", g, new Vector3(XE, YH, zArc), 180f,
                                               12f, YE - YH, 0.5f, 4, 2.0f, 3.0f, 12f, Pal.StucTreillis, Pal.Stuc, 0.28f);
                foreach (float px in piers)
                {
                    float x = XE - px;
                    PropsHall.ColonnesJumelees(g, new Vector3(x, YH, zArc - s * 0.42f), 0f, 3.0f, 0.1f, Pal.MarbreColonne);
                }
            }

            // Mur est de la nef en bas (arche de la descente)
            MeshKit.WBox("Mur_Est_Bas", g, new Vector3(XE + 0.2f, (YH + YE) * 0.5f, ZA), new Vector3(0.4f, YE - YH, 16.0f), Pal.StucTreillis);

            // Mur ouest de la nef en bas (porte du bit gaâd avec rosaces de stuc)
            MeshKit.WBox("Mur_Ouest_Bas", g, new Vector3(XW - 0.2f, (YH + YE) * 0.5f, ZA), new Vector3(0.4f, YE - YH, 16.0f), Pal.StucTreillis);
            for (int s = -1; s <= 1; s += 2)
            {
                float zp = ZA + s * 2.3f;
                BuildKit.Box("Rosace_Stuc", g, new Vector3(XW - 0.01f, YH + 3.5f, zp), new Vector3(1.7f, 1.7f, 0.03f), Pal.RosaceStuc, -90f, false);
            }
        }

        // ========================================================================= 2. LA GALERIE HAUTE SURPLOMBANT LA NEF
        /// <summary>
        /// Coursives nord, sud, passerelle est et coursive ouest bordées de balustrades en bois tourné (frame 600).
        /// </summary>
        static void BuildGalerieHaute(Transform root)
        {
            var g = BuildKit.Group("Galerie_Haute", root);

            // Planchers de coursive (marbre blanc veiné avec tapis de couloir orientés dans le sens de la marche)
            // 1. Coursive Nord (de z = 81.75 à 86.0)
            MeshKit.WBox("Sol_Coursive_Nord", g, new Vector3(-49.3f, YE - 0.1f, 83.875f), new Vector3(12.0f, 0.2f, 4.25f), Pal.MarbreBlancPanneau);
            PropsInterieur.Tapis(g, new Vector3(-49.3f, YE, 83.875f), 90f, 1.4f, 10.5f);

            // 2. Coursive Sud (de z = 70.0 à 74.25)
            MeshKit.WBox("Sol_Coursive_Sud", g, new Vector3(-49.3f, YE - 0.1f, 72.125f), new Vector3(12.0f, 0.2f, 4.25f), Pal.MarbreBlancPanneau);
            PropsInterieur.Tapis(g, new Vector3(-49.3f, YE, 72.125f), 90f, 1.4f, 10.5f);

            // 3. Passerelle Est (reliant coursive nord et sud côté entrée)
            MeshKit.WBox("Sol_Passerelle_Est", g, new Vector3(-42.4f, YE - 0.1f, ZA), new Vector3(1.8f, 0.2f, 16.0f), Pal.MarbreBlancPanneau);
            PropsInterieur.Tapis(g, new Vector3(-42.4f, YE, ZA), 0f, 1.4f, 7.5f);

            // 4. Passerelle Ouest (devant la loge des moucharabiehs)
            MeshKit.WBox("Sol_Passerelle_Ouest", g, new Vector3(-54.5f, YE - 0.1f, ZA), new Vector3(1.6f, 0.2f, 7.5f), Pal.MarbreBlancPanneau);

            // Balustrades en bois tourné le long du vide central (hauteur 1.05m)
            PropsHall.Balustrade(g, new Vector3(XE, YE, ZN), new Vector3(XW, YE, ZN), 1.05f);
            PropsHall.Balustrade(g, new Vector3(XE, YE, ZS), new Vector3(XW, YE, ZS), 1.05f);
            PropsHall.Balustrade(g, new Vector3(XE, YE, ZS), new Vector3(XE, YE, ZN), 1.05f);

            // Colonnettes de marbre blanc et arcs hauts en stuc ciselé au-dessus du vide (frame 600)
            for (int s = -1; s <= 1; s += 2)
            {
                float zArc = s > 0 ? ZN : ZS;
                var piers = MeshKit.ArcadeWall(s < 0 ? "Arcades_Hautes_Sud" : "Arcades_Hautes_Nord", g, new Vector3(XE, YE, zArc), 180f,
                                               12f, YC - YE, 0.4f, 6, 1.3f, 2.3f, 0f, Pal.StucTreillis, Pal.Stuc, 0.16f, false);
                for (int i = 0; i < piers.Length; i++)
                {
                    float x = XE - piers[i];
                    PropsHall.ColonnesJumelees(g, new Vector3(x, YE, zArc - s * 0.28f), 0f, 2.3f, 0.06f, Pal.Marbre, 0.2f);
                }

                // Plafond en lattes de bois au-dessus de la coursive
                float zMid = s > 0 ? 83.875f : 72.125f;
                MeshKit.WBox("Plafond_Coursive", g, new Vector3(-49.3f, YCeil + 0.1f, zMid), new Vector3(12.0f, 0.2f, 4.25f), Pal.Lattes, 0f, false);

                // Lustres en disque de bronze suspendus au plafond de la coursive
                foreach (float x in new[] { -46.0f, -52.5f })
                    PropsInterieur.LustreDisque(g, new Vector3(x, YCeil, zMid), 1.1f, 0.5f, 1.3f, 7f, false, Pal.Bronze);
            }

            // Mur Est s'élevant jusqu'au plafond doré (fermeture complète sans jour de ciel)
            MeshKit.WBox("Mur_Est_Galerie", g, new Vector3(-43.0f, (YE + YC) * 0.5f, ZA), new Vector3(0.4f, YC - YE, 16.0f), Pal.StucTreillis);
            // Petit balcon supérieur avec arc mauresque et fenêtre bleue (frames 100 et 600)
            BuildKit.Box("Balcon_Avance", g, new Vector3(-43.4f, YE + 0.5f, ZA), new Vector3(0.8f, 0.25f, 2.6f), Pal.BoisTourne, 0f, true);
            PropsHall.Balustrade(g, new Vector3(-43.75f, YE + 0.6f, ZA - 1.2f), new Vector3(-43.75f, YE + 0.6f, ZA + 1.2f), 0.95f);
            BuildKit.Arch("Arc_Fenetre_Bleue", g, new Vector3(-43.15f, YE + 1.2f, ZA), 90f, 2.2f, 2.6f, 0.2f, 0.2f, Pal.BoisDore, 12f, 12, false);
            BuildKit.Box("Vitre_Bleue_SBS", g, new Vector3(-42.98f, YE + 2.5f, ZA), new Vector3(0.04f, 2.2f, 1.8f), Pal.BleuSBS, 0f, false);

            // Mur Ouest fermant au-dessus des moucharabiehs jusqu'au plafond doré
            MeshKit.WBox("Mur_Ouest_Haut", g, new Vector3(-55.4f, (YCeil + YC) * 0.5f, ZA), new Vector3(0.4f, YC - YCeil, 16.0f), Pal.Chaux);

            // Plafond doré exceptionnel de la nef au sommet (YC = 9.60) couvrant jusqu'au mur est
            BuildKit.Box("Plafond_Dore_Nef", g, new Vector3(-49.15f, YC + 0.05f, ZA), new Vector3(12.7f, 0.1f, 7.8f), Pal.PlafondDore(new Vector2(1.5f, 2.5f)), 0f, false);
            // Grande lanterne de bronze suspendue au centre de la nef
            PropsHall.LanterneSuspendue(g, new Vector3(-48.8f, YC, ZA), 3.2f, 0.9f, 2.5f, 18f, true);

            // Information pour le visiteur
            BuildKit.Info(g, new Vector3(-49.0f, YE + 1.2f, 82.5f), new Vector3(2.5f, 2.2f, 2.0f), "La Galerie Haute",
                "Depuis cette coursive bordée de balustrades en bois tourné, le visiteur domine la grande nef du rez-de-chaussée.\n" +
                "Levez les yeux : le plafond en bois doré est inspiré des plus beaux palais nasrides de l'Alhambra de Grenade.");
        }

        // ========================================================================= 3. ESCALIERS D'ACCÈS ET PALIERS
        /// <summary>
        /// Escaliers de marbre rose arrivant du rez-de-chaussée (Scène 2) avec transitions fluides.
        /// </summary>
        static void BuildStairwellsAndLandings(Transform root, Transform gameplay)
        {
            var g = BuildKit.Group("Escaliers_Et_Paliers", root);

            // ------------------------------------------------------------- 1. Escalier Nord (Accès principal)
            const float xStairN = -50.95f;
            const float zMurN = 86.0f;

            // Cage d'escalier en marbre rose
            MeshKit.WBox("Cage_Mur_Nord_O", g, new Vector3(xStairN - 1.2f, YE + 0.9f, zMurN + 1.25f), new Vector3(0.35f, 4.0f, 2.5f), Pal.MarbreRose);
            MeshKit.WBox("Cage_Mur_Nord_E", g, new Vector3(xStairN + 1.2f, YE + 0.9f, zMurN + 1.25f), new Vector3(0.35f, 4.0f, 2.5f), Pal.MarbreRose);
            MeshKit.WBox("Cage_Mur_Nord_Fond", g, new Vector3(xStairN, YE + 0.9f, zMurN + 2.5f), new Vector3(2.4f, 4.0f, 0.35f), Pal.Chaux);
            BuildKit.Box("Cage_Plafond_Nord", g, new Vector3(xStairN, YCeil + 0.1f, zMurN + 1.25f), new Vector3(2.4f, 0.2f, 2.5f), Pal.Chaux, 0f, false);

            // Escaliers descendants de marbre rose vers le rez-de-chaussée
            BuildKit.Stairs("Escalier_Descente_Nord", g, new Vector3(xStairN, YE, zMurN + 0.3f), 0f, 1.8f, 10, 0.16f, 0.24f, Pal.MarbreRose);
            PropsInterieur.LanterneMurale(g, new Vector3(xStairN, YE + 1.8f, zMurN + 2.3f), 0f, 1.2f, 5f);

            // Balustrade de protection sur le palier d'arrivée
            PropsHall.Balustrade(g, new Vector3(xStairN - 1.0f, YE, zMurN), new Vector3(xStairN - 0.2f, YE, zMurN), 1.0f);

            // SPAWN PRINCIPAL : Joueur arrivant de l'escalier nord du Hall
            var spawnNord = new Vector3(xStairN, YE + 0.05f, 84.8f);
            BuildKit.Spawn(gameplay, spawnNord, 180f, "FromHall");
            BuildKit.CreatePlayer(spawnNord, 180f);

            // Transition retour vers le Hall (Scène 2)
            BuildKit.Transition(gameplay, new Vector3(xStairN, YE - 0.4f, zMurN + 1.6f), new Vector3(1.8f, 2.5f, 0.8f), PrevScene, "FromEtage");

            // ------------------------------------------------------------- 2. Escalier Sud (Accès secondaire)
            const float zMurS = 70.0f;
            MeshKit.WBox("Cage_Mur_Sud_O", g, new Vector3(xStairN - 1.2f, YE + 0.9f, zMurS - 1.25f), new Vector3(0.35f, 4.0f, 2.5f), Pal.MarbreRose);
            MeshKit.WBox("Cage_Mur_Sud_E", g, new Vector3(xStairN + 1.2f, YE + 0.9f, zMurS - 1.25f), new Vector3(0.35f, 4.0f, 2.5f), Pal.MarbreRose);
            MeshKit.WBox("Cage_Mur_Sud_Fond", g, new Vector3(xStairN, YE + 0.9f, zMurS - 2.5f), new Vector3(2.4f, 4.0f, 0.35f), Pal.Chaux);
            BuildKit.Box("Cage_Plafond_Sud", g, new Vector3(xStairN, YCeil + 0.1f, zMurS - 1.25f), new Vector3(2.4f, 0.2f, 2.5f), Pal.Chaux, 0f, false);

            BuildKit.Stairs("Escalier_Descente_Sud", g, new Vector3(xStairN, YE, zMurS - 0.3f), 180f, 1.8f, 10, 0.16f, 0.24f, Pal.MarbreRose);
            PropsInterieur.LanterneMurale(g, new Vector3(xStairN, YE + 1.8f, zMurS - 2.3f), 180f, 1.2f, 5f);
            PropsHall.Balustrade(g, new Vector3(xStairN - 1.0f, YE, zMurS), new Vector3(xStairN - 0.2f, YE, zMurS), 1.0f);

            // Spawn secondaire sud et transition retour
            BuildKit.Spawn(gameplay, new Vector3(xStairN, YE + 0.05f, 71.2f), 0f, "FromHallSud");
            BuildKit.Transition(gameplay, new Vector3(xStairN, YE - 0.4f, zMurS - 1.6f), new Vector3(1.8f, 2.5f, 0.8f), PrevScene, "FromEtage");
        }

        // ========================================================================= 4. LA LOGE DES MOUCHARABIEHS (Fond Ouest)
        /// <summary>
        /// Loge en cèdre sculpté surplombant le salon de réception Bit Gaâd (frames 500, 580, 170, 180).
        /// Les baies 1, 3 et 5 sont ouvertes pour permettre au joueur d'admirer la vue plongeante en 3D.
        /// </summary>
        static void BuildLogeMoucharabiehs(Transform root)
        {
            var g = BuildKit.Group("Loge_Moucharabiehs_Etage", root);
            const float xw = -55.4f;

            // Loge authentique en cèdre rouge
            PropsEtage.LogeMoucharabiehs(g, new Vector3(xw, YE, ZA), -90f, 6.4f, 4.0f, 3.6f);

            // Panneau d'information historique
            BuildKit.Info(g, new Vector3(-55.0f, YE + 1.2f, ZA), new Vector3(2.0f, 2.2f, 2.5f), "La Loge des Moucharabiehs",
                "Cette tribune en bois de cèdre ciselé surplombe le salon de réception (« bit gaâd »).\n" +
                "Elle permettait aux dames du palais et aux hôtes d'écouter les concerts et d'observer les réceptions sans être vus, " +
                "tout en assurant une aération naturelle et une acoustique exceptionnelle.");
        }

        // ========================================================================= 5. ATELIER DE PEINTURE DU BARON D'ERLANGER
        /// <summary>
        /// Suite nord : atelier de travail de l'artiste peintre orientaliste Rodolphe d'Erlanger (frames 200, 217, 220).
        /// Dimensions : x de -49.5 à -39.0 (10.5 m), z de 86.0 à 94.5 (8.5 m).
        /// </summary>
        static void BuildAtelierPeinture(Transform root)
        {
            var g = BuildKit.Group("Atelier_Peinture_Baron", root);

            const float x0 = -49.5f, x1 = -39.0f;
            const float z0 = 86.0f, z1 = 94.5f;
            float xc = (x0 + x1) * 0.5f, zc = (z0 + z1) * 0.5f;
            float w = x1 - x0, d = z1 - z0;

            // Sol de marbre en dallage hexagonal
            MeshKit.WBox("Sol_Atelier", g, new Vector3(xc, YE - 0.1f, zc), new Vector3(w, 0.2f, d), Pal.SolHexagones(w, d));

            // Plafond à caissons de bois sombre
            PropsInterieur.PlafondCaissons(g, new Vector3(xc, YCeil, zc), w, d, 1.2f, 0.25f);

            // ------------------------------------------------------------- MURS ET OUVERTURES (SANS CHEVAUCHEMENT)
            // Mur Nord (extérieur avec 2 grandes fenêtres de peintre)
            MeshKit.WBox("Mur_Nord", g, new Vector3(xc, YE + 1.9f, z1 + 0.175f), new Vector3(w + 0.35f, 3.8f, 0.35f), Pal.Chaux);
            PropsInterieur.FenetreInterieure(g, new Vector3(xc - 2.5f, YE + 0.9f, z1), 0f, 1.9f, 2.2f);
            PropsInterieur.FenetreInterieure(g, new Vector3(xc + 2.5f, YE + 0.9f, z1), 0f, 1.9f, 2.2f);
            BuildKit.PointLight("Jour_Nord_Atelier", g, new Vector3(xc, YE + 2.4f, z1 - 1.2f), new Color(0.92f, 0.96f, 1.0f), 1.6f, 9.0f);

            // Mur Est (mur de tableaux et gramophone)
            MeshKit.WBox("Mur_Est", g, new Vector3(x1 + 0.175f, YE + 1.9f, zc), new Vector3(0.35f, 3.8f, d + 0.35f), Pal.Chaux);

            // Mur Ouest (portrait du Baron)
            MeshKit.WBox("Mur_Ouest", g, new Vector3(x0 - 0.175f, YE + 1.9f, zc), new Vector3(0.35f, 3.8f, d + 0.35f), Pal.Chaux);

            // Mur Sud (séparation avec la coursive nord, avec PASSAGE OUVERT DE 1,6 m pour le joueur)
            const float doorX = -45.5f;
            const float doorW = 1.6f;
            float wSegO = (doorX - doorW * 0.5f) - x0;
            float xMidO = x0 + wSegO * 0.5f;
            MeshKit.WBox("Mur_Sud_Ouest", g, new Vector3(xMidO, YE + 1.9f, z0 - 0.175f), new Vector3(wSegO, 3.8f, 0.35f), Pal.Chaux);

            float wSegE = x1 - (doorX + doorW * 0.5f);
            float xMidE = (doorX + doorW * 0.5f) + wSegE * 0.5f;
            MeshKit.WBox("Mur_Sud_Est", g, new Vector3(xMidE, YE + 1.9f, z0 - 0.175f), new Vector3(wSegE, 3.8f, 0.35f), Pal.Chaux);

            // Linteau au-dessus du passage
            MeshKit.WBox("Linteau_Porte_Atelier", g, new Vector3(doorX, YE + 3.2f, z0 - 0.175f), new Vector3(doorW, 1.2f, 0.35f), Pal.Chaux);
            // Porte sculptée repliée contre le mur intérieur
            PropsInterieur.PorteSculptee(g, new Vector3(doorX + 0.7f, YE, z0 + 0.1f), 70f, doorW - 0.1f, 2.5f);

            // ------------------------------------------------------------- MOBILIER DE L'ATELIER (frame 200)
            // Grand tapis d'Orient au centre
            PropsInterieur.Tapis(g, new Vector3(xc, YE, zc + 0.4f), 0f, 3.8f, 5.2f);

            // 1. Vitrine centrale inclinée d'exposition des partitions et esquisses (frame 200)
            PropsEtage.VitrineExposition(g, new Vector3(xc, YE, zc - 0.8f), 0f, 2.6f, 0.95f);

            // 2. Chevalet principal avec toile peinte en cours (frame 200)
            PropsEtage.ChevaletPeintre(g, new Vector3(xc - 1.6f, YE, zc + 1.8f), 15f, Pal.AtelierPeintures, 1.2f);

            // 3. Chevalet secondaire avec étude orientale
            PropsEtage.ChevaletPeintre(g, new Vector3(xc + 1.6f, YE, zc + 1.6f), -20f, Pal.ChambreDivan, 1.05f);

            // 4. Table de travail de l'artiste : palette, huiles, carnet, pinceaux (frame 200)
            PropsEtage.TableArtiste(g, new Vector3(xc + 2.2f, YE, zc + 0.2f), -40f);

            // 5. Fauteuil en cuir de repos de l'artiste
            PropsInterieur.ChaiseLyre(g, new Vector3(xc + 1.5f, YE, zc + 0.8f), 45f);

            // 6. Gramophone historique d'époque sur meuble (frame 217)
            PropsEtage.Gramophone(g, new Vector3(x1 - 0.45f, YE, z0 + 1.4f), -90f);

            // 7. Grand portrait du Baron Rodolphe d'Erlanger sur le mur ouest (frame 220)
            PropsEtage.TableauBaron(g, new Vector3(x0 + 0.05f, YE + 2.0f, zc + 0.8f), -90f, 1.4f, 1.9f);

            // 8. Galerie de tableaux accrochés au mur est (style salon, frame 217)
            for (int k = 0; k < 3; k++)
            {
                float pz = z0 + 2.8f + k * 1.8f;
                BuildKit.Box("Tableau_Mur_Est", g, new Vector3(x1 - 0.04f, YE + 2.1f, pz), new Vector3(0.06f, 1.1f, 1.4f), Pal.BoisDore);
                BuildKit.Box("Toile_Cadre", g, new Vector3(x1 - 0.07f, YE + 2.1f, pz), new Vector3(0.01f, 0.95f, 1.25f), Pal.AtelierPeintures);
            }

            // Panneau d'information
            BuildKit.Info(g, new Vector3(doorX, YE + 1.2f, z0 + 1.2f), new Vector3(2.2f, 2.2f, 2.2f), "L'Atelier du Baron d'Erlanger",
                "Le baron Rodolphe d'Erlanger (1872-1932) était un peintre orientaliste accompli, formé à Paris à l'Académie Julian.\n" +
                "Il a immortalisé les couleurs éclatantes et la lumière de Sidi Bou Saïd, les scènes de la médina et les musiciens traditionnels.\n" +
                "Dans cette pièce sont conservés ses chevalets, ses instruments de peinture et ses précieux manuscrits musicaux.");
        }

        // ========================================================================= 6. LA GRANDE CHAMBRE DU BARON
        /// <summary>
        /// Suite sud : chambre privée du Baron d'Erlanger (frames 130, 250, 300).
        /// Lit d'alcôve sous tenture, embrasure à volets ouverts et coffre de nacre,
        /// triple arcature mauresque, salon antérieur et plafond étoilé d'or.
        /// Dimensions : x de -49.5 à -39.0 (10.5 m), z de 61.5 à 70.0 (8.5 m).
        /// </summary>
        static void BuildChambreBaron(Transform root)
        {
            var g = BuildKit.Group("Grande_Chambre_Baron", root);

            const float x0 = -49.5f, x1 = -39.0f;
            const float z0 = 61.5f, z1 = 70.0f;
            float xc = (x0 + x1) * 0.5f, zc = (z0 + z1) * 0.5f;
            float w = x1 - x0, d = z1 - z0;

            // Sol de marbre en dallage hexagonal
            MeshKit.WBox("Sol_Chambre", g, new Vector3(xc, YE - 0.1f, zc), new Vector3(w, 0.2f, d), Pal.SolHexagones(w, d));

            // Plafond doré exceptionnel aux étoiles islamiques (frame 300)
            PropsInterieur.PlafondCaissonsLosanges(g, new Vector3(xc, YCeil, zc), w, d, 0.85f);
            BuildKit.Box("Plafond_Etoiles_Chambre", g, new Vector3(xc, YCeil + 0.02f, zc), new Vector3(w - 0.4f, 0.02f, d - 0.4f), Pal.PlafondChambre, 0f, false);

            // ------------------------------------------------------------- MURS ET OUVERTURES (SANS CHEVAUCHEMENT)
            // Mur Sud (mur du lit d'alcôve)
            MeshKit.WBox("Mur_Sud", g, new Vector3(xc, YE + 1.9f, z0 - 0.175f), new Vector3(w + 0.35f, 3.8f, 0.35f), Pal.Chaux);

            // Mur Est (mur du salon avec horloge comtoise)
            MeshKit.WBox("Mur_Est", g, new Vector3(x1 + 0.175f, YE + 1.9f, zc), new Vector3(0.35f, 3.8f, d + 0.35f), Pal.Chaux);

            // Mur Ouest (embrasure de fenêtre avec volets intérieurs ouverts)
            MeshKit.WBox("Mur_Ouest", g, new Vector3(x0 - 0.175f, YE + 1.9f, zc), new Vector3(0.35f, 3.8f, d + 0.35f), Pal.Chaux);

            // Mur Nord (séparation avec la coursive sud, avec PASSAGE OUVERT DE 1,6 m pour le joueur)
            const float doorX = -45.5f;
            const float doorW = 1.6f;
            float wSegO = (doorX - doorW * 0.5f) - x0;
            float xMidO = x0 + wSegO * 0.5f;
            MeshKit.WBox("Mur_Nord_Ouest", g, new Vector3(xMidO, YE + 1.9f, z1 + 0.175f), new Vector3(wSegO, 3.8f, 0.35f), Pal.Chaux);

            float wSegE = x1 - (doorX + doorW * 0.5f);
            float xMidE = (doorX + doorW * 0.5f) + wSegE * 0.5f;
            MeshKit.WBox("Mur_Nord_Est", g, new Vector3(xMidE, YE + 1.9f, z1 + 0.175f), new Vector3(wSegE, 3.8f, 0.35f), Pal.Chaux);

            // Linteau au-dessus du passage
            MeshKit.WBox("Linteau_Porte_Chambre", g, new Vector3(doorX, YE + 3.2f, z1 + 0.175f), new Vector3(doorW, 1.2f, 0.35f), Pal.Chaux);
            // Porte sculptée repliée contre le mur intérieur
            PropsInterieur.PorteSculptee(g, new Vector3(doorX + 0.7f, YE, z1 - 0.1f), 110f, doorW - 0.1f, 2.5f);

            // ------------------------------------------------------------- SÉPARATION : TRIPLE ARCATURE MAURESQUE (frame 300)
            // Sépare le salon antérieur de l'alcôve de repos, avec large arche centrale ouverte
            PropsEtage.TripleArcatureBois(g, new Vector3(xc, YE, z0 + 3.8f), 0f, w - 0.2f, 3.6f);

            // ------------------------------------------------------------- 1. ZONE ALCÔVE ET LIT (Sud de l'arcature, frame 130)
            // Grand lit d'alcôve / divan adossé au mur sud (orienté à 180° pour faire face au nord vers le visiteur)
            PropsEtage.LitAlcoveBaron(g, new Vector3(xc, YE, z0 + 0.85f), 180f, 2.7f, 1.25f);

            // Embrasure de fenêtre sur le mur ouest avec volets ouverts et coffre de nacre (frame 130)
            PropsEtage.EmbrasureFenetre(g, new Vector3(x0 + 0.1f, YE, z0 + 1.8f), 90f, 1.8f, 2.3f);

            // ------------------------------------------------------------- 2. ZONE SALON ANTERIEUR (Nord de l'arcature)
            // Grand tapis d'Orient
            PropsInterieur.Tapis(g, new Vector3(xc, YE, z1 - 1.8f), 90f, 3.2f, 4.6f);

            // Table de jeu marquetée et chaises lyre
            PropsInterieur.TableDeJeu(g, new Vector3(xc + 1.6f, YE, z1 - 1.8f), 0f, 1);
            PropsInterieur.ChaiseLyre(g, new Vector3(xc + 1.6f, YE, z1 - 1.1f), 180f);
            PropsInterieur.ChaiseLyre(g, new Vector3(xc + 1.6f, YE, z1 - 2.5f), 0f);

            // Horloge comtoise en bois sombre contre le mur est
            PropsInterieur.HorlogeComtoise(g, new Vector3(x1 - 0.25f, YE, z1 - 1.6f), -90f);

            // Miroir andalou sur le mur ouest du salon
            PropsEtage.MiroirAndalouPateres(g, new Vector3(x0 + 0.05f, YE + 2.0f, z1 - 1.8f), 90f);

            // Panneau d'information
            BuildKit.Info(g, new Vector3(doorX, YE + 1.2f, z1 - 1.2f), new Vector3(2.2f, 2.2f, 2.2f), "La Grande Chambre du Baron",
                "Cette suite privée illustre tout le raffinement de l'art arabo-andalou du début du XXe siècle :\n" +
                "un grand divan de repos sous tenture, une embrasure à volets sculptés pliants avec coffre marqueté de nacre, " +
                "une triple arcature en cèdre et un plafond d'une exceptionnelle richesse aux motifs d'étoiles dorées.");
        }

        // ========================================================================= 7. COULOIRS D'ART ET VESTIBULE
        /// <summary>
        /// Console drapée de pourpre, miroir sculpté andalou à patères et tapis de couloir (frames 160 et 430).
        /// </summary>
        static void BuildCouloirArt(Transform root)
        {
            var g = BuildKit.Group("Couloirs_Et_Vestibule_Art", root);

            // Console drapée le long du mur nord de la coursive (adossée proprement au mur nord à z = 86.0)
            PropsEtage.ConsoleDrapee(g, new Vector3(-48.2f, YE, 85.65f), 180f);
        }
    }
}
