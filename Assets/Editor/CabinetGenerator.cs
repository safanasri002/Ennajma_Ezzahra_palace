using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Générateur procédural du buffet traditionnel tunisien en bois peint bordeaux
    /// et de sa composition d'objets artisanaux (vase émeraude, assiette sur chevalet,
    /// plateau ciselé + service à thé, bol émaillé, bougeoir en verre).
    /// </summary>
    public static class CabinetGenerator
    {
        public enum TopFinish { MarbreCreme, BoisVerni }

        public struct Config
        {
            public float width;
            public float depth;
            public float height;
            public Color paintColor;
            public TopFinish topFinish;
            public int seed;

            public static Config Default => new Config
            {
                width = 1.52f,
                depth = 0.54f,
                height = 0.95f,
                paintColor = new Color(0.361f, 0.122f, 0.169f), // #5C1F2B
                topFinish = TopFinish.MarbreCreme,
                seed = 1922,
            };
        }

        const int LatheSegs = 64;
        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();

        // ------------------------------------------------------------------ MeshBuilder local (normales lisses / dures + UV)
        sealed class MB
        {
            readonly List<Vector3> v = new List<Vector3>();
            readonly List<Vector3> n = new List<Vector3>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<int> t = new List<int>();

            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d,
                             Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud,
                             Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd)
            {
                int i = v.Count;
                v.Add(a); v.Add(b); v.Add(c); v.Add(d);
                n.Add(na.normalized); n.Add(nb.normalized); n.Add(nc.normalized); n.Add(nd.normalized);
                uv.Add(ua); uv.Add(ub); uv.Add(uc); uv.Add(ud);
                t.Add(i); t.Add(i + 1); t.Add(i + 2);
                t.Add(i); t.Add(i + 2); t.Add(i + 3);
            }

            public void FlatQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
            {
                Vector3 nm = Vector3.Cross(b - a, c - a).normalized;
                if (nm.sqrMagnitude < 1e-8f) nm = Vector3.up;
                Quad(a, b, c, d, ua, ub, uc, ud, nm, nm, nm, nm);
            }

            public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector2 ua, Vector2 ub, Vector2 uc, Vector3 nm)
            {
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), nm) < 0f)
                { (b, c) = (c, b); (ub, uc) = (uc, ub); }
                int i = v.Count;
                v.Add(a); v.Add(b); v.Add(c);
                n.Add(nm); n.Add(nm); n.Add(nm);
                uv.Add(ua); uv.Add(ub); uv.Add(uc);
                t.Add(i); t.Add(i + 1); t.Add(i + 2);
            }

            public Mesh ToMesh(string name)
            {
                var m = new Mesh { name = name };
                if (v.Count > 65000) m.indexFormat = IndexFormat.UInt32;
                m.SetVertices(v);
                m.SetNormals(n);
                m.SetUVs(0, uv);
                m.SetTriangles(t, 0);
                m.RecalculateBounds();
                return m;
            }
        }

        // ================================================================== POINT D'ENTRÉE
        public static Transform Build(Transform parent, Vector3 pos, float yaw, Config cfg)
        {
            mats.Clear();
            var rng = new System.Random(cfg.seed);
            var root = BuildKit.Group("Cabinet", parent, pos, new Vector3(0f, yaw, 0f));

            float w = cfg.width;
            float d = cfg.depth;
            float totalH = cfg.height;

            const float legH = 0.06f;
            const float plinthH = 0.08f;
            const float topH = 0.04f;
            const float corniceH = 0.03f;
            const float drawerH = 0.125f;
            float bodyH = totalH - legH - topH;             // 0,85 m
            float doorsH = bodyH - plinthH - corniceH - drawerH - 0.025f;
            float yPlinth = legH;
            float yDoors = legH + plinthH + 0.008f;
            float yDrawers = yDoors + doorsH + 0.012f;
            float yCornice = legH + bodyH - corniceH;
            float yTop = totalH - topH;                     // 0,91 m ; dessus à totalH = 0,95 m

            Material paintMat = PaintMat(cfg.paintColor, cfg.seed);
            Material paintWearMat = PaintWearMat(cfg.paintColor, cfg.seed);
            Material topMat = cfg.topFinish == TopFinish.MarbreCreme ? MarbleTopMat(cfg.seed) : paintMat;
            Material brassMat = BrassMat();
            Material goldTrimMat = GoldPatinaMat();
            Material aoMat = ContactShadowMat();

            BuildLegs(root, w, d, legH, paintMat, goldTrimMat, aoMat);
            BuildBody(root, w, d, legH, bodyH, plinthH, corniceH, yPlinth, yCornice, paintMat, goldTrimMat);
            BuildDoors(root, w, d, yDoors, doorsH, paintMat, paintWearMat, goldTrimMat, brassMat, rng);
            BuildDrawers(root, w, d, yDrawers, drawerH, paintMat, paintWearMat, goldTrimMat, brassMat);
            BuildTop(root, w, d, yTop, topH, topMat, paintMat, goldTrimMat);
            BuildProps(root, w, d, totalH, brassMat, aoMat, rng);

            return root;
        }

        // ================================================================== 1. PIEDS TOURNÉS + OMBRE AU SOL
        static void BuildLegs(Transform parent, float w, float d, float legH, Material paintMat, Material goldMat, Material aoMat)
        {
            var g = BuildKit.Group("Legs", parent);
            // Profil de pied tourné : patin, boule aplatie, fût court, collerette
            var prof = new[]
            {
                new Vector2(0.000f, 0.000f),
                new Vector2(0.022f, 0.000f),
                new Vector2(0.024f, 0.008f),
                new Vector2(0.036f, 0.022f),
                new Vector2(0.038f, 0.034f),
                new Vector2(0.023f, 0.046f),
                new Vector2(0.028f, 0.055f),
                new Vector2(0.026f, legH),
            };
            Mesh legMesh = BuildLathe("Cabinet_Pied_Tourne", prof, 32);

            float lx = w * 0.5f - 0.065f;
            float lz = d * 0.5f - 0.060f;
            string[] names = { "Pied_AVG", "Pied_AVD", "Pied_ARG", "Pied_ARD" };
            int idx = 0;
            for (int sz = -1; sz <= 1; sz += 2)
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    var lp = new Vector3(sx * lx, 0f, sz * lz);
                    MeshObj(names[idx++], g, legMesh, lp, Vector3.zero, paintMat, true);
                    // Bague dorée discrète au col du pied
                    BuildKit.Cyl("Bague_Pied", g, lp + new Vector3(0f, 0.047f, 0f), 0.0245f, 0.004f, goldMat);
                    // Ombre de contact douce sous chaque pied
                    ContactQuad(g, "Ombre_Pied", lp + new Vector3(0f, 0.001f, 0f), 0.12f, 0.12f, aoMat);
                }
            ContactQuad(g, "Ombre_Corps_Sol", new Vector3(0f, 0.0006f, 0f), w * 1.04f, d * 1.06f, aoMat);
        }

        // ================================================================== 2. CAISSON, PLINTHE, MONTANT CENTRAL, CORNICHE
        static void BuildBody(Transform parent, float w, float d, float legH, float bodyH, float plinthH, float corniceH,
                              float yPlinth, float yCornice, Material paintMat, Material goldMat)
        {
            var g = BuildKit.Group("Body", parent);

            // Caisson principal légèrement en retrait derrière la façade (+5 mm)
            float coreH = bodyH - plinthH - corniceH;
            BuildKit.Box("Caisson_Principal", g, new Vector3(0f, yPlinth + plinthH + coreH * 0.5f, 0.005f),
                         new Vector3(w, coreH, d - 0.01f), paintMat, 0f, true);

            // Soubassement : plinthe de 8 cm + moulure supérieure en quart-de-rond
            BuildKit.Box("Plinthe", g, new Vector3(0f, yPlinth + plinthH * 0.5f, 0f),
                         new Vector3(w + 0.008f, plinthH, d + 0.008f), paintMat, 0f, true);
            BuildKit.Box("Plinthe_Moulure", g, new Vector3(0f, yPlinth + plinthH + 0.004f, -0.004f),
                         new Vector3(w + 0.018f, 0.010f, d + 0.016f), paintMat, 0f, false);
            BuildKit.Box("Plinthe_Filet_Dore", g, new Vector3(0f, yPlinth + plinthH + 0.004f, -d * 0.5f - 0.012f),
                         new Vector3(w + 0.016f, 0.005f, 0.003f), goldMat, 0f, false);

            // Montant central vertical de 4 cm entre les deux portes (légèrement en retrait de 2 mm)
            float midH = coreH;
            BuildKit.Box("Montant_Central", g, new Vector3(0f, yPlinth + plinthH + midH * 0.5f, -d * 0.5f + 0.008f),
                         new Vector3(0.04f, midH, 0.022f), paintMat, 0f, false);

            // Corniche en doucine de 3 cm tout le tour sous le plateau + fin liseré doré
            Mesh cyma = BuildMoldedFrame("Cabinet_Corniche_Doucine", w + 0.024f, d + 0.024f, corniceH, 0.014f);
            MeshObj("Corniche_Doucine", g, cyma, new Vector3(0f, yCornice, 0f), Vector3.zero, paintMat, false);
            BuildKit.Box("Lisere_Dore_SousPlateau_F", g, new Vector3(0f, yCornice - 0.003f, -d * 0.5f - 0.005f),
                         new Vector3(w + 0.016f, 0.006f, 0.004f), goldMat, 0f, false);
            BuildKit.Box("Lisere_Dore_SousPlateau_G", g, new Vector3(-w * 0.5f - 0.005f, yCornice - 0.003f, 0f),
                         new Vector3(0.004f, 0.006f, d + 0.014f), goldMat, 0f, false);
            BuildKit.Box("Lisere_Dore_SousPlateau_D", g, new Vector3(w * 0.5f + 0.005f, yCornice - 0.003f, 0f),
                         new Vector3(0.004f, 0.006f, d + 0.014f), goldMat, 0f, false);
        }

        // ================================================================== 3. PORTES À PANNEAUX + ROSACE + FERRURES
        static void BuildDoors(Transform parent, float w, float d, float yDoors, float doorsH,
                               Material paintMat, Material wearMat, Material goldMat, Material brassMat, System.Random rng)
        {
            var doors = BuildKit.Group("Doors", parent);
            var hw = BuildKit.Group("Hardware", parent);

            const float centerStile = 0.04f;
            const float gap = 0.003f;       // joint 3 mm
            const float frameW = 0.05f;     // montants/traverses 5 cm
            float doorW = (w - centerStile) * 0.5f - gap * 2f;
            float zFront = -d * 0.5f - 0.005f; // saillie 5 mm devant le caisson
            Material rosetteMat = DoorRosetteMat(rng);

            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "G" : "D";
                float cx = side * (centerStile * 0.5f + gap + doorW * 0.5f);
                float cy = yDoors + doorsH * 0.5f;
                var dg = BuildKit.Group("Porte_" + tag, doors, new Vector3(cx, cy, zFront));

                // Cadre extérieur (montants gauche/droite + traverses haut/bas de 5 cm)
                BuildKit.Box("Montant_G", dg, new Vector3(-doorW * 0.5f + frameW * 0.5f, 0f, 0f), new Vector3(frameW, doorsH, 0.018f), wearMat, 0f, false);
                BuildKit.Box("Montant_D", dg, new Vector3(doorW * 0.5f - frameW * 0.5f, 0f, 0f), new Vector3(frameW, doorsH, 0.018f), wearMat, 0f, false);
                BuildKit.Box("Traverse_H", dg, new Vector3(0f, doorsH * 0.5f - frameW * 0.5f, 0f), new Vector3(doorW - frameW * 2f, frameW, 0.018f), paintMat, 0f, false);
                BuildKit.Box("Traverse_B", dg, new Vector3(0f, -doorsH * 0.5f + frameW * 0.5f, 0f), new Vector3(doorW - frameW * 2f, frameW, 0.018f), paintMat, 0f, false);

                // Panneau central en retrait de 6 mm avec décor rosace 8 branches + moulure intérieure (+4 mm)
                float panW = doorW - frameW * 2f;
                float panH = doorsH - frameW * 2f;
                BuildKit.Box("Panneau_Fond", dg, new Vector3(0f, 0f, 0.006f), new Vector3(panW, panH, 0.012f), paintMat, 0f, false);
                BuildKit.Prim(PrimitiveType.Quad, "Panneau_Decor_Rosace", dg, new Vector3(0f, 0f, -0.001f),
                              new Vector3(panW * 0.92f, panH * 0.92f, 1f), rosetteMat, Vector3.zero, false);

                // Relief géométrique discret (+2 mm) d'étoile/rosace à 8 branches au centre du panneau
                float rSize = Mathf.Min(panW, panH) * 0.24f;
                BuildKit.Box("Rosace_Relief_A", dg, new Vector3(0f, 0f, -0.001f), new Vector3(rSize, rSize, 0.004f), goldMat, 0f, false);
                BuildKit.BoxE("Rosace_Relief_B", dg, new Vector3(0f, 0f, -0.001f), new Vector3(rSize, rSize, 0.004f), goldMat, new Vector3(0f, 0f, 45f), false);
                BuildKit.Cyl("Rosace_Coeur", dg, new Vector3(0f, 0f, -0.002f), rSize * 0.26f, 0.004f, brassMat, new Vector3(90f, 0f, 0f));

                // Cadre intérieur en relief de 4 mm + filet doré de 6 mm
                const float mThick = 0.012f;
                BuildKit.Box("Moulure_G", dg, new Vector3(-panW * 0.5f + mThick * 0.5f, 0f, -0.002f), new Vector3(mThick, panH, 0.010f), paintMat, 0f, false);
                BuildKit.Box("Moulure_D", dg, new Vector3(panW * 0.5f - mThick * 0.5f, 0f, -0.002f), new Vector3(mThick, panH, 0.010f), paintMat, 0f, false);
                BuildKit.Box("Moulure_H", dg, new Vector3(0f, panH * 0.5f - mThick * 0.5f, -0.002f), new Vector3(panW, mThick, 0.010f), paintMat, 0f, false);
                BuildKit.Box("Moulure_B", dg, new Vector3(0f, -panH * 0.5f + mThick * 0.5f, -0.002f), new Vector3(panW, mThick, 0.010f), paintMat, 0f, false);

                const float gw = 0.006f;
                BuildKit.Box("Filet_Dore_G", dg, new Vector3(-panW * 0.5f - 0.005f, 0f, -0.0095f), new Vector3(gw, panH + 0.012f, 0.002f), goldMat, 0f, false);
                BuildKit.Box("Filet_Dore_D", dg, new Vector3(panW * 0.5f + 0.005f, 0f, -0.0095f), new Vector3(gw, panH + 0.012f, 0.002f), goldMat, 0f, false);
                BuildKit.Box("Filet_Dore_H", dg, new Vector3(0f, panH * 0.5f + 0.005f, -0.0095f), new Vector3(panW + 0.018f, gw, 0.002f), goldMat, 0f, false);
                BuildKit.Box("Filet_Dore_B", dg, new Vector3(0f, -panH * 0.5f - 0.005f, -0.0095f), new Vector3(panW + 0.018f, gw, 0.002f), goldMat, 0f, false);

                // Clous bombés en laiton aux 4 coins de la porte, posés sur le bois (z = -0,009)
                for (int kx = -1; kx <= 1; kx += 2)
                    for (int ky = -1; ky <= 1; ky += 2)
                        BuildKit.Sph("Clou_Coin_" + tag, hw,
                                     new Vector3(cx + kx * (doorW * 0.5f - 0.025f), cy + ky * (doorsH * 0.5f - 0.025f), zFront - 0.009f),
                                     new Vector3(0.014f, 0.014f, 0.008f), brassMat);

                // Poignée en laiton ciselé (platine + anneau tombant) côté montant central
                float hx = cx - side * (doorW * 0.5f - 0.026f);
                float hy = cy + 0.05f;
                BuildKit.Cyl("Platine_Porte_" + tag, hw, new Vector3(hx, hy, zFront - 0.010f), 0.016f, 0.004f, brassMat, new Vector3(90f, 0f, 0f));
                BuildKit.Sph("Bouton_Porte_" + tag, hw, new Vector3(hx, hy, zFront - 0.017f), new Vector3(0.016f, 0.016f, 0.014f), brassMat);
                Mesh ring = BuildTorus("Cabinet_Anneau_Laiton", 0.016f, 0.0032f, 24, 10);
                MeshObj("Anneau_Porte_" + tag, hw, ring, new Vector3(hx, hy - 0.016f, zFront - 0.016f), Vector3.zero, brassMat, false);

                // Paumelles laiton sur le bord extérieur
                for (int h = -1; h <= 1; h += 2)
                    BuildKit.Cyl("Charniere_" + tag, hw, new Vector3(cx + side * (doorW * 0.5f), cy + h * (doorsH * 0.36f), zFront),
                                 0.005f, 0.042f, brassMat);
            }
        }

        // ================================================================== 4. TIROIRS MOULURÉS + ÉCUSSONS SERRURE
        static void BuildDrawers(Transform parent, float w, float d, float yDrawers, float drawerH,
                                 Material paintMat, Material wearMat, Material goldMat, Material brassMat)
        {
            var g = BuildKit.Group("Drawers", parent);
            var hw = BuildKit.Group("Drawer_Hardware", parent);

            const float centerStile = 0.04f;
            const float gap = 0.003f;
            float drW = (w - centerStile) * 0.5f - gap * 2f;
            float zFront = -d * 0.5f - 0.005f;

            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "G" : "D";
                float cx = side * (centerStile * 0.5f + gap + drW * 0.5f);
                float cy = yDrawers + drawerH * 0.5f;
                var dg = BuildKit.Group("Tiroir_" + tag, g, new Vector3(cx, cy, zFront));

                BuildKit.Box("Facade", dg, Vector3.zero, new Vector3(drW, drawerH, 0.016f), wearMat, 0f, false);
                BuildKit.Box("Moulure_Int", dg, new Vector3(0f, 0f, -0.0085f), new Vector3(drW - 0.036f, drawerH - 0.034f, 0.004f), paintMat, 0f, false);
                // Fin cadre doré sur la façade du tiroir
                BuildKit.Box("Filet_H", dg, new Vector3(0f, (drawerH - 0.026f) * 0.5f, -0.010f), new Vector3(drW - 0.026f, 0.004f, 0.002f), goldMat, 0f, false);
                BuildKit.Box("Filet_B", dg, new Vector3(0f, -(drawerH - 0.026f) * 0.5f, -0.010f), new Vector3(drW - 0.026f, 0.004f, 0.002f), goldMat, 0f, false);

                // Bouton laiton tourné + écusson de serrure juste en dessous
                BuildKit.Cyl("Platine_Tiroir_" + tag, hw, new Vector3(cx, cy + 0.010f, zFront - 0.011f), 0.013f, 0.004f, brassMat, new Vector3(90f, 0f, 0f));
                BuildKit.Sph("Bouton_Tiroir_" + tag, hw, new Vector3(cx, cy + 0.010f, zFront - 0.021f), new Vector3(0.022f, 0.022f, 0.018f), brassMat);

                // Petit écusson laiton avec fente de serrure sombre dessous
                BuildKit.Box("Ecusson_Serrure_" + tag, hw, new Vector3(cx, cy - 0.022f, zFront - 0.011f), new Vector3(0.016f, 0.024f, 0.003f), brassMat, 0f, false);
                BuildKit.Box("Trou_Serrure_" + tag, hw, new Vector3(cx, cy - 0.022f, zFront - 0.0126f), new Vector3(0.0035f, 0.012f, 0.002f), PalEtage2.Noir, 0f, false);
            }
        }

        // ================================================================== 5. PLATEAU MOULURÉ À COINS ARRONDIS
        static void BuildTop(Transform parent, float w, float d, float yTop, float topH,
                             Material topMat, Material woodMat, Material goldMat)
        {
            var g = BuildKit.Group("Top", parent);
            float tw = w + 0.04f; // déborde de 2 cm de chaque côté
            float td = d + 0.04f; // déborde de 2 cm avant/arrière
            Mesh slab = BuildMoldedTopMesh("Cabinet_Plateau_Marbre", tw, td, topH, 0.010f);
            MeshObj("Plateau_Marbre", g, slab, new Vector3(0f, yTop, 0f), Vector3.zero, topMat, true);

            // Rebord / sous-chant bois peint de 6 mm juste sous le marbre
            BuildKit.Box("Rebord_Bois_Sous_Marbre", g, new Vector3(0f, yTop - 0.003f, 0f),
                         new Vector3(w + 0.026f, 0.008f, d + 0.026f), woodMat, 0f, false);
            BuildKit.Box("Rebord_Dore_Plateau", g, new Vector3(0f, yTop + 0.002f, -td * 0.5f + 0.001f),
                         new Vector3(tw - 0.02f, 0.004f, 0.003f), goldMat, 0f, false);
        }

        // ================================================================== 6. COMPOSITION D'OBJETS ARTISANAUX SUR LE PLATEAU
        static void BuildProps(Transform parent, float w, float d, float topY, Material brassMat, Material aoMat, System.Random rng)
        {
            var props = BuildKit.Group("Props", parent);
            Material emeraldMat = EmeraldGlazeMat(rng);
            Material plateMat = BlueCreamCeramicMat(rng);
            Material trayMat = ChiseledBrassMat(rng);
            Material glassMat = ClearGlassMat();
            Material teaMat = MatColor("Z2_Buffet_The_Ambre", new Color(0.72f, 0.36f, 0.08f, 0.72f), 0.90f);
            Material silverMat = MatColor("Z2_Buffet_Metal_Argente", new Color(0.86f, 0.87f, 0.89f), 0.82f, 0.55f);
            Material woodMat = PalEtage2.BoisSombre;
            Material oliveMat = MatColor("Z2_Buffet_Olivier", new Color(0.28f, 0.38f, 0.24f), 0.15f);

            // 1) Grand vase vert émeraude à gauche (profil Lathe 64 segments, anneau d'appui au sol + bande dorée sur l'épaule)
            var vaseG = BuildKit.Group("Vase", props, new Vector3(-0.46f, topY, 0.045f), new Vector3(0f, -11f, 0f));
            var vaseProf = new[]
            {
                new Vector2(0.000f, 0.002f),
                new Vector2(0.056f, 0.000f), // anneau d'appui touche exactement y = 0
                new Vector2(0.064f, 0.012f),
                new Vector2(0.058f, 0.032f),
                new Vector2(0.118f, 0.095f),
                new Vector2(0.138f, 0.155f),
                new Vector2(0.112f, 0.215f),
                new Vector2(0.044f, 0.252f),
                new Vector2(0.042f, 0.295f),
                new Vector2(0.068f, 0.334f),
                new Vector2(0.072f, 0.342f),
                new Vector2(0.062f, 0.342f),
                new Vector2(0.038f, 0.295f),
                new Vector2(0.000f, 0.245f),
            };
            MeshObj("Vase_Emeraude", vaseG, BuildLathe("Cabinet_Vase_Lathe", vaseProf, LatheSegs), Vector3.zero, Vector3.zero, emeraldMat, false);
            BuildKit.Cyl("Bande_Doree_Epaule", vaseG, new Vector3(0f, 0.216f, 0f), 0.111f, 0.010f, brassMat);
            ContactQuad(vaseG, "Ombre_Vase", new Vector3(0f, 0.0006f, 0f), 0.22f, 0.22f, aoMat);

            // 2) Assiette décorative bleu & crème posée debout sur petit chevalet en bois (arrière droite-centre)
            var plateG = BuildKit.Group("Plate", props, new Vector3(0.24f, topY, 0.145f), new Vector3(0f, -13f, 0f));
            // Petit chevalet bois touchant le plateau
            BuildKit.BoxE("Chevalet_Pied_G", plateG, new Vector3(-0.05f, 0.075f, 0.02f), new Vector3(0.014f, 0.15f, 0.014f), woodMat, new Vector3(14f, 0f, 8f), false);
            BuildKit.BoxE("Chevalet_Pied_D", plateG, new Vector3(0.05f, 0.075f, 0.02f), new Vector3(0.014f, 0.15f, 0.014f), woodMat, new Vector3(14f, 0f, -8f), false);
            BuildKit.Box("Chevalet_Support", plateG, new Vector3(0f, 0.022f, -0.025f), new Vector3(0.11f, 0.012f, 0.035f), woodMat, 0f, false);
            Mesh plateMesh = BuildScallopedPlate("Cabinet_Assiette_Bleue", 0.125f, 48);
            MeshObj("Assiette_Ceramique", plateG, plateMesh, new Vector3(0f, 0.128f, -0.018f), new Vector3(74f, 0f, 0f), plateMat, false);
            ContactQuad(plateG, "Ombre_Assiette", new Vector3(0f, 0.0006f, 0f), 0.22f, 0.14f, aoMat);

            // 3) Plateau ciselé de 25 cm au centre-droit + verre à thé tunisien + petite théière
            var trayG = BuildKit.Group("Tray", props, new Vector3(0.05f, topY, -0.045f), new Vector3(0f, 9f, 0f));
            Mesh trayMesh = BuildScallopedTray("Cabinet_Plateau_Cisele", 0.125f, 48);
            MeshObj("Plateau_Cisele", trayG, trayMesh, Vector3.zero, Vector3.zero, trayMat, false);
            ContactQuad(trayG, "Ombre_Plateau", new Vector3(0f, 0.0006f, 0f), 0.27f, 0.27f, aoMat);

            // Petit verre à thé transparent sur le plateau
            var teaGlassProf = new[]
            {
                new Vector2(0.000f, 0.000f),
                new Vector2(0.020f, 0.000f),
                new Vector2(0.024f, 0.032f),
                new Vector2(0.028f, 0.072f),
                new Vector2(0.026f, 0.073f),
                new Vector2(0.022f, 0.032f),
                new Vector2(0.016f, 0.006f),
                new Vector2(0.000f, 0.006f),
            };
            MeshObj("Verre_The", trayG, BuildLathe("Cabinet_Verre_The", teaGlassProf, 32), new Vector3(-0.048f, 0.006f, -0.022f), Vector3.zero, glassMat, false);
            BuildKit.Cyl("The_Liquide", trayG, new Vector3(-0.048f, 0.034f, -0.022f), 0.021f, 0.042f, teaMat);
            BuildKit.Cyl("Filet_Or_Verre", trayG, new Vector3(-0.048f, 0.072f, -0.022f), 0.0272f, 0.003f, brassMat);

            // Petite théière argentée sur le plateau
            var potPos = new Vector3(0.036f, 0.006f, 0.018f);
            var potProf = new[]
            {
                new Vector2(0.000f, 0.000f),
                new Vector2(0.028f, 0.000f),
                new Vector2(0.030f, 0.006f),
                new Vector2(0.052f, 0.042f),
                new Vector2(0.048f, 0.074f),
                new Vector2(0.026f, 0.095f),
                new Vector2(0.030f, 0.105f),
                new Vector2(0.020f, 0.115f),
                new Vector2(0.008f, 0.125f),
                new Vector2(0.000f, 0.130f),
            };
            var potG = BuildKit.Group("Theiere_Argent", trayG, potPos, new Vector3(0f, -28f, 0f));
            MeshObj("Theiere_Corps", potG, BuildLathe("Cabinet_Theiere", potProf, 36), Vector3.zero, Vector3.zero, silverMat, false);
            BuildKit.BoxE("Theiere_Bec", potG, new Vector3(0.052f, 0.068f, 0f), new Vector3(0.048f, 0.014f, 0.014f), silverMat, new Vector3(0f, 0f, 38f), false);
            BuildKit.BoxE("Theiere_Anse_H", potG, new Vector3(-0.048f, 0.080f, 0f), new Vector3(0.035f, 0.010f, 0.010f), silverMat, new Vector3(0f, 0f, 15f), false);
            BuildKit.BoxE("Theiere_Anse_B", potG, new Vector3(-0.054f, 0.048f, 0f), new Vector3(0.012f, 0.058f, 0.010f), silverMat, new Vector3(0f, 0f, -12f), false);

            // 4) Bol en céramique vert émeraude devant à gauche (profil Lathe réel à paroi fine et pied annulaire)
            var bowlG = BuildKit.Group("Bowl", props, new Vector3(-0.19f, topY, -0.095f), new Vector3(0f, 14f, 0f));
            var bowlProf = new[]
            {
                new Vector2(0.000f, 0.005f),
                new Vector2(0.034f, 0.000f), // anneau d'appui au sol
                new Vector2(0.038f, 0.008f),
                new Vector2(0.068f, 0.036f),
                new Vector2(0.082f, 0.068f),
                new Vector2(0.077f, 0.070f),
                new Vector2(0.062f, 0.038f),
                new Vector2(0.030f, 0.014f),
                new Vector2(0.000f, 0.012f),
            };
            MeshObj("Bol_Ceramique_Vert", bowlG, BuildLathe("Cabinet_Bol_Vert", bowlProf, 48), Vector3.zero, Vector3.zero, emeraldMat, false);
            ContactQuad(bowlG, "Ombre_Bol", new Vector3(0f, 0.0006f, 0f), 0.16f, 0.16f, aoMat);

            // 5) Bocal / bougeoir en verre à couvercle bois + petit soliflore à branche d'olivier à droite
            var candleG = BuildKit.Group("Candle", props, new Vector3(0.50f, topY, -0.055f), new Vector3(0f, -8f, 0f));
            var jarProf = new[]
            {
                new Vector2(0.000f, 0.000f),
                new Vector2(0.038f, 0.000f),
                new Vector2(0.042f, 0.014f),
                new Vector2(0.042f, 0.092f),
                new Vector2(0.036f, 0.098f),
                new Vector2(0.033f, 0.098f),
                new Vector2(0.036f, 0.012f),
                new Vector2(0.000f, 0.010f),
            };
            MeshObj("Bocal_Verre", candleG, BuildLathe("Cabinet_Bocal_Verre", jarProf, 36), Vector3.zero, Vector3.zero, glassMat, false);
            BuildKit.Cyl("Cire_Bougie", candleG, new Vector3(0f, 0.048f, 0f), 0.033f, 0.072f, PalEtage2.Chaux);
            BuildKit.Cyl("Couvercle_Bois", candleG, new Vector3(0f, 0.104f, 0f), 0.040f, 0.014f, woodMat);
            BuildKit.Sph("Bouton_Couvercle", candleG, new Vector3(0f, 0.116f, 0f), new Vector3(0.018f, 0.014f, 0.018f), woodMat);
            ContactQuad(candleG, "Ombre_Bougie", new Vector3(0f, 0.0006f, 0f), 0.12f, 0.12f, aoMat);

            // Petit vase soliflore avec branche d'olivier (équilibre triangulaire à droite-arrière)
            var twigG = BuildKit.Group("Branche_Olivier", props, new Vector3(0.45f, topY, 0.11f), new Vector3(0f, 12f, 0f));
            var budProf = new[]
            {
                new Vector2(0.000f, 0.000f),
                new Vector2(0.022f, 0.000f),
                new Vector2(0.036f, 0.045f),
                new Vector2(0.018f, 0.095f),
                new Vector2(0.023f, 0.115f),
                new Vector2(0.014f, 0.115f),
                new Vector2(0.000f, 0.045f),
            };
            MeshObj("Soliflore_Creme", twigG, BuildLathe("Cabinet_Soliflore", budProf, 32), Vector3.zero, Vector3.zero, plateMat, false);
            BuildKit.Cyl("Tige_Olivier", twigG, new Vector3(0.01f, 0.16f, 0f), 0.003f, 0.14f, woodMat, new Vector3(6f, 0f, -14f));
            for (int f = 0; f < 5; f++)
                BuildKit.Sph("Feuille_" + f, twigG, new Vector3(0.012f + (f % 2 == 0 ? 0.016f : -0.012f), 0.15f + f * 0.022f, (f % 3 - 1) * 0.010f),
                             new Vector3(0.024f, 0.008f, 0.011f), oliveMat);
            ContactQuad(twigG, "Ombre_Soliflore", new Vector3(0f, 0.0006f, 0f), 0.10f, 0.10f, aoMat);
        }

        // ================================================================== GÉNÉRATION DE MAILLAGES
        static Mesh BuildLathe(string name, Vector2[] profile, int segs)
        {
            var mb = new MB();
            int nPts = profile.Length;
            var norms2D = new Vector2[nPts];
            for (int i = 0; i < nPts; i++)
            {
                Vector2 prev = profile[Mathf.Max(0, i - 1)];
                Vector2 next = profile[Mathf.Min(nPts - 1, i + 1)];
                Vector2 tang = (next - prev);
                Vector2 n2 = tang.sqrMagnitude > 1e-8f ? new Vector2(tang.y, -tang.x).normalized : Vector2.right;
                norms2D[i] = n2;
            }

            for (int i = 0; i < nPts - 1; i++)
            {
                float r0 = profile[i].x, y0 = profile[i].y;
                float r1 = profile[i + 1].x, y1 = profile[i + 1].y;
                float v0 = i / (float)(nPts - 1), v1 = (i + 1) / (float)(nPts - 1);

                for (int s = 0; s < segs; s++)
                {
                    float a0 = s / (float)segs * Mathf.PI * 2f;
                    float a1 = (s + 1) / (float)segs * Mathf.PI * 2f;
                    float c0 = Mathf.Cos(a0), s0 = Mathf.Sin(a0);
                    float c1 = Mathf.Cos(a1), s1 = Mathf.Sin(a1);

                    Vector3 p00 = new Vector3(r0 * c0, y0, r0 * s0);
                    Vector3 p10 = new Vector3(r0 * c1, y0, r0 * s1);
                    Vector3 p11 = new Vector3(r1 * c1, y1, r1 * s1);
                    Vector3 p01 = new Vector3(r1 * c0, y1, r1 * s0);

                    Vector3 n00 = new Vector3(norms2D[i].x * c0, norms2D[i].y, norms2D[i].x * s0);
                    Vector3 n10 = new Vector3(norms2D[i].x * c1, norms2D[i].y, norms2D[i].x * s1);
                    Vector3 n11 = new Vector3(norms2D[i + 1].x * c1, norms2D[i + 1].y, norms2D[i + 1].x * s1);
                    Vector3 n01 = new Vector3(norms2D[i + 1].x * c0, norms2D[i + 1].y, norms2D[i + 1].x * s0);

                    float u0 = s / (float)segs, u1 = (s + 1) / (float)segs;
                    mb.Quad(p00, p01, p11, p10, new Vector2(u0, v0), new Vector2(u0, v1), new Vector2(u1, v1), new Vector2(u1, v0),
                            n00, n01, n11, n10);
                }
            }
            return mb.ToMesh(name);
        }

        static Mesh BuildMoldedTopMesh(string name, float w, float d, float h, float cornerR)
        {
            var mb = new MB();
            // Profil de chant mouluré (quart-de-rond + filet + congé + chanfrein 5 mm)
            var rim = new[]
            {
                new Vector2(0.000f, 0.000f),
                new Vector2(0.008f, 0.006f),
                new Vector2(0.011f, 0.014f),
                new Vector2(0.007f, 0.020f),
                new Vector2(0.013f, 0.028f),
                new Vector2(0.012f, 0.035f),
                new Vector2(0.007f, h),
            };
            float hx = w * 0.5f - cornerR - 0.013f;
            float hz = d * 0.5f - cornerR - 0.013f;
            var ring = RoundedRectRing(hx, hz, cornerR, 4);
            int m = ring.Count;

            for (int s = 0; s < m; s++)
            {
                var (p0, out0) = ring[s];
                var (p1, out1) = ring[(s + 1) % m];
                for (int r = 0; r < rim.Length - 1; r++)
                {
                    Vector3 a = new Vector3(p0.x + out0.x * rim[r].x, rim[r].y, p0.y + out0.y * rim[r].x);
                    Vector3 b = new Vector3(p0.x + out0.x * rim[r + 1].x, rim[r + 1].y, p0.y + out0.y * rim[r + 1].x);
                    Vector3 c = new Vector3(p1.x + out1.x * rim[r + 1].x, rim[r + 1].y, p1.y + out1.y * rim[r + 1].x);
                    Vector3 dd = new Vector3(p1.x + out1.x * rim[r].x, rim[r].y, p1.y + out1.y * rim[r].x);
                    mb.FlatQuad(a, b, c, dd, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                }
                // Capuchons supérieur et inférieur
                Vector3 top0 = new Vector3(p0.x + out0.x * rim[rim.Length - 1].x, h, p0.y + out0.y * rim[rim.Length - 1].x);
                Vector3 top1 = new Vector3(p1.x + out1.x * rim[rim.Length - 1].x, h, p1.y + out1.y * rim[rim.Length - 1].x);
                mb.Tri(new Vector3(0f, h, 0f), top0, top1, new Vector2(0.5f, 0.5f),
                       new Vector2(top0.x / w + 0.5f, top0.z / d + 0.5f), new Vector2(top1.x / w + 0.5f, top1.z / d + 0.5f), Vector3.up);
                Vector3 bot0 = new Vector3(p0.x, 0f, p0.y);
                Vector3 bot1 = new Vector3(p1.x, 0f, p1.y);
                mb.Tri(Vector3.zero, bot1, bot0, Vector2.zero, Vector2.one, Vector2.right, Vector3.down);
            }
            return mb.ToMesh(name);
        }

        static Mesh BuildMoldedFrame(string name, float w, float d, float h, float flare)
        {
            var mb = new MB();
            var prof = new[]
            {
                new Vector2(0.000f, 0.000f),
                new Vector2(flare * 0.4f, h * 0.35f),
                new Vector2(flare * 0.7f, h * 0.65f),
                new Vector2(flare, h),
            };
            float hx = w * 0.5f - flare;
            float hz = d * 0.5f - flare;
            var ring = RoundedRectRing(hx, hz, 0.005f, 2);
            int m = ring.Count;
            for (int s = 0; s < m; s++)
            {
                var (p0, out0) = ring[s];
                var (p1, out1) = ring[(s + 1) % m];
                for (int r = 0; r < prof.Length - 1; r++)
                {
                    Vector3 a = new Vector3(p0.x + out0.x * prof[r].x, prof[r].y, p0.y + out0.y * prof[r].x);
                    Vector3 b = new Vector3(p0.x + out0.x * prof[r + 1].x, prof[r + 1].y, p0.y + out0.y * prof[r + 1].x);
                    Vector3 c = new Vector3(p1.x + out1.x * prof[r + 1].x, prof[r + 1].y, p1.y + out1.y * prof[r + 1].x);
                    Vector3 dd = new Vector3(p1.x + out1.x * prof[r].x, prof[r].y, p1.y + out1.y * prof[r].x);
                    mb.FlatQuad(a, b, c, dd, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
                }
            }
            return mb.ToMesh(name);
        }

        static List<(Vector2 pos, Vector2 outDir)> RoundedRectRing(float hx, float hz, float r, int arcSegs)
        {
            var pts = new List<(Vector2, Vector2)>();
            Vector2[] centers = { new Vector2(hx, hz), new Vector2(-hx, hz), new Vector2(-hx, -hz), new Vector2(hx, -hz) };
            float[] aStart = { 0f, Mathf.PI * 0.5f, Mathf.PI, Mathf.PI * 1.5f };
            for (int c = 0; c < 4; c++)
                for (int k = 0; k <= arcSegs; k++)
                {
                    float a = aStart[c] + (k / (float)arcSegs) * Mathf.PI * 0.5f;
                    Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    pts.Add((centers[c] + dir * r, dir));
                }
            return pts;
        }

        static Mesh BuildTorus(string name, float majorR, float minorR, int majSegs, int minSegs)
        {
            var mb = new MB();
            for (int i = 0; i < majSegs; i++)
            {
                float a0 = i / (float)majSegs * Mathf.PI * 2f;
                float a1 = (i + 1) / (float)majSegs * Mathf.PI * 2f;
                for (int j = 0; j < minSegs; j++)
                {
                    float b0 = j / (float)minSegs * Mathf.PI * 2f;
                    float b1 = (j + 1) / (float)minSegs * Mathf.PI * 2f;
                    Vector3 p00 = TorusPt(majorR, minorR, a0, b0, out Vector3 n00);
                    Vector3 p10 = TorusPt(majorR, minorR, a1, b0, out Vector3 n10);
                    Vector3 p11 = TorusPt(majorR, minorR, a1, b1, out Vector3 n11);
                    Vector3 p01 = TorusPt(majorR, minorR, a0, b1, out Vector3 n01);
                    mb.Quad(p00, p01, p11, p10, Vector2.zero, Vector2.up, Vector2.one, Vector2.right, n00, n01, n11, n10);
                }
            }
            return mb.ToMesh(name);
        }

        static Vector3 TorusPt(float R, float r, float a, float b, out Vector3 n)
        {
            float ca = Mathf.Cos(a), sa = Mathf.Sin(a), cb = Mathf.Cos(b), sb = Mathf.Sin(b);
            n = new Vector3(ca * cb, sa * cb, sb);
            return new Vector3((R + r * cb) * ca, (R + r * cb) * sa, r * sb);
        }

        static Mesh BuildScallopedPlate(string name, float radius, int segs)
        {
            var mb = new MB();
            for (int s = 0; s < segs; s++)
            {
                float a0 = s / (float)segs * Mathf.PI * 2f;
                float a1 = (s + 1) / (float)segs * Mathf.PI * 2f;
                float r0 = radius * (1f + 0.04f * Mathf.Sin(12f * a0));
                float r1 = radius * (1f + 0.04f * Mathf.Sin(12f * a1));
                float ri0 = radius * 0.68f, ri1 = radius * 0.68f;
                Vector3 c = new Vector3(0f, 0.008f, 0f);
                Vector3 m0 = new Vector3(ri0 * Mathf.Cos(a0), 0.008f, ri0 * Mathf.Sin(a0));
                Vector3 m1 = new Vector3(ri1 * Mathf.Cos(a1), 0.008f, ri1 * Mathf.Sin(a1));
                Vector3 o0 = new Vector3(r0 * Mathf.Cos(a0), 0.026f, r0 * Mathf.Sin(a0));
                Vector3 o1 = new Vector3(r1 * Mathf.Cos(a1), 0.026f, r1 * Mathf.Sin(a1));
                mb.Tri(c, m0, m1, new Vector2(0.5f, 0.5f),
                       new Vector2(0.5f + 0.34f * Mathf.Cos(a0), 0.5f + 0.34f * Mathf.Sin(a0)),
                       new Vector2(0.5f + 0.34f * Mathf.Cos(a1), 0.5f + 0.34f * Mathf.Sin(a1)), Vector3.up);
                mb.FlatQuad(m0, o0, o1, m1,
                            new Vector2(0.5f + 0.34f * Mathf.Cos(a0), 0.5f + 0.34f * Mathf.Sin(a0)),
                            new Vector2(0.5f + 0.48f * Mathf.Cos(a0), 0.5f + 0.48f * Mathf.Sin(a0)),
                            new Vector2(0.5f + 0.48f * Mathf.Cos(a1), 0.5f + 0.48f * Mathf.Sin(a1)),
                            new Vector2(0.5f + 0.34f * Mathf.Cos(a1), 0.5f + 0.34f * Mathf.Sin(a1)));
            }
            return mb.ToMesh(name);
        }

        static Mesh BuildScallopedTray(string name, float radius, int segs)
        {
            var mb = new MB();
            for (int s = 0; s < segs; s++)
            {
                float a0 = s / (float)segs * Mathf.PI * 2f;
                float a1 = (s + 1) / (float)segs * Mathf.PI * 2f;
                float r0 = radius * (1f + 0.035f * Mathf.Sin(16f * a0));
                float r1 = radius * (1f + 0.035f * Mathf.Sin(16f * a1));
                float ri = radius * 0.88f;
                Vector3 c = new Vector3(0f, 0.006f, 0f);
                Vector3 m0 = new Vector3(ri * Mathf.Cos(a0), 0.006f, ri * Mathf.Sin(a0));
                Vector3 m1 = new Vector3(ri * Mathf.Cos(a1), 0.006f, ri * Mathf.Sin(a1));
                Vector3 o0 = new Vector3(r0 * Mathf.Cos(a0), 0.016f, r0 * Mathf.Sin(a0));
                Vector3 o1 = new Vector3(r1 * Mathf.Cos(a1), 0.016f, r1 * Mathf.Sin(a1));
                mb.Tri(c, m0, m1, new Vector2(0.5f, 0.5f),
                       new Vector2(0.5f + 0.44f * Mathf.Cos(a0), 0.5f + 0.44f * Mathf.Sin(a0)),
                       new Vector2(0.5f + 0.44f * Mathf.Cos(a1), 0.5f + 0.44f * Mathf.Sin(a1)), Vector3.up);
                mb.FlatQuad(m0, o0, o1, m1,
                            new Vector2(0.5f + 0.44f * Mathf.Cos(a0), 0.5f + 0.44f * Mathf.Sin(a0)),
                            new Vector2(0.5f + 0.50f * Mathf.Cos(a0), 0.5f + 0.50f * Mathf.Sin(a0)),
                            new Vector2(0.5f + 0.50f * Mathf.Cos(a1), 0.5f + 0.50f * Mathf.Sin(a1)),
                            new Vector2(0.5f + 0.44f * Mathf.Cos(a1), 0.5f + 0.44f * Mathf.Sin(a1)));
            }
            return mb.ToMesh(name);
        }

        static GameObject MeshObj(string name, Transform parent, Mesh mesh, Vector3 pos, Vector3 euler, Material mat, bool collider)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = euler;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            if (collider) go.AddComponent<MeshCollider>().sharedMesh = mesh;
            go.isStatic = true;
            return go;
        }

        static void ContactQuad(Transform parent, string name, Vector3 pos, float sx, float sz, Material aoMat)
            => BuildKit.Prim(PrimitiveType.Quad, name, parent, pos, new Vector3(sx, sz, 1f), aoMat, new Vector3(90f, 0f, 0f), false);

        // ================================================================== MATÉRIAUX & TEXTURES PROCÉDURALES
        static Material MatColor(string name, Color col, float smooth, float metallic = 0f)
        {
            if (mats.TryGetValue(name, out var m) && m != null) return m;
            m = BuildKit.Mat(name, col, smooth, metallic);
            mats[name] = m;
            return m;
        }

        static Material PaintMat(Color baseCol, int seed)
        {
            string key = "Z2_Buffet_Bordeaux_" + seed;
            if (mats.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = BuildKit.TexMat(key, () => TexBurgundyWood(baseCol, false, seed), Vector2.one, 0.35f, Color.white);
            ApplyNormal(m, key + "_N", () => TexWoodNormal(seed), 0.35f);
            mats[key] = m;
            return m;
        }

        static Material PaintWearMat(Color baseCol, int seed)
        {
            string key = "Z2_Buffet_Bordeaux_Usure_" + seed;
            if (mats.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = BuildKit.TexMat(key, () => TexBurgundyWood(baseCol, true, seed), Vector2.one, 0.38f, Color.white);
            ApplyNormal(m, key + "_N", () => TexWoodNormal(seed), 0.35f);
            mats[key] = m;
            return m;
        }

        static Material MarbleTopMat(int seed)
        {
            string key = "Z2_Buffet_Marbre_Creme_" + seed;
            if (mats.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = BuildKit.TexMat(key, () => TexCreamMarble(seed), Vector2.one, 0.78f, Color.white);
            mats[key] = m;
            return m;
        }

        static Material BrassMat() => MatColor("Z2_Buffet_Laiton_Patine", new Color(0.722f, 0.573f, 0.227f), 0.60f, 0.90f);
        static Material GoldPatinaMat() => MatColor("Z2_Buffet_Or_Patine", new Color(0.68f, 0.53f, 0.21f), 0.45f, 0.65f);

        static Material DoorRosetteMat(System.Random rng)
        {
            int s = rng.Next(1000);
            string key = "Z2_Buffet_Rosace_Porte_" + s;
            if (mats.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = BuildKit.TexMat(key, () => TexDoorRosette(s), Vector2.one, 0.38f, Color.white);
            mats[key] = m;
            return m;
        }

        static Material EmeraldGlazeMat(System.Random rng)
        {
            int s = rng.Next(1000);
            string key = "Z2_Buffet_Email_Emeraude_" + s;
            if (mats.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = BuildKit.TexMat(key, () => TexEmeraldGlaze(s), Vector2.one, 0.90f, Color.white);
            mats[key] = m;
            return m;
        }

        static Material BlueCreamCeramicMat(System.Random rng)
        {
            int s = rng.Next(1000);
            string key = "Z2_Buffet_Assiette_Cobalt_" + s;
            if (mats.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = BuildKit.TexMat(key, () => TexCobaltPlate(s), Vector2.one, 0.84f, Color.white);
            mats[key] = m;
            return m;
        }

        static Material ChiseledBrassMat(System.Random rng)
        {
            int s = rng.Next(1000);
            string key = "Z2_Buffet_Plateau_Cisele_" + s;
            if (mats.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = BuildKit.TexMat(key, () => TexChiseledTray(s), Vector2.one, 0.58f, Color.white, 0f, 0.58f);
            mats[key] = m;
            return m;
        }

        static Material ClearGlassMat()
        {
            if (mats.TryGetValue("Z2_Buffet_Verre_Clair", out var cached) && cached != null) return cached;
            var m = BuildKit.Mat("Z2_Buffet_Verre_Clair", new Color(0.88f, 0.95f, 0.96f, 0.24f), 0.96f);
            m.SetFloat("_Surface", 1f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            mats["Z2_Buffet_Verre_Clair"] = m;
            return m;
        }

        static Material ContactShadowMat()
        {
            if (mats.TryGetValue("Z2_Buffet_AO_Ombre", out var cached) && cached != null) return cached;
            var tex = BuildKit.ProcTexture("Tex_Buffet_AO_Ombre_v1", 64, 64, (u, v) =>
            {
                float d = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f)) * 2f;
                float a = Mathf.Clamp01(1f - Mathf.SmoothStep(0.15f, 1.0f, d)) * 0.34f;
                return new Color(0.05f, 0.03f, 0.03f, a);
            });
            var m = BuildKit.TexMat("Z2_Buffet_AO_Ombre", () => tex, Vector2.one, 0f, Color.white);
            m.SetFloat("_Surface", 1f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            mats["Z2_Buffet_AO_Ombre"] = m;
            return m;
        }

        static void ApplyNormal(Material m, string texName, System.Func<Texture2D> fn, float bumpScale)
        {
            var t = fn();
            string path = AssetDatabase.GetAssetPath(t);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null && imp.textureType != TextureImporterType.NormalMap)
            {
                imp.textureType = TextureImporterType.NormalMap;
                imp.SaveAndReimport();
                t = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }
            m.EnableKeyword("_NORMALMAP");
            if (m.HasProperty("_BumpMap")) m.SetTexture("_BumpMap", t);
            if (m.HasProperty("_BumpScale")) m.SetFloat("_BumpScale", bumpScale);
        }

        // ------------------------------------------------------------------ TEXTURES PROCÉDURALES
        static Texture2D TexBurgundyWood(Color baseCol, bool edgeWear, int seed) =>
            BuildKit.ProcTexture($"Tex_Buffet_Bordeaux_{(edgeWear ? "U" : "N")}_{seed}", 160, 160, (u, v) =>
            {
                float grain = Mathf.PerlinNoise(u * 28f + seed, v * 4f) * 0.09f - 0.045f;
                float patch = (Mathf.PerlinNoise(u * 4.5f, v * 4.5f) - 0.5f) * 0.08f;
                Color dark = new Color(0.290f, 0.090f, 0.133f);   // #4A1722
                Color light = new Color(0.431f, 0.157f, 0.212f);  // #6E2836
                Color c = Color.Lerp(dark, light, Mathf.Clamp01(0.5f + grain * 4f + patch * 4f));
                c = Color.Lerp(c, baseCol, 0.35f);
                if (edgeWear)
                {
                    float edge = Mathf.Max(0f, 1f - Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v)) * 18f);
                    c = Color.Lerp(c, new Color(0.55f, 0.32f, 0.26f), edge * 0.28f);
                }
                return c;
            });

        static Texture2D TexWoodNormal(int seed) =>
            BuildKit.ProcTexture($"Tex_Buffet_Bois_N_{seed}", 128, 128, (u, v) =>
            {
                float h0 = Mathf.PerlinNoise(u * 34f + seed, v * 5f);
                float hx = Mathf.PerlinNoise((u + 0.01f) * 34f + seed, v * 5f);
                float hy = Mathf.PerlinNoise(u * 34f + seed, (v + 0.01f) * 5f);
                Vector3 n = new Vector3((h0 - hx) * 2.2f, (h0 - hy) * 2.2f, 1f).normalized;
                return new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            });

        static Texture2D TexCreamMarble(int seed) =>
            BuildKit.ProcTexture($"Tex_Buffet_Marbre_{seed}", 256, 256, (u, v) =>
            {
                Color cream = new Color(0.902f, 0.875f, 0.816f); // #E6DFD0
                float warp = Mathf.PerlinNoise(u * 4f + seed, v * 4f) * 0.45f;
                float vein = Mathf.Abs(Mathf.Sin((u * 3.5f + v * 2.2f + warp * 3.0f) * Mathf.PI));
                float fine = Mathf.Pow(1f - Mathf.Clamp01(vein), 9f);
                return Color.Lerp(cream, new Color(0.62f, 0.60f, 0.58f), fine * 0.55f);
            });

        static Texture2D TexDoorRosette(int seed) =>
            BuildKit.ProcTexture($"Tex_Buffet_Rosace_{seed}", 192, 192, (u, v) =>
            {
                Color bg = new Color(0.32f, 0.10f, 0.145f);
                Color gold = new Color(0.75f, 0.59f, 0.27f);
                float dx = u - 0.5f, dy = v - 0.5f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);
                float petals = 0.25f + 0.055f * Mathf.Cos(8f * ang);
                float inner = 0.12f + 0.025f * Mathf.Cos(8f * (ang + Mathf.PI / 8f));
                bool ringOuter = Mathf.Abs(r - petals) < 0.014f;
                bool ringInner = Mathf.Abs(r - inner) < 0.010f;
                bool border = Mathf.Abs(dx) > 0.44f || Mathf.Abs(dy) > 0.44f;
                if (ringOuter || ringInner || border) return gold;
                if (r < petals) return Color.Lerp(bg, new Color(0.42f, 0.15f, 0.20f), 0.45f);
                return bg;
            });

        static Texture2D TexEmeraldGlaze(int seed) =>
            BuildKit.ProcTexture($"Tex_Buffet_Emeraude_{seed}", 128, 128, (u, v) =>
            {
                Color deep = new Color(0.035f, 0.22f, 0.15f);
                Color mid = new Color(0.059f, 0.353f, 0.247f); // #0F5A3F
                Color c = Color.Lerp(deep, mid, Mathf.Clamp01(0.25f + v * 0.85f));
                float n = (Mathf.PerlinNoise(u * 10f + seed, v * 10f) - 0.5f) * 0.06f;
                if (v > 0.62f && v < 0.68f && Mathf.Sin(u * Mathf.PI * 16f) > 0.2f)
                    return new Color(0.76f, 0.60f, 0.24f);
                return new Color(Mathf.Clamp01(c.r + n), Mathf.Clamp01(c.g + n), Mathf.Clamp01(c.b + n), 1f);
            });

        static Texture2D TexCobaltPlate(int seed) =>
            BuildKit.ProcTexture($"Tex_Buffet_Cobalt_{seed}", 160, 160, (u, v) =>
            {
                Color cream = new Color(0.910f, 0.863f, 0.769f); // #E8DCC4
                Color cobalt = new Color(0.118f, 0.267f, 0.541f);
                float dx = u - 0.5f, dy = v - 0.5f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);
                bool ring1 = Mathf.Abs(r - 0.44f) < 0.015f;
                bool ring2 = Mathf.Abs(r - 0.30f) < 0.014f;
                bool star = Mathf.Abs(r - (0.14f + 0.035f * Mathf.Cos(8f * ang))) < 0.014f;
                bool dots = Mathf.Abs(r - 0.37f) < 0.018f && Mathf.Cos(16f * ang) > 0.6f;
                if (ring1 || ring2 || star || dots || r < 0.03f) return cobalt;
                return cream;
            });

        static Texture2D TexChiseledTray(int seed) =>
            BuildKit.ProcTexture($"Tex_Buffet_Cisele_{seed}", 160, 160, (u, v) =>
            {
                Color brass = new Color(0.76f, 0.60f, 0.26f);
                Color engraved = new Color(0.54f, 0.41f, 0.16f);
                float dx = u - 0.5f, dy = v - 0.5f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);
                bool pattern = Mathf.Abs(r - 0.42f) < 0.01f || Mathf.Abs(r - 0.24f) < 0.008f ||
                               (r < 0.38f && Mathf.Abs(Mathf.Sin(12f * ang)) < 0.10f);
                return pattern ? engraved : brass;
            });
    }
}
