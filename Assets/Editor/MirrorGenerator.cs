using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ennejma.EditorTools
{
    public static class MirrorGenerator
    {
        static readonly Color WoodColor = new Color(0.306f, 0.188f, 0.125f);
        static readonly Color GoldColor = new Color(0.722f, 0.573f, 0.227f);
        static readonly Color PatinaColor = new Color(0.586f, 0.454f, 0.170f);

        const int ArcSegments = 64;
        const string CubePath = BuildKit.TextureFolder + "/Z2_Miroir_Environnement.cubemap";

        static readonly Vector2[] Profile =
        {
            new Vector2(0.063f, 0.048f),
            new Vector2(0.059f, 0.048f),
            new Vector2(0.059f, 0.044f),
            new Vector2(0.053f, 0.044f),
            new Vector2(0.053f, 0.054f),
            new Vector2(0.045f, 0.054f),
            new Vector2(0.045f, 0.050f),
            new Vector2(0.005f, 0.050f),
            new Vector2(0.002f, 0.049f),
            new Vector2(0.000f, 0.046f),
            new Vector2(0.000f, 0.000f),
            new Vector2(0.060f, 0.000f),
            new Vector2(0.060f, 0.043f),
            new Vector2(0.063f, 0.043f),
        };

        static readonly int[] SegmentMat = { 2, 3, 1, 3, 2, 3, 0, 0, 0, 0, 1, 1, 1, 1 };

        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        sealed class MBX
        {
            readonly List<Vector3> v = new List<Vector3>();
            readonly List<Vector3> n = new List<Vector3>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<int> t = new List<int>();

            public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector2 ua, Vector2 ub, Vector2 uc, Vector3 hint)
                => Tri(a, b, c, ua, ub, uc, hint, hint, hint);

            public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector2 ua, Vector2 ub, Vector2 uc,
                            Vector3 na, Vector3 nb, Vector3 nc)
            {
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), na + nb + nc) < 0f)
                {
                    Vector3 sw = b; b = c; c = sw;
                    Vector2 su = ub; ub = uc; uc = su;
                    Vector3 sn = nb; nb = nc; nc = sn;
                }
                int i = v.Count;
                v.Add(a); v.Add(b); v.Add(c);
                n.Add(na); n.Add(nb); n.Add(nc);
                uv.Add(ua); uv.Add(ub); uv.Add(uc);
                t.Add(i); t.Add(i + 1); t.Add(i + 2);
            }

            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d,
                             Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud, Vector3 hint)
                => Quad(a, b, c, d, ua, ub, uc, ud, hint, hint, hint, hint);

            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d,
                             Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud,
                             Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd)
            {
                Tri(a, b, c, ua, ub, uc, na, nb, nc);
                Tri(a, c, d, ua, uc, ud, na, nc, nd);
            }

            public Mesh Build(string name)
            {
                var m = new Mesh { name = name };
                if (v.Count > 65000) m.indexFormat = IndexFormat.UInt32;
                m.SetVertices(v);
                m.SetNormals(n);
                m.SetUVs(0, uv);
                m.SetTriangles(t, 0);
                m.RecalculateBounds();
                m.RecalculateTangents();
                return m;
            }
        }
        public static Transform Build(Transform parent, Vector3 pos, float yaw, float width, float height, float archRise)
        {
            mats.Clear();
            var root = BuildKit.Group("Miroir_Oriental", parent, pos, new Vector3(0f, yaw, 0f));
            var gCadre = BuildKit.Group("Cadre", root);
            var gDorures = BuildKit.Group("Dorures", root);
            var gOrn = BuildKit.Group("Ornements", root);
            var gVerre = BuildKit.Group("Verre", root);
            var gSus = BuildKit.Group("Suspension", root);

            var contour = new Contour(width * 0.5f, height, archRise);

            var wood = WoodMat("Z2M_Miroir_Noyer", 1.15f, 0.40f);
            var dark = WoodMat("Z2M_Miroir_Noyer_Creux", 0.74f, 0.32f);
            var gold = MatColor("Z2M_Miroir_Or", GoldColor, 0.62f, 0.90f);
            var patina = MatColor("Z2M_Miroir_Or_Patine", PatinaColor, 0.50f, 0.82f);

            BuildFrame(contour, gCadre, gDorures, wood, dark, gold, patina);
            BuildGlass(contour, gVerre);
            BuildOrnaments(contour, height, width * 0.5f, gOrn, wood, gold);
            BuildSuspension(height, width * 0.5f, gSus, gold);
            BuildProbe(height, root);

            Debug.Log("[Z2] Miroir oriental " + width.ToString("F2") + " x " + height.ToString("F2") +
                      " m, arc brise " + archRise.ToString("F2") + " m, reflet bake.");
            return root;
        }

        static GameObject MeshGo(string name, Transform parent, MBX b, Material m, bool noShadow = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = b.Build(name);
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = m;
            if (noShadow)
            {
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
            go.isStatic = true;
            return go;
        }

        static Material MatColor(string name, Color c, float smooth, float metallic)
        {
            if (mats.TryGetValue(name, out var m) && m != null) return m;
            m = BuildKit.Mat(name, c, smooth, metallic);
            mats[name] = m;
            return m;
        }
        sealed class Contour
        {
            public readonly List<Vector2> P = new List<Vector2>();
            public readonly List<Vector2> N = new List<Vector2>();
            public readonly List<Vector2> M = new List<Vector2>();
            public readonly List<float> Len = new List<float>();
            public readonly float Spring, ThetaEnd, Radius, ArchLength, Total;

            public Contour(float a, float h, float rise)
            {
                Spring = h - rise;
                Radius = (a * a + rise * rise) / (2f * a);
                float cx = a - Radius;
                ThetaEnd = Mathf.Atan2(rise, -cx);
                ArchLength = 2f * Radius * ThetaEnd;

                P.Add(new Vector2(-a, 0f));
                P.Add(new Vector2(a, 0f));
                P.Add(new Vector2(a, Spring));
                for (int k = 1; k <= ArcSegments; k++)
                {
                    float th = ThetaEnd * k / ArcSegments;
                    P.Add(new Vector2(cx + Radius * Mathf.Cos(th), Spring + Radius * Mathf.Sin(th)));
                }
                for (int k = 1; k <= ArcSegments; k++)
                {
                    float th = Mathf.PI - ThetaEnd + ThetaEnd * k / ArcSegments;
                    P.Add(new Vector2(-cx + Radius * Mathf.Cos(th), Spring + Radius * Mathf.Sin(th)));
                }

                int n = P.Count;
                for (int i = 0; i < n; i++)
                {
                    Vector2 d = P[(i + 1) % n] - P[i];
                    d.Normalize();
                    N.Add(new Vector2(-d.y, d.x));
                }
                Len.Add(0f);
                float len = 0f;
                for (int i = 0; i < n; i++)
                {
                    len += Vector2.Distance(P[i], P[(i + 1) % n]);
                    Len.Add(len);
                }
                Total = len;
                for (int i = 0; i < n; i++)
                {
                    Vector2 np = N[(i - 1 + n) % n];
                    Vector2 nn = N[i];
                    Vector2 mit = np + nn;
                    if (mit.sqrMagnitude < 1e-8f) mit = nn;
                    mit.Normalize();
                    float sc = 1f / Mathf.Max(0.25f, Vector2.Dot(mit, nn));
                    M.Add(mit * sc);
                }
            }

            public void Sample(float s, out Vector2 p, out Vector2 tan, out Vector2 inner)
            {
                int n = P.Count;
                s = Mathf.Clamp(s, 0f, Total);
                int i = 0;
                while (i < n - 1 && Len[i + 1] <= s) i++;
                float seg = Mathf.Max(1e-6f, Len[i + 1] - Len[i]);
                float t = (s - Len[i]) / seg;
                p = Vector2.Lerp(P[i], P[(i + 1) % n], t);
                tan = (P[(i + 1) % n] - P[i]).normalized;
                inner = N[i];
            }
        }

        static void BuildFrame(Contour c, Transform gCadre, Transform gDor,
                               Material wood, Material dark, Material gold, Material patina)
        {
            var mbW = new MBX();
            var mbD = new MBX();
            var mbG = new MBX();
            var mbP = new MBX();
            var targets = new[] { mbW, mbD, mbG, mbP };

            var pl = new float[Profile.Length + 1];
            for (int j = 0; j < Profile.Length; j++)
                pl[j + 1] = pl[j] + Vector2.Distance(Profile[j], Profile[(j + 1) % Profile.Length]);

            int n = c.P.Count;
            for (int i = 0; i < n; i++)
            {
                int i1 = (i + 1) % n;
                Vector2 pa = c.P[i], pb = c.P[i1];
                Vector2 ma = c.M[i], mb = c.M[i1];
                Vector2 inw = c.N[i];
                float s0 = c.Len[i], s1 = c.Len[i + 1];
                for (int j = 0; j < Profile.Length; j++)
                {
                    Vector2 q0 = Profile[j];
                    Vector2 q1 = Profile[(j + 1) % Profile.Length];
                    Vector2 e = q1 - q0;
                    Vector2 n2 = new Vector2(e.y, -e.x).normalized;
                    Vector3 n3 = new Vector3(inw.x * n2.x, inw.y * n2.x, -n2.y);
                    Vector3 p00 = new Vector3(pa.x + ma.x * q0.x, pa.y + ma.y * q0.x, -q0.y);
                    Vector3 p10 = new Vector3(pb.x + mb.x * q0.x, pb.y + mb.y * q0.x, -q0.y);
                    Vector3 p11 = new Vector3(pb.x + mb.x * q1.x, pb.y + mb.y * q1.x, -q1.y);
                    Vector3 p01 = new Vector3(pa.x + ma.x * q1.x, pa.y + ma.y * q1.x, -q1.y);
                    targets[SegmentMat[j]].Quad(p00, p10, p11, p01,
                        new Vector2(s0, pl[j]), new Vector2(s1, pl[j]),
                        new Vector2(s1, pl[j + 1]), new Vector2(s0, pl[j + 1]), n3);
                }
            }

            MeshGo("Cadre_Noyer", gCadre, mbW, wood);
            MeshGo("Cadre_Noyer_Creux", gCadre, mbD, dark);
            MeshGo("Dorures_Or", gDor, mbG, gold);
            MeshGo("Dorures_Or_Patine", gDor, mbP, patina);
        }
        static void BuildGlass(Contour c, Transform g)
        {
            var tex = GlassTex();
            var matMirror = GlassMat("Z2M_Miroir_Verre", Color.white, 1f, tex);
            var matBevel = GlassMat("Z2M_Miroir_Biseau", new Color(1.08f, 1.09f, 1.10f), 0.78f, tex);
            var matBack = MatColor("Z2M_Miroir_Fond_Verre", new Color(0.09f, 0.07f, 0.05f), 0.15f, 0f);

            float minX = 1e9f, maxX = -1e9f, minY = 1e9f, maxY = -1e9f;
            foreach (var p in c.P)
            {
                minX = Mathf.Min(minX, p.x);
                maxX = Mathf.Max(maxX, p.x);
                minY = Mathf.Min(minY, p.y);
                maxY = Mathf.Max(maxY, p.y);
            }
            Vector2 Map(Vector3 p) => new Vector2((p.x - minX) / (maxX - minX), (p.y - minY) / (maxY - minY));

            var bevel = new MBX();
            var flat = new MBX();
            var back = new MBX();
            int n = c.P.Count;
            for (int i = 0; i < n; i++)
            {
                int i1 = (i + 1) % n;
                Vector2 inw = c.N[i];
                Vector3 nb = new Vector3(-inw.x * 0.1667f, -inw.y * 0.1667f, -1f).normalized;
                Vector3 a0 = Off(c, i, 0.060f, -0.043f);
                Vector3 b0 = Off(c, i1, 0.060f, -0.043f);
                Vector3 b1 = Off(c, i1, 0.075f, -0.0455f);
                Vector3 a1 = Off(c, i, 0.075f, -0.0455f);
                bevel.Quad(a0, b0, b1, a1,
                    new Vector2(c.Len[i], 0f), new Vector2(c.Len[i + 1], 0f),
                    new Vector2(c.Len[i + 1], 0.015f), new Vector2(c.Len[i], 0.015f), nb);
            }

            Vector3 cent = Vector3.zero;
            for (int i = 0; i < n; i++) cent += Off(c, i, 0.075f, -0.0455f);
            cent /= n;
            Vector3 centBack = cent + new Vector3(0f, 0f, 0.005f);
            for (int i = 0; i < n; i++)
            {
                int i1 = (i + 1) % n;
                Vector3 a = Off(c, i, 0.075f, -0.0455f);
                Vector3 b = Off(c, i1, 0.075f, -0.0455f);
                flat.Tri(cent, a, b, Map(cent), Map(a), Map(b), Vector3.back);
                Vector3 a2 = Off(c, i, 0.0595f, -0.0405f);
                Vector3 b2 = Off(c, i1, 0.0595f, -0.0405f);
                back.Tri(centBack, a2, b2, Map(centBack), Map(a2), Map(b2), Vector3.back);
            }

            MeshGo("Verre_Biseau", g, bevel, matBevel, true);
            MeshGo("Verre_Miroir", g, flat, matMirror, true);
            MeshGo("Verre_Fond", g, back, matBack, true);
        }

        static Vector3 Off(Contour c, int i, float u, float z)
        {
            Vector2 p = c.P[i] + c.M[i] * u;
            return new Vector3(p.x, p.y, z);
        }
        static Material WoodMat(string name, float mul, float smooth)
        {
            if (mats.TryGetValue(name, out var m) && m != null) return m;
            var tex = WoodTex();
            var nrm = WoodNormalTex();
            var tint = new Color(WoodColor.r * mul, WoodColor.g * mul, WoodColor.b * mul, 1f);
            m = BuildKit.TexMat(name, () => tex, new Vector2(1f / 0.95f, 1f / 0.32f), smooth, tint);
            m.SetTexture("_BumpMap", nrm);
            m.SetFloat("_BumpScale", 0.75f);
            m.EnableKeyword("_NORMALMAP");
            EditorUtility.SetDirty(m);
            mats[name] = m;
            return m;
        }

        static Material GlassMat(string name, Color tint, float smooth, Texture2D tex)
        {
            var m = BuildKit.TexMat(name, () => tex, Vector2.one, smooth, tint, 0f, 1f);
            m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            m.SetFloat("_SpecularHighlights", 0f);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Texture2D WoodTex() => BuildKit.ProcTexture("Z2_Miroir_Bois_v1", 256, 128, (u, v) =>
        {
            float warp = Mathf.Sin(v * 7.3f + Mathf.Sin(u * 3.1f) * 1.2f);
            float rings = 0.5f + 0.5f * Mathf.Sin((v * 17f + warp * 2.4f) * Mathf.PI);
            float fine = 0.5f + 0.5f * Mathf.Sin((v * 121f + u * 23f) * Mathf.PI);
            float g = 0.80f + 0.13f * rings + 0.05f * fine;
            float vein = Mathf.Pow(Mathf.Abs(Mathf.Sin((v * 9.7f + Mathf.Sin(u * 2.3f) * 0.8f) * Mathf.PI)), 8f);
            g -= 0.06f * vein;
            return new Color(g, g, g);
        });

        static Texture2D GlassTex() => BuildKit.ProcTexture("Z2_Miroir_Verre_v1", 128, 128, (u, v) =>
        {
            float g = 1f + 0.030f * (1f - u) * v;
            return new Color(0.835f * g, 0.847f * g, 0.855f * g);
        });

        static Texture2D WoodNormalTex()
        {
            const string path = BuildKit.TextureFolder + "/Z2_Miroir_Bois_Normal_v1.png";
            BuildKit.ProcTexture("Z2_Miroir_Bois_Normal_v1", 256, 128, (u, v) =>
            {
                float h0 = WH(u, v);
                float hu = WH(u + 1f / 256f, v) - h0;
                float hv = WH(u, v + 1f / 128f) - h0;
                var n = new Vector3(-hu * 6f, -hv * 6f, 1f).normalized;
                return new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f);
            });
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null && imp.textureType != TextureImporterType.NormalMap)
            {
                imp.textureType = TextureImporterType.NormalMap;
                imp.sRGBTexture = false;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.mipmapEnabled = true;
                imp.anisoLevel = 4;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static float WH(float u, float v)
        {
            float warp = Mathf.Sin(v * 7.3f + Mathf.Sin(u * 3.1f) * 1.2f);
            return 0.5f + 0.5f * Mathf.Sin((v * 17f + warp * 2.4f) * Mathf.PI)
                 + 0.15f * Mathf.Sin((v * 121f + u * 23f) * Mathf.PI);
        }

        static Vector2 UVAt(Vector3 p) => new Vector2(p.x, p.y);

        static void Star(MBX b, Vector2 c, float rOut, float rIn, float zBase, float rise, float topScale,
                         Vector2 e1, Vector2 e2)
        {
            const int br = 8;
            int n = br * 2;
            var bot = new Vector3[n];
            var top = new Vector3[n];
            for (int k = 0; k < n; k++)
            {
                float ang = k * Mathf.PI / br;
                float r = (k % 2 == 0) ? rOut : rIn;
                Vector2 d = e1 * Mathf.Cos(ang) + e2 * Mathf.Sin(ang);
                Vector2 pb = c + d * r;
                Vector2 pt = c + d * (r * topScale);
                bot[k] = new Vector3(pb.x, pb.y, zBase);
                top[k] = new Vector3(pt.x, pt.y, zBase - rise);
            }
            for (int k = 0; k < n; k++)
            {
                int k1 = (k + 1) % n;
                Vector3 hint = new Vector3((bot[k].x + bot[k1].x) * 0.5f - c.x,
                                           (bot[k].y + bot[k1].y) * 0.5f - c.y, -0.8f);
                b.Quad(bot[k], bot[k1], top[k1], top[k],
                       UVAt(bot[k]), UVAt(bot[k1]), UVAt(top[k1]), UVAt(top[k]), hint);
            }
            Vector3 c3 = new Vector3(c.x, c.y, zBase - rise);
            for (int k = 0; k < n; k++)
                b.Tri(c3, top[k], top[(k + 1) % n],
                      UVAt(c3), UVAt(top[k]), UVAt(top[(k + 1) % n]), Vector3.back);
        }

        static void Petal(MBX b, Vector2 c, Vector2 dir, float len, float halfW, float z, float ridge)
        {
            Vector2 side = new Vector2(-dir.y, dir.x);
            Vector2 mid = c + dir * (len * 0.46f);
            Vector3 B = new Vector3(c.x, c.y, z);
            Vector3 L = new Vector3(mid.x + side.x * halfW, mid.y + side.y * halfW, z);
            Vector3 R = new Vector3(mid.x - side.x * halfW, mid.y - side.y * halfW, z);
            Vector3 T = new Vector3(c.x + dir.x * len, c.y + dir.y * len, z);
            Vector3 K = new Vector3(mid.x, mid.y, z - ridge);
            b.Tri(B, L, K, UVAt(B), UVAt(L), UVAt(K), Vector3.back);
            b.Tri(L, T, K, UVAt(L), UVAt(T), UVAt(K), Vector3.back);
            b.Tri(T, R, K, UVAt(T), UVAt(R), UVAt(K), Vector3.back);
            b.Tri(R, B, K, UVAt(R), UVAt(B), UVAt(K), Vector3.back);
        }

        static void Leaf(MBX b, Vector2 baseP, Vector2 dir, Vector2 perp, float len, float halfW, float z, float ridge)
        {
            Vector2 mid = baseP + dir * (len * 0.46f) + perp * (len * 0.03f);
            Vector2 tip = baseP + dir * len + perp * (len * 0.10f);
            Vector3 B = new Vector3(baseP.x, baseP.y, z);
            Vector3 L = new Vector3(mid.x + perp.x * halfW, mid.y + perp.y * halfW, z);
            Vector3 R = new Vector3(mid.x - perp.x * halfW, mid.y - perp.y * halfW, z);
            Vector3 T = new Vector3(tip.x, tip.y, z);
            Vector3 K = new Vector3(mid.x, mid.y, z - ridge);
            b.Tri(B, L, K, UVAt(B), UVAt(L), UVAt(K), Vector3.back);
            b.Tri(L, T, K, UVAt(L), UVAt(T), UVAt(K), Vector3.back);
            b.Tri(T, R, K, UVAt(T), UVAt(R), UVAt(K), Vector3.back);
            b.Tri(R, B, K, UVAt(R), UVAt(B), UVAt(K), Vector3.back);
        }
        static void BuildOrnaments(Contour c, float height, float a, Transform g, Material wood, Material gold)
        {
            var mbW = new MBX();
            var mbG = new MBX();

            for (int s = -1; s <= 1; s += 2)
            {
                for (int k = 0; k < 7; k++)
                {
                    float y = 0.09f + k * 0.06f;
                    if (y > c.Spring - 0.05f) break;
                    Star(mbW, new Vector2(s * (a - 0.025f), y), 0.009f, 0.0042f, -0.050f, 0.0025f, 0.68f,
                         new Vector2(0f, 1f), new Vector2(-s, 0f));
                }
            }

            float sArch = 2f * a + c.Spring;
            for (float s = sArch + 0.035f; s <= sArch + c.ArchLength - 0.105f; s += 0.06f)
            {
                c.Sample(s, out Vector2 p, out Vector2 tan, out Vector2 inw);
                Star(mbW, p + inw * 0.025f, 0.009f, 0.0042f, -0.050f, 0.0025f, 0.68f, tan, inw);
            }

            for (int s = -1; s <= 1; s += 2)
            {
                var cc = new Vector2(s * (a - 0.035f), 0.035f);
                for (int k = 0; k < 8; k++)
                {
                    float ang = k * Mathf.PI * 0.25f;
                    Petal(mbW, cc, new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)), 0.034f, 0.011f, -0.050f, 0.005f);
                }
                SphInto(mbG, new Vector3(cc.x, cc.y, -0.0505f), 0.0065f);
            }

            float L = c.Total;
            for (float s = 0.012f; s <= L - 0.05f; s += 0.035f)
            {
                c.Sample(s, out Vector2 p, out _, out Vector2 inw);
                Vector2 q = p + inw * 0.012f;
                SphInto(mbG, new Vector3(q.x, q.y, -0.0490f), 0.0035f, 8, 5);
            }

            var crest = new Vector2(0f, height - 0.022f);
            float[] angs = { -58f, -38f, -19f, 0f, 19f, 38f, 58f };
            float[] lens = { 0.048f, 0.060f, 0.072f, 0.085f, 0.072f, 0.060f, 0.048f };
            float[] ws = { 0.012f, 0.014f, 0.016f, 0.018f, 0.016f, 0.014f, 0.012f };
            for (int k = 0; k < 7; k++)
            {
                float rad = angs[k] * Mathf.Deg2Rad;
                var dir = new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
                var perp = new Vector2(dir.y, -dir.x);
                Leaf(mbW, crest, dir, perp, lens[k], ws[k], -0.0505f, 0.007f);
            }
            TorusInto(mbG, new Vector3(0f, height - 0.019f, -0.0525f), Vector3.forward, 0.016f, 0.0035f);
            SphInto(mbG, new Vector3(0f, height - 0.013f, -0.0540f), 0.006f);
            float tipY = crest.y + lens[3];
            SphInto(mbG, new Vector3(0f, tipY + 0.010f, -0.0555f), 0.011f);

            MeshGo("Ornements_Noyer", g, mbW, wood);
            MeshGo("Ornements_Or", g, mbG, gold);
        }

        static void SphInto(MBX b, Vector3 c, float r, int lon = 10, int lat = 6)
        {
            for (int i = 0; i < lat; i++)
            {
                float p0 = -Mathf.PI * 0.5f + Mathf.PI * i / lat;
                float p1 = -Mathf.PI * 0.5f + Mathf.PI * (i + 1) / lat;
                for (int j = 0; j < lon; j++)
                {
                    float t0 = Mathf.PI * 2f * j / lon;
                    float t1 = Mathf.PI * 2f * (j + 1) / lon;
                    Vector3 a = c + new Vector3(Mathf.Cos(p0) * Mathf.Cos(t0), Mathf.Cos(p0) * Mathf.Sin(t0), Mathf.Sin(p0)) * r;
                    Vector3 bb = c + new Vector3(Mathf.Cos(p0) * Mathf.Cos(t1), Mathf.Cos(p0) * Mathf.Sin(t1), Mathf.Sin(p0)) * r;
                    Vector3 cc = c + new Vector3(Mathf.Cos(p1) * Mathf.Cos(t1), Mathf.Cos(p1) * Mathf.Sin(t1), Mathf.Sin(p1)) * r;
                    Vector3 dd = c + new Vector3(Mathf.Cos(p1) * Mathf.Cos(t0), Mathf.Cos(p1) * Mathf.Sin(t0), Mathf.Sin(p1)) * r;
                    b.Quad(a, bb, cc, dd, UVAt(a), UVAt(bb), UVAt(cc), UVAt(dd),
                           (a - c).normalized, (bb - c).normalized, (cc - c).normalized, (dd - c).normalized);
                }
            }
        }

        static void TorusInto(MBX b, Vector3 c, Vector3 axis, float major, float minor, int seg = 24, int sides = 10)
        {
            axis = axis.normalized;
            Vector3 u = Vector3.Cross(axis, Mathf.Abs(axis.z) > 0.9f ? Vector3.up : Vector3.forward).normalized;
            Vector3 w = Vector3.Cross(axis, u).normalized;
            for (int i = 0; i < seg; i++)
            {
                float a0 = Mathf.PI * 2f * i / seg;
                float a1 = Mathf.PI * 2f * (i + 1) / seg;
                Vector3 r0 = u * Mathf.Cos(a0) + w * Mathf.Sin(a0);
                Vector3 r1 = u * Mathf.Cos(a1) + w * Mathf.Sin(a1);
                for (int j = 0; j < sides; j++)
                {
                    float b0 = Mathf.PI * 2f * j / sides;
                    float b1 = Mathf.PI * 2f * (j + 1) / sides;
                    Vector3 p00 = c + r0 * (major + minor * Mathf.Cos(b0)) + axis * (minor * Mathf.Sin(b0));
                    Vector3 p10 = c + r1 * (major + minor * Mathf.Cos(b0)) + axis * (minor * Mathf.Sin(b0));
                    Vector3 p11 = c + r1 * (major + minor * Mathf.Cos(b1)) + axis * (minor * Mathf.Sin(b1));
                    Vector3 p01 = c + r0 * (major + minor * Mathf.Cos(b1)) + axis * (minor * Mathf.Sin(b1));
                    Vector3 n00 = (r0 * Mathf.Cos(b0) + axis * Mathf.Sin(b0)).normalized;
                    Vector3 n10 = (r1 * Mathf.Cos(b0) + axis * Mathf.Sin(b0)).normalized;
                    Vector3 n11 = (r1 * Mathf.Cos(b1) + axis * Mathf.Sin(b1)).normalized;
                    Vector3 n01 = (r0 * Mathf.Cos(b1) + axis * Mathf.Sin(b1)).normalized;
                    b.Quad(p00, p10, p11, p01, UVAt(p00), UVAt(p10), UVAt(p11), UVAt(p01), n00, n10, n11, n01);
                }
            }
        }
        static void BuildSuspension(float height, float a, Transform g, Material gold)
        {
            var cord = MatColor("Z2M_Miroir_Cordon", new Color(0.213f, 0.152f, 0.103f), 0.20f, 0f);
            var rings = new MBX();
            for (int s = -1; s <= 1; s += 2)
            {
                float xr = s * a * 0.6833f;
                float yr = height - 0.062f;
                TorusInto(rings, new Vector3(xr, yr, -0.0545f), Vector3.forward, 0.0125f, 0.0028f);
                BuildKit.Cyl("Platine_Anneau", g, new Vector3(xr, yr, -0.0515f), 0.018f, 0.005f, gold,
                             new Vector3(90f, 0f, 0f));

                float xh = s * a * 0.45f;
                float yh = height + 0.072f;
                BuildKit.Cyl("Platine_Mur", g, new Vector3(xh, yh, 0.0075f), 0.016f, 0.005f, gold,
                             new Vector3(90f, 0f, 0f));
                BuildKit.Sph("Crochet_Mur", g, new Vector3(xh, yh, -0.001f), Vector3.one * 0.018f, gold);

                Vector3 ringTop = new Vector3(xr, yr + 0.0153f, -0.0545f);
                Vector3 elbow = new Vector3(s * a * 0.66f, height + 0.012f, -0.0540f);
                Vector3 hook = new Vector3(xh, yh - 0.006f, -0.001f);
                Rod("Cordon_1", g, ringTop, elbow, 0.0018f, cord);
                Rod("Cordon_2", g, elbow, hook, 0.0018f, cord);
            }
            MeshGo("Anneaux", g, rings, gold);
        }

        static void Rod(string name, Transform parent, Vector3 a, Vector3 b, float r, Material m)
        {
            Vector3 d = b - a;
            if (d.sqrMagnitude < 1e-8f) return;
            var go = BuildKit.Cyl(name, parent, (a + b) * 0.5f, r, d.magnitude, m);
            go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, d.normalized);
        }
        static void BuildProbe(float height, Transform root)
        {
            var go = new GameObject("Sonde_Reflet");
            go.transform.SetParent(root, false);
            go.transform.localPosition = new Vector3(0f, height * 0.5f, -0.12f);
            var p = go.AddComponent<ReflectionProbe>();
            p.mode = ReflectionProbeMode.Custom;
            p.size = new Vector3(3.2f, 2.8f, 3.2f);
            p.boxProjection = true;
            p.resolution = 256;
            p.hdr = false;
            p.importance = 1;
            p.nearClipPlane = 0.05f;
            p.farClipPlane = 30f;
        }

        public static void BakeReflection(Transform root)
        {
            if (root == null) return;
            var probe = root.GetComponentInChildren<ReflectionProbe>(true);
            if (probe == null) return;
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Debug.LogWarning("[Z2] Miroir : bake du reflet ignore (pas de GPU).");
                return;
            }

            var camGo = new GameObject("~Bake_Miroir");
            camGo.hideFlags = HideFlags.HideAndDontSave;
            var cam = camGo.AddComponent<Camera>();
            cam.transform.SetPositionAndRotation(probe.transform.position, Quaternion.identity);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.11f, 0.10f, 0.085f);
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 30f;
            cam.fieldOfView = 90f;
            cam.aspect = 1f;
            cam.allowHDR = false;
            cam.allowMSAA = false;

            bool active = root.gameObject.activeSelf;
            root.gameObject.SetActive(false);
            Cubemap cube = null;
            bool ok = false;
            var rt = new RenderTexture(256, 256, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var face = new Texture2D(256, 256, TextureFormat.RGBA32, false);
            bool async = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;
            try
            {
                cube = new Cubemap(256, TextureFormat.RGBA32, false);
                cam.targetTexture = rt;
                cam.transform.rotation = Quaternion.identity;
                cam.Render();
                CubemapFace[] faces =
                {
                    CubemapFace.PositiveX, CubemapFace.NegativeX,
                    CubemapFace.PositiveY, CubemapFace.NegativeY,
                    CubemapFace.PositiveZ, CubemapFace.NegativeZ,
                };
                Quaternion[] rots =
                {
                    Quaternion.Euler(0f, 90f, 0f), Quaternion.Euler(0f, -90f, 0f),
                    Quaternion.Euler(-90f, 0f, 0f), Quaternion.Euler(90f, 0f, 0f),
                    Quaternion.identity, Quaternion.Euler(0f, 180f, 0f),
                };
                for (int i = 0; i < 6; i++)
                {
                    cam.transform.rotation = rots[i];
                    cam.Render();
                    var prev = RenderTexture.active;
                    RenderTexture.active = rt;
                    face.ReadPixels(new Rect(0f, 0f, 256f, 256f), 0, 0, false);
                    face.Apply(false, false);
                    RenderTexture.active = prev;
                    cube.SetPixels(face.GetPixels(), faces[i], 0);
                }
                cube.Apply(false, false);
                ok = true;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[Z2] Miroir : bake impossible (" + ex.Message + ").");
                ok = false;
            }
            finally
            {
                ShaderUtil.allowAsyncCompilation = async;
                cam.targetTexture = null;
                root.gameObject.SetActive(active);
                Object.DestroyImmediate(camGo);
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(face);
            }

            if (!ok || cube == null)
            {
                if (cube != null) Object.DestroyImmediate(cube);
                Debug.LogWarning("[Z2] Miroir : echec du rendu de la cubemap de reflet.");
                return;
            }

            AssetDatabase.DeleteAsset(CubePath);
            AssetDatabase.CreateAsset(cube, CubePath);
            AssetDatabase.SaveAssets();
            var baked = AssetDatabase.LoadAssetAtPath<Cubemap>(CubePath);
            if (baked != null) probe.customBakedTexture = baked;
            probe.mode = ReflectionProbeMode.Custom;
            probe.boxProjection = true;
            EditorUtility.SetDirty(probe);
            Debug.Log("[Z2] Miroir : reflet bake dans " + CubePath);
        }
    }
}
