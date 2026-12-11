using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// SCÈNE 8 — LE MUSÉE DES INSTRUMENTS DE MUSIQUE (salle secrète du Hunting Game, fin du jeu)
    ///
    /// D'après la visite virtuelle du CMAM (panoramas « Musée d'Instruments de Musique Mannoubi Snoussi » et
    /// « … Ahmed Elwafi », fiches des objets) et la photo 53 de l'autrice. Cotes estimées : voir MUSEE_HYPOTHESES.md.
    ///
    ///   Salle Mannoubi Snoussi  x 0 → 7,5   z 1 → 9,6   (porte vert sombre fermée au mur nord)
    ///   Vestibule bleu          x 7,5 → 10  z 3,5 → 5,7 (puits de lumière, portes bleues ouvertes)
    ///   Couloir d'accès sombre  x 2,5 → 9,3 z 6 → 13,1  (ajout de jeu : arrivée depuis l'étage, débouche au nord du vestibule)
    ///   Salle Ahmed Elwafi      x 10 → 21   z 0 → 10    (piliers, estrade de marbre noir, claviers)
    /// Sol à y = 0, plafond gris-noir à 3 m. +Z = nord.
    /// </summary>
    public static class Scene08_MuseeBuilder
    {
        public const string SceneName = "08_Musee_Instruments";
        public const string ScenePath = "Assets/Scenes/08_Musee_Instruments.unity";
        public const string PrevScene = "03_Etage_Chambres";

        const float H = 3f;          // plafond des salles
        const float HV = 3.4f;       // plafond du vestibule (puits de lumière)
        const float T = 0.3f;        // épaisseur des murs
        const float ZP = 4.6f;       // axe des portes du vestibule

        // Salle Snoussi
        const float SX0 = 0f, SX1 = 7.5f, SZ0 = 1f, SZ1 = 9.6f;
        // Salle Elwafi
        const float EX0 = 10f, EX1 = 21f, EZ0 = 0f, EZ1 = 10f;
        // Porte vert sombre (arrivée du couloir secret)
        static readonly Vector3 PorteSecrete = new Vector3(6.6f, 0f, SZ1);
        // Vestibule
        const float VZ0 = 3.5f, VZ1 = 5.7f;
        // Couloir d'accès (en L) : branche nord-sud x CX0 → CX1 depuis le vestibule, puis branche est-ouest z CZN0 → CZN1
        // jusqu'à la porte d'arrivée (x = CXW). Plafond bas, enduit sombre, trois lanternes faibles.
        const float CX0 = 8.2f, CX1 = 9.3f, CZN0 = 12.0f, CZN1 = 13.1f, CXW = 2.5f, HC = 2.5f;

        [MenuItem("Ennejma/Phase 2/Scène 8 - Musée des instruments", priority = 8)]
        public static void Build()
        {
            var scene = BuildKit.NewScene();
            if (!scene.IsValid()) return;
            BuildKit.BeginBuild(1932);
            PropsInstruments.Begin();

            BuildKit.SetupInterior(new Color(0.38f, 0.37f, 0.35f), new Color(0.42f, 0.38f, 0.32f), new Color(0.5f, 0.42f, 0.3f), 0.14f);

            var root = new GameObject("=== MUSEE DES INSTRUMENTS ===").transform;
            BuildSalleSnoussi(BuildKit.Group("Salle_Mannoubi_Snoussi", root));
            BuildVestibule(BuildKit.Group("Vestibule_Bleu", root));
            BuildSalleElwafi(BuildKit.Group("Salle_Ahmed_Elwafi", root));

            BuildCouloir(BuildKit.Group("Couloir_Acces", root));

            // Arrivée par le couloir sombre (depuis l'étage) ; la porte vert sombre de la salle Snoussi reste fermée
            var gameplay = new GameObject("=== GAMEPLAY ===").transform;
            var spawnPos = new Vector3(CXW + 0.9f, 0.05f, (CZN0 + CZN1) * 0.5f);
            BuildKit.Spawn(gameplay, spawnPos, 90f, "FromEtage");
            BuildKit.Transition(gameplay, new Vector3(CXW + 0.25f, 1.2f, (CZN0 + CZN1) * 0.5f), new Vector3(0.3f, 2.2f, 1.0f), PrevScene, "FromMusee");
            BuildKit.CreatePlayer(spawnPos, 90f);

            BuildKit.SaveScene(scene, SceneName);
            if (!Application.isBatchMode)
                EditorUtility.DisplayDialog("Ennejma Ezzahra",
                    "Scène 8 (musée des instruments) construite !\n\nVous arrivez par le couloir sombre qui mène au vestibule bleu.", "OK");
        }

        /// <summary>Génère la scène puis enregistre les captures de contrôle dans Screenshots/ (mode batch).</summary>
        public static void BuildAndCapture()
        {
            Build();
            CaptureTool.Capture(ScenePath, "scene08", CapturePoses);
        }

        public static readonly CaptureTool.Pose[] CapturePoses =
        {
            new CaptureTool.Pose("01_snoussi_depuis_porte_bleue", new Vector3(6.9f, 1.65f, ZP), new Vector3(4f, -90f, 0f)),
            new CaptureTool.Pose("02_snoussi_vitrine_qanuns", new Vector3(4.8f, 1.6f, 3.2f), new Vector3(14f, -150f, 0f)),
            new CaptureTool.Pose("03_snoussi_portraits", new Vector3(5.2f, 1.65f, 6.3f), new Vector3(4f, 75f, 0f)),
            new CaptureTool.Pose("04_snoussi_depuis_porte_secrete", new Vector3(6.6f, 1.65f, 8.7f), new Vector3(6f, 215f, 0f)),
            new CaptureTool.Pose("05_vestibule", new Vector3(7.9f, 1.65f, ZP), new Vector3(0f, 90f, 0f)),
            new CaptureTool.Pose("06_elwafi_depuis_porte", new Vector3(11.3f, 1.65f, ZP), new Vector3(6f, 90f, 0f)),
            new CaptureTool.Pose("07_elwafi_percussions", new Vector3(12.8f, 1.65f, 5.6f), new Vector3(8f, -40f, 0f)),
            new CaptureTool.Pose("08_elwafi_darbouka_harmonium", new Vector3(10.9f, 1.65f, 5.4f), new Vector3(18f, 40f, 0f)),
            new CaptureTool.Pose("09_elwafi_estrade_claviers", new Vector3(13.2f, 1.65f, 6.2f), new Vector3(12f, 130f, 0f)),
            new CaptureTool.Pose("10_elwafi_vents_cuivres", new Vector3(16.5f, 1.65f, 5.4f), new Vector3(8f, 160f, 0f)),
            new CaptureTool.Pose("11_elwafi_cordes", new Vector3(17.5f, 1.65f, 6.0f), new Vector3(6f, 30f, 0f)),
            new CaptureTool.Pose("12_detail_qanun", new Vector3(3.6f, 1.75f, 2.5f), new Vector3(50f, 180f, 0f)),
            new CaptureTool.Pose("13_detail_hadharya", new Vector3(11.6f, 1.5f, 5.6f), new Vector3(42f, 0f, 0f)),
            new CaptureTool.Pose("14_couloir_depuis_arrivee", new Vector3(3.4f, 1.65f, 12.55f), new Vector3(2f, 90f, 0f)),
            new CaptureTool.Pose("15_couloir_vers_vestibule", new Vector3(8.75f, 1.65f, 12.4f), new Vector3(2f, 180f, 0f)),
            new CaptureTool.Pose("16_vestibule_depuis_couloir", new Vector3(8.75f, 1.65f, 6.6f), new Vector3(6f, 180f, 0f)),
            new CaptureTool.Pose("17_detail_lanterne_couloir", new Vector3(4.3f, 1.75f, 12.35f), new Vector3(-28f, 0f, 0f)),
        };

        // =====================================================================  OUTILS
        /// <summary>Mur rectiligne parallèle à X (alongX) ou à Z, percé de baies (centre, largeur, hauteur).</summary>
        static void Mur(Transform g, string name, bool alongX, float fixedC, float from, float to, float height, Material m, params Vector3[] baies)
        {
            System.Array.Sort(baies, (a, b) => a.x.CompareTo(b.x));
            float cur = from;
            void Seg(float a, float b, float y0, float y1)
            {
                if (b - a < 0.01f || y1 - y0 < 0.01f) return;
                float c = (a + b) * 0.5f, l = b - a;
                Vector3 pos = alongX ? new Vector3(c, (y0 + y1) * 0.5f, fixedC) : new Vector3(fixedC, (y0 + y1) * 0.5f, c);
                Vector3 size = alongX ? new Vector3(l, y1 - y0, T) : new Vector3(T, y1 - y0, l);
                MeshKit.WBox(name, g, pos, size, m);
            }
            foreach (var b in baies)
            {
                Seg(cur, b.x - b.y * 0.5f, 0f, height);
                Seg(b.x - b.y * 0.5f, b.x + b.y * 0.5f, b.z, height);
                cur = b.x + b.y * 0.5f;
            }
            Seg(cur, to, 0f, height);
        }

        static void SolPlafond(Transform g, float x0, float x1, float z0, float z1, float h, Material sol, float marge = T)
        {
            MeshKit.WBox("Sol_Marbre", g, new Vector3((x0 + x1) * 0.5f, -0.05f, (z0 + z1) * 0.5f), new Vector3(x1 - x0 + 2f * marge, 0.1f, z1 - z0 + 2f * marge), sol);
            BuildKit.Box("Plafond", g, new Vector3((x0 + x1) * 0.5f, h + 0.05f, (z0 + z1) * 0.5f), new Vector3(x1 - x0 + 2f * marge, 0.1f, z1 - z0 + 2f * marge), Pal.PlafondNoir, 0f, false);
        }

        /// <summary>InfoZone d'une fiche du CMAM (texte recopié de la fiche, sans ajout).</summary>
        static void Fiche(Transform g, Vector3 pos, Vector3 size, string titre, string texte) => BuildKit.Info(g, pos, size, titre, texte);

        // =====================================================================  SALLE MANNOUBI SNOUSSI
        static void BuildSalleSnoussi(Transform g)
        {
            SolPlafond(g, SX0, SX1, SZ0, SZ1, H, Pal.MarbreDalles);
            Mur(g, "Mur_Sud", true, SZ0 - T * 0.5f, SX0 - T, SX1 + T, H, Pal.EnduitGris);
            Mur(g, "Mur_Nord", true, SZ1 + T * 0.5f, SX0 - T, SX1 + T, H, Pal.EnduitGris, new Vector3(PorteSecrete.x, 1.0f, 2.2f));
            Mur(g, "Mur_Ouest", false, SX0 - T * 0.5f, SZ0, SZ1, H, Pal.EnduitGris);
            Mur(g, "Mur_Est", false, SX1 + T * 0.5f, SZ0, SZ1, H, Pal.EnduitGris, new Vector3(ZP, 1.3f, 2.4f));

            // taches d'humidité au pied des murs (panorama : à côté de la vitrine des qanuns)
            MeshKit.WBox("Tache_Humidite_Sud", g, new Vector3(0.65f, 0.5f, SZ0 + 0.004f), new Vector3(1.3f, 1f, 0.004f), Pal.TacheHumidite, 0f, false);
            MeshKit.WBox("Tache_Humidite_Ouest", g, new Vector3(SX0 + 0.004f, 0.5f, 3.0f), new Vector3(0.004f, 1f, 4f), Pal.TacheHumidite, 0f, false);

            // bandeau de plafond abaissé à bord courbe au-dessus de l'îlot et des vitrines centrales
            PropsMusee.BandeauCourbe(g, new Vector3(6.2f, 0f, 5.0f), 2.6f, 1.0f, 100f, 215f, H, 0.45f);

            // ---------------------------------------------------------- Vitrine des qanuns (mur sud) + banc
            var vq = PropsMusee.VitrineMurale(g, "Vitrine_Qanuns", new Vector3(1.3f, 0f, SZ0), new Vector3(4.7f, 0f, SZ0), 0.75f, Pal.FondVitrineVert);
            PropsInstruments.Place("Qanun_Turki", t => PropsInstruments.Qanun(t), vq, new Vector3(0.55f, 0.005f, 0.4f), new Vector3(0f, 180f, 0f));
            PropsMusee.Etiquette(vq, new Vector3(0.55f, 0f, 0.68f));
            // pan coupé (panorama pano31) : l'angle sud-est de la salle est un mur en biais, du bout de la vitrine
            // jusqu'au mur est ; la vitrine s'y retourne sur 1,5 m et présente l'instrument à chevilles incliné
            Vector3 pcA = new Vector3(4.7f, 0f, SZ0), pcB = new Vector3(SX1, 0f, 3.0f);
            Vector3 pcU = (pcB - pcA).normalized, pcN = new Vector3(pcU.z, 0f, -pcU.x);   // pcN : vers l'extérieur (sud-est)
            float pcL = Vector3.Distance(pcA, pcB) + 0.4f;
            MeshKit.WBox("Mur_Pan_Coupe", g, (pcA + pcB) * 0.5f + pcN * (T * 0.5f) + Vector3.up * (H * 0.5f), new Vector3(T, H, pcL), Pal.EnduitGris,
                         Mathf.Atan2(pcU.x, pcU.z) * Mathf.Rad2Deg);
            var vpc = PropsMusee.VitrineMurale(g, "Vitrine_Qanuns_Pan_Coupe", pcA + pcU * 0.05f, pcA + pcU * 1.55f, 0.6f, Pal.FondVitrineVert);
            PropsInstruments.Place("Instrument_A_Chevilles", t => PropsInstruments.Qanun(t, 0.85f, 22, false), vpc, new Vector3(0f, 0.04f, 0.3f), new Vector3(12f, 180f, 0f));
            PropsMusee.Etiquette(vpc, new Vector3(0.45f, 0f, 0.54f));
            PropsMusee.Prise(g, pcA + pcU * 2.4f + Vector3.up * 0.35f - pcN * 0.01f, Mathf.Atan2(-pcN.x, -pcN.z) * Mathf.Rad2Deg + 180f, 1);
            PropsMusee.Cadre(vq, new Vector3(-1.4f, 0.5f, 0.035f), 180f, 0.24f, 0.32f, false, 0.02f);
            PropsMusee.Cadre(vq, new Vector3(1.35f, 0.55f, 0.035f), 180f, 0.32f, 0.26f, false, 0.02f);
            PropsMusee.Banc(g, new Vector3(3.0f, 0f, 2.05f), 0f);
            Fiche(g, new Vector3(3.0f, 1.2f, 2.6f), new Vector3(3.2f, 2.4f, 1.2f), "Qanun turki",
                "Date de fabrication : années 20 / Turquie\nContexte d'utilisation : musique savante\n" +
                "Description : instrument polycordes à cordes pincées (75 groupées par 3) se jouant avec 2 onglets faits en corne " +
                "et portés aux indexes par deux bagues en cuivre ou en argent\nLong. grande base : 102 cm\n*Collection particulière du baron Rodolphe d'Erlanger");

            // ---------------------------------------------------------- Vitrines centrales hautes (verre vert)
            var v1 = PropsMusee.VitrineHaute(g, "Vitrine_Centrale_1", new Vector3(4.6f, 0f, 4.4f), 0f, 1.9f, 0.62f);
            PropsInstruments.Place("Monocorde", PropsInstruments.Monocorde, v1, new Vector3(0f, 0f, 0f), Vector3.zero);
            PropsMusee.Etiquette(v1, new Vector3(0.7f, 0f, -0.24f), 0f);
            Fiche(g, new Vector3(4.6f, 1.2f, 3.6f), new Vector3(2.2f, 2.4f, 0.9f), "Monocorde (sonomètre)",
                "Date de fabrication : années 20\nContexte d'utilisation : recherches et expérimentations");
            var v2 = PropsMusee.VitrineHaute(g, "Vitrine_Centrale_2", new Vector3(2.3f, 0f, 4.4f), 0f, 1.9f, 0.62f);
            PropsInstruments.Place("Violon", t => PropsInstruments.Viole(t, false), v2, new Vector3(0.3f, 0f, 0f), new Vector3(6f, 0f, 0f));
            PropsMusee.Etiquette(v2, new Vector3(0.3f, 0f, -0.24f), 0f);

            // ---------------------------------------------------------- Îlot en pan coupé sous le bandeau courbe
            var ia = PropsMusee.VitrineIlot(g, "Vitrine_Ilot_A", new Vector3(2.6f, 0f, 7.3f), 0f, 1.8f, 0.8f, Pal.FondVitrine);
            PropsInstruments.Place("Bol_Bois", PropsInstruments.Bol, ia, new Vector3(-0.72f, 0f, -0.12f), Vector3.zero);
            PropsInstruments.Place("Bol_Bois", PropsInstruments.Bol, ia, new Vector3(-0.45f, 0f, 0.08f), new Vector3(0f, 40f, 0f));
            PropsInstruments.Place("Gourde_Verte", PropsInstruments.Gourde, ia, new Vector3(-0.12f, 0.085f, -0.05f), new Vector3(0f, 20f, 90f));
            PropsInstruments.Place("Oud", t => PropsInstruments.Oud(t), ia, new Vector3(0.35f, 0f, 0.12f), new Vector3(10f, 0f, 0f));
            PropsInstruments.Place("Luth", t => PropsInstruments.Oud(t, true), ia, new Vector3(0.72f, 0f, 0.15f), new Vector3(10f, 0f, 0f));
            var ib = PropsMusee.VitrineIlot(g, "Vitrine_Ilot_B", new Vector3(4.15f, 0f, 6.95f), -35f, 1.2f, 0.8f, Pal.FondVitrine);
            PropsInstruments.Place("Rbab", PropsInstruments.Rbab, ib, new Vector3(-0.2f, 0f, 0.05f), Vector3.zero);
            PropsInstruments.Place("Violon", t => PropsInstruments.Viole(t, false), ib, new Vector3(0.25f, 0.018f, 0.12f), new Vector3(90f, 0f, 0f));
            PropsMusee.Etiquette(ib, new Vector3(-0.2f, 0f, -0.3f), 0f);
            Fiche(g, new Vector3(4.6f, 1.2f, 6.0f), new Vector3(1.6f, 2.4f, 1.2f), "Rbâb",
                "Date de fabrication : années 20\nContexte d'utilisation : musique traditionnelle savante.\n" +
                "Description : instrument à cordes frottées, interceptées. La caisse de résonance, taillée dans une pièce massive de bois, " +
                "dont la partie inférieure est recouverte de parchemin et la partie supérieure est recouverte d'une plaque de cuivre gravée et ciselée.\n" +
                "L'archet est constitué par une mèche de crins de cheval tendue sur un arc fait de roseau recourbé.\nLong. 34 cm\n" +
                "*Collection particulière du baron Rodolphe d'Erlanger");

            // ---------------------------------------------------------- Vitrine à paravent de photos (viole d'amour)
            var vp = PropsMusee.VitrineIlot(g, "Vitrine_Paravent", new Vector3(5.2f, 0f, 8.3f), -20f, 1.4f, 0.7f, Pal.FondVitrine);
            for (int i = 0; i < 4; i++)
            {
                float x = -0.5f + i * 0.33f;
                var pan = BuildKit.Group("Panneau_Paravent", vp, new Vector3(x, 0f, 0.22f), new Vector3(0f, i % 2 == 0 ? 15f : -15f, 0f));
                BuildKit.Box("Feuille", pan, new Vector3(0f, 0.4f, 0f), new Vector3(0.32f, 0.8f, 0.02f), Pal.FondVitrine, 0f, false);
                PropsMusee.Cadre(pan, new Vector3(0f, 0.55f, -0.012f), 0f, 0.22f, 0.28f, false, 0.01f);
                PropsMusee.Cadre(pan, new Vector3(0f, 0.22f, -0.012f), 0f, 0.22f, 0.22f, false, 0.01f);
            }
            PropsInstruments.Place("Viole_d_Amour", t => PropsInstruments.Viole(t, true), vp, new Vector3(-0.12f, 0f, -0.05f), new Vector3(0f, 0f, -16f));
            PropsInstruments.Place("Violon", t => PropsInstruments.Viole(t, false), vp, new Vector3(0.16f, 0f, -0.05f), new Vector3(0f, 0f, 16f), 1.12f);
            PropsMusee.Etiquette(vp, new Vector3(0f, 0f, -0.28f), 0f);
            Fiche(g, new Vector3(5.6f, 1.2f, 7.3f), new Vector3(1.4f, 2.4f, 1.1f), "Viole d'amour",
                "Date de fabrication : indéterminée\nContexte d'utilisation : musique classique européenne\n" +
                "Description : instrument à cordes frottées ; à double systèmes de cordes : 7 cordes mélodiques et 7 cordes sympathiques\n" +
                "Long. totale : 82 cm\n*Collection particulière du baron Rodolphe d'Erlanger");

            // ---------------------------------------------------------- Portraits sous grillage (mur est) et photographies
            PropsMusee.Cadre(g, new Vector3(SX1 - 0.02f, 1.65f, 5.85f), 90f, 0.8f, 1.05f, true, 0.07f);
            PropsMusee.Cadre(g, new Vector3(SX1 - 0.02f, 1.7f, 6.9f), 90f, 0.62f, 0.82f, true, 0.07f);
            PropsMusee.Cadre(g, new Vector3(SX1 - 0.02f, 1.75f, 7.75f), 90f, 0.52f, 0.7f, true, 0.07f);
            Fiche(g, new Vector3(6.6f, 1.2f, 6.8f), new Vector3(1.6f, 2.4f, 2.6f), "Trois portraits",
                "Mannoubi Snoussi (secrétaire particulier du baron d'Erlanger), 1901 - 1966\n" +
                "Le baron Rodolphe François d'Erlanger (1872 - 1932)\nCheikh Ahmed Elwafi, 1850 - 1921");
            PropsMusee.Cadre(g, new Vector3(SX0 + 0.02f, 1.7f, 3.2f), -90f, 1.1f, 0.62f);
            PropsMusee.Cadre(g, new Vector3(SX0 + 0.02f, 1.7f, 5.2f), -90f, 0.7f, 0.9f);
            PropsMusee.Cadre(g, new Vector3(SX0 + 0.02f, 1.7f, 7.4f), -90f, 1.2f, 0.8f);
            PropsMusee.Cadre(g, new Vector3(1.3f, 1.6f, SZ1 - 0.02f), 0f, 0.75f, 0.9f, false, 0.12f);
            BuildKit.Box("Tablette_Buste", g, new Vector3(1.3f, 1.23f, SZ1 - 0.12f), new Vector3(0.42f, 0.04f, 0.2f), Pal.SocleNoir, 0f, false);
            PropsInstruments.Place("Buste", PropsInstruments.Buste, g, new Vector3(1.3f, 1.25f, SZ1 - 0.12f), new Vector3(0f, 180f, 0f), 0.85f);
            PropsMusee.Cadre(g, new Vector3(3.1f, 1.7f, SZ1 - 0.02f), 0f, 1.2f, 0.8f);

            // ---------------------------------------------------------- Porte vert sombre (arrivée du couloir secret) et porte bleue
            PropsMusee.PortePanneaux(g, "Porte_Vert_Sombre", PorteSecrete + new Vector3(0f, 0f, 0.05f), 0f, 1.0f, 2.2f, Pal.VertSombrePorte, 1, 0f, true);
            PropsMusee.PortePanneaux(g, "Porte_Bleue_Vestibule", new Vector3(SX1 + T * 0.5f, 0f, ZP), -90f, 1.3f, 2.4f, Pal.BleuPorte, 2, 92f, true);

            // ---------------------------------------------------------- Éclairage et équipements
            PropsMusee.Downlight(g, new Vector3(1.6f, H, 2.8f), true);
            PropsMusee.Downlight(g, new Vector3(1.4f, H, 6.0f), true);
            PropsMusee.Downlight(g, new Vector3(6.4f, H, 2.6f), true);
            PropsMusee.Downlight(g, new Vector3(3.6f, H, 9.0f), true);
            PropsMusee.Downlight(g, new Vector3(6.9f, H, 9.0f), true, 1.6f);
            PropsMusee.Downlight(g, new Vector3(3.4f, H, 2.6f), false);
            PropsMusee.RailProjecteurs(g, new Vector3(6.3f, H - 0.02f, 5.3f), new Vector3(6.3f, H - 0.02f, 8.1f),
                new[] { new Vector3(SX1, 1.65f, 5.85f), new Vector3(SX1, 1.7f, 6.9f), new Vector3(SX1, 1.75f, 7.75f) }, 2.4f);
            PropsMusee.RailProjecteurs(g, new Vector3(0.9f, H - 0.02f, 3.0f), new Vector3(0.9f, H - 0.02f, 7.6f),
                new[] { new Vector3(0f, 1.7f, 3.2f), new Vector3(0f, 1.7f, 5.2f), new Vector3(0f, 1.7f, 7.4f) }, 2f);
            PropsMusee.DiffuseurClim(g, new Vector3(2.0f, H, 8.4f), 0.55f);
            PropsMusee.GrilleLineaire(g, new Vector3(4.8f, H - 0.01f, 2.2f), new Vector3(0.9f, 0.02f, 0.22f));
            PropsMusee.GrilleLineaire(g, new Vector3(0.9f, 2.55f, SZ0 + 0.01f), new Vector3(0.6f, 0.2f, 0.02f));
            PropsMusee.Detecteur(g, new Vector3(2.4f, H, 3.0f));
            PropsMusee.Detecteur(g, new Vector3(5.0f, H, 8.6f));
            PropsMusee.SonnerieIncendie(g, new Vector3(SX1 - 0.01f, 2.45f, 3.3f), 90f);
            PropsMusee.SonnerieIncendie(g, new Vector3(SX1 - 0.01f, 2.15f, 3.6f), 90f);
            PropsMusee.BlocSortie(g, new Vector3(SX1 - 0.04f, 2.75f, ZP), 90f);
            PropsMusee.Prise(g, new Vector3(1.0f, 0.4f, SZ0 + 0.01f), 180f, 2);

            BuildKit.Info(g, new Vector3(6.6f, 1.2f, 8.2f), new Vector3(1.6f, 2.4f, 1.6f), "Musée d'instruments de musique Mannoubi Snoussi",
                "Mannoubi Snoussi (1901 - 1966), secrétaire particulier du baron Rodolphe d'Erlanger.");
        }

        // =====================================================================  VESTIBULE BLEU
        static void BuildVestibule(Transform g)
        {
            const float z0 = VZ0, z1 = VZ1;
            SolPlafond(g, SX1 + T, EX0 - T, z0, z1, HV, Pal.MarbreDallesVestibule, 0f);
            Mur(g, "Mur_Sud", true, z0 - T * 0.5f, SX1, EX0, HV, Pal.EnduitVestibule);
            // baie du couloir d'accès, entre les battants ouverts des deux portes bleues
            Mur(g, "Mur_Nord", true, z1 + T * 0.5f, SX1, EX0, HV, Pal.EnduitVestibule, new Vector3((CX0 + CX1) * 0.5f, CX1 - CX0, 2.3f));
            // dessus des portes (le vestibule est plus haut que les salles)
            BuildKit.Box("Retombee_Ouest", g, new Vector3(SX1 + T * 0.5f, (H + HV) * 0.5f, (z0 + z1) * 0.5f), new Vector3(T, HV - H, z1 - z0), Pal.EnduitVestibule, 0f, false);
            BuildKit.Box("Retombee_Est", g, new Vector3(EX0 - T * 0.5f, (H + HV) * 0.5f, (z0 + z1) * 0.5f), new Vector3(T, HV - H, z1 - z0), Pal.EnduitVestibule, 0f, false);
            for (int s = 0; s < 2; s++)
            {
                float z = s == 0 ? z0 + 0.01f : z1 - 0.01f;
                MeshKit.WBox("Plinthe_Marbre", g, new Vector3((SX1 + EX0) * 0.5f, 0.15f, z), new Vector3(EX0 - SX1 - 0.6f, 0.3f, 0.02f), Pal.Plinthe, 0f, false);
            }
            // puits de lumière encadré de bleu
            float cx = (SX1 + EX0) * 0.5f, cz = (z0 + z1) * 0.5f;
            BuildKit.Box("Puits_Lumiere", g, new Vector3(cx, HV - 0.02f, cz), new Vector3(1.6f, 0.02f, 1.3f), Pal.PuitsLumiere, 0f, false);
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Box("Poutre_Bleue", g, new Vector3(cx, HV - 0.15f, cz + s * 0.75f), new Vector3(2.2f, 0.28f, 0.2f), Pal.BleuPoutre, 0f, false);
                BuildKit.Box("Poutre_Bleue", g, new Vector3(cx + s * 0.9f, HV - 0.15f, cz), new Vector3(0.2f, 0.28f, 1.7f), Pal.BleuPoutre, 0f, false);
            }
            PropsMusee.Spot("Lumiere_Puits", g, new Vector3(cx, HV - 0.1f, cz), new Vector3(cx, 0f, cz), new Color(0.88f, 0.94f, 1f), 4f, 6f, 110f);
            PropsMusee.MeubleBois(g, new Vector3(8.15f, 0f, z0 + 0.23f), 180f);
            PropsMusee.SonnerieIncendie(g, new Vector3(9.55f, 2.2f, z1 - 0.01f), 0f);   // à côté de la baie du couloir
        }

        // =====================================================================  COULOIR D'ACCÈS (ajout de jeu)
        /// <summary>
        /// Couloir sombre en L entre l'étage et le musée (hypothèse 34 : absent de la visite du CMAM, ajouté pour le jeu).
        /// Le visiteur arrive par une vieille porte de bois à l'ouest, avance dans la pénombre (plafond bas, enduit sombre,
        /// trois lanternes faibles), tourne au sud et voit au bout la lumière du puits du vestibule bleu ; là, la salle
        /// Mannoubi Snoussi est à droite et la salle Ahmed Elwafi à gauche.
        /// Sols et plafonds en deux pièces qui ne se chevauchent pas, murs aboutés sans faces coplanaires visibles.
        /// </summary>
        static void BuildCouloir(Transform g)
        {
            float zDebut = VZ1 + T;                    // face nord du mur du vestibule
            float zm = (CZN0 + CZN1) * 0.5f;
            // sol et plafond : branche nord-sud (sous la baie comprise), puis branche est-ouest
            MeshKit.WBox("Sol_Couloir", g, new Vector3((CX0 + CX1) * 0.5f, -0.05f, (VZ1 + CZN0) * 0.5f), new Vector3(CX1 - CX0 + 2f * T, 0.1f, CZN0 - VZ1), Pal.MarbreCouloir);
            MeshKit.WBox("Sol_Couloir", g, new Vector3((CXW - T + CX1 + T) * 0.5f, -0.05f, (CZN0 + CZN1 + T) * 0.5f), new Vector3(CX1 - CXW + 2f * T, 0.1f, CZN1 + T - CZN0), Pal.MarbreCouloir);
            BuildKit.Box("Plafond_Couloir", g, new Vector3((CX0 + CX1) * 0.5f, HC + 0.05f, (zDebut + CZN0) * 0.5f), new Vector3(CX1 - CX0 + 2f * T, 0.1f, CZN0 - zDebut), Pal.PlafondNoir, 0f, false);
            BuildKit.Box("Plafond_Couloir", g, new Vector3((CXW - T + CX1 + T) * 0.5f, HC + 0.05f, (CZN0 + CZN1 + T) * 0.5f), new Vector3(CX1 - CXW + 2f * T, 0.1f, CZN1 + T - CZN0), Pal.PlafondNoir, 0f, false);

            // murs : branche nord-sud
            Mur(g, "Mur_Couloir_Ouest", false, CX0 - T * 0.5f, zDebut, CZN0 - T, HC, Pal.EnduitCouloir);
            Mur(g, "Mur_Couloir_Est", false, CX1 + T * 0.5f, zDebut, CZN1, HC, Pal.EnduitCouloir);
            // branche est-ouest (le mur sud ferme l'angle intérieur, le mur nord l'angle extérieur)
            Mur(g, "Mur_Couloir_Sud", true, CZN0 - T * 0.5f, CXW - T, CX0, HC, Pal.EnduitCouloir);
            Mur(g, "Mur_Couloir_Nord", true, CZN1 + T * 0.5f, CXW - T, CX1 + T, HC, Pal.EnduitCouloir);
            // mur d'arrivée percé de la porte de bois (fermée, fond noir derrière)
            Mur(g, "Mur_Couloir_Arrivee", false, CXW - T * 0.5f, CZN0, CZN1, HC, Pal.EnduitCouloir, new Vector3(zm, 1.0f, 2.2f));
            BuildKit.Box("Fond_Porte", g, new Vector3(CXW - T - 0.05f, 1.15f, zm), new Vector3(0.1f, 2.3f, 1.2f), Pal.PlafondNoir, 0f, false);
            PropsMusee.PortePanneaux(g, "Porte_Arrivee_Etage", new Vector3(CXW - T * 0.5f, 0f, zm), -90f, 1.0f, 2.2f, Pal.BoisPorteAncienne, 1, 0f, true);
            // encadrement de bois sombre de la baie du vestibule, côté couloir
            for (int s = -1; s <= 1; s += 2)
                BuildKit.Box("Chambranle_Baie", g, new Vector3((CX0 + CX1) * 0.5f + s * ((CX1 - CX0) * 0.5f - 0.04f), 1.15f, zDebut + 0.03f), new Vector3(0.08f, 2.3f, 0.06f), Pal.SocleNoir, 0f, false);
            BuildKit.Box("Linteau_Baie", g, new Vector3((CX0 + CX1) * 0.5f, 2.26f, zDebut + 0.03f), new Vector3(CX1 - CX0, 0.08f, 0.06f), Pal.SocleNoir, 0f, false);

            // plinthes sombres (le long des faces visibles)
            MeshKit.WBox("Plinthe_Couloir", g, new Vector3(CX0 + 0.01f, 0.06f, (zDebut + CZN0) * 0.5f), new Vector3(0.02f, 0.12f, CZN0 - zDebut), Pal.SocleNoir, 0f, false);
            MeshKit.WBox("Plinthe_Couloir", g, new Vector3(CX1 - 0.01f, 0.06f, (zDebut + CZN1 - 0.02f) * 0.5f), new Vector3(0.02f, 0.12f, CZN1 - 0.02f - zDebut), Pal.SocleNoir, 0f, false);
            MeshKit.WBox("Plinthe_Couloir", g, new Vector3((CXW + CX0) * 0.5f, 0.06f, CZN0 + 0.01f), new Vector3(CX0 - CXW, 0.12f, 0.02f), Pal.SocleNoir, 0f, false);
            MeshKit.WBox("Plinthe_Couloir", g, new Vector3((CXW + CX1) * 0.5f, 0.06f, CZN1 - 0.01f), new Vector3(CX1 - CXW - 0.02f, 0.12f, 0.02f), Pal.SocleNoir, 0f, false);

            // trois lanternes de fer et verre ambré, faibles (portée courte : la lumière ne traverse pas jusqu'aux salles)
            PropsMusee.LanterneCouloir(g, new Vector3(4.3f, 2.3f, CZN1), 0f, 0.5f, 2.8f);
            PropsMusee.LanterneCouloir(g, new Vector3((CX0 + CX1) * 0.5f, 2.3f, CZN1), 0f, 0.55f, 2.8f);
            PropsMusee.LanterneCouloir(g, new Vector3(CX0, 2.3f, 10.9f), -90f, 0.4f, 2.6f);

            BuildKit.Info(g, new Vector3(CXW + 1.2f, 1.2f, zm), new Vector3(1.2f, 2.4f, CZN1 - CZN0), "Vers le musée des instruments",
                "Ce couloir mène au musée des instruments de musique du Centre des musiques arabes et méditerranéennes. " +
                "Au bout, dans le vestibule bleu : à droite la salle Mannoubi Snoussi, à gauche la salle Ahmed Elwafi.");
        }

        // =====================================================================  SALLE AHMED ELWAFI
        static void BuildSalleElwafi(Transform g)
        {
            SolPlafond(g, EX0, EX1, EZ0, EZ1, H, Pal.MarbreDalles);
            Mur(g, "Mur_Sud", true, EZ0 - T * 0.5f, EX0 - T, EX1 + T, H, Pal.EnduitGris, new Vector3(13.9f, 1.2f, 2.3f));
            Mur(g, "Mur_Nord", true, EZ1 + T * 0.5f, EX0 - T, EX1 + T, H, Pal.EnduitGris);
            Mur(g, "Mur_Ouest", false, EX0 - T * 0.5f, EZ0, EZ1, H, Pal.EnduitGris, new Vector3(ZP, 1.4f, 2.4f));
            Mur(g, "Mur_Est", false, EX1 + T * 0.5f, EZ0, EZ1, H, Pal.EnduitGris);
            // mur en retour au sud de la porte, contre lequel sont alignés trois harmoniums
            MeshKit.WBox("Mur_Retour", g, new Vector3(11.65f, H * 0.5f, 3.15f), new Vector3(3.3f, H, T), Pal.EnduitGris);
            // retombées de plafond au-dessus des vitrines murales
            BuildKit.Box("Retombee_Nord", g, new Vector3(15.5f, H - 0.2f, EZ1 - 0.5f), new Vector3(11f, 0.4f, 1f), Pal.PlafondNoir, 0f, false);
            BuildKit.Box("Retombee_Ouest", g, new Vector3(EX0 + 0.5f, H - 0.2f, 7.5f), new Vector3(1f, 0.4f, 4f), Pal.PlafondNoir, 0f, false);
            BuildKit.Box("Retombee_Sud", g, new Vector3(17.6f, H - 0.2f, EZ0 + 0.5f), new Vector3(6.8f, 0.4f, 1f), Pal.PlafondNoir, 0f, false);
            BuildKit.Box("Retombee_Est", g, new Vector3(EX1 - 0.5f, H - 0.2f, 7.2f), new Vector3(1f, 0.4f, 4.6f), Pal.PlafondNoir, 0f, false);

            // ---------------------------------------------------------- Percussions : vitrines murales en L (ouest et nord)
            var vo = PropsMusee.VitrineMurale(g, "Vitrine_Percussions_Ouest", new Vector3(EX0, 0f, 9.15f), new Vector3(EX0, 0f, 5.8f), 0.8f, Pal.FondVitrine);
            PropsInstruments.Place("Tbal", t => PropsInstruments.TambourLace(t, 0.3f, 0.3f, Pal.InstrNoyer, false, false, true, false), vo, new Vector3(-0.9f, 0f, 0.4f), new Vector3(0f, 90f, 0f));
            PropsInstruments.Place("Tbal", t => PropsInstruments.TambourLace(t, 0.3f, 0.3f, Pal.InstrNoyer, false, false, true, false), vo, new Vector3(0.95f, 0f, 0.4f), new Vector3(0f, 70f, 0f));
            // gradins gris tendus de tissu (panorama pano33) : les petites pièces sont présentées en hauteur
            PropsInstruments.Place("Naqqarat", PropsInstruments.Naqqarat, PropsMusee.Gradin(vo, new Vector3(0.0f, 0f, 0.45f), new Vector3(0.55f, 0.16f, 0.4f)), Vector3.zero, Vector3.zero);
            PropsInstruments.Place("Petite_Darbouka", PropsInstruments.PetiteDarbouka, PropsMusee.Gradin(vo, new Vector3(1.42f, 0f, 0.42f), new Vector3(0.36f, 0.32f, 0.36f)), Vector3.zero, Vector3.zero);
            for (int i = 0; i < 4; i++)
                PropsInstruments.Place(i % 2 == 0 ? "Bendir_40" : "Tar_26",
                    i % 2 == 0 ? (System.Action<Transform>)(t => PropsInstruments.TambourSurCadre(t, 0.4f, 0.08f, false)) : t => PropsInstruments.TambourSurCadre(t, 0.26f, 0.06f, true),
                    vo, new Vector3(-1.3f + i * 0.85f, 0.62f + (i % 2) * 0.12f, 0.04f), new Vector3(90f, 0f, 0f));

            var vn = PropsMusee.VitrineMurale(g, "Vitrine_Percussions_Nord", new Vector3(13.8f, 0f, EZ1), new Vector3(10.85f, 0f, EZ1), 0.8f, Pal.FondVitrine);
            PropsInstruments.Place("Banga", t => PropsInstruments.TambourLace(t, 0.44f, 0.36f, Pal.InstrBleuBanga, false, true, true, false, Pal.InstrCercleClair), vn, new Vector3(0.85f, 0f, 0.4f), new Vector3(0f, 10f, 0f));
            PropsInstruments.Place("Doundfa", t => PropsInstruments.TambourLace(t, 0.35f, 0.7f, Pal.InstrNoirDoundfa, true, false, false, true, Pal.InstrCercleClair, 0.009f), vn, new Vector3(-0.75f, 0f, 0.4f), Vector3.zero);
            PropsInstruments.Place("Petite_Darbouka", PropsInstruments.PetiteDarbouka, PropsMusee.Gradin(vn, new Vector3(0.1f, 0f, 0.45f), new Vector3(0.36f, 0.24f, 0.36f)), Vector3.zero, Vector3.zero);
            for (int i = 0; i < 5; i++)
            {
                float d = i % 3 == 0 ? 0.4f : (i % 3 == 1 ? 0.36f : 0.3f);
                PropsInstruments.Place("Bendir_" + Mathf.RoundToInt(d * 100f),
                    t => PropsInstruments.TambourSurCadre(t, d, 0.08f, false),
                    vn, new Vector3(-1.25f + i * 0.62f, 0.58f + (i % 2) * 0.2f, 0.04f), new Vector3(90f, 0f, 0f));
            }
            PropsMusee.Etiquette(vn, new Vector3(0.85f, 0f, 0.74f));
            PropsMusee.Etiquette(vn, new Vector3(-0.75f, 0f, 0.74f));
            for (int i = 0; i < 2; i++)
                PropsMusee.PanneauTexte(vn, new Vector3(-0.2f + i * 0.34f, -0.42f, 0.8f - 0.155f), 180f, 0.3f, 0.42f);
            Fiche(g, new Vector3(12.3f, 1.2f, 8.6f), new Vector3(1.4f, 2.4f, 1.0f), "Banga",
                "Date de fabrication : env. 1945\nContexte d'utilisation : musique confrérique\n" +
                "Description : tambours à deux peaux lacées, frappées d'une côté avec une baguette et de l'autre avec la main\nDiam. 44 cm");
            Fiche(g, new Vector3(13.1f, 1.2f, 8.6f), new Vector3(0.9f, 2.4f, 1.0f), "Dound'fa",
                "Date de fabrication : années 60\nContexte d'utilisation : musique confrérique / confrérie stambali rattachée à certaines ethnies négro-africaines en Tunisie.\n" +
                "Description : caisse cylindrique oblongue tendue de deux peaux\nØ 35 cm\nLong. 70 cm");

            // ---------------------------------------------------------- Cube de verre : darboukas (photo 53)
            var cube = PropsMusee.CubeVerre(g, "Cube_Darbouka", new Vector3(11.65f, 0f, 6.3f), 15f);
            // panorama : une seule darbouka couchée dans ce cube (la verte est dans le cube des vents)
            PropsInstruments.Place("Darbouka_Hadharya", t => PropsInstruments.Darbouka(t), cube, new Vector3(0.2f, 0.078f, 0f), new Vector3(0f, 15f, 80f));
            PropsMusee.Etiquette(cube, new Vector3(0.05f, 0f, -0.3f), 15f);
            PropsHall.LanterneSuspendue(g, new Vector3(11.65f, H, 6.3f), 0.95f, 0.18f, 1.2f, 4f);
            Fiche(g, new Vector3(11.65f, 1.2f, 5.6f), new Vector3(1.3f, 2.4f, 0.8f), "Darbouka hadharya",
                "Date de fabrication : 1937\nContexte d'utilisation : musique confrérique / musique populaire rurale et citadine\n" +
                "Description : Tambour – calice en terre cuite émaillée et décorée de motif floraux gravés ; la partie large du calice est recouverte d'une peau de chèvre\nHaut : 42 cm");

            // ---------------------------------------------------------- Piliers (photos)
            Vector3[] piliers = { new Vector3(12.9f, 0f, 7.5f), new Vector3(15.0f, 0f, 7.2f), new Vector3(18.7f, 0f, 5.9f), new Vector3(18.3f, 0f, 4.0f) };
            foreach (var p in piliers)
                MeshKit.WBox("Pilier", g, p + Vector3.up * H * 0.5f, new Vector3(0.6f, H, 0.6f), Pal.EnduitPilier);
            PropsMusee.Cadre(g, new Vector3(12.58f, 2.0f, 7.5f), 90f, 0.6f, 0.8f);                       // joueur de bendir (photo 53)
            PropsMusee.Cadre(g, new Vector3(18.38f, 1.9f, 5.9f), 90f, 0.42f, 0.55f);                     // joueur d'oud
            PropsMusee.Cadre(g, new Vector3(17.98f, 1.75f, 4.0f), 90f, 0.55f, 1.0f, false, 0.08f);       // saxophone encadré
            PropsInstruments.Place("Saxophone_Laiton", t => PropsInstruments.Saxophone(t, true), g, new Vector3(17.9f, 1.32f, 4.05f), new Vector3(0f, 90f, 0f), 0.95f);
            PropsMusee.Cadre(g, new Vector3(15.0f, 1.9f, 6.88f), 0f, 0.8f, 0.55f);

            // ---------------------------------------------------------- Harmonium à tulipes, devant le pilier (photo 53)
            PropsInstruments.Place("Harmonium_Tulipes", PropsInstruments.HarmoniumTulipes, g, new Vector3(12.4f, 0f, 7.5f), new Vector3(0f, 90f, 0f));

            // ---------------------------------------------------------- Estrade de marbre noir : claviers
            PropsMusee.Estrade(g, new Vector3(15.4f, 0f, 3.6f), 3.2f, 2.4f);
            PropsInstruments.Place("Harmonium_Flancs_Orange", PropsInstruments.HarmoniumOrange, g, new Vector3(14.2f, 0.014f, 4.1f), new Vector3(0f, 60f, 0f));
            PropsInstruments.Place("Harmonium", t => PropsInstruments.Harmonium(t, false), g, new Vector3(15.1f, 0.014f, 3.3f), new Vector3(0f, 80f, 0f));
            PropsInstruments.Place("Piano_Droit_Noir", PropsInstruments.PianoDroit, g, new Vector3(16.6f, 0.014f, 3.5f), new Vector3(0f, 90f, 0f));
            PropsInstruments.Place("Harmonium_Treteau", PropsInstruments.HarmoniumTreteau, g, new Vector3(16.9f, 0f, 1.55f), new Vector3(0f, 60f, 0f));
            BuildKit.Box("Puits_Lumiere", g, new Vector3(14.2f, H - 0.01f, 4.6f), new Vector3(1.2f, 0.02f, 1.2f), Pal.PuitsLumiere, 0f, false);
            PropsMusee.Spot("Lumiere_Puits", g, new Vector3(14.2f, H - 0.05f, 4.6f), new Vector3(14.6f, 0f, 4.0f), new Color(0.85f, 0.93f, 1f), 3f, 5f, 90f);

            // ---------------------------------------------------------- Trois harmoniums contre le mur en retour
            for (int i = 0; i < 3; i++)
                PropsInstruments.Place(i == 1 ? "Harmonium" : "Harmonium_Haut", t => PropsInstruments.Harmonium(t, true), g,
                    new Vector3(10.62f + i * 1.14f, 0f, 3.6f), new Vector3(0f, 180f, 0f));
            // (le prefab « Harmonium » est déjà construit plus haut ; la lambda ci-dessus ne sert que pour « Harmonium_Haut »)

            // ---------------------------------------------------------- Cordes : vitrine nord (est) et vitrine est
            var vc = PropsMusee.VitrineMurale(g, "Vitrine_Cordes_Nord", new Vector3(17.6f, 0f, EZ1), new Vector3(14.0f, 0f, EZ1), 0.8f, Pal.FondVitrine);
            PropsInstruments.Place("Guembri", PropsInstruments.Guembri, vc, new Vector3(0.55f, 0.17f, 0.4f), new Vector3(90f, 90f, 0f));
            PropsInstruments.Place("Dongombri", PropsInstruments.Dongombri, vc, new Vector3(-0.35f, 0f, 0.42f), new Vector3(0f, 200f, 0f));
            PropsInstruments.Place("Oud", t => PropsInstruments.Oud(t), vc, new Vector3(-1.25f, 0f, 0.3f), new Vector3(12f, 180f, 0f));
            PropsMusee.Etiquette(vc, new Vector3(0.9f, 0f, 0.72f));
            PropsMusee.Etiquette(vc, new Vector3(-0.35f, 0f, 0.72f));
            Fiche(g, new Vector3(15.4f, 1.2f, 8.7f), new Vector3(1.0f, 2.4f, 1.0f), "Dongombri",
                "Date de fabrication : indéterminée\nContexte d'utilisation : musique populaire en Afrique noire sub-saharienne\n" +
                "Description : instrument à corde (cinq) pincées ; caisse de résonance sculptée dans le bois ; manche constitué de 5 tiges d'arbre ; " +
                "les cordes sont en feuilles d'alfa\nLong. total : 55,5 cm\n*Collection particulière du baron Rodolphe d'Erlanger");
            Fiche(g, new Vector3(16.5f, 1.2f, 8.7f), new Vector3(1.0f, 2.4f, 1.0f), "Guembri",
                "Date de fabrication : années 50\nContexte d'utilisation : musique confrérique / confrérie stambali rattachée à certaines ethnies négro-africaines en Tunisie\n" +
                "Description : instrument à cordes pincées, à deux cordes ; la caisse de résonance est en bois, et tendue d'une peau fine décorée au henné ; " +
                "une sonnaille est inséré à travers les cordes\nLong. totale : 109 cm");

            var ve = PropsMusee.VitrineMurale(g, "Vitrine_Cordes_Est", new Vector3(EX1, 0f, 5.2f), new Vector3(EX1, 0f, 9.15f), 0.8f, Pal.FondVitrine);
            PropsInstruments.Place("Oud", t => PropsInstruments.Oud(t), ve, new Vector3(-1.2f, 0f, 0.3f), new Vector3(12f, 180f, 0f));
            PropsInstruments.Place("Luth", t => PropsInstruments.Oud(t, true), ve, new Vector3(-0.45f, 0f, 0.3f), new Vector3(12f, 180f, 0f));
            PropsInstruments.Place("Violon", t => PropsInstruments.Viole(t, false), ve, new Vector3(0.3f, 0f, 0.3f), new Vector3(10f, 180f, 0f));
            PropsInstruments.Place("Instrument_A_Chevilles", t => PropsInstruments.Qanun(t, 0.85f, 22, false), ve, new Vector3(1.1f, 0.005f, 0.42f), new Vector3(0f, 180f, 0f));

            // ---------------------------------------------------------- Vents et cuivres : vitrine sud + cube n° 2
            var vv = PropsMusee.VitrineMurale(g, "Vitrine_Vents_Cuivres", new Vector3(15.3f, 0f, EZ0), new Vector3(20.7f, 0f, EZ0), 0.8f, Pal.FondVitrine);
            PropsInstruments.Place("Mezoued", PropsInstruments.Mezoued, vv, new Vector3(-2.2f, 0f, 0.42f), new Vector3(0f, 200f, 0f));
            for (int i = 0; i < 6; i++)
            {
                float L = 0.42f + (i % 3) * 0.14f;
                PropsInstruments.Place("Nay_" + Mathf.RoundToInt(L * 100f), t => PropsInstruments.Nay(t, L, 0.011f, Pal.InstrRoseau), vv,
                    new Vector3(-1.2f + i * 0.13f, 0.12f + L * 0.5f, 0.05f), new Vector3(0f, 0f, 75f + i * 2f));
            }
            for (int i = 0; i < 3; i++)
                PropsInstruments.Place("Fifre", t => PropsInstruments.Nay(t, 0.3f, 0.008f, Pal.InstrBoisSombre), vv, new Vector3(-0.3f + i * 0.06f, 0f, 0.55f + i * 0.04f), new Vector3(0f, 180f + i * 8f, 0f));
            PropsInstruments.Place("Saxophone_Tenor", t => PropsInstruments.Saxophone(t), vv, new Vector3(0.6f, 0f, 0.3f), new Vector3(0f, 180f, 0f));
            PropsInstruments.Place("Saxophone_Laiton", t => PropsInstruments.Saxophone(t, true), vv, new Vector3(1.15f, 0f, 0.3f), new Vector3(0f, 170f, 0f));
            PropsInstruments.Place("Trompette", PropsInstruments.Trompette, vv, new Vector3(1.75f, 0f, 0.5f), new Vector3(0f, 160f, 0f));
            PropsInstruments.Place("Tuba", PropsInstruments.Tuba, vv, new Vector3(2.3f, 0f, 0.35f), new Vector3(0f, 200f, 0f));
            PropsMusee.Etiquette(vv, new Vector3(-2.2f, 0f, 0.72f));
            PropsMusee.Etiquette(vv, new Vector3(0.6f, 0f, 0.72f));
            Fiche(g, new Vector3(15.5f, 1.2f, 1.3f), new Vector3(1.4f, 2.4f, 1.0f), "Mezoued",
                "Date de fabrication : années 60\nContexte d'utilisation : musique populaire citadine\n" +
                "Description : cornemuse à chalumeau double avec pavillons en métal, soufflet en forme de sac, fait d'une peau de chèvre\nLong. : 64 cm");
            Fiche(g, new Vector3(18.6f, 1.2f, 1.3f), new Vector3(1.4f, 2.4f, 1.0f), "Saxophone ténor",
                "Date de fabrication : SD / par Couesnon et Cie\nContexte d'utilisation : fanfares militaires et civiles\n" +
                "Description : instrument à vent de la famille des cuivres. Ce spécimen porte gravé le mot « el-Islamia », nom de l'association " +
                "musicale de Tunis au sein de laquelle il était utilisé\nLong. 82 cm");
            var c2 = PropsMusee.CubeVerre(g, "Cube_2", new Vector3(18.6f, 0f, 1.9f), 0f, 0.6f, 0.5f);
            PropsInstruments.Place("Darbouka_Verte", t => PropsInstruments.Darbouka(t, true), c2, new Vector3(0.18f, 0.082f, 0f), new Vector3(0f, 0f, 80f));

            // ---------------------------------------------------------- Porte bleue fermée du mur sud (vers la terrasse : hypothèse 12)
            PropsMusee.PortePanneaux(g, "Porte_Bleue_Sud", new Vector3(13.9f, 0f, EZ0 - 0.05f), 180f, 1.2f, 2.3f, Pal.BleuPorte, 2, 0f, true);
            PropsMusee.PortePanneaux(g, "Porte_Bleue_Vestibule", new Vector3(EX0 - T * 0.5f, 0f, ZP), 90f, 1.4f, 2.4f, Pal.BleuPorte, 2, 92f, true);

            // ---------------------------------------------------------- Éclairage et équipements
            Vector3[] spots = { new Vector3(12.2f, H, 5.2f), new Vector3(13.4f, H, 8.6f), new Vector3(16.3f, H, 8.6f), new Vector3(19.6f, H, 7.5f),
                                new Vector3(19.8f, H, 2.4f), new Vector3(16.2f, H, 1.6f), new Vector3(12.0f, H, 1.4f), new Vector3(17.0f, H, 6.3f) };
            for (int i = 0; i < spots.Length; i++)
                PropsMusee.Downlight(g, spots[i], true);
            PropsMusee.RailProjecteurs(g, new Vector3(17.2f, H - 0.02f, 2.4f), new Vector3(17.2f, H - 0.02f, 4.8f),
                new[] { new Vector3(15.1f, 1.0f, 3.3f), new Vector3(16.6f, 1.2f, 3.5f), new Vector3(14.2f, 1.0f, 4.1f) }, 2.6f);
            PropsMusee.DiffuseurClim(g, new Vector3(12.6f, H, 4.4f), 0.6f);
            PropsMusee.DiffuseurClim(g, new Vector3(16.8f, H, 5.2f), 0.6f);
            PropsMusee.DiffuseurClim(g, new Vector3(19.4f, H, 4.2f), 0.55f);
            PropsMusee.GrilleLineaire(g, new Vector3(13.2f, H - 0.01f, 8.2f), new Vector3(1.2f, 0.02f, 0.3f), 20f);
            PropsMusee.Detecteur(g, new Vector3(14.0f, H, 6.2f));
            PropsMusee.Detecteur(g, new Vector3(19.0f, H, 6.0f));
            BuildKit.Sph("Camera_Surveillance", g, new Vector3(10.6f, H - 0.02f, 8.8f), new Vector3(0.12f, 0.08f, 0.12f), Pal.PlastiqueBlanc);
            PropsMusee.SonnerieIncendie(g, new Vector3(11.4f, 2.2f, 3.31f), 180f);
            PropsMusee.SonnerieIncendie(g, new Vector3(EX0 + 0.01f, 2.25f, 3.75f), -90f);
            PropsMusee.SonnerieIncendie(g, new Vector3(12.58f, 2.6f, 7.5f), 90f);
            PropsMusee.Prise(g, new Vector3(EX0 + 0.01f, 0.4f, 5.5f), -90f, 1);
            PropsMusee.BlocSortie(g, new Vector3(13.9f, 2.6f, EZ0 + 0.04f), 180f);

            BuildKit.Info(g, new Vector3(11.3f, 1.2f, ZP), new Vector3(1.4f, 2.4f, 1.6f), "Musée d'instruments de musique Ahmed Elwafi",
                "Cheikh Ahmed Elwafi (1850 - 1921).");
        }
    }
}
