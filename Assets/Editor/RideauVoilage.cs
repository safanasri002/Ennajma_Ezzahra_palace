using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Ennejma;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Voilage blanc devant la baie de la chambre bleue : deux panneaux froncés
    /// générés par CurtainGenerator, tringle en laiton, anneaux, embouts et supports.
    /// Le tissu est placé à 9 cm devant la vitre (aucun contact, pas de z-fighting).
    /// </summary>
    public static class RideauVoilage
    {
        const float XFen = -36.38f;      // nu intérieur du mur est (vitre)
        const float ZC = 82.40f;         // centre de la fenêtre
        const float YTop = 2.958f;       // axe de la tringle (au-dessus du linteau à 2,90)
        const float DemiTringle = 0.960f;

        public static void Build(Transform parent, float ye)
        {
            var g = BuildKit.Group("Rideau_Voilage", parent);
            g.localPosition = Vector3.zero;

            float xc = XFen - 0.090f;                    // 9 cm devant la fenêtre
            var voile = MaterialVoilage();
            var laiton = BuildKit.Mat("Z2B_Laiton_Tringle", new Color(0.66f, 0.52f, 0.28f), 0.55f, 0.88f);

            // ---------------------------------------------------------- panneaux
            // le bas du voilage s'arrête au bas du cadre de la baie (WinY0 = 0,95),
            // avec 1,5 cm de marge au-dessus du rebord blanc.
            const float basCadre = 0.950f;
            const float marge = 0.015f;
            float yBas = basCadre + marge;              // 0,965
            float yHautTissu = 2.885f;                  // sous la tringle (2,958)

            var curtain = new GameObject("Curtain");
            curtain.transform.SetParent(g, false);
            curtain.transform.position = new Vector3(xc, ye + yBas, ZC);
            var gen = curtain.AddComponent<CurtainGenerator>();
            gen.height = yHautTissu - yBas;             // 1,920 m
            gen.widthSegments = 200;
            gen.heightSegments = 80;
            gen.foldsPerMeter = 7.6f;
            gen.amplitudeTop = 0.032f;
            gen.amplitudeBottom = 0.048f;
            gen.noiseAmount = 0.022f;
            gen.breezeAmplitude = 0.016f;               // la brise ne fait que décaler en X
            gen.curtainMaterial = voile;
            gen.Build();

            // ---------------------------------------------------------- tringle
            var rod = new GameObject("Rod");
            rod.transform.SetParent(g, false);
            rod.transform.position = new Vector3(xc, ye + YTop, ZC);
            BuildKit.Cyl("Tringle", rod.transform, Vector3.zero, 0.0125f, DemiTringle * 2f,
                         laiton, new Vector3(90f, 0f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Cyl("Tringle_Embout_" + (s > 0 ? "D" : "G"), rod.transform,
                             new Vector3(0f, 0f, s * (DemiTringle + 0.018f)), 0.021f, 0.040f,
                             laiton, new Vector3(90f, 0f, 0f));
                BuildKit.Cyl("Tringle_Pointe_" + (s > 0 ? "D" : "G"), rod.transform,
                             new Vector3(0f, 0f, s * (DemiTringle + 0.050f)), 0.010f, 0.026f,
                             laiton, new Vector3(90f, 0f, 0f));
                // support mural : de la tringle vers le nu du mur
                MeshKit.WBox("Tringle_Support_" + (s > 0 ? "D" : "G"), rod.transform,
                             new Vector3(0.048f, 0f, s * 0.700f),
                             new Vector3(0.096f, 0.026f, 0.020f), laiton);
            }

            // ---------------------------------------------------------- anneaux
            var rings = new GameObject("Rings");
            rings.transform.SetParent(g, false);
            rings.transform.position = new Vector3(xc, ye + YTop, ZC);
            var rmb = new RingBuilder();
            int n = 14;
            for (int i = 0; i < n; i++)
            {
                float z = Mathf.Lerp(-DemiTringle + 0.045f, DemiTringle - 0.045f, i / (float)(n - 1));
                rmb.Add(z, 0.0205f, 0.0042f);
            }
            var rgo = new GameObject("Anneaux");
            rgo.transform.SetParent(rings.transform, false);
            var rmf = rgo.AddComponent<MeshFilter>();
            rmf.sharedMesh = rmb.ToMesh("Voilage_Anneaux");
            var rmr = rgo.AddComponent<MeshRenderer>();
            rmr.sharedMaterial = laiton;
            rmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        }

        // ------------------------------------------------------------- matériau voilage
        static Material MaterialVoilage()
        {
            string file = "Z2_Voilage_Trame";
            string path = BuildKit.TextureFolder + "/" + file + ".png";
            BuildKit.ProcTexture(file, 64, 64, (u, v) =>
            {
                float nx = Mathf.Sin(u * Mathf.PI * 40f);
                float ny = Mathf.Sin(v * Mathf.PI * 40f);
                var n = new Vector3(nx * 0.55f, ny * 0.55f, 1f).normalized;
                return new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            });
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null && imp.textureType != TextureImporterType.NormalMap)
            {
                imp.textureType = TextureImporterType.NormalMap;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.SaveAndReimport();
            }
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);

            // trame du tissu (albédo) : fils verticaux/horizontaux très légers
            string tfile = "Z2_Voilage_Tissu";
            string tpath = BuildKit.TextureFolder + "/" + tfile + ".png";
            BuildKit.ProcTexture(tfile, 64, 64, (u, v) =>
            {
                float fil = 0.5f + 0.5f * Mathf.Sin(u * Mathf.PI * 64f);
                float trame = 0.5f + 0.5f * Mathf.Sin(v * Mathf.PI * 64f);
                float k = 0.94f + 0.030f * fil + 0.026f * trame;
                return new Color(0.969f * k, 0.957f * k, 0.933f * k, 1f);
            });
            AssetDatabase.ImportAsset(tpath, ImportAssetOptions.ForceUpdate);
            var texTissu = AssetDatabase.LoadAssetAtPath<Texture2D>(tpath);

            var m = BuildKit.Mat("Z2_Voilage_Blanc", new Color(0.969f, 0.957f, 0.933f, 0.50f), 0.06f, 0f);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_Cull", 0f);                       // Render Face : Both
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.DisableKeyword("_ALPHATEST_ON");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = 3000;
            m.SetColor("_BaseColor", new Color(0.969f, 0.957f, 0.933f, 0.50f));
            m.SetFloat("_Smoothness", 0.02f);
            m.SetFloat("_Metallic", 0f);
            if (texTissu != null)
            {
                m.SetTexture("_BaseMap", texTissu);
                m.SetTextureScale("_BaseMap", new Vector2(6f, 14f));
            }
            if (tex != null)
            {
                m.SetTexture("_BumpMap", tex);
                m.SetTextureScale("_BumpMap", new Vector2(6f, 14f));
                m.SetFloat("_BumpScale", 0.06f);
                m.EnableKeyword("_NORMALMAP");
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        // ------------------------------------------------------------- anneaux (tore)
        sealed class RingBuilder
        {
            readonly List<Vector3> v = new List<Vector3>();
            readonly List<Vector3> n = new List<Vector3>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<int> t = new List<int>();

            public void Add(float z, float R, float r)
            {
                int segU = 32, segV = 10;
                int b = v.Count;
                for (int i = 0; i <= segU; i++)
                {
                    float a = 2f * Mathf.PI * i / segU;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    for (int j = 0; j <= segV; j++)
                    {
                        float b2 = 2f * Mathf.PI * j / segV;
                        float cb = Mathf.Cos(b2), sb = Mathf.Sin(b2);
                        var p = new Vector3((R + r * cb) * ca, (R + r * cb) * sa, z + r * sb);
                        var nn = new Vector3(cb * ca, cb * sa, sb);
                        v.Add(p); n.Add(nn); uv.Add(new Vector2(i / (float)segU, j / (float)segV));
                    }
                }
                for (int i = 0; i < segU; i++)
                    for (int j = 0; j < segV; j++)
                    {
                        int a = b + i * (segV + 1) + j;
                        int c = a + segV + 1;
                        t.Add(a); t.Add(c); t.Add(a + 1);
                        t.Add(a + 1); t.Add(c); t.Add(c + 1);
                    }
            }

            public Mesh ToMesh(string name)
            {
                var m = new Mesh { name = name };
                m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(v);
                m.SetNormals(n);
                m.SetUVs(0, uv);
                m.SetTriangles(t, 0);
                m.RecalculateBounds();
                return m;
            }
        }
    }
}
