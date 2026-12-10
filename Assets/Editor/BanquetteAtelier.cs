using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Banquette / daybed de la chambre bleue, entièrement générée :
    /// bois tourné (pieds, balustres, accoudoirs chanfreinés), matelas capitonné
    /// et passepoilé, coussins gonflés, traversin froncé, plaid plié, ombre de contact.
    /// </summary>
    public static class BanquetteAtelier
    {
        // ------------------------------------------------------------------ matériaux
        static Material velours, passepoil, creme, terracotta, moutarde,
                        raye, traversinMat, plaidMat, boutonMat, filMat, ombreMat;

        static void Mats()
        {
            if (velours != null) return;

            // Matelas : matériaux strictement inchangés.
            var trame = WeaveNormal("Z2B3_Trame_Normal");
            velours = Tissu("Z2B3_Velours_Canard", new Color(0.121f, 0.435f, 0.470f), trame, 0.15f, 0.35f);
            passepoil = Tissu("Z2B3_Passepoil", new Color(0.085f, 0.330f, 0.360f), trame, 0.22f, 0.35f);

            // Coussins : URP/Lit, Smoothness 0.1, trame très fine (invisible de loin), léger sheen.
            var trameFine = WeaveFineNormal("Z2B3_Trame_Fine");
            creme = Tissu("Z2B3_Lin_Creme", Hex("#EDE4D3"), trameFine, 0.10f, 0.07f);
            terracotta = Tissu("Z2B3_Lin_Terracotta", Hex("#C9825B"), trameFine, 0.10f, 0.07f);
            moutarde = Tissu("Z2B3_Lin_Moutarde", Hex("#C9A24F"), trameFine, 0.10f, 0.07f);
            traversinMat = Tissu("Z2B3_Lin_Traversin", Hex("#E8DCC4"), trameFine, 0.10f, 0.07f);

            var rayures = FineStripeTex("Z2B3_Rayures_Fines", Hex("#EDE4D3"), Hex("#C9825B"));
            raye = Tissu("Z2B3_Lin_Raye_Terracotta", Color.white, trameFine, 0.10f, 0.07f);
            raye.SetTexture("_BaseMap", rayures);
            raye.SetTextureScale("_BaseMap", new Vector2(1.6f, 1f));

            var laine = WoolTex("Z2B3_Laine_Beige_Gris", Hex("#B8AC9B"));
            plaidMat = Tissu("Z2B3_Laine_Beige_Gris_Mat", Color.white, trameFine, 0.08f, 0.10f);
            plaidMat.SetTexture("_BaseMap", laine);
            plaidMat.SetTextureScale("_BaseMap", new Vector2(3.2f, 2.4f));

            boutonMat = Tissu("Z2B3_Bouton_Pompon", Hex("#B9714F"), trameFine, 0.18f, 0.12f);
            filMat = Tissu("Z2B3_Fil_Couture", Hex("#D8CBB4"), trameFine, 0.12f, 0.10f);
            ombreMat = Ombre();
        }

        static Color Hex(string s) => ColorUtility.TryParseHtmlString(s, out var c) ? c : Color.magenta;

        static Material Tissu(string n, Color c, Texture2D nrm, float smooth, float bump = 0.35f)
        {
            var m = BuildKit.Mat(n, c, smooth, 0f);
            if (nrm != null)
            {
                m.SetTexture("_BumpMap", nrm);
                m.SetFloat("_BumpScale", bump);
                m.EnableKeyword("_NORMALMAP");
            }
            m.SetFloat("_Cull", 0f);                 // tissu visible des deux faces (plis)
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material Ombre()
        {
            string file = "Z2B3_Ombre_Contact";
            string path = BuildKit.TextureFolder + "/" + file + ".png";
            BuildKit.ProcTexture(file, 128, 128, (u, v) =>
            {
                float dx = (u - 0.5f) * 2f, dy = (v - 0.5f) * 2f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - d);
                a = Mathf.Pow(a, 1.6f) * 0.55f;
                return new Color(0f, 0f, 0f, a);
            });
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            var m = BuildKit.Mat("Z2B3_Ombre_Contact_Mat", new Color(0f, 0f, 0f, 0.55f), 0.05f, 0f);
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", new Color(0f, 0f, 0f, 0.55f));
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_Cull", 0f);
            m.SetFloat("_Smoothness", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = 2990;
            EditorUtility.SetDirty(m);
            return m;
        }

        // ------------------------------------------------------------------ textures
        static Texture2D WeaveNormal(string name)
        {
            BuildKit.ProcTexture(name, 128, 128, (u, v) =>
            {
                float a = Mathf.Sin(u * Mathf.PI * 16f);
                float b = Mathf.Sin(v * Mathf.PI * 16f);
                var n = new Vector3(a * 0.55f, b * 0.55f, 1f).normalized;
                return new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            });
            string path = BuildKit.TextureFolder + "/" + name + ".png";
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null) { imp.textureType = TextureImporterType.NormalMap; imp.wrapMode = TextureWrapMode.Repeat; imp.SaveAndReimport(); }
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Texture2D WeaveFineNormal(string name)
        {
            BuildKit.ProcTexture(name, 256, 256, (u, v) =>
            {
                float a = Mathf.Sin(u * Mathf.PI * 96f) * 0.35f + Mathf.Sin((u + v) * Mathf.PI * 173f) * 0.15f;
                float b = Mathf.Sin(v * Mathf.PI * 96f) * 0.35f + Mathf.Sin((u - v) * Mathf.PI * 167f) * 0.15f;
                var n = new Vector3(a * 0.22f, b * 0.22f, 1f).normalized;
                return new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            });
            string path = BuildKit.TextureFolder + "/" + name + ".png";
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null) { imp.textureType = TextureImporterType.NormalMap; imp.wrapMode = TextureWrapMode.Repeat; imp.SaveAndReimport(); }
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Texture2D FineStripeTex(string name, Color clair, Color fond)
        {
            BuildKit.ProcTexture(name, 256, 256, (u, v) =>
            {
                float f = Mathf.Repeat(u * 12f, 1f);
                Color c = f < 0.30f ? clair : fond;
                float fil = 0.955f + 0.045f * Mathf.Sin(v * Mathf.PI * 110f);
                return new Color(c.r * fil, c.g * fil, c.b * fil, 1f);
            });
            return AssetDatabase.LoadAssetAtPath<Texture2D>(BuildKit.TextureFolder + "/" + name + ".png");
        }

        static Texture2D WoolTex(string name, Color c)
        {
            BuildKit.ProcTexture(name, 256, 256, (u, v) =>
            {
                float chevron = Mathf.Sin((u + Mathf.Abs(v - 0.5f) * 0.18f) * Mathf.PI * 46f);
                float grain = Mathf.PerlinNoise(u * 9f + 3f, v * 31f + 7f) - 0.5f;
                float t = 0.94f + 0.035f * chevron + 0.06f * grain;
                return new Color(c.r * t, c.g * t, c.b * t, 1f);
            });
            return AssetDatabase.LoadAssetAtPath<Texture2D>(BuildKit.TextureFolder + "/" + name + ".png");
        }

        /// <summary>
        /// Shader du velours : URP/Lit modifié par script pour ajouter un terme de sheen
        /// (éclairage rasant sur les bords, type fraise) sans toucher aux autres matériaux.
        /// </summary>
        static Shader VeloursShader()
        {
            const string path = "Assets/Materials/Generated/Z2B3_Velours_Sheen.shader";
            if (AssetDatabase.LoadAssetAtPath<Shader>(path) == null)
            {
                string cu = System.IO.File.ReadAllText(PathOf("Shaders/LitCustom.hlsl"));
                cu = cu.Replace("    // Not used in Lit forward pass.",
                    "    // sheen du velours\n" +
                    "    half3 _SheenColor;\n" +
                    "    half _SheenStrength;\n\n" +
                    "    // Not used in Lit forward pass.");
                cu = cu.Replace("Varyings LitCustomPassVertex(",
                    "half3 ApplyVeloursSheen(half3 colour, half3 N, half3 V)\n" +
                    "{\n" +
                    "    half fres = (half)pow((double)saturate(1.0 - saturate(dot(N, V))), 3.0);\n" +
                    "    return colour + _SheenColor * fres * _SheenStrength;\n" +
                    "}\n\n" +
                    "Varyings LitCustomPassVertex(");
                System.IO.File.WriteAllText(PathOf("Materials/Generated/Z2B3_LitCustom_Sheen.hlsl"), cu);

                string src = System.IO.File.ReadAllText(PathOf("Shaders/Lit.shader"));
                src = src.Replace("#include \"Packages/com.unity.render-pipelines.universal/Shaders/LitCustom.hlsl\"",
                                  "#include \"Assets/Materials/Generated/Z2B3_LitCustom_Sheen.hlsl\"");
                src = src.Replace("_BaseColor(\"Color\", Color) = (1,1,1,1)",
                                  "_BaseColor(\"Color\", Color) = (1,1,1,1)\n        _SheenColor(\"Sheen Color\", Color) = (0.55,0.85,0.95,1)\n        _SheenStrength(\"Sheen Strength\", Range(0,1)) = 0.55");
                src = src.Replace("    color.rgb = MixFog(color.rgb, inputData.fogCoord);",
                                  "    color.rgb = ApplyVeloursSheen(color.rgb, inputData.normalWS, inputData.viewDirectionWS);\n    color.rgb = MixFog(color.rgb, inputData.fogCoord);");
                System.IO.File.WriteAllText(PathOf("Materials/Generated/Z2B3_Velours_Sheen.shader"), src);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            return AssetDatabase.LoadAssetAtPath<Shader>(path);
        }

        static string PathOf(string rel)
        {
            string data = System.IO.Path.GetDirectoryName(UnityEngine.Application.dataPath);
            string pk = System.IO.Path.Combine(data, "Library/PackageCache");
            foreach (var d in System.IO.Directory.GetDirectories(pk, "com.unity.render-pipelines.universal@*"))
            {
                string p = System.IO.Path.Combine(d, rel);
                if (System.IO.File.Exists(p)) return p;
            }
            return System.IO.Path.Combine(UnityEngine.Application.dataPath, rel);
        }

        // ------------------------------------------------------------------ mesh builder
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

        static GameObject Part(string name, Transform p, Vector3 pos, Mesh mesh, Material mat, float yaw = 0f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(p, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            return go;
        }

        // ---- boîte chanfreinée : arêtes adoucies sur b, normales lissées
        static Mesh BevelBox(string name, Vector3 size, float b, float uvScale = 2.4f, int seg = 5)
        {
            Vector3 h = size * 0.5f;
            Vector3 inner = new Vector3(Mathf.Max(0.0001f, h.x - b), Mathf.Max(0.0001f, h.y - b), Mathf.Max(0.0001f, h.z - b));
            var mb = new MB();

            // 6 faces : grille plaquée sur la boîte arrondie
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
                            Vector3 p = nrm * h[axis] + uDir * (u * (axis == 0 ? h.z : h.x))
                                        + vDir * (w * (axis == 1 ? h.z : h.y));
                            Vector3 q = new Vector3(
                                Mathf.Clamp(p.x, -inner.x, inner.x),
                                Mathf.Clamp(p.y, -inner.y, inner.y),
                                Mathf.Clamp(p.z, -inner.z, inner.z));
                            Vector3 d = p - q;
                            if (d.magnitude > 1e-6f) p = q + d.normalized * b;
                            Vector3 nl = (p - q);
                            if (nl.magnitude < 1e-6f) nl = nrm;
                            nl.Normalize();
                            Vector2 uvw = axis == 0 ? new Vector2(p.z, p.y) * uvScale
                                       : axis == 1 ? new Vector2(p.x, p.z) * uvScale
                                       : new Vector2(p.x, p.y) * uvScale;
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

        // ---- tournage : profil (rayon, hauteur) -> mesh de révolution
        static Mesh Lathe(string name, Vector2[] prof, int segs = 24)
        {
            var mb = new MB();
            float yMin = prof[0].y, yMax = prof[prof.Length - 1].y;
            var idx = new int[prof.Length, segs + 1];
            for (int i = 0; i < prof.Length; i++)
            {
                float r = Mathf.Max(0.0004f, prof[i].x);
                for (int j = 0; j <= segs; j++)
                {
                    float a = 2f * Mathf.PI * j / segs;
                    var p = new Vector3(Mathf.Cos(a) * r, prof[i].y, Mathf.Sin(a) * r);
                    var nn = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    idx[i, j] = mb.Add(p, nn, new Vector2(j / (float)segs * 3f, (prof[i].y - yMin) * 4f));
                }
            }
            for (int i = 0; i < prof.Length - 1; i++)
                for (int j = 0; j < segs; j++)
                    mb.Quad(idx[i, j], idx[i, j + 1], idx[i + 1, j], idx[i + 1, j + 1], true);

            // bouchons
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

        // ---- matelas : boîte arrondie (60 x 30) bombée + capitonnage
        static Mesh Matelas(string name, Vector3 size, float round, Vector2[] boutons, float prof)
        {
            // boîte arrondie fermée, maillage fin (grille 54 x 54 par face)
            var m = BevelBox(name, size, round, 2.0f, 54);
            Vector3 h = size * 0.5f;
            var v = m.vertices;

            for (int i = 0; i < v.Length; i++)
            {
                if (v[i].y < h.y - 0.030f) continue;             // dessus + haut des côtés

                float u = (v[i].x + h.x) / (2f * h.x);
                float w = (v[i].z + h.z) / (2f * h.z);

                // bombé (+2 cm au centre)
                float dome = 0.020f * Mathf.Cos(u * Mathf.PI - Mathf.PI * 0.5f) *
                                     Mathf.Cos(w * Mathf.PI - Mathf.PI * 0.5f);

                // capitonnage : creux + plis en étoile
                float tuft = 0f;
                if (boutons != null)
                    foreach (var b in boutons)
                    {
                        float dx = (v[i].x - b.x) / 0.118f, dz = (v[i].z - b.y) / 0.118f;
                        float d2 = dx * dx + dz * dz;
                        float ang = Mathf.Atan2(v[i].z - b.y, v[i].x - b.x);
                        tuft -= prof * Mathf.Exp(-d2 * 1.7f);
                        // plis rayonnants (8) entre les boutons
                        float r = Mathf.Sqrt(d2);
                        float pli = Mathf.Cos(ang * 8f);
                        tuft -= prof * 0.55f * Mathf.Exp(-d2 * 0.055f) * (r < 0.14f ? 1f : 0f) * pli;
                    }

                // bords gonflés (léger renflement près du passepoil)
                float bord = 0.010f * Mathf.Pow(Mathf.Abs(u * 2f - 1f), 8f) +
                             0.010f * Mathf.Pow(Mathf.Abs(w * 2f - 1f), 8f);

                v[i].y += dome + tuft + bord;
            }

            m.vertices = v;
            m.RecalculateNormals();
            m.RecalculateTangents();
            m.RecalculateBounds();
            return m;
        }

        // ---- passepoil : tube le long d'un rectangle arrondi
        static Mesh Passepoil(string name, Vector2 half, float y, float rad, int segs = 10)
        {
            var mb = new MB();
            int NB = 96;
            var pts = new List<Vector3>();
            for (int i = 0; i <= NB; i++)
            {
                float t = i / (float)NB * 2f * Mathf.PI;
                // rectangle arrondi paramétrique
                float cx = Mathf.Cos(t), sz = Mathf.Sin(t);
                float x = half.x * Mathf.Sign(cx) * Mathf.Pow(Mathf.Abs(cx), 0.35f);
                float z = half.y * Mathf.Sign(sz) * Mathf.Pow(Mathf.Abs(sz), 0.35f);
                pts.Add(new Vector3(x, y, z));
            }
            for (int i = 0; i < NB; i++)
            {
                Vector3 p0 = pts[i], p1 = pts[i + 1];
                Vector3 dir = (p1 - p0);
                if (dir.magnitude < 1e-5f) continue;
                dir.Normalize();
                Vector3 up = Mathf.Abs(dir.y) > 0.9f ? Vector3.forward : Vector3.up;
                Vector3 nx = Vector3.Cross(dir, up).normalized;
                Vector3 ny = Vector3.Cross(nx, dir).normalized;
                int b = mb.v.Count;
                for (int j = 0; j <= segs; j++)
                {
                    float a = 2f * Mathf.PI * j / segs;
                    Vector3 off = nx * Mathf.Cos(a) * rad + ny * Mathf.Sin(a) * rad;
                    mb.Add(p0 + off, off.normalized, new Vector2(i / (float)NB * 8f, j / (float)segs));
                }
                for (int j = 0; j < segs; j++)
                    mb.Quad(b + j, b + j + 1, b + segs + 1 + j, b + segs + 1 + j + 1, false);
            }
            var m = mb.ToMesh(name);
            m.RecalculateNormals();
            return m;
        }

        // ---- coussin carré : grille 30 x 30, bombé au centre, coins tombants,
        //      bords gonflés, couture de contour, pli diagonal léger
        static Mesh Coussin(string name, float w, float d, float seed)
        {
            const int N = 30;
            const float bulge = 0.040f;
            bool diag = ((int)(seed * 1000f) & 1) == 0;
            var mb = new MB();
            for (int side = 1; side >= -1; side -= 2)
            {
                int b0 = mb.v.Count;
                for (int j = 0; j <= N; j++)
                    for (int i = 0; i <= N; i++)
                    {
                        float u = i / (float)N * 2f - 1f, v = j / (float)N * 2f - 1f;
                        float au = Mathf.Abs(u), av = Mathf.Abs(v);
                        float fu = Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(au, 2.2f)), 0.42f);
                        float fv = Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(av, 2.2f)), 0.42f);
                        float pinch = 1f - 0.34f * Mathf.Pow(au * av, 2f);
                        float r = Mathf.Max(au, av);
                        float seam = 1f - 0.50f * Mathf.Exp(-Mathf.Pow((r - 0.955f) / 0.030f, 2f));
                        float bord = 0.0065f * Mathf.Exp(-Mathf.Pow((r - 0.86f) / 0.075f, 2f));
                        float crease = (diag ? u - v : u + v) / Mathf.Sqrt(2f);
                        float karate = 0.0055f * Mathf.Exp(-Mathf.Pow(crease / 0.24f, 2f)) *
                                       Mathf.Exp(-Mathf.Pow(r / 0.72f, 2f));
                        float h = bulge * fu * fv * pinch + bord * fu * fv - karate;
                        h += 0.0014f * Mathf.Sin(u * 7.1f + v * 5.3f + seed * 3f) * fu * fv;
                        h *= seam;
                        float arrondi = 1f - 0.15f * Mathf.Pow(au * av, 1.7f);
                        mb.Add(new Vector3(u * w * 0.5f * arrondi, side * h, v * d * 0.5f * arrondi),
                               new Vector3(0f, side, 0f), new Vector2(u * 0.5f + 0.5f, v * 0.5f + 0.5f));
                    }
                bool flip = side > 0;
                for (int j = 0; j < N; j++)
                    for (int i = 0; i < N; i++)
                    {
                        int a = b0 + j * (N + 1) + i;
                        mb.Quad(a, a + 1, a + N + 1, a + N + 2, flip);
                    }
            }
            var m = mb.ToMesh(name);
            m.RecalculateNormals();
            return m;
        }

        // ---- contour du coussin (raccord de couture)
        static List<Vector3> CushionOutline(float w, float d)
        {
            const int per = 24;
            var pts = new List<Vector3>(per * 4);
            for (int side = 0; side < 4; side++)
                for (int k = 0; k < per; k++)
                {
                    float a = k / (float)per;
                    float u, v;
                    if (side == 0) { u = -1f + 2f * a; v = -1f; }
                    else if (side == 1) { u = 1f; v = -1f + 2f * a; }
                    else if (side == 2) { u = 1f - 2f * a; v = 1f; }
                    else { u = -1f; v = 1f - 2f * a; }
                    float arrondi = 1f - 0.15f * Mathf.Pow(Mathf.Abs(u * v), 1.7f);
                    pts.Add(new Vector3(u * w * 0.5f * arrondi, 0f, v * d * 0.5f * arrondi));
                }
            return pts;
        }

        // ---- tube le long d'une polyligne (coutures, sillons)
        static Mesh Tube(string name, List<Vector3> pts, float rad, int segs = 6, bool closed = true)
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
                    mb.Add(p0 + off, off.normalized, new Vector2(i / (float)count * 6f, j / (float)segs));
                }
                for (int j = 0; j < segs; j++)
                    mb.Quad(b + j, b + j + 1, b + segs + 1 + j, b + segs + 1 + j + 1, false);
            }
            return mb.ToMesh(name);
        }

        static void AddCoussinCouture(GameObject coussin, float w, float d)
        {
            var pts = CushionOutline(w, d);
            Part(coussin.name + "_Couture", coussin.transform, Vector3.zero,
                 Tube("CoutureM_" + coussin.name, pts, 0.0032f, 6, true), filMat);
        }

        // ---- traversin : axe Z, profil bombé, embouts froncés en rosette
        static float TravRadius(float z, float len, float rEnd)
        {
            float u = (z + len * 0.5f) / len;
            float s = Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI);
            float r = Mathf.Lerp(rEnd, rEnd * 1.05f, Mathf.Pow(s, 0.80f));
            float gz = Mathf.Abs(Mathf.Abs(z) - (len * 0.5f - 0.03f));
            r *= 1f - 0.055f * Mathf.Exp(-Mathf.Pow(gz / 0.006f, 2f));
            float toEnd = Mathf.Min(len * 0.5f - z, z + len * 0.5f);
            float gather = Mathf.Clamp01(toEnd / 0.055f);
            r *= Mathf.Lerp(0.80f, 1f, Mathf.Sqrt(gather));
            return r;
        }

        static Mesh Traversin(string name, float len, float rEnd)
        {
            const int NR = 56, NS = 40, NC = 10;
            var mb = new MB();
            var idx = new int[NR + 1, NS + 1];
            for (int i = 0; i <= NR; i++)
            {
                float z = Mathf.Lerp(-len * 0.5f, len * 0.5f, i / (float)NR);
                float toEnd = Mathf.Min(len * 0.5f - z, z + len * 0.5f);
                float gather = Mathf.Clamp01(toEnd / 0.055f);
                for (int j = 0; j <= NS; j++)
                {
                    float a = 2f * Mathf.PI * j / NS;
                    float ripple = 1f + 0.070f * (1f - gather) * Mathf.Cos(a * 9f + 0.6f);
                    float r = TravRadius(z, len, rEnd) * ripple;
                    idx[i, j] = mb.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, z),
                                       new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f),
                                       new Vector2(i / (float)NR * 4f, j / (float)NS * 2f));
                }
            }
            for (int i = 0; i < NR; i++)
                for (int j = 0; j < NS; j++)
                    mb.Quad(idx[i, j], idx[i, j + 1], idx[i + 1, j], idx[i + 1, j + 1], false);

            foreach (int e in new[] { -1, 1 })
            {
                float zEnd = e * len * 0.5f;
                int cIdx = mb.Add(new Vector3(0f, 0f, zEnd - e * 0.014f),
                                  new Vector3(0f, 0f, e), new Vector2(0.5f, 0.5f));
                var starts = new List<int>();
                for (int c = 1; c <= NC; c++)
                {
                    float rho = c / (float)NC;
                    float zc = zEnd - e * 0.014f * (1f - Mathf.Pow(rho, 1.6f));
                    starts.Add(mb.v.Count);
                    for (int j = 0; j <= NS; j++)
                    {
                        float a = 2f * Mathf.PI * j / NS;
                        float ripple = 1f + 0.070f * Mathf.Cos(a * 9f + 0.6f);
                        float r = rho * rEnd * 0.80f * ripple;
                        float zz = zc + e * 0.0025f * Mathf.Cos(a * 8f + 0.6f) *
                                   Mathf.Sin(rho * Mathf.PI) * (1f - rho);
                        mb.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, zz),
                               new Vector3(0f, 0f, e),
                               new Vector2(Mathf.Cos(a) * rho * 0.5f + 0.5f, Mathf.Sin(a) * rho * 0.5f + 0.5f));
                    }
                }
                int r0 = starts[0];
                for (int j = 0; j < NS; j++)
                {
                    if (e > 0) { mb.t.Add(cIdx); mb.t.Add(r0 + j); mb.t.Add(r0 + j + 1); }
                    else { mb.t.Add(cIdx); mb.t.Add(r0 + j + 1); mb.t.Add(r0 + j); }
                }
                for (int c = 0; c < NC - 1; c++)
                {
                    int ra = starts[c], rb = starts[c + 1];
                    for (int j = 0; j < NS; j++)
                        mb.Quad(ra + j, ra + j + 1, rb + j, rb + j + 1, e > 0);
                }
            }

            var m = mb.ToMesh(name);
            m.RecalculateNormals();
            return m;
        }

        // ---- rouleau capsule sur Z (plis arrondis du plaid)
        static Mesh CapsuleZ(string name, float r, float len, int seg = 18, int ring = 22)
        {
            var mb = new MB();
            var idx = new int[ring + 1, seg + 1];
            for (int i = 0; i <= ring; i++)
            {
                float t = i / (float)ring;
                float z = Mathf.Lerp(-(len * 0.5f + r), len * 0.5f + r, t);
                float over = Mathf.Max(0f, Mathf.Abs(z) - len * 0.5f);
                float rr = Mathf.Sqrt(Mathf.Max(0f, r * r - over * over));
                if (rr < 0.0002f) rr = 0.0002f;
                for (int j = 0; j <= seg; j++)
                {
                    float a = 2f * Mathf.PI * j / seg;
                    float axial = over > 0f ? Mathf.Sign(z) * (over / r) : 0f;
                    var nn = new Vector3(Mathf.Cos(a) * (rr / r), Mathf.Sin(a) * (rr / r), axial).normalized;
                    idx[i, j] = mb.Add(new Vector3(Mathf.Cos(a) * rr, Mathf.Sin(a) * rr, z), nn,
                                       new Vector2(i / (float)ring * 2f, j / (float)seg));
                }
            }
            for (int i = 0; i < ring; i++)
                for (int j = 0; j < seg; j++)
                    mb.Quad(idx[i, j], idx[i, j + 1], idx[i + 1, j], idx[i + 1, j + 1], false);
            var m = mb.ToMesh(name);
            m.RecalculateNormals();
            return m;
        }

        // ---- plaid : nappe épaisse qui retombe de l'accoudoir sur le matelas
        static Mesh PlaidDrape(string name, Vector2[] ctrl, float z0, float z1, float thick)
        {
            const int NS = 56, NT = 18;
            var p = new Vector2[NS + 1];
            var nrm = new Vector2[NS + 1];
            for (int i = 0; i <= NS; i++)
            {
                float t = i / (float)NS * (ctrl.Length - 1);
                int i1 = Mathf.Clamp(Mathf.FloorToInt(t), 0, ctrl.Length - 1);
                int i0 = Mathf.Clamp(i1 - 1, 0, ctrl.Length - 1);
                int i2 = Mathf.Clamp(i1 + 1, 0, ctrl.Length - 1);
                int i3 = Mathf.Clamp(i1 + 2, 0, ctrl.Length - 1);
                p[i] = Catmull(ctrl[i0], ctrl[i1], ctrl[i2], ctrl[i3], t - Mathf.Floor(t));
            }
            for (int i = 0; i <= NS; i++)
            {
                Vector2 tg = p[Mathf.Min(i + 1, NS)] - p[Mathf.Max(i - 1, 0)];
                tg.Normalize();
                nrm[i] = new Vector2(tg.y, -tg.x);
            }

            var mb = new MB();
            var offs = new int[2];
            int k = 0;
            for (int side = 1; side >= -1; side -= 2)
            {
                offs[k++] = mb.v.Count;
                for (int i = 0; i <= NS; i++)
                    for (int j = 0; j <= NT; j++)
                    {
                        float t = j / (float)NT;
                        float z = Mathf.Lerp(z0, z1, t);
                        float lobes = 0.0025f * (0.5f + 0.5f * Mathf.Cos(3f * Mathf.PI * 2f * (t - 0.5f)));
                        float wave = 0.0012f * Mathf.Sin(i / (float)NS * Mathf.PI * 3.2f + t * 2.5f);
                        float off = side * (thick * 0.5f) + lobes + wave;
                        mb.Add(new Vector3(p[i].x + nrm[i].x * off, p[i].y + nrm[i].y * off, z),
                               new Vector3(nrm[i].x, nrm[i].y, 0f) * side,
                               new Vector2(i / (float)NS * 3f, t));
                    }
                for (int i = 0; i < NS; i++)
                    for (int j = 0; j < NT; j++)
                        mb.Quad(offs[k - 1] + i * (NT + 1) + j, offs[k - 1] + i * (NT + 1) + j + 1,
                                offs[k - 1] + (i + 1) * (NT + 1) + j, offs[k - 1] + (i + 1) * (NT + 1) + j + 1, side < 0);
            }
            int top = offs[0], bot = offs[1];
            for (int i = 0; i < NS; i++)
                for (int e = 0; e < 2; e++)
                {
                    int j = e == 0 ? 0 : NT;
                    mb.Quad(top + i * (NT + 1) + j, top + (i + 1) * (NT + 1) + j,
                            bot + i * (NT + 1) + j, bot + (i + 1) * (NT + 1) + j, e == 0);
                }
            for (int j = 0; j < NT; j++)
            {
                mb.Quad(top + j, top + j + 1, bot + j, bot + j + 1, true);
                mb.Quad(top + NS * (NT + 1) + j, top + NS * (NT + 1) + j + 1,
                        bot + NS * (NT + 1) + j, bot + NS * (NT + 1) + j + 1, false);
            }
            var m = mb.ToMesh(name);
            m.RecalculateNormals();
            return m;
        }

        static Vector2 Catmull(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
        {
            float t2 = t * t, t3 = t2 * t;
            return 0.5f * ((2f * p1) + (-p0 + p2) * t +
                           (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                           (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        // ---- mesures du placement (sommets du mesh tournés, en repère banquette)
        static Vector3[] RotatedVerts(Mesh mesh, Quaternion rot)
        {
            var vs = mesh.vertices;
            for (int i = 0; i < vs.Length; i++) vs[i] = rot * vs[i];
            return vs;
        }

        static float Ext(Vector3[] vs, int axis, bool max)
        {
            float v = max ? float.NegativeInfinity : float.PositiveInfinity;
            for (int i = 0; i < vs.Length; i++)
            {
                float c = axis == 0 ? vs[i].x : axis == 1 ? vs[i].y : vs[i].z;
                if (max ? c > v : c < v) v = c;
            }
            return v;
        }

        static float MaxZBelow(Vector3[] vs, float yOffset, float yLimit)
        {
            float z = float.NegativeInfinity;
            for (int i = 0; i < vs.Length; i++)
                if (vs[i].y + yOffset < yLimit && vs[i].z > z) z = vs[i].z;
            return z;
        }

        // ------------------------------------------------------------------ montage
        public static void Build(Transform parent, float ye)
        {
            Mats();

            var g = BuildKit.Group("Banquette_Bois", parent);
            g.position = new Vector3(-38.06f, ye, 83.80f);
            g.rotation = Quaternion.identity;

            // ---- charpente bois : pieds, traverses, accoudoirs et dossier
            BenchFrameGenerator.Build(g, Hex("#5A3825"), 10, 2025);

            // ---- matelas capitonné
            var boutons = new[]
            {
                new Vector2(-0.520f, -0.135f), new Vector2(-0.174f, -0.135f),
                new Vector2(0.174f, -0.135f), new Vector2(0.520f, -0.135f),
                new Vector2(-0.520f, 0.145f), new Vector2(-0.174f, 0.145f),
                new Vector2(0.174f, 0.145f), new Vector2(0.520f, 0.145f)
            };
            var mt = Matelas("Banquette_Matelas_Mesh", new Vector3(1.545f, 0.195f, 0.680f), 0.045f, boutons, 0.022f);
            var matelas = Part("Banquette_Matelas", g, new Vector3(0f, 0.418f, -0.020f), mt, velours);

            // passepoil
            var pp = Passepoil("Banquette_Passepoil_Mesh", new Vector2(0.775f, 0.345f), 0f, 0.0075f);
            Part("Banquette_Passepoil", g, new Vector3(0f, 0.418f, -0.020f), pp, passepoil);

            // boutons
            var boutonMesh = Lathe("Banquette_Bouton_Mesh", new[]
            {
                new Vector2(0.019f, 0f), new Vector2(0.019f, 0.004f),
                new Vector2(0.013f, 0.010f), new Vector2(0.006f, 0.013f)
            }, 12);
            foreach (var b in boutons)
                Part("Banquette_Bouton_" + b.x.ToString("0.00") + "_" + b.y.ToString("0.00"), g,
                     new Vector3(b.x, 0.494f, b.y - 0.020f), boutonMesh, boutonMat);

            // ---- coussins : trois coussins gonflés, jamais alignés, adossés au dossier
            float yAssise = 0.418f + mt.bounds.max.y;

            // traversin crème à gauche, axe Z contre l'accoudoir
            const float travLen = 0.57f, travR = 0.105f;
            var travMesh = Traversin("Banquette_Traversin_Mesh", travLen, travR);
            var travRot = Quaternion.Euler(0f, 1.5f, 0f);
            var travVs = RotatedVerts(travMesh, travRot);
            float travX = -0.7945f - Ext(travVs, 0, false);
            float travY = yAssise - 0.015f - Ext(travVs, 1, false);
            var traversin = Part("Banquette_Traversin", g, new Vector3(travX, travY, 0.020f),
                 travMesh, traversinMat);
            traversin.transform.localRotation = travRot;
            foreach (int e in new[] { -1, 1 })
                BuildKit.Sph("Banquette_Traversin_Pompon_" + (e < 0 ? "G" : "D"), traversin.transform,
                     new Vector3(0f, 0f, e * (travLen * 0.5f - 0.014f)),
                     Vector3.one * 0.042f, boutonMat);

            // coussin A crème : dossier gauche, à 10 cm du traversin
            var meshA = Coussin("Banquette_Coussin_A_Mesh", 0.50f, 0.50f, 1.3f);
            var rotA = Quaternion.Euler(-75f, 5f, 1f);
            var vsA = RotatedVerts(meshA, rotA);
            float yA = yAssise - 0.015f - Ext(vsA, 1, false);
            float xA = travX + Ext(travVs, 0, true) + 0.100f - Ext(vsA, 0, false);
            float zA = 0.311f - MaxZBelow(vsA, yA, 0.906f);
            var coussinA = Part("Banquette_Coussin_A_Creme", g, new Vector3(xA, yA, zA), meshA, creme);
            coussinA.transform.localRotation = rotA;
            AddCoussinCouture(coussinA, 0.50f, 0.50f);

            // coussin B terracotta rayé : devant A, décalé à droite
            var meshB = Coussin("Banquette_Coussin_B_Mesh", 0.45f, 0.45f, 3.7f);
            var rotB = Quaternion.Euler(-65f, 25f, -1.5f);
            var vsB = RotatedVerts(meshB, rotB);
            float yB = yAssise - 0.018f - Ext(vsB, 1, false);
            var coussinB = Part("Banquette_Coussin_B_Terracotta", g,
                 new Vector3(xA + 0.200f, yB, zA - 0.210f), meshB, raye);
            coussinB.transform.localRotation = rotB;
            AddCoussinCouture(coussinB, 0.45f, 0.45f);

            // coussin C moutarde : angle droit, contre dossier et accoudoir
            var meshC = Coussin("Banquette_Coussin_C_Mesh", 0.40f, 0.40f, 6.1f);
            var rotC = Quaternion.Euler(-78f, 7f, 1.3f);
            var vsC = RotatedVerts(meshC, rotC);
            float yC = yAssise - 0.016f - Ext(vsC, 1, false);
            float xC = 0.796f - Ext(vsC, 0, true);
            float zC = 0.311f - MaxZBelow(vsC, yC, 0.906f);
            var coussinC = Part("Banquette_Coussin_C_Moutarde", g, new Vector3(xC, yC, zC), meshC, moutarde);
            coussinC.transform.localRotation = rotC;
            AddCoussinCouture(coussinC, 0.40f, 0.40f);

            // ---- plaid plié en trois sur l'accoudoir droit, retombant sur l'assise
            var plaid = BuildKit.Group("Banquette_Plaid_Droit", g);
            Part("Banquette_Plaid_Base", plaid, new Vector3(0.836f, 0.669f, -0.140f),
                 BevelBox("Banquette_Plaid_Base_Mesh", new Vector3(0.100f, 0.004f, 0.340f), 0.0015f), plaidMat);
            var pliMesh = CapsuleZ("Banquette_Plaid_Pli_Mesh", 0.0062f, 0.335f);
            int pi = 0;
            foreach (float dx in new[] { -0.013f, 0f, 0.013f })
                Part("Banquette_Plaid_Pli_" + pi++, plaid,
                     new Vector3(0.836f + dx, 0.6725f, -0.140f), pliMesh, plaidMat);

            var ctrlPlaid = new[]
            {
                new Vector2(0.786f, 0.676f), new Vector2(0.778f, 0.668f),
                new Vector2(0.758f, 0.638f), new Vector2(0.726f, 0.598f),
                new Vector2(0.694f, 0.562f), new Vector2(0.668f, 0.536f),
                new Vector2(0.650f, 0.530f)
            };
            Part("Banquette_Plaid_Retombe", plaid, Vector3.zero,
                 PlaidDrape("Banquette_Plaid_Retombe_Mesh", ctrlPlaid, -0.310f, 0.030f, 0.007f), plaidMat);

            // ---- ombre de contact
            var sh = new GameObject("Banquette_Ombre_Contact");
            sh.transform.SetParent(g, false);
            sh.transform.localPosition = new Vector3(0f, 0.004f, 0f);
            sh.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            sh.transform.localScale = new Vector3(2.30f, 1.30f, 1f);
            var fmf = sh.AddComponent<MeshFilter>();
            fmf.sharedMesh = QuadMesh("Ombre_Quad");
            var fmr = sh.AddComponent<MeshRenderer>();
            fmr.sharedMaterial = ombreMat;
            fmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            fmr.receiveShadows = false;
        }

        static Mesh QuadMesh(string name)
        {
            var mb = new MB();
            mb.Add(new Vector3(-0.5f, -0.5f, 0f), Vector3.up, new Vector2(0f, 0f));
            mb.Add(new Vector3(0.5f, -0.5f, 0f), Vector3.up, new Vector2(1f, 0f));
            mb.Add(new Vector3(-0.5f, 0.5f, 0f), Vector3.up, new Vector2(0f, 1f));
            mb.Add(new Vector3(0.5f, 0.5f, 0f), Vector3.up, new Vector2(1f, 1f));
            mb.Quad(0, 1, 2, 3, true);
            var m = mb.ToMesh(name);
            m.RecalculateNormals();
            return m;
        }
    }
}
