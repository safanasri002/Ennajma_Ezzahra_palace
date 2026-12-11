using UnityEngine;

namespace Ennejma.EditorTools
{
    public static partial class Pal
    {
        public static Material PortraitBaron => BuildKit.TexMat("Photo_Portrait_Baron", () => Photo("Photo_Portrait_Baron"), Vector2.one, 0.25f, Color.white);
        public static Material VeloursPourpre => BuildKit.Mat("Velours_Pourpre", new Color(0.42f, 0.12f, 0.35f), 0.2f);

        public static Material VerreTransparent
        {
            get
            {
                var m = BuildKit.Mat("Verre_Transparent_URP", new Color(0.85f, 0.92f, 0.98f, 0.35f), 0.95f);
                m.SetFloat("_Surface", 1f);
                m.SetFloat("_Blend", 0f);
                m.SetOverrideTag("RenderType", "Transparent");
                m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.SetInt("_ZWrite", 0);
                return m;
            }
        }
    }

    /// <summary>
    /// Accessoires et mobilier authentiques du 2ème étage du Palais Ennejma Ezzahra :
    /// - Galerie haute surplombant la grande nef (balustrades en bois tourné, arcades stuc et marbre) ;
    /// - Loge des moucharabiehs en cèdre rouge (5 baies ciselées, vue 3D plongeante sur le rez-de-chaussée) ;
    /// - Atelier de peinture du Baron Rodolphe d'Erlanger (vitrine d'exposition, chevalets, table d'artiste, gramophone, toiles) ;
    /// - Grande chambre du Baron (lit bas d'alcôve sous tenture, embrasure à volets sculptés, triple arcature mauresque, plafond étoilé) ;
    /// - Vestibule d'art et couloirs (console drapée pourpre, céramique de Sidi Bou Saïd, miroir andalou à patères).
    /// </summary>
    public static class PropsEtage
    {
        // ========================================================================= 1. ATELIER DU BARON D'ERLANGER
        /// <summary>
        /// Chevalet de peintre en bois avec sa toile d'huile peinte par le Baron (frame 200).
        /// </summary>
        public static void ChevaletPeintre(Transform parent, Vector3 pos, float yaw, Material toileMat = null, float scale = 1.0f)
        {
            var g = BuildKit.Group("Chevalet_Peintre", parent, pos, new Vector3(0f, yaw, 0f));
            float h = 1.9f * scale;

            // Pieds du trépied en bois
            BuildKit.BoxE("Pied_G", g, new Vector3(-0.35f * scale, h * 0.48f, -0.1f * scale), new Vector3(0.04f, h * 0.98f, 0.04f), Pal.BoisClair, new Vector3(6f, 0f, 10f), false);
            BuildKit.BoxE("Pied_D", g, new Vector3(0.35f * scale, h * 0.48f, -0.1f * scale), new Vector3(0.04f, h * 0.98f, 0.04f), Pal.BoisClair, new Vector3(6f, 0f, -10f), false);
            BuildKit.BoxE("Pied_Arriere", g, new Vector3(0f, h * 0.48f, 0.42f * scale), new Vector3(0.04f, h * 0.98f, 0.04f), Pal.BoisClair, new Vector3(-18f, 0f, 0f), false);

            // Mât central vertical
            BuildKit.BoxE("Mat_Central", g, new Vector3(0f, h * 0.52f, 0f), new Vector3(0.06f, h, 0.04f), Pal.BoisClair, new Vector3(6f, 0f, 0f), false);

            // Tablette de support
            float tabY = 0.85f * scale;
            BuildKit.BoxE("Tablette", g, new Vector3(0f, tabY, -0.05f * scale), new Vector3(0.85f * scale, 0.05f, 0.12f), Pal.BoisSombre, new Vector3(6f, 0f, 0f), false);

            // Toile peinte tendue sur châssis
            float tw = 0.75f * scale, th = 0.6f * scale;
            var cPos = new Vector3(0f, tabY + th * 0.5f + 0.03f, -0.06f * scale);
            BuildKit.BoxE("Chassis", g, cPos, new Vector3(tw, th, 0.03f), Pal.BoisClair, new Vector3(6f, 0f, 0f), true);
            BuildKit.BoxE("Toile", g, cPos - new Vector3(0f, 0f, 0.02f), new Vector3(tw - 0.04f, th - 0.04f, 0.005f),
                          toileMat != null ? toileMat : Pal.AtelierPeintures, new Vector3(6f, 0f, 0f), false);

            // Serre-toile supérieur
            BuildKit.BoxE("Serre_Toile", g, new Vector3(0f, tabY + th + 0.05f, -0.05f * scale), new Vector3(0.2f * scale, 0.06f, 0.08f), Pal.BoisSombre, new Vector3(6f, 0f, 0f), false);
        }

        /// <summary>
        /// Table de travail de peintre : palette, pinceaux, godets, flacons d'huile.
        /// </summary>
        public static void TableArtiste(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Table_Artiste", parent, pos, new Vector3(0f, yaw, 0f));
            // Table en bois sombre
            BuildKit.Box("Plateau", g, new Vector3(0f, 0.75f, 0f), new Vector3(1.25f, 0.04f, 0.7f), Pal.BoisSombre, 0f, true);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    BuildKit.Box("Pied", g, new Vector3(sx * 0.55f, 0.36f, sz * 0.28f), new Vector3(0.06f, 0.72f, 0.06f), Pal.BoisSombre);

            // Drap de travail rouge sous les instruments
            BuildKit.Box("Tapis_Table", g, new Vector3(-0.1f, 0.772f, 0f), new Vector3(0.9f, 0.005f, 0.5f), Pal.VeloursRouge, 0f, false);

            // Palette d'artiste ovale en bois
            BuildKit.BoxE("Palette", g, new Vector3(-0.25f, 0.78f, 0.05f), new Vector3(0.35f, 0.01f, 0.25f), Pal.BoisClair, new Vector3(0f, 25f, 0f), false);
            // Touches de couleur sur la palette
            BuildKit.Sph("Touche_Bleu", g, new Vector3(-0.35f, 0.79f, 0.12f), Vector3.one * 0.035f, Pal.BleuSBS);
            BuildKit.Sph("Touche_Ocre", g, new Vector3(-0.30f, 0.79f, 0.15f), Vector3.one * 0.035f, Pal.JaunePorte);
            BuildKit.Sph("Touche_Blanc", g, new Vector3(-0.24f, 0.79f, 0.16f), Vector3.one * 0.035f, Pal.Marbre);
            BuildKit.Sph("Touche_Rouge", g, new Vector3(-0.18f, 0.79f, 0.15f), Vector3.one * 0.035f, Pal.VeloursRouge);

            // Pot à pinceaux en céramique
            BuildKit.Cyl("Pot", g, new Vector3(0.32f, 0.85f, 0.15f), 0.06f, 0.16f, Pal.TerreCuite);
            for (int i = 0; i < 4; i++)
            {
                float a = i * 40f - 60f;
                BuildKit.Cyl("Pinceau", g, new Vector3(0.32f + i * 0.02f - 0.03f, 0.97f, 0.15f), 0.008f, 0.28f, Pal.BoisSombre, new Vector3(12f, a, 8f));
            }

            // Flacons et carnet d'esquisses
            BuildKit.Cyl("Flacon_Huile", g, new Vector3(0.42f, 0.83f, -0.1f), 0.04f, 0.12f, Pal.Verre);
            BuildKit.Box("Carnet_Esquisses", g, new Vector3(0.05f, 0.78f, -0.1f), new Vector3(0.3f, 0.025f, 0.22f), Pal.Marbre, -15f, false);
        }

        /// <summary>
        /// Grande vitrine centrale d'exposition (partitions de musique et esquisses, frame 200).
        /// Cadre métallique fin, plateau feutre vert et vitrage transparent URP.
        /// </summary>
        public static void VitrineExposition(Transform parent, Vector3 pos, float yaw, float length = 2.4f, float width = 0.9f)
        {
            var g = BuildKit.Group("Vitrine_Exposition", parent, pos, new Vector3(0f, yaw, 0f));
            float hBase = 0.65f;

            // Piètement métallique sombre
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    BuildKit.Box("Pied_Metal", g, new Vector3(sx * (length * 0.5f - 0.06f), hBase * 0.5f, sz * (width * 0.5f - 0.06f)), new Vector3(0.04f, hBase, 0.04f), Pal.Noir);
            BuildKit.Box("Traverse_Basse", g, new Vector3(0f, 0.15f, 0f), new Vector3(length - 0.1f, 0.03f, width - 0.1f), Pal.Noir, 0f, false);

            // Plateau intérieur en feutre vert d'exposition
            BuildKit.Box("Fond_Vitrine", g, new Vector3(0f, hBase + 0.01f, 0f), new Vector3(length, 0.03f, width), Pal.FeutreVert, 0f, true);

            // Montants fins de la cloche de verre
            float hGlass = 0.32f;
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    BuildKit.Box("Montant_Verre", g, new Vector3(sx * (length * 0.5f - 0.015f), hBase + hGlass * 0.5f, sz * (width * 0.5f - 0.015f)), new Vector3(0.03f, hGlass, 0.03f), Pal.Laiton, 0f, false);

            // Vitrage transparent URP
            BuildKit.Box("Verre_Dessus", g, new Vector3(0f, hBase + hGlass, 0f), new Vector3(length, 0.01f, width), Pal.VerreTransparent, 0f, false);
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Box("Verre_Long", g, new Vector3(0f, hBase + hGlass * 0.5f, s * (width * 0.5f - 0.01f)), new Vector3(length - 0.03f, hGlass - 0.02f, 0.01f), Pal.VerreTransparent, 0f, false);
                BuildKit.Box("Verre_Court", g, new Vector3(s * (length * 0.5f - 0.01f), hBase + hGlass * 0.5f, 0f), new Vector3(0.01f, hGlass - 0.02f, width - 0.03f), Pal.VerreTransparent, 0f, false);
            }

            // Documents historiques de la musique arabe exposés à l'intérieur
            BuildKit.Box("Partition_Musicale", g, new Vector3(-0.55f, hBase + 0.035f, 0.05f), new Vector3(0.48f, 0.01f, 0.35f), Pal.Cadran, 12f, false);
            BuildKit.Box("Livre_Musique_Arabe", g, new Vector3(0.45f, hBase + 0.045f, -0.05f), new Vector3(0.42f, 0.035f, 0.3f), Pal.CuivreGrave, -8f, false);
            BuildKit.Box("Esquisse_SidiBouSaid", g, new Vector3(0f, hBase + 0.03f, 0.08f), new Vector3(0.35f, 0.008f, 0.25f), Pal.Marbre, 0f, false);

            // Potelets de sécurité musée en façade
            PropsHall.LigneCordons(g, "Cordons_Vitrine", new[] {
                new Vector3(-length * 0.65f, 0f, width * 0.5f + 0.45f),
                new Vector3(0f, 0f, width * 0.5f + 0.45f),
                new Vector3(length * 0.65f, 0f, width * 0.5f + 0.45f)
            });
        }

        /// <summary>
        /// Gramophone d'époque à pavillon noir/laiton sur son meuble en bois (frame 217).
        /// </summary>
        public static void Gramophone(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Gramophone", parent, pos, new Vector3(0f, yaw, 0f));
            // Meuble en bois sombre
            BuildKit.Box("Meuble_Bois", g, new Vector3(0f, 0.4f, 0f), new Vector3(0.6f, 0.8f, 0.5f), Pal.BoisSombre, 0f, true);
            // Platine et plateau
            BuildKit.Box("Boitier_Platine", g, new Vector3(0f, 0.84f, 0f), new Vector3(0.45f, 0.08f, 0.42f), Pal.BoisDore, 0f, false);
            BuildKit.Cyl("Disque_Vinyle", g, new Vector3(0f, 0.89f, -0.04f), 0.16f, 0.01f, Pal.Noir);
            BuildKit.Cyl("Etiquette_Centrale", g, new Vector3(0f, 0.896f, -0.04f), 0.05f, 0.011f, Pal.JaunePorte);

            // Bras de lecture et pavillon
            BuildKit.Cyl("Bras_Axe", g, new Vector3(0.14f, 0.94f, 0.12f), 0.015f, 0.12f, Pal.Laiton);
            BuildKit.Cyl("Pavillon_Tube", g, new Vector3(0.1f, 1.1f, 0.08f), 0.025f, 0.25f, Pal.Laiton, new Vector3(25f, -20f, 0f));
            BuildKit.Cyl("Pavillon_Cornet", g, new Vector3(0f, 1.28f, -0.05f), 0.18f, 0.35f, Pal.Noir, new Vector3(-35f, 0f, 0f));
            BuildKit.Cyl("Pavillon_Bordure", g, new Vector3(0f, 1.38f, -0.19f), 0.22f, 0.02f, Pal.Laiton, new Vector3(-35f, 0f, 0f));
        }

        /// <summary>
        /// Grand portrait de Baron Rodolphe d'Erlanger accroché au mur (frame 220).
        /// </summary>
        public static void TableauBaron(Transform parent, Vector3 pos, float yaw, float width = 1.4f, float height = 1.9f)
        {
            var g = BuildKit.Group("Tableau_Baron_Erlanger", parent, pos, new Vector3(0f, yaw, 0f));
            // Cadre doré mouluré
            BuildKit.Box("Cadre_Dore", g, Vector3.zero, new Vector3(width, height, 0.06f), Pal.BoisDore, 0f, false);
            // Toile du portrait
            BuildKit.Box("Toile_Portrait", g, new Vector3(0f, 0f, -0.025f), new Vector3(width - 0.16f, height - 0.16f, 0.01f), Pal.PortraitBaron, 0f, false);
            // Spot de tableau en laiton
            BuildKit.Cyl("Spot_Tige", g, new Vector3(0f, height * 0.5f + 0.08f, -0.18f), 0.012f, 0.2f, Pal.Laiton, new Vector3(45f, 0f, 0f));
            BuildKit.Box("Spot_Rampe", g, new Vector3(0f, height * 0.5f + 0.15f, -0.22f), new Vector3(0.4f, 0.04f, 0.05f), Pal.Laiton, 0f, false);
            BuildKit.PointLight("Lumiere_Portrait", g, new Vector3(0f, height * 0.5f + 0.1f, -0.3f), new Color(1f, 0.95f, 0.85f), 1.2f, 3.5f);
        }

        // ========================================================================= 2. LA GRANDE CHAMBRE DU BARON
        /// <summary>
        /// Le grand lit/divan de repos de la chambre du Baron (frame 130).
        /// Lit bas en cèdre sculpté, matelas rouge carmin, coussins dorés, tenture murale sombre,
        /// table de chevet avec lampe en laiton allumée, pouf et cordons de protection.
        /// Orienté pour faire face à la pièce (le dos est contre le mur arrière).
        /// </summary>
        public static void LitAlcoveBaron(Transform parent, Vector3 pos, float yaw, float length = 2.6f, float depth = 1.2f)
        {
            var g = BuildKit.Group("Lit_Alcove_Baron", parent, pos, new Vector3(0f, yaw, 0f));

            // Cadre bas en cèdre sculpté
            BuildKit.Box("Cadre_Bois", g, new Vector3(0f, 0.22f, 0f), new Vector3(length, 0.44f, depth), Pal.BoisSombre, 0f, true);
            // Frise ciselée sur la face avant (-Z local)
            BuildKit.Box("Frise_Sculptee", g, new Vector3(0f, 0.22f, -depth * 0.5f - 0.015f), new Vector3(length - 0.1f, 0.26f, 0.02f), Pal.BoisDore, 0f, false);

            // Dossier arrière (+Z local, contre le mur) et panneaux latéraux
            BuildKit.Box("Dossier_Arriere", g, new Vector3(0f, 0.65f, depth * 0.5f - 0.03f), new Vector3(length, 0.65f, 0.06f), Pal.BoisSombre, 0f, false);
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * (length * 0.5f - 0.04f);
                BuildKit.Box("Montant_Cote", g, new Vector3(x, 0.55f, 0f), new Vector3(0.08f, 0.7f, depth), Pal.BoisSombre, 0f, false);
                BuildKit.Box("Panneau_Cote", g, new Vector3(x, 0.58f, 0f), new Vector3(0.04f, 0.55f, depth - 0.12f), Pal.BoisSculpte, 0f, false);
            }

            // Matelas en velours rouge carmin
            BuildKit.Box("Matelas_Rouge", g, new Vector3(0f, 0.48f, 0f), new Vector3(length - 0.16f, 0.22f, depth - 0.12f), Pal.VeloursRouge, 0f, false);

            // Coussins de soie ocre et dorée adossés (frame 130)
            int nCoussins = 5;
            float stepC = (length - 0.6f) / nCoussins;
            for (int i = 0; i < nCoussins; i++)
            {
                float cx = -length * 0.5f + 0.35f + (i + 0.5f) * stepC;
                BuildKit.BoxE("Coussin", g, new Vector3(cx, 0.72f, depth * 0.5f - 0.22f), new Vector3(stepC - 0.05f, 0.38f, 0.2f), Pal.Coussin(i), new Vector3(-18f, 0f, 0f), false);
            }

            // Traversins latéraux cylindriques
            for (int s = -1; s <= 1; s += 2)
                BuildKit.Cyl("Traversin", g, new Vector3(s * (length * 0.5f - 0.2f), 0.66f, 0f), 0.14f, depth - 0.3f, Pal.Coussin(0), new Vector3(90f, 0f, 0f));

            // Grande tapisserie murale sombre accrochée au-dessus du divan (frame 130)
            BuildKit.Box("Tenture_Murale", g, new Vector3(0f, 1.85f, depth * 0.5f + 0.02f), new Vector3(length * 0.85f, 1.5f, 0.02f), Pal.Tapis, 0f, false);

            // Table de chevet à droite du divan (frame 130)
            float tableX = length * 0.5f + 0.45f;
            BuildKit.Box("Table_Chevet", g, new Vector3(tableX, 0.35f, 0.1f), new Vector3(0.5f, 0.7f, 0.5f), Pal.BoisSombre, 0f, true);

            // Lampe de chevet en laiton avec abat-jour doré chaud (frame 130)
            BuildKit.Cyl("Pied_Lampe", g, new Vector3(tableX, 0.85f, 0.1f), 0.08f, 0.3f, Pal.Laiton);
            BuildKit.Box("Abat_Jour", g, new Vector3(tableX, 1.15f, 0.1f), new Vector3(0.38f, 0.35f, 0.32f), Pal.LanterneVerre, 0f, false);
            BuildKit.PointLight("Lumiere_Lampe_Chevet", g, new Vector3(tableX, 1.15f, 0.1f), new Color(1f, 0.82f, 0.5f), 1.5f, 5.5f);

            // Pouf / tabouret bas garni à côté de la lampe (frame 130)
            BuildKit.Box("Tabouret_Bas", g, new Vector3(tableX + 0.65f, 0.22f, 0.1f), new Vector3(0.45f, 0.44f, 0.45f), Pal.BoisSombre, 0f, true);
            BuildKit.Box("Coussin_Tabouret", g, new Vector3(tableX + 0.65f, 0.47f, 0.1f), new Vector3(0.43f, 0.1f, 0.43f), Pal.Coussin(1), 0f, false);

            // Potelets de sécurité musée en façade avant (-Z local)
            PropsHall.LigneCordons(g, "Cordons_Lit", new[] {
                new Vector3(-length * 0.55f, 0f, -depth * 0.5f - 0.45f),
                new Vector3(0f, 0f, -depth * 0.5f - 0.45f),
                new Vector3(length * 0.55f, 0f, -depth * 0.5f - 0.45f)
            });
        }

        /// <summary>
        /// Embrasure de fenêtre profonde avec volets intérieurs ouverts et coffre de nacre (frame 130).
        /// </summary>
        public static void EmbrasureFenetre(Transform parent, Vector3 pos, float yaw, float width = 1.8f, float height = 2.4f)
        {
            var g = BuildKit.Group("Embrasure_Fenetre_Chambre", parent, pos, new Vector3(0f, yaw, 0f));
            float depth = 0.8f;

            // Allège et banquette basse en marbre de l'embrasure
            BuildKit.Box("Banquette_Embrasure", g, new Vector3(0f, 0.25f, depth * 0.5f), new Vector3(width, 0.5f, depth), Pal.MarbreBlancPanneau, 0f, true);

            // Encadrement en bois sombre de l'embrasure
            BuildKit.Box("Encadrement_G", g, new Vector3(-width * 0.5f + 0.05f, height * 0.5f + 0.25f, depth * 0.5f), new Vector3(0.1f, height, depth), Pal.BoisSombre, 0f, false);
            BuildKit.Box("Encadrement_D", g, new Vector3(width * 0.5f - 0.05f, height * 0.5f + 0.25f, depth * 0.5f), new Vector3(0.1f, height, depth), Pal.BoisSombre, 0f, false);
            BuildKit.Box("Linteau", g, new Vector3(0f, height + 0.25f, depth * 0.5f), new Vector3(width, 0.12f, depth), Pal.BoisSombre, 0f, false);

            // Vitrage extérieur baigné de lumière du jour
            BuildKit.Box("Vitre_Exterieur", g, new Vector3(0f, height * 0.5f + 0.25f, depth), new Vector3(width - 0.1f, height - 0.1f, 0.02f), Pal.VitreJour, 0f, false);
            BuildKit.Box("Voilage_Blanc", g, new Vector3(0f, height * 0.5f + 0.25f, depth - 0.1f), new Vector3(width - 0.15f, height - 0.1f, 0.01f), Pal.Voilage, 0f, false);

            // Volets intérieurs sculptés pliants tenus grands ouverts (frame 130)
            float vW = (width - 0.2f) * 0.5f;
            BuildKit.BoxE("Volet_G", g, new Vector3(-width * 0.5f + 0.15f, height * 0.5f + 0.25f, depth * 0.35f), new Vector3(0.04f, height - 0.1f, vW), Pal.BoisSculpte, new Vector3(0f, 20f, 0f), false);
            BuildKit.BoxE("Volet_D", g, new Vector3(width * 0.5f - 0.15f, height * 0.5f + 0.25f, depth * 0.35f), new Vector3(0.04f, height - 0.1f, vW), Pal.BoisSculpte, new Vector3(0f, -20f, 0f), false);

            // Petit coffre marqueté de nacre reposant au sol devant la fenêtre (frame 130)
            BuildKit.Box("Coffre_Nacre", g, new Vector3(0f, 0.22f, -0.3f), new Vector3(0.6f, 0.42f, 0.45f), Pal.Nacre, 0f, true);
            BuildKit.Box("Couvercle_Coffre", g, new Vector3(0f, 0.44f, -0.3f), new Vector3(0.63f, 0.06f, 0.48f), Pal.BoisSombre, 0f, false);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    BuildKit.Box("Pied_Coffre", g, new Vector3(sx * 0.26f, 0.06f, -0.3f + sz * 0.18f), new Vector3(0.05f, 0.12f, 0.05f), Pal.BoisSombre, 0f, false);

            // Lumière douce du jour entrant par la fenêtre
            BuildKit.PointLight("Lumiere_Jour_Fenetre", g, new Vector3(0f, height * 0.5f + 0.5f, 0.2f), new Color(0.95f, 0.95f, 1f), 1.6f, 7.5f);
        }

        /// <summary>
        /// Triple arcature mauresque en bois sculpté séparant l'alcôve du salon (frame 300).
        /// Porte centrale ouverte pour le passage, baies latérales à balustres.
        /// </summary>
        public static void TripleArcatureBois(Transform parent, Vector3 pos, float yaw, float width = 10.0f, float height = 3.6f)
        {
            var g = BuildKit.Group("Triple_Arcature_Bois", parent, pos, new Vector3(0f, yaw, 0f));
            float bayW = width / 3f;

            // Piliers verticaux en cèdre sculpté
            for (int i = 0; i <= 3; i++)
            {
                float x = -width * 0.5f + i * bayW;
                BuildKit.Box("Pilier", g, new Vector3(x, height * 0.5f, 0f), new Vector3(0.2f, height, 0.2f), Pal.BoisSombre, 0f, true);
                BuildKit.Box("Chapiteau", g, new Vector3(x, 2.45f, 0f), new Vector3(0.28f, 0.15f, 0.28f), Pal.BoisDore, 0f, false);
            }

            // Arcs outrepassés au-dessus des 3 baies
            for (int i = 0; i < 3; i++)
            {
                float x = -width * 0.5f + (i + 0.5f) * bayW;
                BuildKit.Arch("Arc_Outrepasse", g, new Vector3(x, 2.45f, 0f), 0f, bayW - 0.2f, 0.6f, 0.18f, 0.18f, Pal.BoisDore, 12f, 12, false);
                BuildKit.Box("Tympan_Stuc", g, new Vector3(x, 3.15f, 0f), new Vector3(bayW - 0.2f, 0.7f, 0.08f), Pal.StucTreillis, 0f, false);

                // Baies latérales (i = 0 et 2) : balustrades basses
                if (i != 1)
                {
                    BuildKit.Box("Allege_Bois", g, new Vector3(x, 0.45f, 0f), new Vector3(bayW - 0.2f, 0.85f, 0.08f), Pal.BoisSombre, 0f, true);
                    PropsHall.Balustrade(g, new Vector3(x - (bayW - 0.2f) * 0.5f, 0.85f, 0f), new Vector3(x + (bayW - 0.2f) * 0.5f, 0.85f, 0f), 0.45f);
                }
                // Baie centrale (i = 1) : GRAND PASSAGE LIBRE POUR LE VISITEUR
            }

            // Frise somptueuse et corniche au sommet
            BuildKit.Box("Frise_Dentilee", g, new Vector3(0f, height + 0.1f, 0f), new Vector3(width + 0.2f, 0.2f, 0.25f), Pal.BoisDore, 0f, false);
            BuildKit.Box("Corniche_Sommet", g, new Vector3(0f, height + 0.25f, 0f), new Vector3(width + 0.3f, 0.1f, 0.35f), Pal.BoisSombre, 0f, false);
        }

        // ========================================================================= 3. LA LOGE DES MOUCHARABIEHS
        /// <summary>
        /// Loge des moucharabiehs en cèdre rouge surplombant le rez-de-chaussée (frames 500, 580, 170, 180).
        /// Baies 1, 3 et 5 ouvertes avec balustres pour une vue 3D plongeante sur le hall et le bit gaâd.
        /// </summary>
        public static void LogeMoucharabiehs(Transform parent, Vector3 pos, float yaw, float width = 6.2f, float depth = 3.8f, float height = 3.6f)
        {
            var g = BuildKit.Group("Loge_Moucharabiehs", parent, pos, new Vector3(0f, yaw, 0f));

            // Sol de la loge couvert d'un tapis rouge chaleureux
            BuildKit.Box("Sol_Tapis_Loge", g, new Vector3(0f, 0.02f, depth * 0.5f), new Vector3(width, 0.04f, depth), Pal.VeloursRouge, 0f, false);

            // Façade avant (surplombant le vide) : 5 baies ciselées
            int nArcs = 5;
            float arcW = width / nArcs;
            for (int i = 0; i < nArcs; i++)
            {
                float x = -width * 0.5f + (i + 0.5f) * arcW;
                var gArc = BuildKit.Group($"Baie_{i + 1}", g, new Vector3(x, 0f, 0f));

                // Montants latéraux
                BuildKit.Box("Poteau_G", gArc, new Vector3(-arcW * 0.5f + 0.04f, height * 0.5f, 0f), new Vector3(0.08f, height, 0.12f), Pal.BoisRouge);
                BuildKit.Box("Poteau_D", gArc, new Vector3(arcW * 0.5f - 0.04f, height * 0.5f, 0f), new Vector3(0.08f, height, 0.12f), Pal.BoisRouge);

                // Arc outrepassé sculpté en haut de chaque baie
                float springY = 2.1f;
                BuildKit.Arch("Arc_Haut", gArc, new Vector3(0f, springY, 0f), 0f, arcW - 0.12f, 0f, 0.1f, 0.12f, Pal.BoisRouge, 15f, 12, false);

                // Alternance authentique (comme sur la frame 500) :
                // Baies 1, 3, 5 : ouvertes avec balustrade à barreaux (vue directe 3D sur le hall)
                // Baies 2, 4 : grille en bois ajouré
                if (i % 2 == 0)
                {
                    // Balustrade basse en bois tourné (h = 0.95m pour sécurité du joueur)
                    BuildKit.Box("Allège_Base", gArc, new Vector3(0f, 0.45f, 0f), new Vector3(arcW - 0.08f, 0.9f, 0.08f), Pal.BoisRouge, 0f, true);
                    for (int b = 0; b < 6; b++)
                    {
                        float bx = -(arcW - 0.2f) * 0.5f + (b + 0.5f) * ((arcW - 0.2f) / 6f);
                        BuildKit.Cyl("Balustre", gArc, new Vector3(bx, 0.65f, 0f), 0.025f, 0.5f, Pal.BoisTourne);
                    }
                    // Le haut de l'arc reste OUVERT pour une vue 3D plongeante imprenable !
                }
                else
                {
                    // Panneau sculpté bas et grille de fuseaux verticaux en cèdre
                    BuildKit.Box("Panneau_Bas", gArc, new Vector3(0f, 0.45f, 0f), new Vector3(arcW - 0.08f, 0.9f, 0.08f), Pal.BoisSculpte, 0f, true);
                    for (int b = 0; b < 8; b++)
                    {
                        float bx = -(arcW - 0.15f) * 0.5f + (b + 0.5f) * ((arcW - 0.15f) / 8f);
                        BuildKit.Cyl("Fuseau_Grille", gArc, new Vector3(bx, springY * 0.5f + 0.45f, 0f), 0.015f, springY - 0.9f, Pal.BoisRouge);
                    }
                }
            }

            // Côtés gauche et droit de la loge (murs en cèdre avec arcades décoratives)
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * (width * 0.5f - 0.05f);
                BuildKit.Box("Mur_Cote", g, new Vector3(x, height * 0.5f, depth * 0.5f), new Vector3(0.1f, height, depth), Pal.BoisRouge, 0f, true);
                BuildKit.Box("Panneau_Cote", g, new Vector3(x - s * 0.02f, height * 0.5f, depth * 0.5f), new Vector3(0.04f, height - 0.4f, depth - 0.4f), Pal.BoisSculpte, 0f, false);
            }

            // Banquette de repos au fond de la loge pour admirer la vue
            PropsInterieur.Divan(g, new Vector3(0f, 0.04f, depth - 0.55f), 180f, width - 0.8f, 0.75f, Pal.VeloursRouge);

            // Frise dorée somptueuse et corniche de cèdre au sommet (frames 170 et 500)
            BuildKit.Box("Frise_Doree_Loge", g, new Vector3(0f, height + 0.15f, 0f), new Vector3(width + 0.2f, 0.35f, 0.18f), Pal.FriseDoree(width, 0.35f), 0f, false);
            BuildKit.Box("Corniche_Loge", g, new Vector3(0f, height + 0.35f, 0.05f), new Vector3(width + 0.3f, 0.15f, 0.3f), Pal.BoisSombre, 0f, false);

            // Plafond en cèdre de la loge
            BuildKit.Box("Plafond_Loge", g, new Vector3(0f, height + 0.05f, depth * 0.5f), new Vector3(width, 0.1f, depth), Pal.Lattes, 0f, false);
        }

        // ========================================================================= 4. VESTIBULE D'ART ET COULOIRS
        /// <summary>
        /// Console drapée de velours pourpre avec céramique et grand miroir sculpté (frames 160 et 430).
        /// </summary>
        public static void ConsoleDrapee(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Console_Drapee", parent, pos, new Vector3(0f, yaw, 0f));

            // Table avec nappe drapée pourpre
            BuildKit.Box("Draperie_Pourpre", g, new Vector3(0f, 0.42f, 0f), new Vector3(1.15f, 0.84f, 0.55f), Pal.VeloursPourpre, 0f, true);
            BuildKit.Box("Plateau_Marbre", g, new Vector3(0f, 0.85f, 0f), new Vector3(1.18f, 0.03f, 0.58f), Pal.Marbre, 0f, false);

            // Aiguière en céramique émaillée turquoise de Sidi Bou Saïd (frame 160)
            BuildKit.Cyl("Aiguiere_Pied", g, new Vector3(-0.2f, 0.9f, 0f), 0.06f, 0.06f, Pal.BleuSBS);
            BuildKit.Cyl("Aiguiere_Corps", g, new Vector3(-0.2f, 1.05f, 0f), 0.1f, 0.24f, Pal.BleuSBS);
            BuildKit.Cyl("Aiguiere_Col", g, new Vector3(-0.2f, 1.25f, 0f), 0.04f, 0.16f, Pal.BleuSBS);
            BuildKit.Cyl("Coupe_Cisele", g, new Vector3(0.2f, 0.89f, 0f), 0.15f, 0.06f, Pal.Laiton);

            // Grand miroir sculpté au-dessus de la console avec patères en laiton (frames 160 et 430)
            MiroirAndalouPateres(g, new Vector3(0f, 1.95f, 0.23f), 180f);

            // Cordon de protection devant la console
            PropsHall.LigneCordons(g, "Cordons_Console", new[] {
                new Vector3(-0.75f, 0f, -0.45f),
                new Vector3(0.75f, 0f, -0.45f)
            });
        }

        /// <summary>
        /// Miroir mural andalou en bois sculpté avec patères en laiton (frames 160 et 430).
        /// </summary>
        public static void MiroirAndalouPateres(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Miroir_Andalou_Pateres", parent, pos, new Vector3(0f, yaw, 0f));
            // Cadre en bois sculpté sombre
            BuildKit.Box("Cadre_Miroir", g, Vector3.zero, new Vector3(0.7f, 1.1f, 0.06f), Pal.BoisSombre, 0f, false);
            BuildKit.Box("Fronton_Dore", g, new Vector3(0f, 0.62f, -0.01f), new Vector3(0.8f, 0.16f, 0.08f), Pal.BoisDore, 0f, false);
            // Glace ovale réfléchissante en façade (-Z local)
            BuildKit.Box("Miroir_Verre", g, new Vector3(0f, 0.02f, -0.035f), new Vector3(0.5f, 0.82f, 0.01f), Pal.VitreJour, 0f, false);

            // Patères en laiton courbé sur les côtés du cadre (frame 430)
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Cyl("Patere_Haut", g, new Vector3(s * 0.38f, 0.25f, -0.06f), 0.012f, 0.12f, Pal.Laiton, new Vector3(30f, 0f, s * 45f));
                BuildKit.Cyl("Patere_Bas", g, new Vector3(s * 0.38f, -0.15f, -0.06f), 0.012f, 0.12f, Pal.Laiton, new Vector3(30f, 0f, s * 45f));
            }
        }
    }
}
