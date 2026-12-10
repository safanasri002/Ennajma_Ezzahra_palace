using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Constructeur haute fidélité de l'Atelier de peinture du Baron Rodolphe d'Erlanger
    /// (Salle 12, 2e étage — 03_Etage_Chambres, d'après Tunisia_frames 514 à 558).
    /// La salle est décalée et pivotée par <see cref="Offset"/> et <see cref="YawDeg"/> : la porte
    /// s'ouvre dans le mur ouest du couloir du tour de la loge (l'ancienne porte O2, z = 76,6 —
    /// frame 456, à côté de la grande double porte « armoire » du fond), et la grande baie voilée
    /// regarde l'extérieur ouest. La salle est tournée de 90° : porte côté couloir (est de la salle),
    /// baie nord voilée vers l'ouest, cheminée au nord et accrochage de tableaux au sud.
    /// </summary>
    public static class AtelierBaronBuilder
    {
        public const float XMin = -60.4f;
        public const float XMax = -55.7f;
        public const float ZMin = 81.9f;
        public const float ZMax = 88.3f;
        public const float RoomH = 3.65f;
        public const float DoorX = -57.775f;
        public const float DoorW = 1.20f;
        public const float DoorH = 2.45f;

        /// <summary>Porte cible dans le mur ouest du couloir (l'ancienne porte O2, frames 456 et 514).</summary>
        public const float DoorTargetZ = 76.6f;
        /// <summary>Face ouest du mur ouest de la galerie (x = -61,7), où vient s'appuyer la salle.</summary>
        public const float EastFaceX = -61.7f;
        /// <summary>
        /// Décalage + pivot de toute la salle : la porte (mur sud local, z = 81,8) vient se poser
        /// sur la porte O2 du mur ouest du couloir ; la salle s'étend vers l'ouest
        /// (x = -68,1 à -61,7 ; z = 74,0 à 78,7).
        /// </summary>
        public static readonly Vector3 Offset = new Vector3(EastFaceX + ZMin, 0f, DoorTargetZ - DoorX);
        /// <summary>Rotation de la salle : le mur sud local (porte) devient la face est (côté couloir).</summary>
        public const float YawDeg = -90f;

        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();

        struct PaintingSpec
        {
            public float z, y, w, h;
            public string texKey, frameKind;
            public PaintingSpec(float z, float y, float w, float h, string texKey, string frameKind)
            { this.z = z; this.y = y; this.w = w; this.h = h; this.texKey = texKey; this.frameKind = frameKind; }
        }

        public static void Build(Transform parent, Transform gameplay)
        {
            mats.Clear();
            float ye = PropsEtage2.YE;
            var root = BuildKit.Group("Z6_Atelier_Baron", parent, Offset, new Vector3(0f, YawDeg, 0f));

            BuildShell(root, ye);
            BuildOpenDoorwayAndSign(root, ye);
            BuildNorthWindowWall(root, ye);
            BuildGlassEnclosure(root, ye);
            BuildWallArtworksAndFireplace(root, ye);
            BuildStudioWorkspace(root, ye);
            BuildLightingAndTriggers(root, gameplay, ye);
            if (gameplay != null) BuildLienMusee(gameplay, ye);
        }

        // ========================================================================= PASSAGE SECRET VERS LE MUSÉE (ajout de jeu)
        // La niche peinte du mur ouest (z 82,12 → 83,18), à gauche de l'entrée, est une porte dérobée : elle est
        // ouverte en grand vers l'atelier et laisse voir un court passage sombre (même enduit, même marbre et même
        // lanterne que le couloir d'accès du musée, scène 8). Au fond, la transition vers 08_Musee_Instruments.
        // Hypothèse 35 de MUSEE_HYPOTHESES.md : ce passage n'existe pas dans le vrai palais.
        public const float PassageZ0 = 82.12f, PassageZ1 = 83.18f, PassageH = 2.55f;
        const float PassageFond = -62.0f;            // x local du fond du passage (au-delà du mur ouest x = -60,6)
        const float OuvertureNiche = -60f;           // niche-porte ouverte vers l'atelier, charnière au bord nord : la toile
                                                     // reste tournée vers l'entrée et on passe côté sud

        /// <summary>Repère local de l'atelier (x, z) → monde (pour les objets de jeu, posés hors du groupe pivoté).</summary>
        static Vector3 Monde(float lx, float y, float lz) => new Vector3(Offset.x - lz, y, Offset.z + lx);

        static void BuildPassageSecret(Transform parent, float ye)
        {
            var g = BuildKit.Group("Passage_Secret_Musee", parent);
            float w = PassageZ1 - PassageZ0, zm = (PassageZ0 + PassageZ1) * 0.5f;

            // niche-porte : panneau de bois enduit, bord de stuc et toile, pivotant sur son bord nord
            var pivot = BuildKit.Group("Niche_Porte_Ouverte", g, new Vector3(XMin, ye, PassageZ1), new Vector3(0f, OuvertureNiche, 0f));
            BuildKit.Box("Panneau_Niche", pivot, new Vector3(-0.03f, PassageH * 0.5f, -w * 0.5f), new Vector3(0.06f, PassageH - 0.01f, w - 0.01f), PalEtage2.Chaux, 0f, true);
            BuildKit.Box("Niche_Arabe_Bord", pivot, new Vector3(0.018f, 1.32f, -w * 0.5f), new Vector3(0.03f, 2.38f, w - 0.01f), PalEtage2.Stuc, 0f, false);
            FramedProcedural(pivot, "Toile_Figure_Arabe", new Vector3(0.03f, 1.32f, -w * 0.5f), -90f, 0.92f, 2.18f, "Arab_Figure", "wood");
            for (int h = 0; h < 3; h++)
                BuildKit.Cyl("Gond_Niche_" + h, pivot, new Vector3(-0.03f, 0.35f + h * 0.85f, -0.01f), 0.013f, 0.08f, PalEtage2.Fer);

            // court passage sombre derrière le mur (sol, parois, plafond, fond)
            float xa = XMin - 0.2f, L = xa - PassageFond, xc = (xa + PassageFond) * 0.5f;
            MeshKit.WBox("Sol_Passage_Secret", g, new Vector3((XMin + PassageFond) * 0.5f, ye - 0.1f, zm), new Vector3(XMin - PassageFond, 0.2f, w), Pal.MarbreCouloir);
            for (int s = -1; s <= 1; s += 2)
                MeshKit.WBox("Paroi_Passage_Secret", g, new Vector3(xc, ye + PassageH * 0.5f, zm + s * (w * 0.5f + 0.1f)), new Vector3(L, PassageH, 0.2f), Pal.EnduitCouloir);
            BuildKit.Box("Plafond_Passage_Secret", g, new Vector3(xc - 0.1f, ye + PassageH + 0.05f, zm), new Vector3(L + 0.2f, 0.1f, w + 0.4f), Pal.PlafondNoir, 0f, false);
            MeshKit.WBox("Fond_Passage_Secret", g, new Vector3(PassageFond - 0.1f, ye + PassageH * 0.5f, zm), new Vector3(0.2f, PassageH, w + 0.4f), Pal.EnduitCouloir);
            // lanterne du couloir du musée, faible : on l'aperçoit depuis l'atelier par la niche ouverte
            PropsMusee.LanterneCouloir(g, new Vector3(PassageFond, ye + 2.3f, zm), -90f, 0.35f, 1.8f);
        }

        /// <summary>Transition vers le musée au fond du passage, et arrivée « FromMusee » devant la niche ouverte.</summary>
        static void BuildLienMusee(Transform gameplay, float ye)
        {
            float zm = (PassageZ0 + PassageZ1) * 0.5f;
            // dans le repère monde, l'axe x local de l'atelier devient l'axe z (taille du trigger : 1,0 en x, 0,3 en z)
            BuildKit.Transition(gameplay, Monde(PassageFond + 0.5f, ye + 1.2f, zm), new Vector3(PassageZ1 - PassageZ0 - 0.06f, 2.2f, 0.3f),
                                Scene08_MuseeBuilder.SceneName, "FromEtage");
            // arrivée depuis le musée : dans l'atelier, au sud de la niche ouverte, regard vers l'intérieur (x local + = z monde +)
            BuildKit.Spawn(gameplay, Monde(XMin + 0.8f, ye + 0.05f, 82.3f), 0f, "FromMusee");
        }

        // ========================================================================= 1. SHELL
        static void BuildShell(Transform parent, float ye)
        {
            var g = BuildKit.Group("Enveloppe_Atelier", parent);
            float cx = (XMin + XMax) * 0.5f;   // -58.05
            float cz = (ZMin + ZMax) * 0.5f;   // 85.10
            float rw = XMax - XMin;            // 4.70
            float rd = ZMax - ZMin;            // 6.40
            float roofY = ye + RoomH;

            // Sol continu en marbre hexagonal + seuil en marbre blanc sous la porte (sans chevauchement sur le couloir)
            MeshKit.WBox("Sol_Atelier_Hex", g, new Vector3(cx, ye - 0.1f, cz), new Vector3(rw, 0.2f, rd), PalEtage2.SolHex);
            // Seuil sur toute l'épaisseur du mur ouest (0,40 m) : aucun vide visible au seuil,
            // et la face supérieure (ye + 0,01) reste au-dessus des sols adjacents (ye).
            MeshKit.WBox("Seuil_Porte_Marbre", g, new Vector3(DoorX, ye + 0.005f, 81.8f), new Vector3(DoorW, 0.01f, 0.40f), PalEtage2.Marbre);

            // Murs ouest et est pleins sur toute la profondeur : la salle est auto-portante ; après
            // rotation, ils forment les faces sud (accrochage de tableaux) et nord (cheminée) ; la
            // face est (porte) est fournie par le mur ouest de la galerie (porte O2) et la face ouest
            // par la grande baie voilée vers l'extérieur.
            // Mur ouest percé derrière la niche peinte (passage secret vers le musée, voir BuildPassageSecret)
            float hMur = PropsEtage2.YC - ye, z0Mur = cz - (rd + 0.2f) * 0.5f, z1Mur = cz + (rd + 0.2f) * 0.5f;
            MeshKit.WBox("Mur_Atelier_Ouest", g, new Vector3(XMin - 0.1f, ye + hMur * 0.5f, (z0Mur + PassageZ0) * 0.5f),
                         new Vector3(0.2f, hMur, PassageZ0 - z0Mur), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Atelier_Ouest", g, new Vector3(XMin - 0.1f, ye + hMur * 0.5f, (PassageZ1 + z1Mur) * 0.5f),
                         new Vector3(0.2f, hMur, z1Mur - PassageZ1), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Atelier_Ouest_Linteau", g, new Vector3(XMin - 0.1f, ye + PassageH + (hMur - PassageH) * 0.5f, (PassageZ0 + PassageZ1) * 0.5f),
                         new Vector3(0.2f, hMur - PassageH, PassageZ1 - PassageZ0), PalEtage2.Chaux);
            MeshKit.WBox("Mur_Atelier_Est", g, new Vector3(XMax + 0.1f, ye + (PropsEtage2.YC - ye) * 0.5f, cz),
                         new Vector3(0.2f, PropsEtage2.YC - ye, rd + 0.2f), PalEtage2.Chaux);

            // Plinthes claires discrètes en pied de mur
            var plinthe = PalEtage2.MarbreBlancPanneau;
            float zp0 = cz - 0.1f - (rd - 0.2f) * 0.5f, zp1 = cz - 0.1f + (rd - 0.2f) * 0.5f;   // plinthe interrompue au passage
            BuildKit.Box("Plinthe_Ouest", g, new Vector3(XMin + 0.012f, ye + 0.06f, (zp0 + PassageZ0) * 0.5f), new Vector3(0.024f, 0.12f, PassageZ0 - zp0), plinthe, 0f, false);
            BuildKit.Box("Plinthe_Ouest", g, new Vector3(XMin + 0.012f, ye + 0.06f, (PassageZ1 + zp1) * 0.5f), new Vector3(0.024f, 0.12f, zp1 - PassageZ1), plinthe, 0f, false);
            BuildKit.Box("Plinthe_Est", g, new Vector3(XMax - 0.012f, ye + 0.06f, cz - 0.1f), new Vector3(0.024f, 0.12f, rd - 0.2f), plinthe, 0f, false);
            BuildKit.Box("Plinthe_SudO", g, new Vector3((XMin + DoorX - DoorW * 0.5f) * 0.5f, ye + 0.06f, ZMin + 0.012f),
                         new Vector3((DoorX - DoorW * 0.5f) - XMin, 0.12f, 0.024f), plinthe, 0f, false);
            BuildKit.Box("Plinthe_SudE", g, new Vector3((DoorX + DoorW * 0.5f + XMax) * 0.5f, ye + 0.06f, ZMin + 0.012f),
                         new Vector3(XMax - (DoorX + DoorW * 0.5f), 0.12f, 0.024f), plinthe, 0f, false);

            // Plafond blanc mat + 10 solives peintes en blanc cassé (orientées E-O, photos 530 / 552)
            var plafondMat = PalEtage2.Chaux;
            var soliveMat = MatColor("Atelier_Solive_Creme", new Color(0.92f, 0.90f, 0.84f), 0.14f);
            BuildKit.Box("Plafond_Atelier", g, new Vector3(cx, roofY + 0.05f, cz), new Vector3(rw + 0.3f, 0.1f, rd + 0.2f), plafondMat, 0f, false);
            int nBeams = 10;
            for (int i = 0; i < nBeams; i++)
            {
                float bz = ZMin + 0.35f + i * ((rd - 0.7f) / (nBeams - 1));
                BuildKit.Box("Solive_" + (i + 1), g, new Vector3(cx, roofY - 0.07f, bz), new Vector3(rw + 0.04f, 0.14f, 0.13f), soliveMat, 0f, false);
            }

            // Grand tapis persan sombre (photos 530, 552)
            // Bordure et motif central : le centre est posé SUR la bordure (3 cm au-dessus) pour
            // éviter tout z-fighting/scintillement quand la caméra se déplace (surfaces coplanaires).
            BuildKit.Box("Tapis_Persan_Bord", g, new Vector3(-58.15f, ye + 0.005f, 85.85f), new Vector3(2.85f, 0.01f, 3.35f),
                         MatColor("Atelier_Tapis_Bord", new Color(0.32f, 0.11f, 0.09f), 0.05f), 0f, false);
            BuildKit.Box("Tapis_Persan_Centre", g, new Vector3(-58.15f, ye + 0.02f, 85.85f), new Vector3(2.55f, 0.01f, 3.05f),
                         OilTexMat("Rug_Persan_v2", () => TexPersianRug(), Vector2.one, 0.06f), 0f, false);
        }

        // ========================================================================= 2. PORTE OUVERTE & PANNEAU 12
        static void BuildOpenDoorwayAndSign(Transform parent, float ye)
        {
            var g = BuildKit.Group("Entree_Porte_Ouverte", parent);
            var bois = PalEtage2.BoisSombre;
            var boisSculp = PalEtage2.BoisSculpte;
            var laiton = PalEtage2.Laiton;

            // Encadrement bois complet sur les 2 faces du mur z = 81,8 (épaisseur 0,20)
            float xL = DoorX - DoorW * 0.5f;
            float xR = DoorX + DoorW * 0.5f;
            // Battement de 2 cm vers l'ouverture : les faces intérieures des chambranles ne
            // doivent pas être coplanaires avec le nu des tableaux (bandes scintillantes).
            BuildKit.Box("Chambranle_G", g, new Vector3(xL - 0.005f, ye + DoorH * 0.5f, 81.8f), new Vector3(0.06f, DoorH, 0.25f), bois, 0f, false);
            BuildKit.Box("Chambranle_D", g, new Vector3(xR + 0.005f, ye + DoorH * 0.5f, 81.8f), new Vector3(0.06f, DoorH, 0.25f), bois, 0f, false);
            BuildKit.Box("Chambranle_Haut", g, new Vector3(DoorX, ye + DoorH + 0.03f, 81.8f), new Vector3(DoorW + 0.16f, 0.07f, 0.26f), bois, 0f, false);
            BuildKit.Box("Corniche_Couloir", g, new Vector3(DoorX, ye + DoorH + 0.09f, 81.69f), new Vector3(DoorW + 0.24f, 0.05f, 0.07f), boisSculp, 0f, false);

            // Vantail en bois sculpté géométrique OUVERT EN GRAND vers l'intérieur (+Z, charnière à gauche xL, yaw = -80°)
            // Au repos yaw = 0, le vantail s'étend le long de +X depuis la charnière (0 -> leafW).
            // Avec yaw = -80°, +X tourne vers +Z (intérieur de la pièce), dégageant totalement le passage !
            float leafW = DoorW - 0.06f;
            float leafH = DoorH - 0.03f;
            var pivot = BuildKit.Group("Porte_Vantail_Ouvert", g, new Vector3(xL + 0.02f, ye, 81.89f), new Vector3(0f, -80f, 0f));
            BuildKit.Box("Vantail_Corps", pivot, new Vector3(leafW * 0.5f, leafH * 0.5f, 0f), new Vector3(leafW, leafH, 0.055f), bois, 0f, true);
            for (int r = 0; r < 3; r++)
            {
                float py = 0.42f + r * 0.74f;
                for (int c = 0; c < 2; c++)
                {
                    float px = 0.29f + c * 0.54f;
                    BuildKit.Box("Caisson_" + r + "_" + c, pivot, new Vector3(px, py, 0f), new Vector3(0.40f, 0.58f, 0.072f), boisSculp, 0f, false);
                    BuildKit.BoxE("Losange_" + r + "_" + c, pivot, new Vector3(px, py, 0f), new Vector3(0.18f, 0.18f, 0.082f), bois, new Vector3(0f, 0f, 45f), false);
                }
            }
            // Charnières et béquille laiton
            for (int h = 0; h < 3; h++)
                BuildKit.Cyl("Paumelle_" + h, pivot, new Vector3(0.015f, 0.35f + h * 0.85f, -0.028f), 0.015f, 0.09f, laiton);
            BuildKit.Box("Plaque_Serrure", pivot, new Vector3(leafW - 0.08f, 1.04f, 0f), new Vector3(0.045f, 0.19f, 0.068f), laiton, 0f, false);
            BuildKit.Cyl("Bequille_F", pivot, new Vector3(leafW - 0.11f, 1.07f, -0.06f), 0.011f, 0.11f, laiton, new Vector3(0f, 0f, 90f));
            BuildKit.Cyl("Bequille_B", pivot, new Vector3(leafW - 0.11f, 1.07f, 0.06f), 0.011f, 0.11f, laiton, new Vector3(0f, 0f, 90f));

            // Pupitre signalétique "12 / ATELIER DU BARON" dans le couloir, à droite de la porte
            // (frame 516/518) : décollé du mur (0,32 m de la plinthe), panneau incliné face au couloir.
            var stand = BuildKit.Group("Pupitre_Salle_12", g, new Vector3(-56.625f, ye, 81.15f), new Vector3(0f, 0f, 0f));
            BuildKit.Box("Socle_Stand", stand, new Vector3(0f, 0.02f, 0f), new Vector3(0.32f, 0.04f, 0.24f), bois, 0f, true);
            BuildKit.Box("Fut_Stand", stand, new Vector3(0f, 0.56f, 0f), new Vector3(0.08f, 1.06f, 0.06f), bois, 0f, false);
            var tilted = BuildKit.Group("Plateau_Incline", stand, new Vector3(0f, 1.12f, -0.02f), new Vector3(32f, 0f, 0f));
            BuildKit.Box("Tablette_Stand", tilted, Vector3.zero, new Vector3(0.38f, 0.26f, 0.03f), bois, 0f, false);
            // Panneau : vraie photo recadrée de frame_518 (مرسم البارون / ATELIER DU BARON / BARON'S STUDIO)
            var signTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Atelier_Panneau_12.png");
            var signMat = signTex != null
                ? BuildKit.TexMat("Atelier_Panneau_12_Reel", () => signTex, Vector2.one, 0.25f, Color.white)
                : OilTexMat("Atelier_v3_Sign12", () => TexSign12(), Vector2.one, 0.18f);
            BuildKit.Prim(PrimitiveType.Quad, "Face_Stand_Quad", tilted, new Vector3(0f, 0f, -0.017f),
                          new Vector3(0.34f, 0.22f, 1f), signMat, Vector3.zero, false);
        }

        // ========================================================================= 3. FENÊTRE NORD VOILÉE
        static void BuildNorthWindowWall(Transform parent, float ye)
        {
            var g = BuildKit.Group("Fenetre_Nord_Voilee", parent);
            float cx = (XMin + XMax) * 0.5f;
            float rw = XMax - XMin;

            // Fond lumineux doux simulant le contre-jour naturel de la grande baie vitrée (frames 530, 552)
            var skyGlow = BuildKit.Emissive("Atelier_Baie_Lumiere", new Color(0.98f, 0.98f, 0.96f), new Color(1.00f, 0.98f, 0.94f) * 1.15f);
            BuildKit.Box("Fond_Lumineux_Nord", g, new Vector3(cx, ye + RoomH * 0.52f, ZMax + 0.06f), new Vector3(rw + 0.1f, RoomH - 0.3f, 0.04f), skyGlow, 0f, false);

            // Allège blanche sous la baie + impostes vitrées ambrées en haut (frame 530)
            BuildKit.Box("Allege_Nord", g, new Vector3(cx, ye + 0.28f, ZMax - 0.04f), new Vector3(rw, 0.56f, 0.10f), PalEtage2.Chaux, 0f, true);
            for (int t = 0; t < 4; t++)
            {
                float tx = XMin + 0.65f + t * 1.13f;
                BuildKit.Box("Imposte_Vitrail_" + t, g, new Vector3(tx, ye + RoomH - 0.44f, ZMax - 0.01f),
                             new Vector3(0.68f, 0.34f, 0.025f), PalEtage2.Vitrail, 0f, false);
            }

            // Meneaux verticaux en bois peint en blanc + traverses
            int mullions = 6;
            for (int i = 0; i < mullions; i++)
            {
                float mx = XMin + 0.12f + i * ((rw - 0.24f) / (mullions - 1));
                BuildKit.Box("Meneau_" + i, g, new Vector3(mx, ye + RoomH * 0.5f, ZMax - 0.02f), new Vector3(0.065f, RoomH, 0.07f), PalEtage2.Chaux, 0f, false);
            }
            BuildKit.Box("Traverse_Basse", g, new Vector3(cx, ye + 0.56f, ZMax - 0.02f), new Vector3(rw, 0.06f, 0.07f), PalEtage2.Chaux, 0f, false);
            BuildKit.Box("Traverse_Haute", g, new Vector3(cx, ye + RoomH - 0.64f, ZMax - 0.02f), new Vector3(rw, 0.07f, 0.07f), PalEtage2.Chaux, 0f, false);

            // Voilages blancs plissés semi-translucides devant toute la largeur (devant les meneaux, z = 88,21)
            var voilageMat = TransparentMat("Atelier_Voilage", new Color(0.98f, 0.97f, 0.94f, 0.72f), 0.1f, new Color(0.95f, 0.94f, 0.90f) * 0.35f);
            int pleats = 18;
            float pw = rw / pleats;
            for (int p = 0; p < pleats; p++)
            {
                float px = XMin + (p + 0.5f) * pw;
                float pz = ZMax - 0.09f + (p % 2 == 0 ? 0.018f : -0.018f);
                float rotY = (p % 2 == 0 ? 11f : -11f);
                BuildKit.Box("Voilage_Pli_" + p, g, new Vector3(px, ye + RoomH * 0.5f - 0.05f, pz),
                             new Vector3(pw * 1.12f, RoomH - 0.16f, 0.012f), voilageMat, rotY, false);
            }
            BuildKit.Box("Tringle_Voilage", g, new Vector3(cx, ye + RoomH - 0.16f, ZMax - 0.09f), new Vector3(rw - 0.1f, 0.03f, 0.03f), PalEtage2.Laiton, 0f, false);
        }

        // ========================================================================= 4. PAROI VITRÉE & PUPITRE EXPLICATIF
        static void BuildGlassEnclosure(Transform parent, float ye)
        {
            var g = BuildKit.Group("Cloison_Vitree_Visiteur", parent);
            var verre = TransparentMat("Atelier_Verre_Clair", new Color(0.86f, 0.93f, 0.95f, 0.14f), 0.96f, Color.black);
            var rail = PalEtage2.Noir;
            var acier = MatColor("Atelier_Inox_Attache", new Color(0.76f, 0.78f, 0.80f), 0.75f, 0.85f);

            const float gh = 2.42f;
            const float xWestGlass = -59.35f;
            const float xEastGlass = -56.82f;
            const float zFrontGlass = 84.02f;
            const float zSideStep = 83.22f;

            // 1) Aile est (sépare l'entrée du portrait du Baron et de la colonne d'aquarelles — Photo_Portrait_Baron)
            GlassSegment(g, "Vitre_Est", new Vector3(xEastGlass, ye, 81.9f), new Vector3(xEastGlass, ye, zFrontGlass), gh, verre, rail, acier);
            // Poignée / serrure ronde inox sur la vitre est près du pilastre sud (Photo_Portrait_Baron)
            BuildKit.Cyl("Serrure_Vitre_Est", g, new Vector3(xEastGlass, ye + 1.05f, 82.28f), 0.042f, 0.045f, acier, new Vector3(0f, 0f, 90f));

            // 2) Façade nord de la barrière vitrée (entre xWestGlass et xEastGlass, devant le lutrin incliné)
            GlassSegment(g, "Vitre_Nord", new Vector3(xWestGlass, ye, zFrontGlass), new Vector3(xEastGlass, ye, zFrontGlass), gh, verre, rail, acier);

            // 3) Retour ouest vers le mur de la niche arabe (zFrontGlass -> zSideStep -> XMin)
            GlassSegment(g, "Vitre_Ouest_NS", new Vector3(xWestGlass, ye, zSideStep), new Vector3(xWestGlass, ye, zFrontGlass), gh, verre, rail, acier);
            GlassSegment(g, "Vitre_Ouest_EO", new Vector3(XMin, ye, zSideStep), new Vector3(xWestGlass, ye, zSideStep), gh, verre, rail, acier);

            // Lutrin explicatif vitré incliné "The Baron d'Erlanger's painting studio" (Photo_Atelier_Peintures)
            var desk = BuildKit.Group("Lutrin_Explicatif", g, new Vector3(-58.08f, ye, zFrontGlass - 0.14f));
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    float lx = sx * 0.56f;
                    float lz = sz * 0.16f + 0.04f;
                    float lh = sz > 0 ? 1.02f : 0.88f;
                    BuildKit.Box("Pied_Lutrin", desk, new Vector3(lx, lh * 0.5f, lz), new Vector3(0.032f, lh, 0.032f), rail, 0f, false);
                }
            BuildKit.Box("Traverse_Lutrin", desk, new Vector3(0f, 0.92f, 0.04f), new Vector3(1.18f, 0.03f, 0.03f), rail, 0f, false);

            var topRot = new Vector3(-28f, 0f, 0f);
            BuildKit.BoxE("Vitre_Lutrin", desk, new Vector3(0f, 0.96f, 0.02f), new Vector3(2.12f, 0.016f, 0.52f), verre, topRot, false);
            BuildKit.Prim(PrimitiveType.Quad, "Bandeau_Texte", desk, new Vector3(0f, 0.971f, 0.02f), new Vector3(1.96f, 0.44f, 1f),
                          OilTexMat("Lutrin_Texte_v2", () => TexMuseumPlaque(), Vector2.one, 0.35f), new Vector3(62f, 0f, 0f), false);
            BuildKit.BoxE("Baguette_Lutrin_G", desk, new Vector3(-1.07f, 0.96f, 0.02f), new Vector3(0.028f, 0.032f, 0.54f), PalEtage2.BoisDore, topRot, false);
            BuildKit.BoxE("Baguette_Lutrin_D", desk, new Vector3(1.07f, 0.96f, 0.02f), new Vector3(0.028f, 0.032f, 0.54f), PalEtage2.BoisDore, topRot, false);

            // Déshumidificateur mobile "MASTER" blanc/noir derrière le coin gauche du lutrin (frames 521, 552)
            var dehum = BuildKit.Group("Deshumidificateur_Master", g, new Vector3(-59.02f, ye, 84.36f), new Vector3(0f, 18f, 0f));
            var whitePaint = MatColor("Atelier_Metal_Blanc", new Color(0.90f, 0.90f, 0.88f), 0.35f);
            BuildKit.Box("Corps", dehum, new Vector3(0f, 0.31f, 0f), new Vector3(0.36f, 0.52f, 0.34f), whitePaint, 0f, true);
            BuildKit.Box("Grille_Haut", dehum, new Vector3(0f, 0.58f, 0f), new Vector3(0.35f, 0.04f, 0.33f), rail, 0f, false);
            BuildKit.Box("Grille_Avant", dehum, new Vector3(0f, 0.28f, -0.172f), new Vector3(0.28f, 0.24f, 0.015f), rail, 0f, false);
            for (int wx = -1; wx <= 1; wx += 2)
                for (int wz = -1; wz <= 1; wz += 2)
                    BuildKit.Cyl("Roulette", dehum, new Vector3(wx * 0.14f, 0.03f, wz * 0.13f), 0.028f, 0.03f, rail, new Vector3(0f, 0f, 90f));
        }

        static void GlassSegment(Transform parent, string name, Vector3 a, Vector3 b, float h, Material verre, Material rail, Material acier)
        {
            Vector3 d = b - a; d.y = 0f;
            float len = d.magnitude;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            Vector3 mid = (a + b) * 0.5f;
            var g = BuildKit.Group(name, parent, mid, new Vector3(0f, yaw, 0f));
            BuildKit.Box("Vitre", g, new Vector3(0f, h * 0.5f, 0f), new Vector3(0.018f, h, len), verre, 0f, false);
            BuildKit.Box("Rail_Sol", g, new Vector3(0f, 0.015f, 0f), new Vector3(0.034f, 0.03f, len), rail, 0f, false);
            BuildKit.InvisibleWall("Collider", g, new Vector3(0f, h * 0.5f, 0f), new Vector3(0.08f, h, len));
            for (float z = -len * 0.5f + 0.18f; z <= len * 0.5f - 0.15f; z += Mathf.Max(0.75f, len * 0.5f))
            {
                BuildKit.Box("Pince_Bas", g, new Vector3(0f, 0.36f, z), new Vector3(0.026f, 0.042f, 0.052f), acier, 0f, false);
                BuildKit.Box("Pince_Haut", g, new Vector3(0f, h - 0.18f, z), new Vector3(0.026f, 0.042f, 0.052f), acier, 0f, false);
            }
        }

        // ========================================================================= 5. TABLEAUX MURAUX, CHEMINÉE & MIROIR BAROQUE
        static void BuildWallArtworksAndFireplace(Transform parent, float ye)
        {
            var g = BuildKit.Group("Oeuvres_Et_Cheminee", parent);

            // --- A) Mur Sud-Est : Grand Portrait du Baron Rodolphe d'Erlanger ---
            FramedPhoto(g, "Portrait_Baron_Sud", new Vector3(-56.28f, ye + 1.54f, ZMin + 0.02f), 180f,
                        1.04f, 1.52f, OilTexMat("Atelier_v3_BaronPortrait", () => TexBaronPortrait(), Vector2.one, 0.18f), "wood");

            // --- B) Mur Est (x = -55,7) : Crédence basse + colonne d'aquarelles + Cheminée + Miroir baroque ---
            // Crédence en bois sombre + toiles/aquarelles dans le coin visiteur est (frames 527, 529, Photo_Portrait_Baron)
            var cred = BuildKit.Group("Credence_Est", g, new Vector3(XMax - 0.24f, ye, 82.85f));
            BuildKit.Box("Corps", cred, new Vector3(0f, 0.42f, 0f), new Vector3(0.42f, 0.84f, 1.32f), PalEtage2.BoisSombre, 0f, true);
            BuildKit.Box("Plateau", cred, new Vector3(-0.01f, 0.855f, 0f), new Vector3(0.46f, 0.035f, 1.38f), PalEtage2.BoisSculpte, 0f, false);
            for (int d = -1; d <= 1; d += 2)
                BuildKit.Box("Porte_Treillis_" + d, cred, new Vector3(-0.215f, 0.40f, d * 0.30f), new Vector3(0.02f, 0.62f, 0.54f), PalEtage2.BoisSculpte, 0f, false);

            var eastSketches = new[]
            {
                new PaintingSpec(82.45f, 1.48f, 0.44f, 0.54f, "Sketch_Hat", "wood"),
                new PaintingSpec(82.45f, 2.15f, 0.44f, 0.50f, "Sketch_Port", "wood"),
                new PaintingSpec(83.02f, 1.48f, 0.44f, 0.54f, "Sketch_Wave", "wood"),
                new PaintingSpec(83.02f, 2.15f, 0.44f, 0.50f, "Sketch_Dome", "wood"),
                new PaintingSpec(83.62f, 1.48f, 0.44f, 0.54f, "Portrait_Chechia", "black"),
                new PaintingSpec(83.62f, 2.15f, 0.44f, 0.50f, "Street_Ochre", "gold"),
            };
            foreach (var p in eastSketches)
                FramedProcedural(g, "Gravure_Est_" + p.texKey, new Vector3(XMax - 0.018f, ye + p.y, p.z), 90f, p.w, p.h, p.texKey, p.frameKind);

            // Cheminée blanche en saillie sur le mur Est (z = 84,65 à 86,25, Photo_Atelier_Peintures / 530)
            var chem = BuildKit.Group("Cheminee_Est", g, new Vector3(XMax - 0.22f, ye, 85.45f));
            BuildKit.Box("Hotte_Base", chem, new Vector3(0f, 0.66f, 0f), new Vector3(0.44f, 1.32f, 1.56f), PalEtage2.Chaux, 0f, true);
            BuildKit.Box("Foyer_Sombre", chem, new Vector3(-0.14f, 0.46f, 0f), new Vector3(0.18f, 0.90f, 0.72f), PalEtage2.Noir, 0f, false);
            BuildKit.Box("Manteau", chem, new Vector3(-0.02f, 1.34f, 0f), new Vector3(0.50f, 0.06f, 1.64f), PalEtage2.Chaux, 0f, false);

            // Objets sur le manteau : vase céramique vert céladon, buste bronze sombre, cadre penché (Photo_Atelier_Peintures)
            var celadon = MatColor("Atelier_Vase_Celadon", new Color(0.54f, 0.66f, 0.48f), 0.72f);
            BuildKit.Cyl("Vase_Pied", chem, new Vector3(-0.08f, 1.40f, 0.48f), 0.055f, 0.06f, celadon);
            BuildKit.Sph("Vase_Panse", chem, new Vector3(-0.08f, 1.50f, 0.48f), new Vector3(0.18f, 0.22f, 0.18f), celadon);
            BuildKit.Cyl("Vase_Col", chem, new Vector3(-0.08f, 1.61f, 0.48f), 0.042f, 0.07f, celadon);

            BuildKit.Box("Buste_Socle", chem, new Vector3(-0.08f, 1.43f, 0.08f), new Vector3(0.14f, 0.12f, 0.14f), PalEtage2.Bronze, 0f, false);
            BuildKit.Sph("Buste_Torse", chem, new Vector3(-0.08f, 1.55f, 0.08f), new Vector3(0.18f, 0.22f, 0.24f), PalEtage2.Fer);
            BuildKit.Sph("Buste_Tete", chem, new Vector3(-0.08f, 1.69f, 0.08f), new Vector3(0.11f, 0.14f, 0.12f), PalEtage2.Fer);

            // Miroir baroque doré au-dessus de la cheminée (Photo_Atelier_Peintures / frame 530, reflet de la baie nord)
            var mir = BuildKit.Group("Miroir_Baroque", g, new Vector3(XMax - 0.02f, ye + 2.08f, 85.45f), new Vector3(0f, 90f, 0f));
            var mirrorGlass = OilTexMat("Atelier_Miroir_Surface_v2", () => TexMirrorWindow(), Vector2.one, 0.92f);
            BuildKit.Prim(PrimitiveType.Quad, "Glace_Miroir", mir, new Vector3(0f, 0f, -0.014f), new Vector3(0.90f, 1.22f, 1f), mirrorGlass, Vector3.zero, false);
            BuildKit.Box("Cadre_G", mir, new Vector3(-0.49f, 0f, -0.02f), new Vector3(0.11f, 1.32f, 0.055f), PalEtage2.BoisDore, 0f, false);
            BuildKit.Box("Cadre_D", mir, new Vector3(0.49f, 0f, -0.02f), new Vector3(0.11f, 1.32f, 0.055f), PalEtage2.BoisDore, 0f, false);
            BuildKit.Box("Cadre_Bas", mir, new Vector3(0f, -0.63f, -0.02f), new Vector3(1.08f, 0.11f, 0.055f), PalEtage2.BoisDore, 0f, false);
            BuildKit.Arch("Fronton_Baroque", mir, new Vector3(0f, 0.56f, -0.025f), 0f, 0.92f, 0f, 0.07f, 0.12f, PalEtage2.BoisDore, 0f, 14, false);
            for (int r = -1; r <= 1; r += 2)
            {
                BuildKit.Sph("Volute_Haut_" + r, mir, new Vector3(r * 0.42f, 0.72f, -0.045f), new Vector3(0.18f, 0.20f, 0.07f), PalEtage2.BoisDore);
                BuildKit.Sph("Volute_Bas_" + r, mir, new Vector3(r * 0.48f, -0.56f, -0.045f), new Vector3(0.16f, 0.18f, 0.07f), PalEtage2.BoisDore);
            }
            BuildKit.Sph("Coquille_Baroque", mir, new Vector3(0f, 1.07f, -0.045f), new Vector3(0.28f, 0.18f, 0.08f), PalEtage2.BoisDore);

            // Toile posée au sol appuyée contre la cheminée + cadre noir posé sur le manteau gauche
            FramedProcedural(g, "Toile_Sol_Cheminee", new Vector3(XMax - 0.52f, ye + 0.44f, 85.30f), 90f, 0.82f, 0.78f, "Street_Ochre", "wood", 12f);
            FramedProcedural(g, "Cadre_Manteau_D", new Vector3(XMax - 0.09f, ye + 1.66f, 84.88f), 90f, 0.52f, 0.58f, "Sketch_Dome", "black", 8f);

            // Empilement de cadres au nord-est (entre cheminée et baie nord, frames 530, 552)
            FramedProcedural(g, "Tableau_NE_Grand", new Vector3(XMax - 0.02f, ye + 1.48f, 87.05f), 90f, 1.15f, 1.25f, "Study_Desk", "black");
            FramedProcedural(g, "Tableau_NE_Haut", new Vector3(XMax - 0.02f, ye + 2.52f, 86.42f), 90f, 0.56f, 0.48f, "Coast_SBS", "gold");

            // --- C) Mur Ouest (x = -60,4) : Niche peinte arabe + accrochage salon 2 rangées + toiles au sol ---
            // Grande arcade/toile personnage arabe blanc en entrée gauche (frame 550)
            // (ajout de jeu) la niche pivote : c'est la porte du passage secret vers le musée, voir BuildPassageSecret
            BuildPassageSecret(g, ye);

            // Salon dense de tableaux encadrés côté Ouest (Photo_Atelier_Peintures gauche, frames 545, 552)
            var westPaintings = new[]
            {
                new PaintingSpec(84.20f, 1.98f, 1.18f, 0.94f, "Street_Ochre", "gold"),
                new PaintingSpec(84.20f, 0.64f, 0.72f, 0.88f, "Arab_Figure", "gold"),
                new PaintingSpec(85.20f, 1.88f, 0.62f, 0.90f, "Coast_SBS", "black"),
                new PaintingSpec(85.92f, 2.28f, 0.76f, 0.62f, "Sketch_Dome", "black"),
                new PaintingSpec(85.85f, 1.44f, 0.58f, 0.68f, "Sketch_Port", "wood"),
                new PaintingSpec(86.72f, 2.15f, 0.74f, 0.60f, "Coast_SBS", "gold"),
                new PaintingSpec(86.68f, 1.28f, 0.46f, 0.74f, "Nocturne_Palms", "black"),
                new PaintingSpec(87.55f, 2.35f, 0.64f, 0.56f, "Floral_Pink", "gold"),
                new PaintingSpec(87.48f, 1.48f, 0.54f, 0.68f, "Portrait_Chechia", "wood"),
            };
            foreach (var p in westPaintings)
                FramedProcedural(g, "Tableau_Ouest_" + p.texKey + "_" + Mathf.RoundToInt(p.z * 10f),
                                 new Vector3(XMin + 0.02f, ye + p.y, p.z), -90f, p.w, p.h, p.texKey, p.frameKind);

            // Châssis & toiles posés au sol le long de la plinthe ouest (Photo_Atelier_Peintures bas-gauche)
            FramedProcedural(g, "Sol_Ouest_1", new Vector3(XMin + 0.14f, ye + 0.42f, 84.95f), -90f, 0.56f, 0.82f, "Sketch_Wave", "wood", 10f);
            FramedProcedural(g, "Sol_Ouest_2", new Vector3(XMin + 0.14f, ye + 0.34f, 85.62f), -90f, 0.44f, 0.62f, "Street_Ochre", "wood", 12f);
            FramedProcedural(g, "Sol_Ouest_3", new Vector3(XMin + 0.14f, ye + 0.44f, 86.25f), -90f, 0.52f, 0.86f, "Nocturne_Palms", "black", 10f);
        }

        // ========================================================================= 6. CHEVALETS, TABLE ROUGE & FAUTEUILS
        static void BuildStudioWorkspace(Transform parent, float ye)
        {
            var g = BuildKit.Group("Mobilier_Atelier", parent);

            // 1) Chevalet gauche (haut mât, paysage sombre, frame 552)
            StudioEasel(g, "Chevalet_Gauche", new Vector3(-59.58f, ye, 87.22f), 14f, 2.48f, 0.94f, 0.74f, "Nocturne_Palms", "wood");

            // 2) Chevalet central (mât en H très haut, toile florale rose/crème au centre — Photo_Atelier_Peintures)
            StudioEasel(g, "Chevalet_Central_Fleurs", new Vector3(-58.42f, ye, 87.38f), -4f, 2.44f, 1.02f, 0.78f, "Floral_Pink", "none");

            // 3) Grand cadre-chevalet à fronton triangulaire (portrait sombre d'homme assis — Photo_Atelier_Peintures)
            PedimentPortraitStand(g, new Vector3(-57.26f, ye, 87.28f), -10f, "Study_Desk");

            // 4) Chevalet droit incliné vers la pièce (grand paysage marin cadre noir — Photo_Atelier_Peintures)
            StudioEasel(g, "Chevalet_Droit", new Vector3(-56.45f, ye, 86.78f), -66f, 2.38f, 0.88f, 1.12f, "Coast_SBS", "black");

            // 5) Table centrale nappée de velours rouge cramoisi + accessoires de peinture
            BuildDrapedWorktable(g, new Vector3(-58.38f, ye, 85.82f), 8f);

            // 6) Fauteuil haut en cuir brun à gauche de la table rouge (Photo_Atelier_Peintures)
            LeatherArmchair(g, new Vector3(-59.30f, ye, 85.75f), 74f);

            // 7) Chaise bois dossier ajouré + tabouret bas octogonal avec chapeau noir devant les chevalets
            SimpleWoodChair(g, "Chaise_Atelier_Centre", new Vector3(-57.42f, ye, 86.25f), -14f);
            SimpleWoodChair(g, "Chaise_Visiteur_Cheminee", new Vector3(-56.25f, ye, 84.18f), -85f);

            var stool = BuildKit.Group("Tabouret_Chapeau", g, new Vector3(-57.45f, ye, 85.56f), new Vector3(0f, 22f, 0f));
            BuildKit.Cyl("Pied_Tabouret", stool, new Vector3(0f, 0.21f, 0f), 0.19f, 0.42f, PalEtage2.BoisSombre, Vector3.zero, true);
            BuildKit.Box("Assise_Tabouret", stool, new Vector3(0f, 0.43f, 0f), new Vector3(0.42f, 0.03f, 0.42f), PalEtage2.BoisSculpte, 0f, false);
            // Chapeau noir du peintre posé sur le tabouret (frames 552, 556)
            BuildKit.Cyl("Chapeau_Bord", stool, new Vector3(0.02f, 0.455f, 0f), 0.17f, 0.015f, PalEtage2.Noir);
            BuildKit.Cyl("Chapeau_Calotte", stool, new Vector3(0.02f, 0.505f, 0f), 0.10f, 0.10f, PalEtage2.Noir);
        }

        static void StudioEasel(Transform parent, string name, Vector3 pos, float yaw, float mastH,
                                float canvasW, float canvasH, string texKey, string frameKind)
        {
            var g = BuildKit.Group(name, parent, pos, new Vector3(0f, yaw, 0f));
            var wood = PalEtage2.BoisSombre;

            // Piètement H-frame robuste à base large et jambe arrière
            BuildKit.Box("Patins_G", g, new Vector3(-0.34f, 0.03f, 0f), new Vector3(0.06f, 0.06f, 0.62f), wood, 0f, true);
            BuildKit.Box("Patins_D", g, new Vector3(0.34f, 0.03f, 0f), new Vector3(0.06f, 0.06f, 0.62f), wood, 0f, false);
            BuildKit.Box("Barre_Sol", g, new Vector3(0f, 0.03f, 0.05f), new Vector3(0.72f, 0.05f, 0.07f), wood, 0f, false);
            BuildKit.Box("Montant_G", g, new Vector3(-0.30f, mastH * 0.44f, 0f), new Vector3(0.05f, mastH * 0.88f, 0.05f), wood, 0f, false);
            BuildKit.Box("Montant_D", g, new Vector3(0.30f, mastH * 0.44f, 0f), new Vector3(0.05f, mastH * 0.88f, 0.05f), wood, 0f, false);
            BuildKit.Box("Mat_Central", g, new Vector3(0f, mastH * 0.5f, 0.02f), new Vector3(0.06f, mastH, 0.05f), wood, 0f, false);
            BuildKit.Box("Traverse_Haute", g, new Vector3(0f, mastH * 0.82f, 0f), new Vector3(0.66f, 0.05f, 0.05f), wood, 0f, false);
            BuildKit.Box("Jambe_Arriere", g, new Vector3(0f, 0.68f, 0.34f), new Vector3(0.05f, 1.38f, 0.05f), wood, 0f, false);
            BuildKit.BoxE("Tablette", g, new Vector3(0f, 0.78f, -0.06f), new Vector3(canvasW + 0.12f, 0.05f, 0.11f), wood, new Vector3(4f, 0f, 0f), false);

            var artMat = OilTexMat("Atelier_v2_" + texKey, () => GetPaintingTex(texKey), Vector2.one, 0.16f);
            float cy = 0.81f + canvasH * 0.5f;
            if (frameKind != "none")
                FramedProcedural(g, "Toile", new Vector3(0f, cy, -0.055f), 0f, canvasW, canvasH, texKey, frameKind, 4f);
            else
            {
                BuildKit.BoxE("Toile_Chassis", g, new Vector3(0f, cy, -0.052f), new Vector3(canvasW, canvasH, 0.026f), PalEtage2.Chaux, new Vector3(4f, 0f, 0f), false);
                BuildKit.Prim(PrimitiveType.Quad, "Toile_Face", g, new Vector3(0f, cy, -0.067f), new Vector3(canvasW, canvasH, 1f), artMat, new Vector3(4f, 0f, 0f), false);
            }
        }

        static void PedimentPortraitStand(Transform parent, Vector3 pos, float yaw, string texKey)
        {
            var g = BuildKit.Group("Cadre_Chevalet_Fronton", parent, pos, new Vector3(0f, yaw, 0f));
            var wood = PalEtage2.BoisSombre;
            const float w = 0.98f;
            const float h = 1.98f;

            // Montants verticaux + socle + traverses
            BuildKit.Box("Pied_G", g, new Vector3(-w * 0.5f, h * 0.5f, 0f), new Vector3(0.065f, h, 0.065f), wood, 0f, true);
            BuildKit.Box("Pied_D", g, new Vector3(w * 0.5f, h * 0.5f, 0f), new Vector3(0.065f, h, 0.065f), wood, 0f, true);
            BuildKit.Box("Patin_G", g, new Vector3(-w * 0.5f, 0.03f, 0f), new Vector3(0.07f, 0.06f, 0.52f), wood, 0f, false);
            BuildKit.Box("Patin_D", g, new Vector3(w * 0.5f, 0.03f, 0f), new Vector3(0.07f, 0.06f, 0.52f), wood, 0f, false);
            BuildKit.Box("Traverse_Basse", g, new Vector3(0f, 0.28f, 0f), new Vector3(w, 0.08f, 0.05f), wood, 0f, false);
            BuildKit.Box("Traverse_Haute", g, new Vector3(0f, h - 0.05f, 0f), new Vector3(w + 0.08f, 0.08f, 0.08f), wood, 0f, false);

            // Fronton triangulaire caractéristique (Photo_Atelier_Peintures / frame 530)
            BuildKit.BoxE("Fronton_G", g, new Vector3(-0.27f, h + 0.09f, 0f), new Vector3(0.58f, 0.065f, 0.09f), wood, new Vector3(0f, 0f, 20f), false);
            BuildKit.BoxE("Fronton_D", g, new Vector3(0.27f, h + 0.09f, 0f), new Vector3(0.58f, 0.065f, 0.09f), wood, new Vector3(0f, 0f, -20f), false);

            var artMat = OilTexMat("Atelier_v2_" + texKey, () => GetPaintingTex(texKey), Vector2.one, 0.16f);
            BuildKit.Box("Portrait_Dos", g, new Vector3(0f, 1.11f, 0.002f), new Vector3(w - 0.12f, 1.54f, 0.024f), PalEtage2.BoisSombre, 0f, false);
            BuildKit.Prim(PrimitiveType.Quad, "Portrait_Assis", g, new Vector3(0f, 1.11f, -0.012f), new Vector3(w - 0.12f, 1.54f, 1f), artMat, Vector3.zero, false);
        }

        static void BuildDrapedWorktable(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Table_Rouge_Artiste", parent, pos, new Vector3(0f, yaw, 0f));
            var cloth = PalEtage2.VeloursRouge;
            var darkCloth = MatColor("Atelier_Velours_Ombre", new Color(0.44f, 0.08f, 0.07f), 0.10f);

            // Nappe rouge tombante presque jusqu'au tapis (Photo_Atelier_Peintures)
            BuildKit.Box("Table_Base", g, new Vector3(0f, 0.42f, 0f), new Vector3(1.02f, 0.72f, 0.78f), cloth, 0f, true);
            BuildKit.Box("Nappe_Plateau", g, new Vector3(0f, 0.785f, 0f), new Vector3(1.06f, 0.03f, 0.82f), cloth, 0f, false);
            BuildKit.BoxE("Pli_Angle_SO", g, new Vector3(-0.50f, 0.40f, -0.38f), new Vector3(0.08f, 0.74f, 0.08f), darkCloth, new Vector3(0f, 45f, 0f), false);
            BuildKit.BoxE("Pli_Angle_SE", g, new Vector3(0.50f, 0.40f, -0.38f), new Vector3(0.08f, 0.74f, 0.08f), darkCloth, new Vector3(0f, 45f, 0f), false);

            // Palette de peintre avec touches de couleur, pot de pinceaux, carnet ouvert incliné
            BuildKit.Cyl("Palette_Peintre", g, new Vector3(-0.24f, 0.805f, -0.14f), 0.17f, 0.012f, PalEtage2.BoisSculpte);
            BuildKit.Sph("Touche_Bleu", g, new Vector3(-0.30f, 0.815f, -0.09f), new Vector3(0.04f, 0.012f, 0.035f), PalEtage2.BleuSBS);
            BuildKit.Sph("Touche_Ocre", g, new Vector3(-0.23f, 0.815f, -0.05f), new Vector3(0.04f, 0.012f, 0.035f), PalEtage2.BoisDore);
            BuildKit.Sph("Touche_Rouge", g, new Vector3(-0.16f, 0.815f, -0.08f), new Vector3(0.04f, 0.012f, 0.035f), PalEtage2.VeloursRouge);

            BuildKit.Cyl("Pot_Pinceaux", g, new Vector3(-0.02f, 0.855f, 0.08f), 0.048f, 0.11f, PalEtage2.Marbre);
            for (int b = 0; b < 5; b++)
                BuildKit.Cyl("Pinceau_" + b, g, new Vector3(-0.035f + b * 0.016f, 0.94f, 0.07f + (b % 2) * 0.02f),
                             0.0045f, 0.22f, b % 2 == 0 ? PalEtage2.BoisSombre : PalEtage2.BoisDore, new Vector3(12f - b * 5f, 0f, -10f + b * 6f));

            // Petit chevalet de table / carnet ouvert à droite (Photo_Atelier_Peintures)
            BuildKit.Box("Boite_Couleurs", g, new Vector3(0.24f, 0.825f, 0.05f), new Vector3(0.26f, 0.05f, 0.20f), PalEtage2.BoisSombre, 12f, false);
            BuildKit.BoxE("Carnet_Ouvert", g, new Vector3(0.24f, 0.88f, 0.10f), new Vector3(0.24f, 0.16f, 0.014f), PalEtage2.Chaux, new Vector3(-55f, 12f, 0f), false);
        }

        static void LeatherArmchair(Transform parent, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group("Fauteuil_Cuir_Baron", parent, pos, new Vector3(0f, yaw, 0f));
            var cuir = MatColor("Atelier_Cuir_Brun", new Color(0.26f, 0.15f, 0.10f), 0.34f);
            var wood = PalEtage2.BoisSombre;

            for (int px = -1; px <= 1; px += 2)
                for (int pz = -1; pz <= 1; pz += 2)
                    BuildKit.Box("Pied", g, new Vector3(px * 0.28f, 0.14f, pz * 0.26f), new Vector3(0.05f, 0.28f, 0.05f), wood, 0f, false);

            BuildKit.Box("Assise", g, new Vector3(0f, 0.35f, 0f), new Vector3(0.66f, 0.18f, 0.62f), cuir, 0f, true);
            BuildKit.Box("Coussin", g, new Vector3(0f, 0.45f, -0.02f), new Vector3(0.54f, 0.07f, 0.54f), cuir, 0f, false);
            BuildKit.BoxE("Dossier_Haut", g, new Vector3(0f, 0.84f, 0.26f), new Vector3(0.62f, 0.84f, 0.12f), cuir, new Vector3(7f, 0f, 0f), false);
            BuildKit.Cyl("Dossier_Cintre", g, new Vector3(0f, 1.24f, 0.30f), 0.065f, 0.62f, cuir, new Vector3(0f, 0f, 90f));
            BuildKit.Box("Accoudoir_G", g, new Vector3(-0.30f, 0.57f, -0.02f), new Vector3(0.09f, 0.14f, 0.56f), cuir, 0f, false);
            BuildKit.Box("Accoudoir_D", g, new Vector3(0.30f, 0.57f, -0.02f), new Vector3(0.09f, 0.14f, 0.56f), cuir, 0f, false);
            BuildKit.Box("Support_Acc_G", g, new Vector3(-0.30f, 0.45f, -0.20f), new Vector3(0.06f, 0.20f, 0.06f), wood, 0f, false);
            BuildKit.Box("Support_Acc_D", g, new Vector3(0.30f, 0.45f, -0.20f), new Vector3(0.06f, 0.20f, 0.06f), wood, 0f, false);
        }

        static void SimpleWoodChair(Transform parent, string name, Vector3 pos, float yaw)
        {
            var g = BuildKit.Group(name, parent, pos, new Vector3(0f, yaw, 0f));
            var wood = PalEtage2.BoisSombre;
            for (int px = -1; px <= 1; px += 2)
                for (int pz = -1; pz <= 1; pz += 2)
                    BuildKit.Box("Pied", g, new Vector3(px * 0.19f, 0.22f, pz * 0.19f), new Vector3(0.036f, 0.44f, 0.036f), wood, 0f, false);
            BuildKit.Box("Assise", g, new Vector3(0f, 0.45f, 0f), new Vector3(0.44f, 0.04f, 0.44f), PalEtage2.BoisSculpte, 0f, true);
            BuildKit.Box("Montant_Dos_G", g, new Vector3(-0.19f, 0.72f, 0.19f), new Vector3(0.035f, 0.52f, 0.035f), wood, 0f, false);
            BuildKit.Box("Montant_Dos_D", g, new Vector3(0.19f, 0.72f, 0.19f), new Vector3(0.035f, 0.52f, 0.035f), wood, 0f, false);
            BuildKit.Box("Traverse_Haut", g, new Vector3(0f, 0.94f, 0.19f), new Vector3(0.42f, 0.06f, 0.035f), wood, 0f, false);
            BuildKit.Box("Traverse_Milieu", g, new Vector3(0f, 0.72f, 0.19f), new Vector3(0.38f, 0.04f, 0.03f), wood, 0f, false);
        }

        // ========================================================================= 7. LUMIÈRES & GAMEPLAY
        static void BuildLightingAndTriggers(Transform root, Transform gameplay, float ye)
        {
            var lum = BuildKit.Group("Eclairage_Atelier", root);
            float cx = (XMin + XMax) * 0.5f;
            float roofY = ye + RoomH;

            // Lustre disque suspendu dans l'atelier (Photo_Atelier_Peintures / frame 530)
            var lustre = BuildKit.Group("Lustre_Atelier", lum, new Vector3(cx, roofY, 85.4f));
            BuildKit.Cyl("Chaine", lustre, new Vector3(0f, -0.45f, 0f), 0.01f, 0.90f, PalEtage2.Bronze);
            BuildKit.Cyl("Disque", lustre, new Vector3(0f, -0.94f, 0f), 0.34f, 0.05f, PalEtage2.LustreVerre);
            BuildKit.Cyl("Cercle", lustre, new Vector3(0f, -0.92f, 0f), 0.37f, 0.03f, PalEtage2.Laiton);
            BuildKit.PointLight("Lumiere_Lustre_Atelier", lustre, new Vector3(0f, -1.25f, 0f), new Color(1f, 0.92f, 0.80f), 1.45f, 7.2f, false);

            // Lumière naturelle froide venant de la grande baie nord + rebond doux côté visiteur
            BuildKit.PointLight("Lumiere_Jour_Baie_Nord", lum, new Vector3(cx, ye + 2.35f, 87.35f), new Color(0.95f, 0.97f, 1.00f), 1.65f, 7.5f, false);
            BuildKit.PointLight("Lumiere_Entree_Atelier", lum, new Vector3(-57.6f, ye + 2.45f, 82.85f), new Color(1.00f, 0.93f, 0.84f), 0.95f, 5.2f, false);

            if (gameplay != null)
            {
                // Zone d'Info dans la salle (coordonnées monde après Offset + rotation -90°)
                BuildKit.Info(gameplay, new Vector3(Offset.x - 82.95f, ye + 1.2f, Offset.z - 58.05f), new Vector3(2.2f, 2.2f, 1.8f),
                    "Atelier de peinture du Baron Rodolphe d'Erlanger",
                    "Conservé tel que l'artiste l'a laissé derrière sa grande paroi vitrée : quatre chevalets à contre-jour " +
                    "devant la baie nord voilée, la table drapée de rouge avec palettes et pinceaux, la cheminée au miroir baroque " +
                    "et des dizaines d'études orientalistes peintes entre 1912 et 1932.");
            }
        }

        // ========================================================================= HELPERS CADRES & MATÉRIAUX
        static void FramedProcedural(Transform parent, string name, Vector3 pos, float yaw, float w, float h,
                                     string texKey, string frameKind, float leanDeg = 0f)
        {
            var m = OilTexMat("Atelier_v3_" + texKey, () => GetPaintingTex(texKey), Vector2.one, 0.16f);
            FramedPhoto(parent, name, pos, yaw, w, h, m, frameKind, leanDeg);
        }

        static void FramedPhoto(Transform parent, string name, Vector3 pos, float yaw, float w, float h,
                                Material artMat, string frameKind, float leanDeg = 0f)
        {
            var g = BuildKit.Group(name, parent, pos, new Vector3(leanDeg, yaw, 0f));
            bool hasFrame = frameKind != "none";
            if (hasFrame)
            {
                Material fMat = frameKind == "gold" ? PalEtage2.BoisDore :
                                frameKind == "black" ? PalEtage2.Noir : PalEtage2.BoisSombre;
                float bw = Mathf.Clamp(Mathf.Min(w, h) * 0.08f, 0.032f, 0.075f);
                BuildKit.Box("Cadre_G", g, new Vector3(-w * 0.5f - bw * 0.35f, 0f, -0.015f), new Vector3(bw, h + bw * 1.4f, 0.045f), fMat, 0f, false);
                BuildKit.Box("Cadre_D", g, new Vector3(w * 0.5f + bw * 0.35f, 0f, -0.015f), new Vector3(bw, h + bw * 1.4f, 0.045f), fMat, 0f, false);
                BuildKit.Box("Cadre_H", g, new Vector3(0f, h * 0.5f + bw * 0.35f, -0.015f), new Vector3(w + bw * 1.4f, bw, 0.045f), fMat, 0f, false);
                BuildKit.Box("Cadre_B", g, new Vector3(0f, -h * 0.5f - bw * 0.35f, -0.015f), new Vector3(w + bw * 1.4f, bw, 0.045f), fMat, 0f, false);
            }
            BuildKit.Box("PassePartout", g, new Vector3(0f, 0f, -0.004f), new Vector3(w, h, 0.014f), PalEtage2.Chaux, 0f, false);
            // Quad orienté -Z : UV V=1 en haut -> toiles et portraits toujours à l'endroit
            float artScale = hasFrame ? 0.88f : 0.98f;
            BuildKit.Prim(PrimitiveType.Quad, "Toile", g, new Vector3(0f, 0f, -0.014f), new Vector3(w * artScale, h * artScale, 1f), artMat, Vector3.zero, false);
        }

        static Material MatColor(string name, Color col, float smooth, float metallic = 0f)
        {
            if (mats.TryGetValue(name, out var m) && m != null) return m;
            m = BuildKit.Mat(name, col, smooth, metallic);
            mats[name] = m;
            return m;
        }

        static Material OilTexMat(string name, System.Func<Texture2D> fn, Vector2 tiling, float smooth)
        {
            if (mats.TryGetValue(name, out var m) && m != null) return m;
            m = BuildKit.TexMat(name, fn, tiling, smooth, Color.white);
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

        // ========================================================================= TEXTURES PROCÉDURALES D'ŒUVRES
        static Texture2D GetPaintingTex(string key)
        {
            switch (key)
            {
                case "Floral_Pink":     return TexFloralPink();
                case "Coast_SBS":       return TexCoastSBS();
                case "Street_Ochre":    return TexStreetOchre();
                case "Study_Desk":      return TexStudyDesk();
                case "Arab_Figure":     return TexArabFigure();
                case "Nocturne_Palms":  return TexNocturnePalms();
                case "Portrait_Chechia":return TexPortraitChechia();
                case "Sketch_Dome":     return TexSketchDome();
                case "Sketch_Port":     return TexSketchPort();
                case "Sketch_Wave":     return TexSketchWave();
                case "Sketch_Hat":      return TexPortraitChechia();
                default:                return TexStreetOchre();
            }
        }

        static float Fbm(float u, float v, float scale = 6f)
        {
            float n = 0f, amp = 0.5f;
            for (int i = 0; i < 4; i++)
            {
                n += amp * (Mathf.PerlinNoise(u * scale + i * 7.3f, v * scale + i * 3.1f) - 0.5f);
                scale *= 2.1f; amp *= 0.5f;
            }
            return n;
        }

        static Color OilFinish(Color c, float u, float v, float strokeAmp = 0.14f)
        {
            float n = Fbm(u * 1.4f, v * 0.9f, 7f) * strokeAmp;
            float weave = 0.015f * Mathf.Sin(u * 190f) * Mathf.Cos(v * 190f);
            float vig = Mathf.Clamp01(Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v)) * 12f);
            Color outC = Color.Lerp(c * 0.82f, c, vig);
            return new Color(Mathf.Clamp01(outC.r + n + weave), Mathf.Clamp01(outC.g + n * 0.9f + weave), Mathf.Clamp01(outC.b + n * 0.85f + weave), c.a);
        }

        static float EllipseMask(float u, float v, float cx, float cy, float rx, float ry, float warp = 0.08f)
        {
            float n = Fbm(u, v, 8f) * warp;
            float dx = (u - cx) / rx, dy = (v - cy) / ry;
            return Mathf.Clamp01(1f - Mathf.SmoothStep(0.65f, 1.08f, Mathf.Sqrt(dx * dx + dy * dy) + n));
        }

        static Texture2D TexFloralPink() => BuildKit.ProcTexture("Atelier_Floral_Pink_v2", 160, 160, (u, v) =>
        {
            Color bg = Color.Lerp(new Color(0.50f, 0.52f, 0.45f), new Color(0.84f, 0.82f, 0.76f), v * 0.85f + Fbm(u, v, 4f) * 0.4f);
            float vase = EllipseMask(u, v, 0.50f, 0.19f, 0.11f, 0.14f, 0.04f);
            float leaf = EllipseMask(u, v, 0.50f, 0.42f, 0.28f, 0.16f, 0.22f);
            float bloom = EllipseMask(u, v, 0.50f, 0.55f, 0.22f, 0.20f, 0.25f);
            float petalSpec = Mathf.Clamp01(0.5f + Fbm(u + 1.3f, v - 0.7f, 14f) * 3.2f);
            Color c = Color.Lerp(bg, new Color(0.24f, 0.36f, 0.23f), leaf * 0.88f);
            c = Color.Lerp(c, new Color(0.46f, 0.35f, 0.26f), vase * 0.92f);
            Color rose = Color.Lerp(new Color(0.78f, 0.48f, 0.50f), new Color(0.96f, 0.87f, 0.84f), petalSpec);
            c = Color.Lerp(c, rose, bloom * 0.94f);
            return OilFinish(c, u, v, 0.16f);
        });

        static Texture2D TexCoastSBS() => BuildKit.ProcTexture("Atelier_Coast_SBS_v2", 160, 160, (u, v) =>
        {
            float horizon = 0.52f + 0.02f * Mathf.Sin(u * 4f);
            Color sky = Color.Lerp(new Color(0.88f, 0.80f, 0.68f), new Color(0.48f, 0.66f, 0.84f), Mathf.Clamp01((v - horizon) / 0.48f));
            Color sea = Color.Lerp(new Color(0.28f, 0.50f, 0.66f), new Color(0.12f, 0.28f, 0.48f), Mathf.Clamp01((v - 0.22f) / 0.30f));
            Color sand = Color.Lerp(new Color(0.62f, 0.52f, 0.38f), new Color(0.78f, 0.68f, 0.52f), v * 2.5f);
            Color c = v > horizon ? sky : (v > 0.24f + Fbm(u, v, 5f) * 0.08f ? sea : sand);
            float hill = horizon + 0.14f * Mathf.Exp(-Mathf.Pow((u - 0.32f) / 0.22f, 2f));
            if (v < hill && v > horizon - 0.04f && u < 0.62f)
                c = Color.Lerp(new Color(0.74f, 0.67f, 0.56f), new Color(0.92f, 0.89f, 0.82f), Mathf.Clamp01(0.4f + Fbm(u, v, 12f) * 2.5f));
            return OilFinish(c, u, v, 0.15f);
        });

        static Texture2D TexStreetOchre() => BuildKit.ProcTexture("Atelier_Street_Ochre_v2", 160, 160, (u, v) =>
        {
            Color c = v > 0.66f ? new Color(0.56f, 0.72f, 0.86f) : Color.Lerp(new Color(0.68f, 0.58f, 0.46f), new Color(0.84f, 0.76f, 0.62f), v);
            float wallL = 0.34f + Fbm(u, v, 5f) * 0.05f;
            float wallR = 0.65f + Fbm(u, v, 5f) * 0.05f;
            if (u < wallL && v < 0.82f) c = Color.Lerp(new Color(0.86f, 0.79f, 0.68f), new Color(0.60f, 0.52f, 0.42f), u * 2.2f);
            if (u > wallR && v < 0.78f) c = new Color(0.52f, 0.44f, 0.36f);
            float shadow = Mathf.Clamp01(1f - Mathf.Abs(u - 0.48f) * 4f);
            c = Color.Lerp(c, new Color(0.32f, 0.29f, 0.27f), shadow * EllipseMask(u, v, 0.48f, 0.34f, 0.08f, 0.18f, 0.05f));
            return OilFinish(c, u, v, 0.15f);
        });

        static Texture2D TexStudyDesk() => BuildKit.ProcTexture("Atelier_Study_Desk_v2", 160, 200, (u, v) =>
        {
            Color bg = Color.Lerp(new Color(0.14f, 0.11f, 0.09f), new Color(0.34f, 0.27f, 0.21f), v * 0.8f + u * 0.2f);
            float torso = EllipseMask(u, v, 0.54f, 0.38f, 0.22f, 0.24f, 0.06f);
            float face = EllipseMask(u, v, 0.53f, 0.66f, 0.07f, 0.085f, 0.03f);
            float paper = EllipseMask(u, v, 0.62f, 0.22f, 0.16f, 0.09f, 0.04f);
            Color c = Color.Lerp(bg, new Color(0.08f, 0.07f, 0.08f), torso * 0.92f);
            c = Color.Lerp(c, new Color(0.82f, 0.70f, 0.58f), face * 0.90f);
            c = Color.Lerp(c, new Color(0.78f, 0.73f, 0.64f), paper * 0.78f);
            return OilFinish(c, u, v, 0.10f);
        });

        static Texture2D TexArabFigure() => BuildKit.ProcTexture("Atelier_Arab_Figure_v3", 160, 256, (u, v) =>
        {
            Color wall = Color.Lerp(new Color(0.68f, 0.62f, 0.52f), new Color(0.84f, 0.79f, 0.69f), v);
            float dxArch = (u - 0.50f) / 0.34f;
            float dyArch = Mathf.Max(0f, (v - 0.64f) / 0.24f);
            if (Mathf.Sqrt(dxArch * dxArch + dyArch * dyArch) > 1.0f && (v > 0.64f || Mathf.Abs(u - 0.5f) > 0.34f))
                wall = new Color(0.38f, 0.31f, 0.24f);
            float robe = EllipseMask(u, v, 0.50f, 0.38f, 0.14f, 0.28f, 0.04f);
            float hood = EllipseMask(u, v, 0.50f, 0.67f, 0.075f, 0.08f, 0.02f);
            float face = EllipseMask(u, v, 0.50f, 0.66f, 0.042f, 0.048f, 0.01f);
            Color c = Color.Lerp(wall, Color.Lerp(new Color(0.93f, 0.91f, 0.87f), new Color(0.72f, 0.69f, 0.64f), Mathf.Abs(u - 0.5f) * 5f), Mathf.Max(robe, hood) * 0.92f);
            c = Color.Lerp(c, new Color(0.66f, 0.50f, 0.38f), face * 0.88f);
            return OilFinish(c, u, v, 0.12f);
        });

        static Texture2D TexBaronPortrait() => BuildKit.ProcTexture("Atelier_Baron_Portrait_v3", 192, 256, (u, v) =>
        {
            Color bg = Color.Lerp(new Color(0.18f, 0.14f, 0.12f), new Color(0.34f, 0.28f, 0.23f), v * 0.75f + u * 0.25f);
            float plushChair = EllipseMask(u, v, 0.62f, 0.14f, 0.36f, 0.16f, 0.03f);
            float coat = EllipseMask(u, v, 0.44f, 0.36f, 0.20f, 0.34f, 0.04f);
            float collar = EllipseMask(u, v, 0.44f, 0.66f, 0.055f, 0.05f, 0.01f);
            float head = EllipseMask(u, v, 0.43f, 0.75f, 0.07f, 0.085f, 0.02f);
            float hair = EllipseMask(u, v, 0.43f, 0.81f, 0.072f, 0.042f, 0.02f);
            float hand = EllipseMask(u, v, 0.56f, 0.54f, 0.042f, 0.045f, 0.02f);
            Color c = Color.Lerp(bg, new Color(0.45f, 0.15f, 0.12f), plushChair * 0.75f);
            c = Color.Lerp(c, new Color(0.08f, 0.08f, 0.09f), coat * 0.95f);
            c = Color.Lerp(c, new Color(0.92f, 0.90f, 0.86f), collar * 0.95f);
            c = Color.Lerp(c, new Color(0.84f, 0.70f, 0.60f), Mathf.Max(head, hand) * 0.92f);
            c = Color.Lerp(c, new Color(0.12f, 0.10f, 0.09f), hair * 0.92f);
            return OilFinish(c, u, v, 0.09f);
        });

        static Texture2D TexNocturnePalms() => BuildKit.ProcTexture("Atelier_Nocturne_Palms_v2", 160, 160, (u, v) =>
        {
            Color c = Color.Lerp(new Color(0.09f, 0.14f, 0.24f), new Color(0.24f, 0.36f, 0.50f), v);
            float terrace = EllipseMask(u, v, 0.55f, 0.20f, 0.36f, 0.15f, 0.04f);
            c = Color.Lerp(c, new Color(0.66f, 0.59f, 0.48f), terrace * 0.88f);
            float trunk = Mathf.Exp(-Mathf.Pow((u - 0.34f - 0.04f * Mathf.Sin(v * 5f)) / 0.022f, 2f)) * (v > 0.22f && v < 0.74f ? 1f : 0f);
            c = Color.Lerp(c, new Color(0.14f, 0.11f, 0.09f), trunk);
            float crown = EllipseMask(u, v, 0.36f, 0.76f, 0.20f, 0.12f, 0.26f);
            c = Color.Lerp(c, new Color(0.11f, 0.22f, 0.15f), crown * 0.92f);
            return OilFinish(c, u, v, 0.11f);
        });

        static Texture2D TexPortraitChechia() => BuildKit.ProcTexture("Atelier_Portrait_Chechia_v2", 160, 180, (u, v) =>
        {
            Color bg = Color.Lerp(new Color(0.52f, 0.48f, 0.40f), new Color(0.72f, 0.67f, 0.58f), v);
            float coat = EllipseMask(u, v, 0.50f, 0.26f, 0.24f, 0.24f, 0.04f);
            float face = EllipseMask(u, v, 0.50f, 0.58f, 0.10f, 0.11f, 0.02f);
            float hat = EllipseMask(u, v, 0.50f, 0.71f, 0.095f, 0.06f, 0.02f);
            Color c = Color.Lerp(bg, new Color(0.18f, 0.20f, 0.26f), coat * 0.92f);
            c = Color.Lerp(c, new Color(0.82f, 0.67f, 0.54f), face * 0.92f);
            c = Color.Lerp(c, new Color(0.66f, 0.12f, 0.12f), hat * 0.94f);
            return OilFinish(c, u, v, 0.10f);
        });

        static Texture2D TexSketchDome() => BuildKit.ProcTexture("Atelier_Sketch_Dome_v2", 140, 140, (u, v) =>
        {
            Color paper = new Color(0.93f, 0.90f, 0.82f);
            float dome = EllipseMask(u, v, 0.50f, 0.56f, 0.15f, 0.14f, 0.03f);
            float body = v < 0.54f && u > 0.28f && u < 0.72f ? 1f : 0f;
            Color c = Color.Lerp(paper, new Color(0.78f, 0.73f, 0.65f), Mathf.Max(dome, body * 0.65f));
            return OilFinish(c, u, v, 0.08f);
        });

        static Texture2D TexSketchPort() => BuildKit.ProcTexture("Atelier_Sketch_Port_v2", 140, 140, (u, v) =>
        {
            Color sky = Color.Lerp(new Color(0.88f, 0.86f, 0.80f), new Color(0.68f, 0.78f, 0.86f), v);
            Color water = Color.Lerp(new Color(0.36f, 0.52f, 0.62f), new Color(0.56f, 0.68f, 0.74f), v * 1.8f);
            Color c = v > 0.54f ? sky : (v > 0.22f ? water : new Color(0.58f, 0.49f, 0.37f));
            float sail = (Mathf.Abs(u - 0.52f) < 0.06f * (0.78f - v) && v > 0.40f && v < 0.74f) ? 1f : 0f;
            c = Color.Lerp(c, new Color(0.95f, 0.93f, 0.88f), sail);
            return OilFinish(c, u, v, 0.09f);
        });

        static Texture2D TexSketchWave() => BuildKit.ProcTexture("Atelier_Sketch_Wave_v2", 140, 140, (u, v) =>
        {
            Color paper = new Color(0.92f, 0.88f, 0.78f);
            float crest = 0.46f + 0.14f * Mathf.Sin(u * 7.5f + 0.5f) + Fbm(u, v, 6f) * 0.05f;
            Color c = v > crest ? paper : (v > crest - 0.14f ? new Color(0.22f, 0.40f, 0.56f) : new Color(0.42f, 0.56f, 0.66f));
            return OilFinish(c, u, v, 0.07f);
        });

        static Texture2D TexPersianRug() => BuildKit.ProcTexture("Atelier_Persian_Rug_v2", 256, 256, (u, v) =>
        {
            float du = Mathf.Abs(u - 0.5f), dv = Mathf.Abs(v - 0.5f);
            bool outer = du > 0.44f || dv > 0.44f;
            bool guard = du > 0.38f || dv > 0.38f;
            float med = Mathf.Sqrt(du * du * 1.45f + dv * dv) + Fbm(u, v, 14f) * 0.03f;
            float weave = 0.04f * Mathf.Sin(u * 120f) * Mathf.Cos(v * 120f);
            Color baseCol = outer ? new Color(0.24f, 0.13f, 0.11f) :
                            guard ? ((Mathf.FloorToInt((u + v) * 26f) % 2 == 0) ? new Color(0.66f, 0.50f, 0.28f) : new Color(0.32f, 0.10f, 0.10f)) :
                            med < 0.14f ? new Color(0.20f, 0.22f, 0.32f) :
                            med < 0.21f ? new Color(0.70f, 0.54f, 0.32f) : new Color(0.43f, 0.12f, 0.11f);
            return OilFinish(baseCol, u, v, 0.05f) + new Color(weave, weave, weave, 0f);
        });

        static Texture2D TexMuseumPlaque() => BuildKit.ProcTexture("Atelier_Lutrin_Plaque_v2", 256, 64, (u, v) =>
        {
            Color glass = new Color(0.84f, 0.87f, 0.82f);
            bool inCol = (u > 0.06f && u < 0.31f) || (u > 0.37f && u < 0.63f) || (u > 0.69f && u < 0.94f);
            if (inCol && v > 0.14f && v < 0.84f)
            {
                if (v > 0.76f) return new Color(0.30f, 0.31f, 0.29f);
                if (Mathf.FloorToInt(v * 64f) % 2 == 0 && (Mathf.PerlinNoise(u * 65f, v * 14f) > 0.32f))
                    return new Color(0.46f, 0.48f, 0.44f);
            }
            return glass;
        });

        static Texture2D TexSign12() => BuildKit.ProcTexture("Atelier_Sign_12_v2", 160, 112, (u, v) =>
        {
            Color cream = new Color(0.95f, 0.93f, 0.86f);
            if (u < 0.04f || u > 0.96f || v < 0.05f || v > 0.95f) return new Color(0.30f, 0.20f, 0.12f);
            // Grand "12" rouge bordeaux centré en haut + barres typographiques nettes
            float d1 = (Mathf.Abs(u - 0.42f) < 0.025f && v > 0.56f && v < 0.82f) ? 1f : 0f;
            float d2 = (v > 0.56f && v < 0.82f && ((v > 0.77f && u > 0.49f && u < 0.60f) ||
                       (v > 0.66f && v < 0.71f && u > 0.49f && u < 0.60f) ||
                       (v < 0.61f && u > 0.49f && u < 0.60f) ||
                       (v > 0.68f && Mathf.Abs(u - 0.585f) < 0.02f) ||
                       (v < 0.69f && Mathf.Abs(u - 0.505f) < 0.02f))) ? 1f : 0f;
            if (d1 > 0.5f || d2 > 0.5f) return new Color(0.55f, 0.16f, 0.12f);
            if ((v > 0.36f && v < 0.42f && u > 0.14f && u < 0.86f) || (v > 0.22f && v < 0.27f && u > 0.20f && u < 0.80f))
                return (Mathf.PerlinNoise(u * 48f, v * 12f) > 0.25f) ? new Color(0.22f, 0.19f, 0.16f) : cream;
            return cream;
        });

        static Texture2D TexMirrorWindow() => BuildKit.ProcTexture("Atelier_Mirror_Window_v2", 128, 160, (u, v) =>
        {
            Color sky = Color.Lerp(new Color(0.76f, 0.82f, 0.88f), new Color(0.95f, 0.95f, 0.94f), v);
            bool barV = Mathf.Abs(u - 0.34f) < 0.03f || Mathf.Abs(u - 0.67f) < 0.03f;
            bool barH = Mathf.Abs(v - 0.38f) < 0.025f || Mathf.Abs(v - 0.68f) < 0.025f;
            if (barV || barH) return new Color(0.62f, 0.60f, 0.56f);
            return sky;
        });
    }
}
