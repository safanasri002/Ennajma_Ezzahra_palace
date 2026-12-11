using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Petite Chambre Bleue (salle 10, frames 413-431) : suite construite à l'est de la galerie
    /// haute Z1, desservie par une porte ouverte dans son mur est (x = -43,10) à z = 82,45,
    /// face à l'extrémité G. Vestibule ocre (table drapée, miroir à patères, armoire blanche,
    /// kilim) puis chambre bleue (baie à cadre bleu et moucharabieh, voilage, banquette de bois
    /// à coussin turquoise, fauteuil blanc et repose-pieds, sol hexagonal).
    /// </summary>
    public static class ChambreBleueBuilder
    {
        // ============================================================= ANCRAGE
        public const float DoorZ = 82.45f;   // porte dans le mur est de la galerie
        public const float DoorW = 1.15f;
        public const float DoorH = 2.42f;

        // ============================================================= EMPRISE (repère monde)
        const float XGallery = -42.90f;   // face est du mur est de la galerie
        const float XPart    = -39.90f;   // axe de la cloison vestibule / chambre
        const float XEast    = -36.20f;               // nu extérieur du mur est
        const float XIN      =  XEast - T;            // nu intérieur (face de la chambre)   // face intérieure du mur de la fenêtre
        const float ZSouth   =  81.25f;   // reculé : le vestibule du hall voisin occupe jusqu'à z 81,20
        const float ZNorth   =  84.20f;
        const float ZVestS   =  ZSouth;   // vestibule = toute la profondeur
        const float ZVestN   =  ZNorth;
        const float T        =   0.18f;   // épaisseur des murs intérieurs
        const float H        =   3.25f;   // hauteur sous plafond

        static float XV1 => XPart - T * 0.5f;    // -39,99 : fond du vestibule
        static float XC0 => XPart + T * 0.5f;    // -39,81 : début de la chambre
        static float XWE => XEast - T * 0.5f;    // -36,29 : axe du mur de la fenêtre

        const float WinZ0 = 81.60f, WinZ1 = 83.20f;   // baie : 1,60 m
        const float WinY0 =  0.95f, WinY1 =  2.90f;   // allège 0,95 m, hauteur 1,95 m
        const float DoorInnerZ0 = 81.85f, DoorInnerZ1 = 83.05f;  // porte intérieure : 1,20 m

        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();

        // ============================================================= MATÉRIAUX
        static Material BleuMur        => TexMat("Z2_Bleu_Mur", () => TexEnduit(), new Vector2(3.6f, 3.6f), 0.06f, new Color(0.60f, 0.73f, 0.82f));
        static Material BleuPlinthe    => MatColor("Z2_Bleu_Plinthe", new Color(0.22f, 0.42f, 0.52f), 0.15f);
        static Material BleuPlafond    => MatColor("Z2_Bleu_Plafond", new Color(0.88f, 0.92f, 0.94f), 0.05f);
        static Material BleuMenuiserie => MatColor("Z2_Bleu_Menuiserie", new Color(0.09f, 0.33f, 0.46f), 0.35f);
        static Material OcreVestibule  => TexMat("Z2_Ocre_Vestibule", () => TexEnduit(), new Vector2(3.6f, 3.6f), 0.06f, new Color(0.80f, 0.69f, 0.52f));
        static Material BlancTissu     => MatColor("Z2_Blanc_Tissu", new Color(0.90f, 0.89f, 0.86f), 0.05f);
        static Material BlancMeuble    => MatColor("Z2_Blanc_Meuble", new Color(0.95f, 0.94f, 0.90f), 0.18f);
        static Material BlancMarbre    => TexMat("Z2_Blanc_Marbre", () => TexMarbre(), new Vector2(1.6f, 1.6f), 0.62f, new Color(0.97f, 0.96f, 0.93f));
        static Material Turquoise      => MatColor("Z2_Turquoise", new Color(0.05f, 0.50f, 0.53f), 0.16f);
        static Material Lilas          => MatColor("Z2_Lilas", new Color(0.58f, 0.51f, 0.66f), 0.22f);
        static Material MauveNappe     => MatColor("Z2_Mauve_Nappe", new Color(0.44f, 0.21f, 0.30f), 0.12f);
        static Material VertEmail      => MatColor("Z2_Vert_Email", new Color(0.07f, 0.38f, 0.28f), 0.85f);
        static Material FerNoir        => PalEtage2.Noir;
        static Material Bois           => PalEtage2.BoisSombre;
        static Material BoisClair      => PalEtage2.BoisSculpte;
        static Material Dore           => PalEtage2.BoisDore;
        static Material Laiton         => PalEtage2.Laiton;

        // ============================================================= CONSTRUCTION
        public static void Build(Transform parent)
        {
            mats.Clear();
            float ye = PropsEtage2.YE;
            var root = BuildKit.Group("Z2_Chambre_Bleue", parent);

            ClearVoisin(root, ye);
            Dedupliquer(ye);
            BuildShell(root, ye);
            BuildEntryDoor(root, ye);
            BuildVestibule(root, ye);
            BuildInnerDoor(root, ye);
            BuildWindowWall(root, ye);
            BuildChamber(root, ye);
            RideauVoilage.Build(root, ye);
            BuildLighting(root, ye);
            MirrorGenerator.BakeReflection(root);

            var cab = root.Find("Vestibule/Cabinet");
            if (cab != null)
            {
                var probeGo = new GameObject("Cabinet_ReflectionProbe");
                probeGo.transform.SetParent(cab, false);
                probeGo.transform.localPosition = new Vector3(0f, 1.15f, -0.15f);
                var rp = probeGo.AddComponent<ReflectionProbe>();
                rp.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
                rp.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;
                rp.boxProjection = true;
                rp.size = new Vector3(2.4f, 2.2f, 1.8f);
                rp.intensity = 1.0f;
                rp.resolution = 128;
            }

            Debug.Log("[Z2] Petite Chambre Bleue : vestibule x " + XGallery + ".." + XV1 +
                      " | chambre x " + XC0 + ".." + XEast + " | z " + ZSouth + ".." + ZNorth);
        }

        /// <summary>
        /// Le lambris, le bandeau, les arcatures et la niche de marbre du vestibule du hall
        /// voisin dépassent de quelques centimètres dans l'emprise, au ras du mur sud.
        /// On neutralise uniquement ces objets, désignés par leur nom et situés dans la
        /// bande sud de la suite : aucun mur, sol ni plafond n'est touché.
        /// </summary>
        static void ClearVoisin(Transform root, float ye)
        {
            var lo = new Vector3(-42.90f, ye - 0.10f, 80.60f);
            var hi = new Vector3(-36.30f, ye + 1.45f, 81.62f);
            var box = new Bounds((lo + hi) * 0.5f, hi - lo);
            string[] noms = { "Lambris_Nord", "Bandeau_Vestibule_N", "Arcature_Stuc", "Niche_Marbre_Noir" };
            foreach (var mr in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                var t = mr.transform;
                if (t == root || t.IsChildOf(root)) continue;
                bool vu = false;
                for (var cur = t; cur != null && !vu; cur = cur.parent)
                    foreach (var n in noms)
                        if (cur.name == n) { vu = true; break; }
                if (!vu) continue;
                if (!box.Intersects(mr.bounds)) continue;
                t.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Deux constructeurs ont posé, au même endroit, des éléments identiques (plinthes,
        /// dalles, soubassements) : surfaces coplanaires, donc scintillement dès qu'on bouge
        /// la caméra. On neutralise les doublons exacts (mêmes limites au demi-millimètre)
        /// dans l'emprise de la suite et de son palier.
        /// </summary>
        static void Dedupliquer(float ye)
        {
            var lo = new Vector3(-46.5f, ye - 0.4f, 78.5f);
            var hi = new Vector3(-35.5f, ye + 3.6f, 85.5f);
            var zone = new Bounds((lo + hi) * 0.5f, hi - lo);
            var vus = new Dictionary<string, GameObject>();
            foreach (var mr in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                var b = mr.bounds;
                if (!zone.Intersects(b)) continue;
                var k = Mathf.RoundToInt(b.center.x * 500f) + "|" + Mathf.RoundToInt(b.center.y * 500f) + "|" +
                        Mathf.RoundToInt(b.center.z * 500f) + "|" + Mathf.RoundToInt(b.size.x * 500f) + "|" +
                        Mathf.RoundToInt(b.size.y * 500f) + "|" + Mathf.RoundToInt(b.size.z * 500f);
                if (vus.TryGetValue(k, out var premier) && premier != null && premier != mr.gameObject)
                {
                    mr.gameObject.SetActive(false);
                    continue;
                }
                vus[k] = mr.gameObject;
            }
        }

        // ------------------------------------------------------------- 1. ENVELOPPE
        static void BuildShell(Transform p, float ye)
        {
            var g = BuildKit.Group("Enveloppe", p);

            // Sol hexagonal continu (vestibule + chambre) : 6,70 x 3,96 m
            // Étendu jusqu'à la face intérieure du mur de la galerie (-43,30) pour
            // faire jonction parfaite avec Sol_Galerie_Nord (qui s'arrête à -43,30).
            // Plus de seuil, plus de marche, sol uni → zéro scintillement.
            MeshKit.WBox("Sol_Z2_Hex", g, new Vector3(-39.75f, ye - 0.1f, (ZSouth + ZNorth) * 0.5f),
                         new Vector3(7.10f, 0.2f, ZNorth - ZSouth), PalEtage2.SolHex);

            // --- murs du vestibule (ocre chaud)
            WallX(g, "Mur_Vestibule_Nord", ZVestN + T * 0.5f, XGallery, XV1, H, T, OcreVestibule);
            WallX(g, "Mur_Vestibule_Sud",  ZVestS - T * 0.5f, XGallery, XV1, H, T, OcreVestibule);
            // Le mur du vestibule voisin affleure 6 cm au-delà du nu : un contre-mur de
            // 9 cm, jusqu'à 0,92 m, le recouvre sans effet de meuble.
            Box(g, "Contre_Mur_Sud_Vestibule", (XGallery + XV1) * 0.5f, H * 0.5f, ZVestS + T * 0.5f + 0.11f,
                XV1 - XGallery, H, 0.22f, OcreVestibule, 0f, true);

            // --- murs de la chambre (bleu clair)
            WallX(g, "Mur_Chambre_Nord", ZNorth + T * 0.5f, XC0, XWE, H, T, BleuMur);
            WallX(g, "Mur_Chambre_Sud",  ZSouth - T * 0.5f, XC0, XWE, H, T, BleuMur);
            Box(g, "Contre_Mur_Sud_Chambre", (XC0 + XWE) * 0.5f, H * 0.5f, ZSouth + T * 0.5f + 0.045f,
                XWE - XC0, H, 0.09f, BleuMur, 0f, true);

            // --- cloison : deux piédroits + linteau au-dessus de la porte intérieure
            WallZ(g, "Cloison_Sud", XPart, ZVestS - T * 0.5f, DoorInnerZ0, H, T, OcreVestibule);
            WallZ(g, "Cloison_Nord", XPart, DoorInnerZ1, ZVestN + T * 0.5f, H, T, OcreVestibule);
            Box(g, "Cloison_Linteau", XPart, (H + DoorH) * 0.5f, DoorZ, T, H - DoorH, DoorInnerZ1 - DoorInnerZ0, OcreVestibule, 0f, true);

            // --- plafonds
            Box(g, "Plafond_Chambre", (XC0 + XEast) * 0.5f, H + 0.05f, (ZSouth + ZNorth) * 0.5f,
                XEast - XC0 + 0.20f, 0.10f, ZNorth - ZSouth + 0.20f, BleuPlafond);
            Box(g, "Plafond_Vestibule", (XGallery + XV1) * 0.5f, H + 0.05f, (ZVestS + ZVestN) * 0.5f,
                XV1 - XGallery + 0.10f, 0.10f, ZVestN - ZVestS + 0.20f, OcreVestibule);

            // --- bandeau peint du plafond de la chambre
            var bordure = MatColor("Z2_Bordure_Plafond", new Color(0.66f, 0.76f, 0.80f), 0.10f);
            float cx = (XC0 + XEast) * 0.5f, cz = (ZSouth + ZNorth) * 0.5f;
            float wx = XEast - XC0, wz = ZNorth - ZSouth;
            Box(g, "Bordure_Plafond_N", cx, H - 0.012f, cz + wz * 0.5f - 0.09f, wx, 0.024f, 0.18f, bordure);
            // le mur sud porte un contre-mur de 9 cm : le bandeau doit être posé sur SON nu,
            // sinon il se retrouve noyé dans l'épaisseur et disparaît.
            float zSudNu = ZSouth + T * 0.5f + 0.09f + 0.09f;
            Box(g, "Bordure_Plafond_S", cx, H - 0.012f, zSudNu, wx, 0.024f, 0.18f, bordure);
            Box(g, "Bordure_Plafond_E", XIN - 0.09f, H - 0.012f, cz, 0.18f, 0.024f, wz - 0.10f, bordure);
            Box(g, "Bordure_Plafond_O", cx - wx * 0.5f + 0.09f, H - 0.012f, cz, 0.18f, 0.024f, wz - 0.10f, bordure);
        }

        // ------------------------------------------------------------- 2. PORTE D'ENTRÉE
        static void BuildEntryDoor(Transform p, float ye)
        {
            var g = BuildKit.Group("Porte_Entree_Galerie", p);
            float zL = DoorZ - DoorW * 0.5f;
            float zR = DoorZ + DoorW * 0.5f;

            // Chambranle de cèdre sur les deux faces du mur (0,40 m)
            foreach (float xf in new[] { -43.285f, -42.885f })
            {
                Box(g, "Chambranle_Montant_G", xf, DoorH * 0.5f, zL - 0.055f, 0.09f, DoorH + 0.10f, 0.11f, Bois);
                Box(g, "Chambranle_Montant_D", xf, DoorH * 0.5f, zR + 0.055f, 0.09f, DoorH + 0.10f, 0.11f, Bois);
                Box(g, "Chambranle_Traverse", xf, DoorH + 0.05f, DoorZ, 0.09f, 0.11f, DoorW + 0.22f, Bois);
            }
            // Dormant intérieur couvrant toute l'épaisseur du mur (0,40 m) jusqu'aux chambranles
            Box(g, "Dormant_G", -43.10f, DoorH * 0.5f, zL + 0.02f, 0.42f, DoorH, 0.04f, Bois);
            Box(g, "Dormant_D", -43.10f, DoorH * 0.5f, zR - 0.02f, 0.42f, DoorH, 0.04f, Bois);
            Box(g, "Dormant_H", -43.10f, DoorH - 0.02f, DoorZ, 0.42f, 0.04f, DoorW, Bois);
            Box(g, "Seuil_Entree", -43.10f, 0.006f, DoorZ, 0.42f, 0.012f, DoorW - 0.08f, BlancMarbre);

            // Deux vantaux ajourés rabattus à plat contre les murs du vestibule
            // charnière au nu intérieur du mur de la galerie (et non dans son épaisseur)
            VantailTreillis(g, "Vantail_Entree_Sud",  -42.885f, ZVestS + 0.075f, 0.56f, 2.30f, +1f);
            VantailTreillis(g, "Vantail_Entree_Nord", -42.885f, ZVestN - 0.075f, 0.56f, 2.30f, +1f);

            // Poignée en fer
            BuildKit.Cyl("Poignee_Entree", g, new Vector3(-43.02f, ye + 1.05f, zL + 0.09f), 0.020f, 0.10f, FerNoir, new Vector3(0f, 0f, 90f));

            // ---- plaque émaillée « 10 » (Salle 10), fixée sur le lambris côté galerie
            var email = MatColor("Z2_Email_Plaque", new Color(0.10f, 0.26f, 0.40f), 0.55f);
            Box(g, "Panneau_10_Cadre", -43.336f, 1.72f, 81.60f, 0.010f, 0.22f, 0.16f, BleuMenuiserie);
            Box(g, "Panneau_10", -43.340f, 1.72f, 81.60f, 0.012f, 0.19f, 0.13f, BlancMarbre);
            Box(g, "Panneau_10_Chiffre_1", -43.348f, 1.720f, 81.573f, 0.006f, 0.075f, 0.012f, email);
            Box(g, "Panneau_10_Chiffre_1_Pied", -43.348f, 1.731f, 81.562f, 0.006f, 0.012f, 0.028f, email);
            float dz0 = 81.624f;
            Box(g, "Panneau_10_Chiffre_0_G", -43.348f, 1.720f, dz0 - 0.021f, 0.006f, 0.080f, 0.010f, email);
            Box(g, "Panneau_10_Chiffre_0_D", -43.348f, 1.720f, dz0 + 0.021f, 0.006f, 0.080f, 0.010f, email);
            Box(g, "Panneau_10_Chiffre_0_H", -43.348f, 1.755f, dz0, 0.006f, 0.010f, 0.052f, email);
            Box(g, "Panneau_10_Chiffre_0_B", -43.348f, 1.685f, dz0, 0.006f, 0.010f, 0.052f, email);

            // ---- pupitre signalétique « 10 / PETITE CHAMBRE BLEUE » côté galerie (comme salle 12)
            var stand = BuildKit.Group("Pupitre_Salle_10", g, new Vector3(-43.68f, ye, 81.55f), new Vector3(0f, 70f, 0f));
            BuildKit.Box("Socle_Stand", stand, new Vector3(0f, 0.02f, 0f), new Vector3(0.32f, 0.04f, 0.24f), Bois, 0f, true);
            BuildKit.Cyl("Fut_Stand", stand, new Vector3(0f, 0.54f, 0f), 0.032f, 1.00f, Bois, Vector3.zero, false);
            BuildKit.Sph("Boule_Col", stand, new Vector3(0f, 1.05f, 0f), new Vector3(0.09f, 0.08f, 0.09f), Bois);
            var tilted = BuildKit.Group("Plateau_Incline", stand, new Vector3(0f, 1.16f, -0.02f), new Vector3(32f, 0f, 0f));
            BuildKit.Box("Tablette_Stand", tilted, Vector3.zero, new Vector3(0.40f, 0.24f, 0.028f), Bois, 0f, false);
            var sign10Mat = TexMat("Z2_Sign_10_Photo", () =>
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/Photos/Photo_Plaque_Salle10.png"), Vector2.one, 0.25f);
            BuildKit.Prim(PrimitiveType.Quad, "Face_Stand_Quad", tilted, new Vector3(0f, 0f, -0.016f),
                          new Vector3(0.38f, 0.22f, 1f), sign10Mat, Vector3.zero, false);
        }

        // ============================================================= OUTILS DE GÉOMÉTRIE
        /// <summary>Boîte en coordonnées locales (y relative au sol de l'étage, YE ajouté ici).</summary>
        static GameObject Box(Transform p, string n, float x, float y, float z, float sx, float sy, float sz,
                              Material m, float yaw = 0f, bool collider = false)
            => BuildKit.Box(n, p, new Vector3(x, PropsEtage2.YE + y, z), new Vector3(sx, sy, sz), m, yaw, collider);

        static void WallX(Transform p, string n, float z, float x0, float x1, float h, float t, Material m)
            => Box(p, n, (x0 + x1) * 0.5f, h * 0.5f, z, Mathf.Abs(x1 - x0), h, t, m, 0f, true);

        static void WallZ(Transform p, string n, float x, float z0, float z1, float h, float t, Material m)
            => Box(p, n, x, h * 0.5f, (z0 + z1) * 0.5f, t, h, Mathf.Abs(z1 - z0), m, 0f, true);

        static void Plate(Transform p, string n, float x, float z, float y, float r, Material m)
        {
            BuildKit.Cyl(n, p, new Vector3(x, PropsEtage2.YE + y, z), r, 0.012f, m);
            BuildKit.Cyl(n + "_Bord", p, new Vector3(x, PropsEtage2.YE + y + 0.008f, z), r * 0.72f, 0.008f, m);
        }
        // ------------------------------------------------------------- 3. VESTIBULE
        static void BuildVestibule(Transform p, float ye)
        {
            var g = BuildKit.Group("Vestibule", p);

            // ---- kilim de couloir
            var kilim = TexMat("Z2_Kilim", () => TexKilim(), Vector2.one, 0.05f);
            Box(g, "Kilim_Vestibule", -41.42f, 0.012f, 82.72f, 2.25f, 0.012f, 0.80f, kilim);

            // ---- buffet traditionnel tunisien en bois peint bordeaux + objets artisanaux
            float txc = -41.42f, tzc = ZVestN - 0.305f;
            CabinetGenerator.Build(g, new Vector3(txc, ye, tzc), 0f, CabinetGenerator.Config.Default);

            // ---- miroir oriental de noyer sculpté, doré et patiné (frame 415)
            MirrorGenerator.Build(g, new Vector3(txc, ye + 1.56f, ZVestN - 0.010f), 0f, 0.66f, 0.77f, 0.192f);

            // ---- armoire blanche moulurée contre le mur sud
            var BlancPanel = MatColor("Z2_Blanc_Panneau", new Color(0.80f, 0.79f, 0.75f), 0.24f);
            float ax = -41.35f, az = ZVestS + 0.52f;
            Box(g, "Armoire_Corps", ax, 1.05f, az, 1.45f, 2.10f, 0.50f, BlancMeuble);
            Box(g, "Armoire_Corniche", ax, 2.13f, az, 1.55f, 0.09f, 0.58f, BlancMeuble);
            Box(g, "Armoire_Socle", ax, 0.07f, az + 0.02f, 1.47f, 0.14f, 0.54f, BlancMeuble);
            for (int s = -1; s <= 1; s += 2)
            {
                string id = (s > 0 ? "D" : "G");
                float px = ax + s * 0.36f;
                Box(g, "Armoire_Panneau_" + id, px, 1.20f, az + 0.252f, 0.60f, 1.66f, 0.022f, BlancPanel);
                Box(g, "Armoire_Moulure_H_" + id, px, 2.02f, az + 0.268f, 0.64f, 0.05f, 0.026f, BlancMeuble);
                Box(g, "Armoire_Moulure_B_" + id, px, 0.38f, az + 0.268f, 0.64f, 0.05f, 0.026f, BlancMeuble);
                Box(g, "Armoire_Moulure_G_" + id, px - 0.295f, 1.20f, az + 0.268f, 0.05f, 1.69f, 0.026f, BlancMeuble);
                Box(g, "Armoire_Moulure_D_" + id, px + 0.295f, 1.20f, az + 0.268f, 0.05f, 1.69f, 0.026f, BlancMeuble);
                BuildKit.Cyl("Armoire_Bouton_" + id, g, new Vector3(ax + s * 0.07f, ye + 1.18f, az + 0.275f), 0.022f, 0.04f, Laiton, new Vector3(90f, 0f, 0f));
            }

            // ---- applique de fer forgé près de la porte intérieure
            float sx = -40.85f;
            Box(g, "Applique_Plaque", sx, 2.10f, ZVestN - 0.015f, 0.10f, 0.20f, 0.03f, FerNoir);
            BuildKit.Cyl("Applique_Bras", g, new Vector3(sx, ye + 2.10f, ZVestN - 0.09f), 0.012f, 0.15f, FerNoir, new Vector3(90f, 0f, 0f));
            BuildKit.Cyl("Applique_Abat", g, new Vector3(sx, ye + 2.16f, ZVestN - 0.16f), 0.075f, 0.10f, FerNoir);
            var ampoule = BuildKit.Emissive("Z2_Applique_Ampoule", new Color(1f, 0.93f, 0.78f), new Color(1f, 0.86f, 0.62f) * 1.2f);
            BuildKit.Cyl("Applique_Ampoule", g, new Vector3(sx, ye + 2.10f, ZVestN - 0.16f), 0.035f, 0.06f, ampoule);

            // ---- plinthes du vestibule
            Box(g, "Plinthe_Vestibule_N", (XGallery + XV1) * 0.5f, 0.07f, ZVestN - 0.012f, XV1 - XGallery - 0.02f, 0.14f, 0.024f, BlancMarbre);
            Box(g, "Plinthe_Vestibule_S", (XGallery + XV1) * 0.5f, 0.07f, ZVestS + 0.232f, XV1 - XGallery - 0.02f, 0.14f, 0.024f, BlancMarbre);
        }

        // ------------------------------------------------------------- 4. PORTE INTÉRIEURE
        static void BuildInnerDoor(Transform p, float ye)
        {
            var g = BuildKit.Group("Porte_Chambre", p);
            float xf = XPart - T * 0.5f;   // -39,99 : face vestibule de la cloison

            Box(g, "Chambranle_G", xf - 0.06f, DoorH * 0.5f, DoorInnerZ0 - 0.055f, 0.10f, DoorH + 0.10f, 0.11f, Bois);
            Box(g, "Chambranle_D", xf - 0.06f, DoorH * 0.5f, DoorInnerZ1 + 0.055f, 0.10f, DoorH + 0.10f, 0.11f, Bois);
            Box(g, "Chambranle_H", xf - 0.06f, DoorH + 0.05f, DoorZ, 0.10f, 0.11f, DoorInnerZ1 - DoorInnerZ0 + 0.22f, Bois);
            Box(g, "Seuil_Chambre", XPart, 0.006f, DoorZ, T, 0.012f, DoorInnerZ1 - DoorInnerZ0, BlancMarbre);

            // Panneau peint au-dessus de la porte (motif bleu et blanc, frame 431)
            var panneau = TexMat("Z2_Panneau_Peint", () => TexPanneauPeint(), Vector2.one, 0.10f);
            Box(g, "Panneau_Peint", xf - 0.015f, 2.75f, DoorZ, 0.030f, 0.34f, 1.34f, panneau);
            Box(g, "Panneau_Peint_Bord_H", xf - 0.035f, 2.93f, DoorZ, 0.030f, 0.035f, 1.40f, BleuMenuiserie);
            Box(g, "Panneau_Peint_Bord_B", xf - 0.035f, 2.57f, DoorZ, 0.030f, 0.035f, 1.40f, BleuMenuiserie);
            Box(g, "Panneau_Peint_Bord_G", xf - 0.035f, 2.75f, DoorZ - 0.685f, 0.030f, 0.38f, 0.035f, BleuMenuiserie);
            Box(g, "Panneau_Peint_Bord_D", xf - 0.035f, 2.75f, DoorZ + 0.685f, 0.030f, 0.38f, 0.035f, BleuMenuiserie);

            // (les vantaux ajourés rabattus contre les murs du vestibule ont été retirés :
            //  ils faisaient double emploi avec les vantaux de la porte d'entrée)
        }
        // ------------------------------------------------------------- 5. FENÊTRE
        static void BuildWindowWall(Transform p, float ye)
        {
            var g = BuildKit.Group("Mur_Fenetre", p);
            float zw = WinZ1 - WinZ0, yh = WinY1 - WinY0;
            float zb = ZSouth - T * 0.5f, zt = ZNorth + T * 0.5f;

            // Allège, linteau et trumeaux : le mur est percé de la baie
            Box(g, "Mur_Est_Allege", XWE, WinY0 * 0.5f, (ZSouth + ZNorth) * 0.5f, T, WinY0, zt - zb, BleuMur, 0f, true);
            Box(g, "Mur_Est_Linteau", XWE, (WinY1 + H) * 0.5f, (ZSouth + ZNorth) * 0.5f, T, H - WinY1, zt - zb, BleuMur, 0f, true);
            Box(g, "Mur_Est_Trumeau_Sud", XWE, (WinY0 + WinY1) * 0.5f, (zb + WinZ0) * 0.5f, T, yh, WinZ0 - zb, BleuMur, 0f, true);
            Box(g, "Mur_Est_Trumeau_Nord", XWE, (WinY0 + WinY1) * 0.5f, (WinZ1 + zt) * 0.5f, T, yh, zt - WinZ1, BleuMur, 0f, true);

            // Appui de marbre blanc, en saillie dans la chambre
            Box(g, "Appui_Fenetre", XIN - 0.02f, WinY0 - 0.03f, WinZ0 + zw * 0.5f, 0.34f, 0.06f, zw + 0.16f, BlancMarbre);

            // Cadre peint en bleu Sidi Bou Saïd, en saillie sur la face intérieure
            float fx = XIN - 0.015f;
            Box(g, "Cadre_Bleu_Appui", fx, WinY0 + 0.05f, WinZ0 + zw * 0.5f, 0.06f, 0.10f, zw, BleuMenuiserie);
            Box(g, "Cadre_Bleu_Linteau", fx, WinY1 - 0.05f, WinZ0 + zw * 0.5f, 0.06f, 0.10f, zw, BleuMenuiserie);
            Box(g, "Cadre_Bleu_G", fx, WinY0 + yh * 0.5f, WinZ0 + 0.035f, 0.06f, yh, 0.07f, BleuMenuiserie);
            Box(g, "Cadre_Bleu_D", fx, WinY0 + yh * 0.5f, WinZ1 - 0.035f, 0.06f, yh, 0.07f, BleuMenuiserie);
            // feuillure intérieure du tableau
            Box(g, "Feuillure_H", XIN + 0.03f, WinY1 - 0.02f, WinZ0 + zw * 0.5f, 0.06f, 0.04f, zw, BlancMarbre);
            Box(g, "Feuillure_B", XIN + 0.03f, WinY0 + 0.02f, WinZ0 + zw * 0.5f, 0.06f, 0.04f, zw, BlancMarbre);

            // Moucharabieh : quadrillage de la baie (4 x 5 carreaux)
            int cols = 4, rows = 5;
            float cw = (zw - 0.14f) / cols, chh = (yh - 0.18f) / rows;
            for (int c = 0; c <= cols; c++)
                Box(g, "Moucharabieh_V_" + c, XIN + 0.075f, WinY0 + yh * 0.5f, WinZ0 + 0.07f + c * cw, 0.07f, yh - 0.14f, 0.048f, BleuMenuiserie);
            for (int r = 0; r <= rows; r++)
                Box(g, "Moucharabieh_H_" + r, XIN + 0.075f, WinY0 + 0.09f + r * chh, WinZ0 + zw * 0.5f, 0.07f, 0.048f, zw - 0.14f, BleuMenuiserie);

            // Jour de la cour-jardin : panneau lumineux derrière le treillis
            var verreJour = BuildKit.Emissive("Z2_Vitre_Jour", new Color(0.86f, 0.91f, 0.98f), new Color(0.78f, 0.87f, 0.98f) * 0.26f);
            Box(g, "Vitre_Jour", XIN + 0.145f, WinY0 + yh * 0.5f, WinZ0 + zw * 0.5f, 0.01f, yh, zw, verreJour);
        }

        // ------------------------------------------------------------- 6. CHAMBRE
        static void BuildChamber(Transform p, float ye)
        {
            var g = BuildKit.Group("Chambre", p);

            // ---- plinthes bleu soutenu
            float xi0 = XC0, xi1 = XEast, zi0 = ZSouth, zi1 = ZNorth;
            Box(g, "Plinthe_Sud",  (xi0 + xi1) * 0.5f, 0.07f, zi0 + 0.012f, xi1 - xi0, 0.14f, 0.024f, BleuPlinthe);
            Box(g, "Plinthe_Nord", (xi0 + xi1) * 0.5f, 0.07f, zi1 - 0.012f, xi1 - xi0, 0.14f, 0.024f, BleuPlinthe);
            Box(g, "Plinthe_Est",  XIN - 0.012f, 0.07f, (zi0 + zi1) * 0.5f, 0.024f, 0.14f, zi1 - zi0, BleuPlinthe);
            Box(g, "Plinthe_Ouest_Sud",  xi0 + 0.012f, 0.07f, (zi0 + DoorInnerZ0) * 0.5f, 0.024f, 0.14f, DoorInnerZ0 - zi0, BleuPlinthe);
            Box(g, "Plinthe_Ouest_Nord", xi0 + 0.012f, 0.07f, (DoorInnerZ1 + zi1) * 0.5f, 0.024f, 0.14f, zi1 - DoorInnerZ1, BleuPlinthe);

            // ---- banquette / daybed de bois tourné, matelas capitonné et coussins (frame 427)
            BanquetteAtelier.Build(g, ye);
            /* ancienne version bloc remplacée
            float bx = -38.06f, bz = ZNorth - 0.40f;
            // sommier ajouré sur quatre pieds tournés
            Box(g, "Banquette_Sommier", bx, 0.30f, bz, 1.74f, 0.09f, 0.76f, Bois);
            Box(g, "Banquette_Traverse_Bas", bx, 0.20f, bz, 1.62f, 0.07f, 0.06f, Bois);
            foreach (float px in new[] { -0.80f, 0.80f })
                foreach (float pz in new[] { -0.32f, 0.32f })
                    Box(g, "Banquette_Pied_" + px + "_" + pz, bx + px, 0.13f, bz + pz, 0.075f, 0.26f, 0.075f, Bois);
            Box(g, "Banquette_Matelas", bx, 0.43f, bz - 0.01f, 1.60f, 0.19f, 0.72f, Turquoise);
            Box(g, "Banquette_Galette", bx - 0.02f, 0.548f, bz - 0.03f, 1.52f, 0.05f, 0.62f, Turquoise);
            Box(g, "Banquette_Bord", bx, 0.53f, bz - 0.36f, 1.58f, 0.04f, 0.04f, Turquoise);
            Box(g, "Banquette_Traverse", bx, 0.82f, bz + 0.36f, 1.72f, 0.07f, 0.07f, Bois);
            for (int i = 0; i < 9; i++)
                BuildKit.Cyl("Banquette_Fuseau_" + i, g, new Vector3(bx - 0.72f + i * 0.18f, ye + 0.62f, bz + 0.36f), 0.014f, 0.36f, Bois);
            BuildKit.Cyl("Banquette_Traversin", g, new Vector3(bx - 0.64f, ye + 0.632f, bz), 0.105f, 0.66f, Lilas, new Vector3(90f, 0f, 0f));
            BuildKit.Cyl("Banquette_Coussin_1", g, new Vector3(bx + 0.42f, ye + 0.662f, bz + 0.16f), 0.135f, 0.42f, BlancTissu, new Vector3(0f, 0f, 90f));
            BuildKit.Cyl("Banquette_Coussin_2", g, new Vector3(bx + 0.58f, ye + 0.647f, bz + 0.13f), 0.120f, 0.38f, BlancTissu, new Vector3(0f, 0f, 90f));
            for (int s = -1; s <= 1; s += 2)
                Box(g, "Banquette_Accoudoir_" + (s > 0 ? "D" : "G"), bx + s * 0.85f, 0.46f, bz, 0.09f, 0.34f, 0.78f, Bois);
            */

            // ---- fauteuil blanc + repose-pieds devant la fenêtre (frames 427 / 431)
            float fxC = -37.30f, fzC = 82.42f;
            Box(g, "Fauteuil_Jupe", fxC, 0.19f, fzC, 0.72f, 0.38f, 0.76f, BlancTissu);
            Box(g, "Fauteuil_Assise", fxC - 0.02f, 0.42f, fzC, 0.68f, 0.10f, 0.70f, BlancTissu);
            Box(g, "Fauteuil_Galette", fxC - 0.02f, 0.485f, fzC, 0.64f, 0.06f, 0.66f, BlancTissu);
            Box(g, "Fauteuil_Dossier", fxC + 0.31f, 0.76f, fzC, 0.14f, 0.60f, 0.74f, BlancTissu);
            Box(g, "Fauteuil_Dossier_Galette", fxC + 0.25f, 0.80f, fzC, 0.12f, 0.50f, 0.66f, BlancTissu);
            BuildKit.Cyl("Fauteuil_Dossier_Rouleau", g, new Vector3(fxC + 0.28f, ye + 1.03f, fzC), 0.072f, 0.72f, BlancTissu, new Vector3(90f, 0f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                string fid = (s > 0 ? "D" : "G");
                Box(g, "Fauteuil_Accoudoir_" + fid, fxC - 0.03f, 0.55f, fzC + s * 0.33f, 0.62f, 0.15f, 0.13f, BlancTissu);
                BuildKit.Cyl("Fauteuil_Accoudoir_Rouleau_" + fid, g, new Vector3(fxC - 0.03f, ye + 0.64f, fzC + s * 0.33f), 0.065f, 0.62f, BlancTissu, new Vector3(0f, 0f, 90f));
            }

            // coussin brodé bourgogne (motif folklorique)
            var coussin = TexMat("Z2_Coussin_Brode", () => TexCoussin(), Vector2.one, 0.12f);
            Box(g, "Coussin_Brode", fxC + 0.17f, 0.80f, fzC, 0.10f, 0.42f, 0.44f, coussin);

            // repose-pieds assorti
            Box(g, "ReposePieds_Corps", fxC - 0.95f, 0.19f, fzC, 0.66f, 0.38f, 0.62f, BlancTissu);
            Box(g, "ReposePieds_Dessus", fxC - 0.95f, 0.39f, fzC, 0.64f, 0.06f, 0.60f, BlancTissu);


            // ---- lanterne de laiton suspendue au centre du plafond (décor)
            float lx2 = -38.10f, lz2 = 82.40f;
            var verreLampe = BuildKit.Emissive("Z2_Verre_Lanterne", new Color(1f, 0.84f, 0.58f),
                                               new Color(1.25f, 0.88f, 0.46f));
            var laitonChaud = MatColor("Z2_Laiton_Lanterne", new Color(0.72f, 0.55f, 0.26f), 0.55f, 0.85f);

            BuildKit.Cyl("Lanterne_Rose", g, new Vector3(lx2, ye + H - 0.02f, lz2), 0.075f, 0.04f, laitonChaud);
            BuildKit.Cyl("Lanterne_Tige", g, new Vector3(lx2, ye + H - 0.30f, lz2), 0.009f, 0.56f, laitonChaud);
            BuildKit.Cyl("Lanterne_Bague_Tige", g, new Vector3(lx2, ye + H - 0.57f, lz2), 0.028f, 0.05f, laitonChaud);
            BuildKit.Cyl("Lanterne_Chapeau_Bas", g, new Vector3(lx2, ye + H - 0.63f, lz2), 0.075f, 0.07f, laitonChaud);
            BuildKit.Cyl("Lanterne_Chapeau_Haut", g, new Vector3(lx2, ye + H - 0.675f, lz2), 0.115f, 0.035f, laitonChaud);
            BuildKit.Sph("Lanterne_Pommeau", g, new Vector3(lx2, ye + H - 0.555f, lz2), Vector3.one * 0.035f, laitonChaud);

            // verre dépoli lumineux, puis 8 montants et deux anneaux de laiton
            BuildKit.Cyl("Lanterne_Verre", g, new Vector3(lx2, ye + H - 0.86f, lz2), 0.140f, 0.34f, verreLampe);
            BuildKit.Cyl("Lanterne_Anneau_Haut", g, new Vector3(lx2, ye + H - 0.70f, lz2), 0.150f, 0.022f, laitonChaud);
            BuildKit.Cyl("Lanterne_Anneau_Bas", g, new Vector3(lx2, ye + H - 1.025f, lz2), 0.152f, 0.028f, laitonChaud);
            for (int m = 0; m < 8; m++)
            {
                float a = m * 45f * Mathf.Deg2Rad;
                BuildKit.Cyl("Lanterne_Montant_" + m, g,
                    new Vector3(lx2 + Mathf.Cos(a) * 0.145f, ye + H - 0.86f, lz2 + Mathf.Sin(a) * 0.145f),
                    0.007f, 0.35f, laitonChaud);
            }
            BuildKit.Sph("Lanterne_Pointe", g, new Vector3(lx2, ye + H - 1.065f, lz2), Vector3.one * 0.030f, laitonChaud);
            BuildKit.Cyl("Lanterne_Pointe_Fine", g, new Vector3(lx2, ye + H - 1.10f, lz2), 0.010f, 0.05f, laitonChaud);

            // ---- panneau de céramique de Nabeul dans un cadre de stuc, au-dessus de la banquette
            // tout est calé sur le nu du mur (z = ZNorth), sans jeu : chaque élément s'appuie
            // sur celui qui le précède (fond -> champ -> céramique -> filets).
            float mx = -37.72f, mz = ZNorth;
            var ceram = TexMat("Z2_Ceramique_Nabeul", () => TexCeramiqueNabeul(), Vector2.one, 0.38f);
            Box(g, "Niche_Stuc_Fond",  mx, 2.02f, mz - 0.015f, 0.88f, 1.14f, 0.030f, BlancMarbre);
            Box(g, "Niche_Stuc_Champ", mx, 2.02f, mz - 0.036f, 0.76f, 1.02f, 0.012f, BlancMarbre);
            Box(g, "Niche_Ceramique",  mx, 2.02f, mz - 0.047f, 0.62f, 0.88f, 0.010f, ceram);
            Box(g, "Niche_Moulure_H",  mx, 2.585f, mz - 0.040f, 0.92f, 0.05f, 0.045f, BlancMarbre);
            Box(g, "Niche_Moulure_B",  mx, 1.455f, mz - 0.040f, 0.92f, 0.05f, 0.045f, BlancMarbre);
            for (int s = -1; s <= 1; s += 2)
                Box(g, "Niche_Moulure_V" + (s > 0 ? "D" : "G"), mx + s * 0.435f, 2.02f, mz - 0.040f,
                    0.05f, 1.08f, 0.045f, BlancMarbre);
            for (int d = 0; d < 9; d++)
                Box(g, "Niche_Denticule_" + d, mx - 0.34f + d * 0.085f, 2.635f, mz - 0.032f,
                    0.045f, 0.045f, 0.035f, BlancMarbre);
            // filet bleu intérieur du cadre
            Box(g, "Niche_Filet_H", mx, 2.475f, mz - 0.052f, 0.66f, 0.012f, 0.004f, BleuMenuiserie);
            Box(g, "Niche_Filet_B", mx, 1.565f, mz - 0.052f, 0.66f, 0.012f, 0.004f, BleuMenuiserie);

            // étagère de stuc encastrée au nu du mur, et trois poteries de Nabeul posées dessus
            Box(g, "Etagere_Stuc", mx, 1.29f, mz - 0.120f, 0.94f, 0.035f, 0.240f, BlancMarbre);
            Box(g, "Etagere_Stuc_Gorge", mx, 1.268f, mz - 0.150f, 0.86f, 0.022f, 0.180f, BlancMarbre);
            // poteries en réserve, franchement devant le lustre de stuc : on compose avec
            // un matériau de terre cuite émaillée (différent du panneau) pour que l'objet
            // se détache, et on les avance au-delà du nu du cadre.
            var email = MatColor("Z2_Email_Turquoise", new Color(0.10f, 0.46f, 0.50f), 0.72f, 0.10f);
            var emailClair = MatColor("Z2_Email_Ivoire", new Color(0.93f, 0.90f, 0.80f), 0.55f, 0.05f);
            float zp = mz - 0.140f;   // 84,06 : dos du pot à 84,145, face avant du panneau 84,148
            for (int s = -1; s <= 1; s += 2)
            {
                string idp = (s > 0 ? "D" : "G");
                float px = mx + s * 0.290f;
                BuildKit.Cyl("Pot_Nabeul_" + idp, g, new Vector3(px, ye + 1.397f, zp), 0.085f, 0.180f, email);
                BuildKit.Cyl("Pot_Nabeul_Epaule_" + idp, g, new Vector3(px, ye + 1.492f, zp), 0.062f, 0.020f, email);
                BuildKit.Cyl("Pot_Nabeul_Col_" + idp, g, new Vector3(px, ye + 1.520f, zp), 0.040f, 0.040f, emailClair);
                BuildKit.Cyl("Pot_Nabeul_Bague_" + idp, g, new Vector3(px, ye + 1.545f, zp), 0.050f, 0.012f, email);
            }
            BuildKit.Cyl("Pot_Nabeul_Centre", g, new Vector3(mx, ye + 1.378f, zp), 0.066f, 0.140f, emailClair);
            BuildKit.Cyl("Pot_Nabeul_Centre_Epaule", g, new Vector3(mx, ye + 1.452f, zp), 0.048f, 0.016f, emailClair);
            BuildKit.Cyl("Pot_Nabeul_Centre_Col", g, new Vector3(mx, ye + 1.470f, zp), 0.030f, 0.028f, email);

            // ---- petite console blanche près de la fenêtre
            Box(g, "Console_Blanche", -36.67f, 0.36f, 83.55f, 0.42f, 0.72f, 0.34f, BlancMeuble);
            Box(g, "Console_Blanche_Dessus", -36.67f, 0.74f, 83.55f, 0.48f, 0.04f, 0.38f, BlancMarbre);
            Box(g, "Console_Blanche_Apre",  -36.67f, 0.702f, 83.55f, 0.46f, 0.036f, 0.36f, BlancMeuble);
            Box(g, "Console_Blanche_Socle", -36.67f, 0.028f, 83.55f, 0.46f, 0.056f, 0.36f, BlancMeuble);

            // ---- vase de céramique tourné + bouquet procédural, sur la console
            var bouquet = BouquetRealiste.Build(g, 0.760f);
            bouquet.transform.position = new Vector3(-36.67f, ye, 83.55f);
        }

        // ------------------------------------------------------------- 7. LUMIÈRES
        static void BuildLighting(Transform p, float ye)
        {
            var g = BuildKit.Group("Eclairage", p);
            // Jour froid venant de la cour-jardin, à travers la baie
            BuildKit.PointLight("Lumiere_Fenetre", g, new Vector3(-36.75f, ye + 2.05f, DoorZ), new Color(0.72f, 0.85f, 1f), 2.10f, 6.2f);
            // Remplissage doux de la chambre
            BuildKit.PointLight("Lumiere_Chambre", g, new Vector3(-38.20f, ye + 2.75f, 82.35f), new Color(0.90f, 0.94f, 1f), 1.35f, 5.4f);
            // Lanterne de laiton du plafond de la chambre
            BuildKit.PointLight("Lumiere_Lanterne", g, new Vector3(-38.10f, ye + H - 0.86f, 82.40f), new Color(1f, 0.86f, 0.64f), 0.95f, 3.4f);
            // Lampe chaude du vestibule (contraste chaud / froid voulu)
            BuildKit.PointLight("Lumiere_Vestibule", g, new Vector3(-41.45f, ye + 2.40f, 82.45f), new Color(1f, 0.85f, 0.62f), 1.10f, 2.6f);
            // Petite touche sur la table et le miroir
            BuildKit.PointLight("Lumiere_Table", g, new Vector3(-41.55f, ye + 1.55f, 82.90f), new Color(1f, 0.88f, 0.70f), 0.32f, 1.7f);
        }
        // ============================================================= OUTILS DÉCOR / MATÉRIAUX
        /// <summary>
        /// Vantail ajouré (moucharabieh) rabattu à plat contre un mur : charnière en xHinge,
        /// largeur développée vers dirSign, 5 cm d'épaisseur dans l'axe z.
        /// </summary>
        static void VantailTreillis(Transform p, string name, float xHinge, float zWall, float w, float h, float dirSign)
        {
            float t = 0.05f;
            float cx = xHinge + dirSign * w * 0.5f;
            var ajour = MatColor("Z2_Ajour", new Color(0.24f, 0.14f, 0.09f), 0.18f);
            Box(p, name + "_Montant_B", xHinge + dirSign * t * 0.5f, h * 0.5f, zWall, t, h, 0.05f, Bois);
            Box(p, name + "_Montant_H", xHinge + dirSign * (w - t * 0.5f), h * 0.5f, zWall, t, h, 0.05f, Bois);
            Box(p, name + "_Traverse_B", cx, t * 0.5f, zWall, w, t, 0.05f, Bois);
            Box(p, name + "_Traverse_H", cx, h - t * 0.5f, zWall, w, t, 0.05f, Bois);
            int cols = 5, rows = 9;
            float cw = (w - 2f * t) / cols, ch = (h - 2f * t) / rows;
            for (int c = 0; c < cols; c++)
                for (int r = 0; r < rows; r++)
                {
                    float xc = xHinge + dirSign * (t + (c + 0.5f) * cw);
                    float yc = t + (r + 0.5f) * ch;
                    Box(p, name + "_Ajour_" + c + "_" + r, xc, yc, zWall, cw * 0.62f, ch * 0.62f, 0.014f, ajour);
                }
            BuildKit.Sph(name + "_Poignee", p, new Vector3(xHinge + dirSign * (w - 0.075f), PropsEtage2.YE + 1.02f, zWall - 0.045f),
                         new Vector3(0.028f, 0.028f, 0.028f), Laiton);
        }

        static Material MatColor(string name, Color c, float smooth = 0.15f, float metallic = 0f)
        {
            if (mats.TryGetValue(name, out var m) && m != null) return m;
            m = BuildKit.Mat(name, c, smooth, metallic);
            mats[name] = m;
            return m;
        }

        static Material TexMat(string name, System.Func<Texture2D> fn, Vector2 tiling, float smooth)
            => TexMat(name, fn, tiling, smooth, Color.white);

        static Material TexMat(string name, System.Func<Texture2D> fn, Vector2 tiling, float smooth, Color tint)
        {
            if (mats.TryGetValue(name, out var m) && m != null) return m;
            m = BuildKit.TexMat(name, fn, tiling, smooth, tint);
            mats[name] = m;
            return m;
        }

        static Material TransparentMat(string name, Color col, float smooth, Color emission)
        {
            if (mats.TryGetValue(name, out var cached) && cached != null) return cached;
            var m = BuildKit.Mat(name, col, smooth);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission);
            EditorUtility.SetDirty(m);
            mats[name] = m;
            return m;
        }

        /// <summary>Enduit à la chaux : grain fin et légères taches, en niveaux de gris (teinté par le matériau).</summary>
        static Texture2D TexEnduit() => BuildKit.ProcTexture("Z2_Enduit_v1", 256, 256, (u, v) =>
        {
            float grain = Mathf.Sin(u * 91.7f + v * 63.3f) * 0.5f + Mathf.Sin(u * 37.1f - v * 53.9f) * 0.5f;
            float tache = Mathf.Sin(u * 5.3f + Mathf.Sin(v * 4.1f) * 1.7f) * Mathf.Sin(v * 6.7f);
            float g = 1f + 0.008f * grain + 0.006f * tache;
            return new Color(g, g, g);
        });

        /// <summary>Marbre blanc veiné de gris, en niveaux de gris.</summary>
        static Texture2D TexMarbre() => BuildKit.ProcTexture("Z2_Marbre_v1", 256, 256, (u, v) =>
        {
            float veine = Mathf.Abs(Mathf.Sin((u * 4.2f + v * 1.35f + Mathf.Sin(v * 7.5f) * 0.35f) * Mathf.PI));
            float s = Mathf.Pow(veine, 0.22f);
            float grain = Mathf.Sin(u * 133f + v * 97f) * 0.006f;
            float g = Mathf.Lerp(0.86f, 1f, s) + grain;
            return new Color(g, g * 0.995f, g * 0.982f);
        });
        /// <summary>Kilim de couloir : fond pourpre sombre, bordures crème et losanges.</summary>
        static Texture2D TexKilim() => BuildKit.ProcTexture("Z2_Kilim_v1", 256, 256, (u, v) =>
        {
            bool bord = u < 0.07f || u > 0.93f || v < 0.07f || v > 0.93f;
            bool filet = u < 0.12f || u > 0.88f || v < 0.12f || v > 0.88f;
            float m = Mathf.Abs(u - 0.5f) * 2.05f + Mathf.Abs(v - 0.5f) * 2.75f;
            float bruit = 0.04f * Mathf.Sin(u * 61f) * Mathf.Cos(v * 47f);
            if (bord) return new Color(0.26f, 0.08f, 0.07f) + new Color(bruit, bruit, bruit);
            if (filet) return new Color(0.74f, 0.62f, 0.42f) + new Color(bruit, bruit, bruit);
            if (m < 0.20f) return new Color(0.80f, 0.68f, 0.46f);
            if (m < 0.32f) return new Color(0.32f, 0.09f, 0.08f);
            return new Color(0.52f, 0.15f, 0.12f) + new Color(bruit, bruit, bruit);
        });

        /// <summary>Coussin brodé bourgogne à rosaces crème (motif folklorique, frame 427).</summary>
        static Texture2D TexCoussin() => BuildKit.ProcTexture("Z2_Coussin_Brode_v1", 128, 128, (u, v) =>
        {
            float cu = Mathf.Abs((u * 3f) % 1f - 0.5f);
            float cv = Mathf.Abs((v * 3f) % 1f - 0.5f);
            float d = Mathf.Sqrt(cu * cu + cv * cv);
            if (d < 0.10f) return new Color(0.85f, 0.76f, 0.55f);
            if (d < 0.17f) return new Color(0.55f, 0.32f, 0.20f);
            if (d < 0.24f && (cu < 0.03f || cv < 0.03f)) return new Color(0.72f, 0.60f, 0.42f);
            return new Color(0.30f, 0.08f, 0.08f);
        });

        /// <summary>Céramique de Nabeul : étoile à huit branches, frise et filets bleus sur fond ivoire.</summary>
        static Texture2D TexCeramiqueNabeul() => BuildKit.ProcTexture("Z2_Ceramique_Nabeul_v1", 256, 256, (u, v) =>
        {
            var ivoire = new Color(0.95f, 0.94f, 0.89f);
            var bleu = new Color(0.13f, 0.31f, 0.54f);
            var bleuClair = new Color(0.44f, 0.62f, 0.78f);

            // bordure : filet plein, puis frise de dents de loup
            if (u < 0.052f || u > 0.948f || v < 0.052f || v > 0.948f) return bleu;
            bool dansFrise = u < 0.080f || u > 0.920f || v < 0.080f || v > 0.920f;
            if (dansFrise && ((int)((u + v) * 30f) & 1) == 0) return bleuClair;

            float du = u - 0.5f, dv = v - 0.5f;
            float r = Mathf.Sqrt(du * du + dv * dv);
            float a = Mathf.Atan2(dv, du);
            float rayon = 0.085f + 0.140f * Mathf.Abs(Mathf.Cos(a * 4f));
            if (r < 0.042f) return ivoire;
            if (r < rayon) return bleu;
            if (r < rayon + 0.016f) return bleuClair;

            // quatre demi-rosaces aux angles
            float cu = Mathf.Abs(du), cv = Mathf.Abs(dv);
            float rc = Mathf.Sqrt((cu - 0.30f) * (cu - 0.30f) + (cv - 0.30f) * (cv - 0.30f));
            if (rc < 0.045f) return bleu;
            if (rc < 0.058f) return bleuClair;
            return ivoire;
        });

        /// <summary>Panneau peint au-dessus de la porte : entrelacs bleus sur fond ivoire.</summary>
        static Texture2D TexPanneauPeint() => BuildKit.ProcTexture("Z2_Panneau_Peint_v1", 256, 64, (u, v) =>
        {
            var ivoire = new Color(0.94f, 0.92f, 0.86f);
            var bleu = new Color(0.26f, 0.44f, 0.55f);
            // filet bleu sur le pourtour
            if (v > 0.93f || v < 0.07f || u < 0.015f || u > 0.985f) return bleu;
            // rosace centrale à quatre pétales
            float du = (u - 0.5f), dv = (v - 0.5f) * 0.42f;
            float r = Mathf.Sqrt(du * du + dv * dv);
            float ang = Mathf.Atan2(dv, du);
            if (r < 0.19f && Mathf.Abs(Mathf.Cos(ang * 2f)) > 0.35f) return Color.Lerp(bleu, ivoire, 0.25f + 0.5f * r);
            if (r < 0.045f) return Color.Lerp(bleu, ivoire, 0.60f);
            return ivoire;
        });
    }
}