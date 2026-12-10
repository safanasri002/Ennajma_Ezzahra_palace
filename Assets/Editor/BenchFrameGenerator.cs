using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Charpente bois de la banquette de la chambre bleue (scène 3).
    /// Noyer/acajou foncé à veinage procédural, pièces tournées et assemblages propres.
    /// Paramètres exposés : couleur de base, nombre de balustres (9-11), seed.
    /// </summary>
    public static class BenchFrameGenerator
    {
        // Bornes de teinte demandées : #4A2C1C -> #6B4430
        static readonly Color DarkWood = new Color(0.290f, 0.173f, 0.110f);
        static readonly Color LightWood = new Color(0.420f, 0.267f, 0.188f);

        // Repères de construction (repère local du groupe Banquette_Bois)
        const float LegX = 0.815f;
        const float FrontLegZ = -0.356f;
        const float RearLegZ = 0.345f;
        const float RailTop = 0.290f;
        const float RailH = 0.060f;
        const float RailY = RailTop - RailH * 0.5f;

        public static void Build(Transform parent, Color baseColor, int balusterCount = 10, int seed = 2025)
        {
            balusterCount = Mathf.Clamp(balusterCount, 9, 11);
            var rng = new System.Random(seed);
            var woodMats = WoodMaterials(baseColor, seed);
            var pegMat = PegMaterial(baseColor);
            var grooveMat = GrooveMaterial(baseColor);

            var frame = BuildKit.Group("Frame", parent);
            var legs = BuildKit.Group("Legs", frame);
            var rails = BuildKit.Group("Rails", frame);
            var arms = BuildKit.Group("Armrests", frame);
            var back = BuildKit.Group("Backrest", frame);

            // ---------------------------------------------------------- maillages partagés
            var legMesh = LegProfile("Banc_Pied_Mesh");
            var socleMesh = BevelBox("Banc_Socle_Mesh", new Vector3(0.060f, 0.062f, 0.060f), 0.003f, 4);
            GrainUV(socleMesh, 1);
            var columnMesh = ColumnProfile("Banc_Montant_Dos_Mesh");
            var postMesh = ArmPostProfile("Banc_Montant_Bras_Mesh");
            var balusterMesh = BalusterProfile("Banc_Balustre_Mesh");
            var brasMesh = OvalBar("Banc_Bras_Lisse_Mesh", 0.030f, 0.020f, 0.720f, 28);
            var voluteMesh = VoluteMesh("Banc_Bras_Volute_Mesh");
            var consoleMesh = ConsoleMesh("Banc_Bras_Console_Mesh");

            var railFbMesh = BevelBox("Banc_Traverse_FB_Mesh", new Vector3(1.570f, RailH, 0.040f), 0.005f, 4);
            GrainUV(railFbMesh, 0);
            var railSideMesh = BevelBox("Banc_Traverse_G_D_Mesh", new Vector3(0.040f, RailH, 0.641f), 0.005f, 4);
            GrainUV(railSideMesh, 2);
            var railCenterMesh = BevelBox("Banc_Traverse_Centrale_Mesh", new Vector3(1.610f, RailH, 0.040f), 0.005f, 4);
            GrainUV(railCenterMesh, 0);
            var sommierMesh = BevelBox("Banc_Sommier_Mesh", new Vector3(1.580f, 0.030f, 0.690f), 0.005f, 4);
            GrainUV(sommierMesh, 0);
            var highRailMesh = BevelBox("Banc_Dossier_Haut_Mesh", new Vector3(1.700f, 0.045f, 0.050f), 0.012f, 6);
            GrainUV(highRailMesh, 0);
            var lowRailMesh = BevelBox("Banc_Dossier_Bas_Mesh", new Vector3(1.600f, 0.035f, 0.040f), 0.006f, 4);
            GrainUV(lowRailMesh, 0);
            var grooveMesh = BevelBox("Banc_Dossier_Sillon_Mesh", new Vector3(1.600f, 0.006f, 0.004f), 0.0015f, 3);
            GrainUV(grooveMesh, 0);

            Material Pick() => woodMats[rng.Next(woodMats.Length)];

            // ---------------------------------------------------------- pieds (4) + montants arrière
            foreach (float sx in new[] { -1f, 1f })
                foreach (float pz in new[] { FrontLegZ, RearLegZ })
                {
                    bool rear = pz > 0f;
                    string tag = (rear ? "Ar" : "Av") + (sx > 0f ? "D" : "G");
                    Part("Banc_Pied_" + tag + "_Tour", legs, new Vector3(sx * LegX, 0f, pz), legMesh, Pick());
                    Part("Banc_Pied_" + tag + "_Socle", legs, new Vector3(sx * LegX, 0.259f, pz), socleMesh, Pick());
                    if (rear)
                        Part("Banc_Pied_" + tag + "_Colonne", legs, new Vector3(sx * LegX, RailTop, pz),
                             columnMesh, Pick());
                }

            // chevilles rondes en bois plus clair (1 cm), visibles sur les faces avant et latérales
            foreach (float sx in new[] { -1f, 1f })
            {
                BuildKit.Cyl("Banc_Cheville_Av" + (sx > 0f ? "D" : "G") + "_Face", legs,
                     new Vector3(sx * LegX, RailY, -0.386f), 0.005f, 0.009f, pegMat, new Vector3(90f, 0f, 0f));
                BuildKit.Cyl("Banc_Cheville_Av" + (sx > 0f ? "D" : "G") + "_Cote", legs,
                     new Vector3(sx * 0.846f, RailY, -0.340f), 0.005f, 0.009f, pegMat, new Vector3(0f, 0f, 90f));
                BuildKit.Cyl("Banc_Cheville_Ar" + (sx > 0f ? "D" : "G") + "_Cote", legs,
                     new Vector3(sx * 0.846f, RailY, 0.330f), 0.005f, 0.009f, pegMat, new Vector3(0f, 0f, 90f));
            }

            // ---------------------------------------------------------- traverses + sommier
            Part("Banc_Traverse_Avant", rails, new Vector3(0f, RailY, -0.366f), railFbMesh, Pick());
            Part("Banc_Traverse_Arriere", rails, new Vector3(0f, RailY, 0.355f), railFbMesh, Pick());
            Part("Banc_Traverse_G", rails, new Vector3(-0.825f, RailY, -0.0055f), railSideMesh, Pick());
            Part("Banc_Traverse_D", rails, new Vector3(0.825f, RailY, -0.0055f), railSideMesh, Pick());
            Part("Banc_Traverse_Centrale", rails, new Vector3(0f, RailY, 0.005f), railCenterMesh, Pick());
            Part("Banc_Sommier", rails, new Vector3(0f, 0.305f, -0.005f), sommierMesh, Pick());

            // ---------------------------------------------------------- accoudoirs
            foreach (float sx in new[] { -1f, 1f })
            {
                string tag = sx > 0f ? "D" : "G";
                var ag = BuildKit.Group("Armrest_" + tag, arms);
                Part("Banc_Bras_" + tag + "_Lisse", ag,
                     new Vector3(sx * 0.835f, 0.6475f, -0.010f), brasMesh, Pick());
                Part("Banc_Bras_" + tag + "_Volute", ag,
                     new Vector3(sx * 0.835f, 0f, 0f), voluteMesh, Pick());
                BuildKit.Sph("Banc_Bras_" + tag + "_Oeil", ag,
                     new Vector3(sx * 0.835f, 0.600f, -0.345f), Vector3.one * 0.023f, Pick());
                Part("Banc_Bras_" + tag + "_Montant_Av", ag,
                     new Vector3(sx * 0.830f, 0.280f, -0.300f), postMesh, Pick());
                Part("Banc_Bras_" + tag + "_Montant_Ar", ag,
                     new Vector3(sx * 0.830f, 0.280f, 0.105f), postMesh, Pick());
                Part("Banc_Bras_" + tag + "_Console", ag,
                     new Vector3(sx * 0.835f, 0f, 0f), consoleMesh, Pick());
            }

            // ---------------------------------------------------------- dossier : lisses + balustres
            Part("Banc_Dossier_Lisse_Haute", back, new Vector3(0f, 0.8825f, 0.345f), highRailMesh, Pick());
            Part("Banc_Dossier_Lisse_Basse", back, new Vector3(0f, 0.6555f, 0.345f), lowRailMesh, Pick());
            Part("Banc_Dossier_Sillon", back, new Vector3(0f, 0.8825f, 0.3185f), grooveMesh, grooveMat);

            const float innerFace = 0.796f;
            float step = innerFace * 2f / (balusterCount + 1);
            for (int i = 0; i < balusterCount; i++)
            {
                float bx = -innerFace + step * (i + 1);
                Part("Banc_Balustre_" + i.ToString("00"), back,
                     new Vector3(bx, 0.663f, 0.345f), balusterMesh, Pick());
            }
        }

        static GameObject Part(string name, Transform parent, Vector3 pos, Mesh mesh, Material mat,
                               Vector3 euler = default)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = euler;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            go.isStatic = true;
            return go;
        }

        // ------------------------------------------------------------------ matériaux
        static Material[] WoodMaterials(Color baseColor, int seed)
        {
            var alb = GrainAlbedo("Z2B3_Banc_Noyer_Veines");
            var nrm = GrainNormal("Z2B3_Banc_Noyer_Veines_Normal");
            var rng = new System.Random(seed);
            var mats = new Material[5];
            for (int i = 0; i < mats.Length; i++)
            {
                float d = 0.975f + (float)rng.NextDouble() * 0.05f;
                Color c = new Color(
                    Mathf.Clamp01(baseColor.r * 1.12f * d),
                    Mathf.Clamp01(baseColor.g * 1.12f * d),
                    Mathf.Clamp01(baseColor.b * 1.12f * d));
                var m = BuildKit.Mat("Z2B3_Banc_Noyer_" + i, c, 0.40f, 0f);
                m.SetTexture("_BaseMap", alb);
                m.SetTextureScale("_BaseMap", Vector2.one);
                m.SetTexture("_BumpMap", nrm);
                m.SetFloat("_BumpScale", 0.12f);
                m.EnableKeyword("_NORMALMAP");
                m.SetFloat("_Smoothness", 0.40f);
                m.SetFloat("_Metallic", 0f);
                EditorUtility.SetDirty(m);
                mats[i] = m;
            }
            return mats;
        }

        static Material PegMaterial(Color baseColor)
        {
            var alb = GrainAlbedo("Z2B3_Banc_Noyer_Veines");
            var m = BuildKit.Mat("Z2B3_Banc_Cheville", new Color(
                Mathf.Clamp01(baseColor.r * 1.65f),
                Mathf.Clamp01(baseColor.g * 1.65f),
                Mathf.Clamp01(baseColor.b * 1.65f)), 0.42f, 0f);
            m.SetTexture("_BaseMap", alb);
            m.SetTextureScale("_BaseMap", Vector2.one);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material GrooveMaterial(Color baseColor)
        {
            var alb = GrainAlbedo("Z2B3_Banc_Noyer_Veines");
            var m = BuildKit.Mat("Z2B3_Banc_Sillon", new Color(
                baseColor.r * 0.62f, baseColor.g * 0.62f, baseColor.b * 0.62f), 0.30f, 0f);
            m.SetTexture("_BaseMap", alb);
            m.SetTextureScale("_BaseMap", Vector2.one);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Texture2D GrainAlbedo(string name)
        {
            return BuildKit.ProcTexture(name, 512, 512, (u, v) =>
            {
                float warp = Mathf.PerlinNoise(u * 2.2f + 13f, v * 3.7f + 7f);
                float vein = Mathf.PerlinNoise(u * 1.6f + warp * 2.8f + 31f, v * 42f + 5f);
                float fine = Mathf.PerlinNoise(u * 3.4f + 3f, v * 110f + 17f);
                float band = Mathf.PerlinNoise(u * 0.9f + 21f, v * 2.0f + 9f);

                float m = 0.90f + (vein - 0.5f) * 0.20f;
                m += (fine - 0.5f) * 0.08f;
                m += (band - 0.5f) * 0.10f;

                float knots = 0f;
                for (int k = 0; k < 4; k++)
                {
                    float cx = Frac(Mathf.Sin(k * 12.9898f + 4.1f) * 43758.5453f);
                    float cy = Frac(Mathf.Sin(k * 78.233f + 1.7f) * 12345.6789f);
                    float dx = (u - cx) * 0.55f;
                    float dy = (v - cy) * 3.2f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    knots += Mathf.Exp(-d * d * 70f);
                }
                m -= Mathf.Clamp01(knots) * 0.16f;
                m = Mathf.Clamp(m, 0.72f, 1f);
                return new Color(m * 1.02f, m, m * 0.97f, 1f);
            });
        }

        static Texture2D GrainNormal(string name)
        {
            BuildKit.ProcTexture(name, 256, 256, (u, v) =>
            {
                float w = Mathf.PerlinNoise(u * 2.0f + 5f, v * 5f + 9f);
                float h = Mathf.PerlinNoise(u * 1.7f + w * 1.8f, v * 70f) * 0.65f
                        + Mathf.PerlinNoise(u * 3.1f, v * 150f) * 0.35f;
                float du = 0.003f, dv = 0.003f;
                float hu = Mathf.PerlinNoise((u + du) * 1.7f + w * 1.8f, v * 70f) * 0.65f
                         + Mathf.PerlinNoise((u + du) * 3.1f, v * 150f) * 0.35f;
                float hv = Mathf.PerlinNoise(u * 1.7f + w * 1.8f, (v + dv) * 70f) * 0.65f
                         + Mathf.PerlinNoise(u * 3.1f, (v + dv) * 150f) * 0.35f;
                var n = new Vector3(-(hu - h) * 18f, -(hv - h) * 18f, 1f).normalized;
                return new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            });
            string path = BuildKit.TextureFolder + "/" + name + ".png";
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null) { imp.textureType = TextureImporterType.NormalMap; imp.SaveAndReimport(); }
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static float Frac(float x) => x - Mathf.Floor(x);

        // ------------------------------------------------------------------ profils tournés
        static Mesh LegProfile(string name)
        {
            var prof = new[]
            {
                new Vector2(0.026f, 0.000f), new Vector2(0.031f, 0.003f),
                new Vector2(0.036f, 0.010f), new Vector2(0.036f, 0.018f),
                new Vector2(0.031f, 0.026f), new Vector2(0.024f, 0.033f),
                new Vector2(0.019f, 0.040f), new Vector2(0.018f, 0.050f),
                new Vector2(0.021f, 0.064f), new Vector2(0.025f, 0.078f),
                new Vector2(0.030f, 0.095f), new Vector2(0.034f, 0.115f),
                new Vector2(0.030f, 0.140f), new Vector2(0.024f, 0.155f),
                new Vector2(0.028f, 0.163f), new Vector2(0.022f, 0.174f),
                new Vector2(0.019f, 0.196f), new Vector2(0.024f, 0.216f),
                new Vector2(0.027f, 0.228f)
            };
            var m = Lathe(name, prof, 32);
            GrainUV(m, 1);
            return m;
        }

        static Mesh ColumnProfile(string name)
        {
            var prof = new[]
            {
                new Vector2(0.021f, 0.000f), new Vector2(0.019f, 0.014f),
                new Vector2(0.016f, 0.035f), new Vector2(0.015f, 0.060f),
                new Vector2(0.019f, 0.090f), new Vector2(0.022f, 0.112f),
                new Vector2(0.019f, 0.134f), new Vector2(0.016f, 0.156f),
                new Vector2(0.015f, 0.200f), new Vector2(0.018f, 0.245f),
                new Vector2(0.021f, 0.268f), new Vector2(0.018f, 0.290f),
                new Vector2(0.016f, 0.330f), new Vector2(0.015f, 0.390f),
                new Vector2(0.018f, 0.440f), new Vector2(0.021f, 0.465f),
                new Vector2(0.018f, 0.490f), new Vector2(0.016f, 0.520f),
                new Vector2(0.019f, 0.545f), new Vector2(0.022f, 0.558f),
                new Vector2(0.022f, 0.572f)
            };
            var m = Lathe(name, prof, 32);
            GrainUV(m, 1);
            return m;
        }

        static Mesh ArmPostProfile(string name)
        {
            var prof = new[]
            {
                new Vector2(0.015f, 0.000f), new Vector2(0.015f, 0.012f),
                new Vector2(0.022f, 0.018f), new Vector2(0.024f, 0.028f),
                new Vector2(0.019f, 0.042f), new Vector2(0.016f, 0.070f),
                new Vector2(0.018f, 0.110f), new Vector2(0.022f, 0.150f),
                new Vector2(0.019f, 0.190f), new Vector2(0.016f, 0.220f),
                new Vector2(0.014f, 0.260f), new Vector2(0.017f, 0.300f),
                new Vector2(0.021f, 0.325f), new Vector2(0.022f, 0.340f),
                new Vector2(0.022f, 0.3495f)
            };
            var m = Lathe(name, prof, 32);
            GrainUV(m, 1);
            return m;
        }

        static Mesh BalusterProfile(string name)
        {
            var prof = new[]
            {
                new Vector2(0.006f, 0.000f), new Vector2(0.006f, 0.010f),
                new Vector2(0.0095f, 0.013f), new Vector2(0.0075f, 0.028f),
                new Vector2(0.009f, 0.050f), new Vector2(0.011f, 0.075f),
                new Vector2(0.0125f, 0.1035f), new Vector2(0.011f, 0.132f),
                new Vector2(0.009f, 0.157f), new Vector2(0.0075f, 0.179f),
                new Vector2(0.0095f, 0.194f), new Vector2(0.006f, 0.197f),
                new Vector2(0.006f, 0.207f)
            };
            var m = Lathe(name, prof, 24);
            GrainUV(m, 1);
            return m;
        }

        // ------------------------------------------------------------------ accoudoir : barre ovale, volute, console
        static Mesh OvalBar(string name, float rx, float ry, float len, int seg)
        {
            var mb = new MB();
            var idx = new int[2, seg + 1];
            for (int e = 0; e < 2; e++)
            {
                float z = e == 0 ? -len * 0.5f : len * 0.5f;
                for (int j = 0; j <= seg; j++)
                {
                    float a = 2f * Mathf.PI * j / seg;
                    var p = new Vector3(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry, z);
                    var n = new Vector3(Mathf.Cos(a) / rx, Mathf.Sin(a) / ry, 0f).normalized;
                    idx[e, j] = mb.Add(p, n, new Vector2(z * 1.35f, j / (float)seg * 1.5f));
                }
            }
            for (int j = 0; j < seg; j++)
                mb.Quad(idx[0, j], idx[0, j + 1], idx[1, j], idx[1, j + 1], false);
            foreach (int e in new[] { 0, 1 })
            {
                int c = mb.Add(new Vector3(0f, 0f, e == 0 ? -len * 0.5f : len * 0.5f),
                               new Vector3(0f, 0f, e == 0 ? -1f : 1f), new Vector2(0.5f, 0.5f));
                int ring = mb.v.Count;
                for (int j = 0; j <= seg; j++)
                {
                    float a = 2f * Mathf.PI * j / seg;
                    mb.Add(new Vector3(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry, e == 0 ? -len * 0.5f : len * 0.5f),
                           new Vector3(0f, 0f, e == 0 ? -1f : 1f),
                           new Vector2(Mathf.Cos(a) * 0.5f + 0.5f, Mathf.Sin(a) * 0.5f + 0.5f));
                }
                for (int j = 0; j < seg; j++)
                {
                    if (e == 0) { mb.t.Add(c); mb.t.Add(ring + j + 1); mb.t.Add(ring + j); }
                    else { mb.t.Add(c); mb.t.Add(ring + j); mb.t.Add(ring + j + 1); }
                }
            }
            var m = mb.ToMesh(name);
            m.RecalculateNormals();
            return m;
        }

        static Mesh VoluteMesh(string name)
        {
            var pts = new List<Vector3>();
            const int n = 52;
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n;
                float a = Mathf.PI * 0.5f + t * Mathf.PI * 3f;
                float r = Mathf.Lerp(0.030f, 0.007f, Mathf.Pow(t, 0.85f));
                pts.Add(new Vector3(0f, 0.600f + Mathf.Sin(a) * r, -0.345f + Mathf.Cos(a) * r));
            }
            var m = Tube(name, pts, 0.011f, 8, false);
            return m;
        }

        static Mesh ConsoleMesh(string name)
        {
            var pts = new List<Vector3>
            {
                new Vector3(0f, 0.629f, 0.235f),
                new Vector3(0f, 0.621f, 0.205f),
                new Vector3(0f, 0.602f, 0.175f),
                new Vector3(0f, 0.575f, 0.148f),
                new Vector3(0f, 0.552f, 0.124f),
                new Vector3(0f, 0.535f, 0.105f)
            };
            var m = Tube(name, pts, 0.010f, 10, false);
            return m;
        }

        // ------------------------------------------------------------------ maillages de base
        static Mesh BevelBox(string name, Vector3 size, float b, int seg)
        {
            Vector3 h = size * 0.5f;
            Vector3 inner = new Vector3(Mathf.Max(0.0001f, h.x - b), Mathf.Max(0.0001f, h.y - b),
                                        Mathf.Max(0.0001f, h.z - b));
            var mb = new MB();
            for (int axis = 0; axis < 3; axis++)
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector3 nrm = Vector3.zero; nrm[axis] = s;
                    Vector3 uDir = axis == 0 ? Vector3.forward : Vector3.right;
                    Vector3 vDir = axis == 1 ? Vector3.forward : Vector3.up;
                    int b0 = mb.v.Count;
                    for (int j = 0; j <= seg; j++)
                        for (int i = 0; i <= seg; i++)
                        {
                            float u = i / (float)seg * 2f - 1f;
                            float w = j / (float)seg * 2f - 1f;
                            Vector3 p = nrm * h[axis]
                                      + uDir * (u * (axis == 0 ? h.z : h.x))
                                      + vDir * (w * (axis == 1 ? h.z : h.y));
                            Vector3 q = new Vector3(
                                Mathf.Clamp(p.x, -inner.x, inner.x),
                                Mathf.Clamp(p.y, -inner.y, inner.y),
                                Mathf.Clamp(p.z, -inner.z, inner.z));
                            Vector3 d = p - q;
                            if (d.magnitude > 1e-6f) p = q + d.normalized * b;
                            Vector3 nl = p - q;
                            if (nl.magnitude < 1e-6f) nl = nrm;
                            nl.Normalize();
                            Vector2 uvw = axis == 0 ? new Vector2(p.z, p.y)
                                       : axis == 1 ? new Vector2(p.x, p.z)
                                       : new Vector2(p.x, p.y);
                            mb.Add(p, nl, uvw);
                        }
                    bool flip = s < 0;
                    for (int j = 0; j < seg; j++)
                        for (int i = 0; i < seg; i++)
                        {
                            int a = b0 + j * (seg + 1) + i;
                            mb.Quad(a, a + 1, a + seg + 1, a + seg + 2, flip);
                        }
                }
            return mb.ToMesh(name);
        }

        static Mesh Lathe(string name, Vector2[] prof, int segs)
        {
            var mb = new MB();
            var idx = new int[prof.Length, segs + 1];
            for (int i = 0; i < prof.Length; i++)
            {
                float r = Mathf.Max(0.0004f, prof[i].x);
                for (int j = 0; j <= segs; j++)
                {
                    float a = 2f * Mathf.PI * j / segs;
                    var p = new Vector3(Mathf.Cos(a) * r, prof[i].y, Mathf.Sin(a) * r);
                    var nn = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    idx[i, j] = mb.Add(p, nn, new Vector2(j / (float)segs * 2f, prof[i].y));
                }
            }
            for (int i = 0; i < prof.Length - 1; i++)
                for (int j = 0; j < segs; j++)
                    mb.Quad(idx[i, j], idx[i, j + 1], idx[i + 1, j], idx[i + 1, j + 1], true);

            foreach (int e in new[] { 0, prof.Length - 1 })
            {
                float r = Mathf.Max(0.0004f, prof[e].x);
                Vector3 nn = e == 0 ? Vector3.down : Vector3.up;
                int c = mb.Add(new Vector3(0f, prof[e].y, 0f), nn, new Vector2(0.5f, 0.5f));
                int ring = mb.v.Count;
                for (int j = 0; j <= segs; j++)
                {
                    float a = 2f * Mathf.PI * j / segs;
                    mb.Add(new Vector3(Mathf.Cos(a) * r, prof[e].y, Mathf.Sin(a) * r), nn,
                           new Vector2(Mathf.Cos(a) * 0.5f + 0.5f, Mathf.Sin(a) * 0.5f + 0.5f));
                }
                for (int j = 0; j < segs; j++)
                {
                    if (e == 0) { mb.t.Add(c); mb.t.Add(ring + j); mb.t.Add(ring + j + 1); }
                    else { mb.t.Add(c); mb.t.Add(ring + j + 1); mb.t.Add(ring + j); }
                }
            }
            var m = mb.ToMesh(name);
            m.RecalculateNormals();
            return m;
        }

        static Mesh Tube(string name, List<Vector3> pts, float rad, int segs, bool closed)
        {
            var mb = new MB();
            int n = pts.Count;
            int count = closed ? n : n - 1;
            for (int i = 0; i < count; i++)
            {
                Vector3 p0 = pts[i], p1 = pts[(i + 1) % n];
                Vector3 dir = p1 - p0;
                if (dir.sqrMagnitude < 1e-10f) continue;
                dir.Normalize();
                Vector3 up = Mathf.Abs(Vector3.Dot(dir, Vector3.up)) > 0.95f ? Vector3.forward : Vector3.up;
                Vector3 nx = Vector3.Cross(dir, up).normalized;
                Vector3 ny = Vector3.Cross(nx, dir).normalized;
                int b = mb.v.Count;
                for (int j = 0; j <= segs; j++)
                {
                    float a = 2f * Mathf.PI * j / segs;
                    Vector3 off = nx * Mathf.Cos(a) * rad + ny * Mathf.Sin(a) * rad;
                    mb.Add(p0 + off, off.normalized, new Vector2(i / (float)count * 3f, j / (float)segs));
                }
                for (int j = 0; j < segs; j++)
                    mb.Quad(b + j, b + j + 1, b + segs + 1 + j, b + segs + 1 + j + 1, false);
            }
            var m = mb.ToMesh(name);
            m.RecalculateNormals();
            return m;
        }

        static void GrainUV(Mesh m, int axis)
        {
            var vs = m.vertices;
            var uvs = new Vector2[vs.Length];
            for (int i = 0; i < vs.Length; i++)
            {
                Vector3 p = vs[i];
                float along = axis == 0 ? p.x : axis == 1 ? p.y : p.z;
                float a = axis == 0 ? p.y : p.x;
                float b = axis == 2 ? p.y : p.z;
                uvs[i] = new Vector2(along * 1.35f, a * 2.3f + b * 1.7f);
            }
            m.uv = uvs;
        }

        sealed class MB
        {
            public readonly List<Vector3> v = new List<Vector3>();
            public readonly List<Vector3> n = new List<Vector3>();
            public readonly List<Vector2> uv = new List<Vector2>();
            public readonly List<int> t = new List<int>();

            public int Add(Vector3 p, Vector3 nn, Vector2 u) { v.Add(p); n.Add(nn); uv.Add(u); return v.Count - 1; }

            public void Quad(int a, int b, int c, int d, bool flip)
            {
                if (flip)
                {
                    t.Add(a); t.Add(c); t.Add(b);
                    t.Add(b); t.Add(c); t.Add(d);
                }
                else
                {
                    t.Add(a); t.Add(b); t.Add(c);
                    t.Add(b); t.Add(d); t.Add(c);
                }
            }

            public Mesh ToMesh(string name)
            {
                var m = new Mesh { name = name };
                m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0);
                m.RecalculateBounds();
                m.RecalculateTangents();
                return m;
            }
        }
    }
}
