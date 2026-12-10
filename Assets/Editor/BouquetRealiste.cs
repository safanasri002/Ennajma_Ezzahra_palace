using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Vase de céramique tourné (lathe) + bouquet procédural :
    /// pétales maillés (grille déformée en goutte, bord ondulé, épaisseur réelle),
    /// tiges en tube le long de courbes de Bézier, feuilles dentelées nervurées.
    /// Aucune primitive brute (sphère / cube / cylindre) n'est utilisée.
    /// </summary>
    public static class BouquetRealiste
    {
        // =========================================================== accumulateur de maillage
        sealed class MB
        {
            readonly List<Vector3> v = new List<Vector3>();
            readonly List<Vector3> n = new List<Vector3>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<int> t = new List<int>();

            public int Count => v.Count;

            public void Add(Vector3 p, Vector3 nn, Vector2 u)
            {
                v.Add(p); n.Add(nn); uv.Add(u);
            }

            public void Tri(int a, int b, int c)
            {
                t.Add(a); t.Add(b); t.Add(c);
            }

            public Mesh ToMesh(string name)
            {
                var m = new Mesh { name = name };
                if (v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(v);
                m.SetNormals(n);
                m.SetUVs(0, uv);
                m.SetTriangles(t, 0);
                m.RecalculateBounds();
                return m;
            }
        }

        // =========================================================== primitives de maillage
        /// <summary>Normalisation sans epsilon : les feuilles ont des dérivées très petites
        /// et Vector3.normalized renvoie (0,0,0) en dessous de 1e-5.</summary>
        static Vector3 Nrm(Vector3 v)
        {
            float mg = v.magnitude;
            return mg > 1e-12f ? v / mg : Vector3.up;
        }

        static void AddQuad(MB mb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
                            Vector3 n0, Vector3 n1, Vector3 n2, Vector3 n3, Matrix4x4 m)
        {
            int a = mb.Count;
            mb.Add(m.MultiplyPoint3x4(p0), Nrm(m.MultiplyVector(n0)), new Vector2(0f, 0f));
            mb.Add(m.MultiplyPoint3x4(p1), Nrm(m.MultiplyVector(n1)), new Vector2(1f, 0f));
            mb.Add(m.MultiplyPoint3x4(p2), Nrm(m.MultiplyVector(n2)), new Vector2(1f, 1f));
            mb.Add(m.MultiplyPoint3x4(p3), Nrm(m.MultiplyVector(n3)), new Vector2(0f, 1f));
            mb.Tri(a, a + 1, a + 2);
            mb.Tri(a, a + 2, a + 3);
        }

        /// <summary>Surface paramétrique épaisse : dessus, dessous et chant (aucune face ouverte).</summary>
        static void AddSheet(MB mb, int nu, int nv, Func<float, float, Vector3> f, float thick, Matrix4x4 m,
                             bool sameNormalBothSides = false)
        {
            var p = new Vector3[nu + 1, nv + 1];
            var nr = new Vector3[nu + 1, nv + 1];
            for (int i = 0; i <= nu; i++)
                for (int j = 0; j <= nv; j++)
                {
                    float u = i / (float)nu, v = j / (float)nv;
                    p[i, j] = f(u, v);
                    const float e = 0.012f;
                    var du = f(Mathf.Min(1f, u + e), v) - f(Mathf.Max(0f, u - e), v);
                    var dv = f(u, Mathf.Min(1f, v + e)) - f(u, Mathf.Max(0f, v - e));
                    var nn = Vector3.Cross(dv, du);          // orienté vers le dessus du pétale
                    nr[i, j] = Nrm(nn);
                }

            int bTop = mb.Count;
            for (int i = 0; i <= nu; i++)
                for (int j = 0; j <= nv; j++)
                    mb.Add(m.MultiplyPoint3x4(p[i, j] + nr[i, j] * (thick * 0.5f)),
                           Nrm(m.MultiplyVector(nr[i, j])), new Vector2(i / (float)nu, j / (float)nv));

            int bBot = mb.Count;
            for (int i = 0; i <= nu; i++)
                for (int j = 0; j <= nv; j++)
                    mb.Add(m.MultiplyPoint3x4(p[i, j] - nr[i, j] * (thick * 0.5f)),
                           Nrm(m.MultiplyVector(sameNormalBothSides ? nr[i, j] : -nr[i, j])),
                           new Vector2(i / (float)nu, j / (float)nv));

            int Idx(int b, int i, int j) => b + i * (nv + 1) + j;

            // orientation des triangles déduite de la normale : aucune face retournée
            Vector3 gu = f(0.98f, 0.02f) - f(0.02f, 0.02f);
            Vector3 gv = f(0.02f, 0.98f) - f(0.02f, 0.02f);
            bool flip = Vector3.Dot(Vector3.Cross(gu, gv), nr[nu / 2, nv / 2]) < 0f;

            for (int i = 0; i < nu; i++)
                for (int j = 0; j < nv; j++)
                {
                    int t0 = Idx(bTop, i, j), t1 = Idx(bTop, i + 1, j),
                        t2 = Idx(bTop, i + 1, j + 1), t3 = Idx(bTop, i, j + 1);
                    int b0 = Idx(bBot, i, j), b1 = Idx(bBot, i + 1, j),
                        b2 = Idx(bBot, i + 1, j + 1), b3 = Idx(bBot, i, j + 1);
                    if (!flip)
                    {
                        mb.Tri(t0, t1, t2); mb.Tri(t0, t2, t3);
                        mb.Tri(b0, b2, b1); mb.Tri(b0, b3, b2);
                    }
                    else
                    {
                        mb.Tri(t0, t2, t1); mb.Tri(t0, t3, t2);
                        mb.Tri(b0, b1, b2); mb.Tri(b0, b2, b3);
                    }
                }

            // pas de chant : l'épaisseur (3 mm) reste invisible et évite le liseré sombre
            // que produisaient les quads de bord sur chaque pétale.
        }

        static void BorderQuad(MB mb, Matrix4x4 m, Vector3 a, Vector3 b, Vector3 na, Vector3 nb, float thick)
        {
            Vector3 o = Vector3.Cross(b - a, na);
            if (o.sqrMagnitude < 1e-10f) o = Vector3.up;
            o = o.normalized;
            AddQuad(mb,
                    a + na * (thick * 0.5f), b + nb * (thick * 0.5f),
                    b - nb * (thick * 0.5f), a - na * (thick * 0.5f),
                    o, o, o, o, m);
        }

        /// <summary>Révolution d'un profil (r, y) autour de l'axe vertical.</summary>
        static void AddLathe(MB mb, Vector2[] prof, int segs, Matrix4x4 m)
        {
            int rings = prof.Length;
            int b = mb.Count;
            for (int k = 0; k < rings; k++)
            {
                Vector2 tgt = k == 0 ? prof[1] - prof[0]
                           : k == rings - 1 ? prof[k] - prof[k - 1]
                           : prof[k + 1] - prof[k - 1];
                float nrx = tgt.y, ny = -tgt.x;
                float len = Mathf.Sqrt(nrx * nrx + ny * ny);
                if (len > 1e-6f) { nrx /= len; ny /= len; }
                for (int j = 0; j <= segs; j++)
                {
                    float a = 2f * Mathf.PI * j / segs;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    mb.Add(m.MultiplyPoint3x4(new Vector3(prof[k].x * ca, prof[k].y, prof[k].x * sa)),
                           Nrm(m.MultiplyVector(new Vector3(nrx * ca, ny, nrx * sa))),
                           new Vector2(j / (float)segs, k / (float)(rings - 1)));
                }
            }
            for (int k = 0; k < rings - 1; k++)
                for (int j = 0; j < segs; j++)
                {
                    int a = b + k * (segs + 1) + j;
                    int c = a + segs + 1;
                    mb.Tri(a, c, a + 1);
                    mb.Tri(a + 1, c, c + 1);
                }
        }

        /// <summary>Tube à rayon variable le long d'une polyligne (tiges).</summary>
        static void AddTube(MB mb, Vector3[] pts, float r0, float r1, int ring, Matrix4x4 m)
        {
            int b = mb.Count;
            for (int i = 0; i < pts.Length; i++)
            {
                Vector3 t = i == 0 ? pts[1] - pts[0]
                         : i == pts.Length - 1 ? pts[i] - pts[i - 1]
                         : pts[i + 1] - pts[i - 1];
                t.Normalize();
                Vector3 side = Vector3.Cross(t, Vector3.forward);
                if (side.sqrMagnitude < 1e-4f) side = Vector3.Cross(t, Vector3.up);
                side.Normalize();
                Vector3 fwd = Vector3.Cross(side, t).normalized;
                float rr = Mathf.Lerp(r0, r1, i / (float)(pts.Length - 1));
                for (int j = 0; j <= ring; j++)
                {
                    float a = 2f * Mathf.PI * j / ring;
                    Vector3 dir = side * Mathf.Cos(a) + fwd * Mathf.Sin(a);
                    mb.Add(m.MultiplyPoint3x4(pts[i] + dir * rr), Nrm(m.MultiplyVector(dir)),
                           new Vector2(j / (float)ring, i / (float)(pts.Length - 1)));
                }
            }
            for (int i = 0; i < pts.Length - 1; i++)
                for (int j = 0; j < ring; j++)
                {
                    int a = b + i * (ring + 1) + j;
                    int c = a + ring + 1;
                    mb.Tri(a, a + 1, c);
                    mb.Tri(a + 1, c + 1, c);
                }
        }

        static Vector3 Bezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float u = 1f - t;
            return u * u * u * p0 + 3f * u * u * t * p1 + 3f * u * t * t * p2 + t * t * t * p3;
        }

        // =========================================================== matières
        static Material PetalMat(string name, Color centre, Color bord, float emis)
        {
            string file = "Z2B_" + name;
            string path = BuildKit.TextureFolder + "/" + file + ".png";
            BuildKit.ProcTexture(file, 96, 96, (u, v) =>
            {
                var c = Color.Lerp(centre, bord, Mathf.Pow(Mathf.Clamp01(v), 0.72f));
                float vein = Mathf.Abs(Mathf.Sin(u * Mathf.PI * 9f));
                c *= 1f - 0.055f * (1f - vein) * Mathf.Clamp01(v);
                return c;
            });
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);

            var m = BuildKit.Mat(file + "_M", Color.white, 0.16f, 0f);
            if (tex != null) m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", Color.white);
            if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);          // double face
            if (m.HasProperty("_SpecularHighlights")) m.SetFloat("_SpecularHighlights", 0.25f);
            if (emis > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", bord * emis);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        // =========================================================== géométrie des fleurs
        /// <summary>Pétale en goutte : creusé, bord ondulé, pointe recourbée.</summary>
        static Vector3 PetalPoint(float u, float v, float w, float len, float cup, float wave, float bend)
        {
            // profil large et arrondi, pointe émoussée (et non un point)
            float prof = 0.34f + 0.66f * Mathf.Sin(Mathf.PI * Mathf.Pow(v, 0.72f));
            float half = 0.5f * w * prof;
            float x = (u * 2f - 1f) * half;
            float y = -cup * (u * 2f - 1f) * (u * 2f - 1f) * (0.30f + 0.70f * v)
                      + wave * Mathf.Sin(4.1f * Mathf.PI * (u * 2f - 1f)) * v * v
                      - bend * v * v;
            return new Vector3(x, y, v * len);
        }

        static void Flower(MB mb, Vector3 centre, Quaternion dir, float size, bool bud, int seed)
        {
            var r = new System.Random(seed);
            float Rnd(float a, float b) => a + (float)r.NextDouble() * (b - a);

            var local = Matrix4x4.TRS(centre, dir, Vector3.one);
            int layers = bud ? 3 : 5;
            for (int L = 0; L < layers; L++)
            {
                int count = bud ? 4 + L : 7 + L * 2;
                float fL = layers <= 1 ? 0f : L / (float)(layers - 1);
                float tilt = bud ? Mathf.Lerp(3f, 14f, fL) : Mathf.Lerp(7f, 46f, fL);
                float scale = size * Mathf.Lerp(0.40f, 1f, fL);
                float radial = size * (bud ? 0.036f : Mathf.Lerp(0.016f, 0.058f, fL));
                float wide = Mathf.Lerp(0.86f, 1.22f, fL);

                for (int i = 0; i < count; i++)
                {
                    float theta = i * 137.508f + L * 31.7f + Rnd(-8f, 8f);
                    float tl = tilt + Rnd(-6f, 6f);
                    float sc = scale * Rnd(0.92f, 1.08f);
                    float cup = bud ? 0.44f : Mathf.Lerp(0.52f, 0.30f, fL);
                    float wave = bud ? 0.006f : Mathf.Lerp(0.008f, 0.020f, fL);
                    float bend = bud ? 0.06f : Mathf.Lerp(0.040f, 0.105f, fL);

                    var pos = Quaternion.Euler(0f, theta, 0f) * new Vector3(0f, 0f, radial);
                    var rot = Quaternion.Euler(0f, theta, 0f) * Quaternion.Euler(-tl, 0f, 0f);
                    var mat = local * Matrix4x4.TRS(pos, rot, Vector3.one * sc);
                    AddSheet(mb, 8, 9, (u, v) => PetalPoint(u, v, wide, 1f, cup, wave, bend), 0.0032f, mat, true);
                }
            }

            // cœur : dôme tourné, refermé par les pétales intérieurs
            var prof = new List<Vector2>();
            for (int i = 0; i <= 6; i++)
            {
                float a = Mathf.PI * 0.5f * i / 6f;
                prof.Add(new Vector2(Mathf.Cos(a) * size * 0.055f, Mathf.Sin(a) * size * 0.040f));
            }
            AddLathe(mb, prof.ToArray(), 24, local);
        }

        // =========================================================== feuilles
        static Vector3 LeafPoint(float u, float v, float w, float len, float curl, float fold)
        {
            float serr = 1f + 0.085f * Mathf.Sin(v * 7f * Mathf.PI);
            float prof = 0.26f + 0.74f * Mathf.Sin(Mathf.PI * Mathf.Pow(v, 0.82f));
            float half = 0.5f * w * prof * serr;
            float x = (u * 2f - 1f) * half;
            float y = fold * Mathf.Abs(u * 2f - 1f) * 0.6f - curl * v * v;
            return new Vector3(x, y, v * len);
        }

        static void Leaf(MB mb, Vector3 from, Vector3 dir, float len, float wid)
        {
            var rot = Quaternion.FromToRotation(Vector3.forward, dir.normalized);
            float roll = Mathf.Sin(from.x * 41f + from.z * 67f) * 35f;
            var mat = Matrix4x4.TRS(from, rot * Quaternion.Euler(0f, 0f, roll), Vector3.one);
            AddSheet(mb, 7, 8, (u, v) => LeafPoint(u, v, wid, len, 0.10f, 0.055f), 0.0024f, mat, true);
        }

        // =========================================================== vase
        static Vector2[] VaseProfil(float h)
        {
            var outer = new List<Vector2>
            {
                new Vector2(0.0010f, 0.000f), new Vector2(0.0290f, 0.002f),
                new Vector2(0.0430f, 0.011f), new Vector2(0.0540f, 0.030f),
                new Vector2(0.0640f, 0.058f), new Vector2(0.0715f, 0.092f),
                new Vector2(0.0755f, 0.130f), new Vector2(0.0752f, 0.166f),
                new Vector2(0.0700f, 0.198f), new Vector2(0.0600f, 0.226f),
                new Vector2(0.0480f, 0.248f), new Vector2(0.0410f, 0.264f),
                new Vector2(0.0382f, 0.278f), new Vector2(0.0392f, 0.290f),
                new Vector2(0.0440f, 0.298f), new Vector2(0.0456f, 0.302f)
            };
            float k = h / 0.302f;
            if (Mathf.Abs(k - 1f) > 0.001f)
                for (int i = 0; i < outer.Count; i++)
                    outer[i] = new Vector2(outer[i].x * Mathf.Lerp(1f, k, 0.6f), outer[i].y * k);

            var prof = new List<Vector2>(outer);
            for (int i = outer.Count - 2; i >= 1; i--)
            {
                if (outer[i].y < 0.028f) break;
                prof.Add(new Vector2(Mathf.Max(0.004f, outer[i].x - 0.0060f), outer[i].y));
            }
            prof.Add(new Vector2(0.0035f, 0.030f));
            return prof.ToArray();
        }

        // =========================================================== entrée
        public static GameObject Build(Transform parent, float baseY)
        {
            var g = BuildKit.Group("Bouquet_Vase_Porcelaine", parent);
            g.localPosition = Vector3.zero;

            var ceramique = BuildKit.Mat("Z2B_Email_Ivoire", new Color(0.945f, 0.930f, 0.885f), 0.82f, 0f);
            var emailBleu = BuildKit.Mat("Z2B_Email_Bleu", new Color(0.075f, 0.185f, 0.360f), 0.88f, 0f);
            var eau = BuildKit.Mat("Z2B_Eau_Vase", new Color(0.62f, 0.78f, 0.82f, 0.35f), 1f, 0f);
            eau.SetFloat("_Surface", 1f);
            eau.SetFloat("_Blend", 0f);
            eau.SetFloat("_ZWrite", 0f);
            eau.SetColor("_BaseColor", new Color(0.62f, 0.78f, 0.82f, 0.32f));
            eau.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            eau.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            EditorUtility.SetDirty(eau);

            var fleurRose = PetalMat("Petale_Rose", new Color(0.66f, 0.34f, 0.38f), new Color(0.95f, 0.74f, 0.75f), 0.30f);
            var fleurCreme = PetalMat("Petale_Creme", new Color(0.84f, 0.70f, 0.58f), new Color(0.99f, 0.955f, 0.89f), 0.24f);
            var fleurCorail = PetalMat("Petale_Corail", new Color(0.72f, 0.31f, 0.28f), new Color(0.95f, 0.61f, 0.53f), 0.32f);
            var tigeMat = BuildKit.Mat("Z2B_Tige", new Color(0.135f, 0.245f, 0.115f), 0.28f, 0f);
            var feuilleA = BuildKit.Mat("Z2B_Feuille_A", new Color(0.135f, 0.265f, 0.120f), 0.32f, 0f);
            var feuilleB = BuildKit.Mat("Z2B_Feuille_B", new Color(0.190f, 0.335f, 0.155f), 0.36f, 0f);
            foreach (var lf in new[] { feuilleA, feuilleB })
            {
                if (lf.HasProperty("_Cull")) lf.SetFloat("_Cull", 0f);
                lf.EnableKeyword("_EMISSION");
                lf.SetColor("_EmissionColor", new Color(0.045f, 0.085f, 0.030f));
                EditorUtility.SetDirty(lf);
            }

            // ---------------------------------------------------------- vase
            var vgo = new GameObject("Vase");
            vgo.transform.SetParent(g, false);
            vgo.transform.localPosition = new Vector3(0f, baseY, 0f);

            var vmb = new MB();
            AddLathe(vmb, VaseProfil(0.302f), 72, Matrix4x4.identity);
            Attach(vgo, vmb.ToMesh("Vase_Email_Mesh"), ceramique);

            var bgo = new GameObject("Vase_Liseres");
            bgo.transform.SetParent(vgo.transform, false);
            var bmb = new MB();
            for (int r = 0; r < 2; r++)
            {
                float y0 = r == 0 ? 0.132f : 0.272f;
                float R0 = r == 0 ? 0.0755f : 0.0400f;
                float bump = r == 0 ? 0.0032f : 0.0022f;
                var bp = new List<Vector2>();
                for (int i = 0; i <= 10; i++)
                {
                    float a = Mathf.Lerp(-Mathf.PI * 0.5f, Mathf.PI * 0.5f, i / 10f);
                    bp.Add(new Vector2(R0 + Mathf.Cos(a) * bump, y0 + Mathf.Sin(a) * bump * 1.3f));
                }
                AddLathe(bmb, bp.ToArray(), 72, Matrix4x4.identity);
            }
            Attach(bgo, bmb.ToMesh("Vase_Liseres_Mesh"), emailBleu);

            var wgo = new GameObject("Vase_Eau");
            wgo.transform.SetParent(vgo.transform, false);
            wgo.transform.localPosition = new Vector3(0f, 0.198f, 0f);
            var wmb = new MB();
            var wprof = new List<Vector2>
            {
                new Vector2(0.0645f, 0f), new Vector2(0.0480f, -0.0012f),
                new Vector2(0.0300f, -0.0024f), new Vector2(0.0005f, -0.0032f)
            };
            AddLathe(wmb, wprof.ToArray(), 48, Matrix4x4.identity);
            Attach(wgo, wmb.ToMesh("Vase_Eau_Mesh"), eau);

            // ---------------------------------------------------------- bouquet
            var fgo = new GameObject("Bouquet");
            fgo.transform.SetParent(g, false);
            fgo.transform.localPosition = new Vector3(0f, baseY + 0.302f, 0f);

            var stems = new MB();
            var leavesA = new MB();
            var leavesB = new MB();
            var rnd = new System.Random(20240517);
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);

            var parFleurs = new GameObject("Fleurs").transform;
            parFleurs.SetParent(fgo.transform, false);

            int nf = 8;
            for (int i = 0; i < nf; i++)
            {
                float az = i * 137.5f + R(-12f, 12f);
                float rad = i == 0 ? 0.010f : Mathf.Lerp(0.080f, 0.215f, R(0.55f, 1f));
                float hh = i == 0 ? 0.500f : Mathf.Lerp(0.235f, 0.455f, R(0.25f, 1f));
                if (i == 1) hh = 0.545f;
                float caz = az * Mathf.Deg2Rad;
                var head = new Vector3(Mathf.Cos(caz) * rad, hh, Mathf.Sin(caz) * rad);

                bool bud = i == 2 || i == 6;
                float sz = bud ? R(0.050f, 0.058f) : R(0.070f, 0.092f);
                Material mat = i % 3 == 0 ? fleurCreme : (i % 3 == 1 ? fleurRose : fleurCorail);

                // inclinaison : la fleur regarde vers l'extérieur et le haut
                var outw = new Vector3(head.x, 0f, head.z);
                var look = (outw.sqrMagnitude > 1e-6f ? outw.normalized * 0.45f : Vector3.zero) + Vector3.up;
                var q = Quaternion.LookRotation(look.normalized, Vector3.up);

                var fmb = new MB();
                Flower(fmb, head, q, sz, bud, 1000 + i * 37);
                var fo = new GameObject("Fleur_" + (i + 1));
                fo.transform.SetParent(parFleurs, false);
                Attach(fo, fmb.ToMesh("Fleur_" + (i + 1) + "_Mesh"), mat);

                // tige : Bézier depuis le fond du vase, croisement naturel dans le col
                var p0 = new Vector3(R(-0.022f, 0.022f), -0.265f, R(-0.022f, 0.022f));
                var p3 = head - look.normalized * 0.030f;
                var p1 = new Vector3(p0.x * 0.5f + R(-0.025f, 0.025f), p0.y + 0.165f, p0.z * 0.5f + R(-0.025f, 0.025f));
                var p2 = new Vector3(p3.x * 0.5f + R(-0.035f, 0.035f), p3.y - 0.105f, p3.z * 0.5f + R(-0.035f, 0.035f));
                var pts = new Vector3[14];
                for (int k = 0; k < pts.Length; k++) pts[k] = Bezier(p0, p1, p2, p3, k / (float)(pts.Length - 1));
                AddTube(stems, pts, 0.0054f, 0.0028f, 8, Matrix4x4.identity);

                for (int lf = 0; lf < 2; lf++)
                {
                    float t = lf == 0 ? 0.50f : 0.72f;
                    Vector3 on = Bezier(p0, p1, p2, p3, t);
                    float a2 = caz + (lf == 0 ? 1.15f : -1.05f) + R(-0.3f, 0.3f);
                    var dir = new Vector3(Mathf.Cos(a2), R(0.18f, 0.60f), Mathf.Sin(a2)).normalized;
                    Leaf(lf == 0 ? leavesA : leavesB, on, dir, R(0.062f, 0.088f), R(0.032f, 0.044f));
                }
            }

            var so = new GameObject("Tiges");
            so.transform.SetParent(fgo.transform, false);
            Attach(so, stems.ToMesh("Bouquet_Tiges_Mesh"), tigeMat);

            var la = new GameObject("Feuilles_A");
            la.transform.SetParent(fgo.transform, false);
            Attach(la, leavesA.ToMesh("Bouquet_Feuilles_A_Mesh"), feuilleA);

            var lb = new GameObject("Feuilles_B");
            lb.transform.SetParent(fgo.transform, false);
            Attach(lb, leavesB.ToMesh("Bouquet_Feuilles_B_Mesh"), feuilleB);

            return g.gameObject;
        }

        static void Attach(GameObject go, Mesh mesh, Material mat)
        {
            Debug.Log($"[BOUQUET] {go.name} : {mesh.vertexCount} sommets, {mesh.triangles.Length / 3} triangles");
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            mr.receiveShadows = true;
        }
    }
}
