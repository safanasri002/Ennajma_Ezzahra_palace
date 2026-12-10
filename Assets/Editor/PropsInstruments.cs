using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Matériaux des instruments : bois vernis, côtes de l'oud, peaux tendues, céramique émaillée, laiton, argent, cordes.
    /// </summary>
    public static partial class Pal
    {
        public static Material InstrBoisVernis => BuildKit.TexMat("Instr_Bois_Vernis_Rouge", () => Tex.Bois, Vector2.one * 3f, 0.78f, new Color(0.72f, 0.33f, 0.18f));
        public static Material InstrNoyer => BuildKit.TexMat("Instr_Bois_Noyer", () => Tex.Bois, Vector2.one * 2f, 0.55f, new Color(0.55f, 0.33f, 0.2f));
        public static Material InstrBoisSombre => BuildKit.TexMat("Instr_Bois_Sombre", () => Tex.Bois, Vector2.one * 2f, 0.45f, new Color(0.32f, 0.2f, 0.13f));
        public static Material InstrTable => BuildKit.Mat("Instr_Table_Epicea", new Color(0.78f, 0.6f, 0.38f), 0.45f);
        public static Material InstrTableClaire => BuildKit.Mat("Instr_Table_Claire", new Color(0.86f, 0.76f, 0.56f), 0.4f);
        public static Material InstrEbene => BuildKit.Mat("Instr_Ebene", new Color(0.045f, 0.035f, 0.03f), 0.6f);
        public static Material InstrCotesOud => BuildKit.TexMat("Instr_Cotes_Oud", () => TexInstr.Cotes, Vector2.one, 0.7f, Color.white);
        public static Material InstrCotesLuth => BuildKit.TexMat("Instr_Cotes_Luth", () => TexInstr.Cotes, Vector2.one, 0.6f, new Color(1f, 0.9f, 0.75f));
        public static Material InstrPeau => BuildKit.TexMat("Instr_Peau_Chevre", () => TexInstr.Peau, Vector2.one, 0.15f, Color.white);
        public static Material InstrPeauHenne => BuildKit.TexMat("Instr_Peau_Henne", () => TexInstr.Henne, Vector2.one, 0.15f, Color.white);
        public static Material InstrHadharya => BuildKit.TexMat("Instr_Ceramique_Hadharya", () => TexInstr.Hadharya, Vector2.one, 0.8f, Color.white);
        public static Material InstrCeramiqueVerte => BuildKit.TexMat("Instr_Ceramique_Verte", () => TexInstr.Verte, Vector2.one, 0.75f, Color.white);
        public static Material InstrTerreCuite => BuildKit.Mat("Instr_Terre_Cuite", new Color(0.62f, 0.38f, 0.24f), 0.2f);
        public static Material InstrCorde => BuildKit.Mat("Instr_Corde_Metal", new Color(0.82f, 0.8f, 0.75f), 0.7f, 0.8f);
        public static Material InstrCordeBoyau => BuildKit.Mat("Instr_Corde_Boyau", new Color(0.88f, 0.84f, 0.72f), 0.45f);
        public static Material InstrAlfa => BuildKit.Mat("Instr_Corde_Alfa", new Color(0.75f, 0.66f, 0.42f), 0.2f);
        public static Material InstrLaiton => BuildKit.Mat("Instr_Laiton", new Color(0.8f, 0.62f, 0.3f), 0.82f, 1f);
        public static Material InstrArgent => BuildKit.Mat("Instr_Argent_Nickel", new Color(0.76f, 0.76f, 0.73f), 0.78f, 1f);
        public static Material InstrRoseau => BuildKit.Mat("Instr_Roseau", new Color(0.8f, 0.68f, 0.42f), 0.4f);
        public static Material InstrCrin => BuildKit.Mat("Instr_Crin", new Color(0.92f, 0.9f, 0.84f), 0.3f);
        public static Material InstrCuir => BuildKit.TexMat("Instr_Cuir_Chevre", () => TexInstr.Cuir, Vector2.one * 2f, 0.25f, Color.white);
        public static Material InstrCordage => BuildKit.Mat("Instr_Cordage", new Color(0.86f, 0.82f, 0.7f), 0.1f);
        public static Material InstrBleuBanga => BuildKit.TexMat("Instr_Banga_Bleu", () => TexInstr.Banga, Vector2.one, 0.3f, Color.white);
        public static Material InstrNoirDoundfa => BuildKit.TexMat("Instr_Doundfa_Noir_Points", () => TexInstr.Doundfa, Vector2.one, 0.35f, Color.white);
        public static Material InstrSangle => BuildKit.TexMat("Instr_Sangle_Rayee", () => TexInstr.Sangle, new Vector2(1f, 20f), 0.15f, Color.white);
        public static Material InstrVertGuembri => BuildKit.Mat("Instr_Vert_Guembri", new Color(0.08f, 0.3f, 0.15f), 0.5f);
        public static Material InstrRougePompon => BuildKit.Mat("Instr_Rouge_Pompon", new Color(0.68f, 0.1f, 0.1f), 0.1f);
        public static Material InstrJauneRuban => BuildKit.Mat("Instr_Jaune_Ruban", new Color(0.88f, 0.75f, 0.15f), 0.3f);
        public static Material InstrCorne => BuildKit.Mat("Instr_Corne_Noire", new Color(0.1f, 0.08f, 0.07f), 0.65f);
        public static Material InstrIvoire => BuildKit.Mat("Instr_Ivoire", new Color(0.94f, 0.92f, 0.85f), 0.6f);
        public static Material InstrClavier => BuildKit.TexMat("Instr_Clavier", () => TexInstr.Clavier, new Vector2(1f / 0.1645f, 1f), 0.6f, Color.white);
        public static Material InstrPianoNoir => BuildKit.Mat("Instr_Piano_Noir", new Color(0.02f, 0.02f, 0.02f), 0.88f);
        public static Material InstrBoisHarmonium => BuildKit.TexMat("Instr_Bois_Harmonium", () => TexInstr.BoisFil, Vector2.one, 0.5f, new Color(0.58f, 0.35f, 0.18f));
        public static Material InstrOrange => BuildKit.Mat("Instr_Flanc_Orange", new Color(0.86f, 0.46f, 0.08f), 0.45f);
        public static Material InstrTulipe => BuildKit.Mat("Instr_Tulipe_Blanche", new Color(0.92f, 0.9f, 0.84f), 0.35f);
        public static Material InstrVertGourde => BuildKit.Mat("Instr_Vert_Gourde", new Color(0.3f, 0.42f, 0.12f), 0.45f);
        public static Material InstrTapisPedale => BuildKit.Mat("Instr_Tapis_Pedale", new Color(0.45f, 0.08f, 0.07f), 0.1f);
        public static Material InstrPlatre => BuildKit.Mat("Instr_Buste_Bronze", new Color(0.32f, 0.28f, 0.22f), 0.45f, 0.5f);
    }

    /// <summary>Textures procédurales des instruments (u = tour, v = hauteur pour les pièces tournées).</summary>
    public static class TexInstr
    {
        public static Texture2D Cotes => BuildKit.ProcTexture("Tex_Instr_Cotes_v1", 256, 64, CotesPx);
        public static Texture2D Peau => BuildKit.ProcTexture("Tex_Instr_Peau_v1", 256, 256, PeauPx);
        public static Texture2D Henne => BuildKit.ProcTexture("Tex_Instr_Peau_Henne_v1", 256, 256, HennePx);
        public static Texture2D Hadharya => BuildKit.ProcTexture("Tex_Instr_Hadharya_v1", 512, 512, HadharyaPx);
        public static Texture2D Verte => BuildKit.ProcTexture("Tex_Instr_Darbouka_Verte_v1", 256, 256, VertePx);
        public static Texture2D Cuir => BuildKit.ProcTexture("Tex_Instr_Cuir_v1", 256, 256, CuirPx);
        public static Texture2D Banga => BuildKit.ProcTexture("Tex_Instr_Banga_v1", 256, 256, BangaPx);
        public static Texture2D Doundfa => BuildKit.ProcTexture("Tex_Instr_Doundfa_v1", 256, 256, DoundfaPx);
        public static Texture2D Sangle => BuildKit.ProcTexture("Tex_Instr_Sangle_v1", 64, 16, SanglePx);
        public static Texture2D Clavier => BuildKit.ProcTexture("Tex_Instr_Clavier_v1", 512, 64, ClavierPx);
        public static Texture2D BoisFil => BuildKit.ProcTexture("Tex_Instr_Bois_Fil_v1", 256, 256, BoisFilPx);

        static float F(float u, float v, int f, int o, int s) => TexMusee.Fbm(u, v, f, o, s);

        // 21 côtes alternées claires et sombres séparées d'un filet (u = demi-tour du dos de l'oud)
        static Color CotesPx(float u, float v)
        {
            float x = u * 21f;
            int i = Mathf.FloorToInt(x);
            float f = x - i;
            if (f < 0.06f) return new Color(0.92f, 0.85f, 0.7f);
            float g = 0.9f + 0.1f * F(u * 3f, v, 4, 3, i);
            return (i % 2 == 0 ? new Color(0.62f, 0.36f, 0.17f) : new Color(0.3f, 0.15f, 0.07f)) * g;
        }

        static Color PeauPx(float u, float v)
        {
            float r = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f)) * 2f;
            float n = F(u, v, 4, 5, 61);
            Color c = Color.Lerp(new Color(0.88f, 0.82f, 0.66f), new Color(0.66f, 0.56f, 0.4f), n * 0.7f + TexMusee.SS(0.75f, 1f, r) * 0.5f);
            return c;
        }

        // Peau décorée au henné : couronne de rayons triangulaires et rosace (guembri)
        static Color HennePx(float u, float v)
        {
            Color c = PeauPx(u, v);
            float dx = u - 0.5f, dy = v - 0.5f;
            float r = Mathf.Sqrt(dx * dx + dy * dy) * 2f;
            float a = Mathf.Atan2(dy, dx) / (2f * Mathf.PI) + 0.5f;
            float tooth = Mathf.Abs((a * 28f) % 1f - 0.5f) * 2f;          // 28 dents
            bool ray = r > 0.72f && r < 0.92f && (r - 0.72f) / 0.2f < tooth;
            bool ring = Mathf.Abs(r - 0.7f) < 0.015f || Mathf.Abs(r - 0.94f) < 0.012f;
            bool centre = r < 0.18f && ((int)(a * 12f) % 2 == 0);
            Color henne = new Color(0.5f, 0.18f, 0.08f);
            return (ray || ring || centre) ? Color.Lerp(c, henne, 0.85f) : c;
        }

        // Darbouka hadharya (fiche CMAM, 1937) : pied à bandeau vert et bleu, col blanc à feuillages verts et fleurs,
        // bandeau médian, panse jaune-ocre à grandes rosaces bleues, rouges et jaunes.
        static Color HadharyaPx(float u, float v)
        {
            Color creme = new Color(0.95f, 0.93f, 0.86f), vert = new Color(0.12f, 0.45f, 0.3f), bleu = new Color(0.12f, 0.25f, 0.62f);
            Color jaune = new Color(0.9f, 0.72f, 0.2f), rouge = new Color(0.72f, 0.16f, 0.12f), ocre = new Color(0.86f, 0.66f, 0.3f);
            if (v < 0.07f) return ((int)(u * 24f) % 2 == 0) ? jaune : vert;
            if (v < 0.1f) return bleu;
            if (v < 0.55f)
            {
                // feuilles en amande inclinées et petites fleurs, sur fond blanc
                float lu = u * 7f, lv = (v - 0.1f) / 0.45f * 3f;
                int ci = Mathf.FloorToInt(lu), cj = Mathf.FloorToInt(lv);
                float fu = lu - ci - 0.5f, fv = lv - cj - 0.5f;
                float rot = (ci + cj) % 2 == 0 ? 0.6f : -0.6f;
                float x = fu * Mathf.Cos(rot) - fv * Mathf.Sin(rot), y = fu * Mathf.Sin(rot) + fv * Mathf.Cos(rot);
                if (x * x / 0.03f + y * y / 0.16f < 1f) return Color.Lerp(vert, new Color(0.3f, 0.6f, 0.3f), Mathf.Abs(y) * 2f);
                float fr = Mathf.Sqrt((fu - 0.32f) * (fu - 0.32f) + (fv + 0.3f) * (fv + 0.3f));
                if (fr < 0.1f) return fr < 0.04f ? jaune : bleu;
                return creme;
            }
            if (v < 0.6f) return ((int)(u * 40f) % 2 == 0) ? vert : jaune;
            // panse : rosaces en quinconce, pétales bleus, couronne jaune, cœur rouge, rinceaux verts sur fond ocre
            float pu = u * 6f, pv = (v - 0.6f) / 0.4f * 2f;
            int i = Mathf.FloorToInt(pu), j = Mathf.FloorToInt(pv);
            float gu = pu - i - 0.5f + (j % 2 == 0 ? 0f : 0.5f), gv = pv - j - 0.5f;
            if (gu > 0.5f) gu -= 1f;
            float rr = Mathf.Sqrt(gu * gu + gv * gv);
            float ang = Mathf.Atan2(gv, gu);
            float petal = 0.36f + 0.06f * Mathf.Cos(ang * 8f);
            if (rr < 0.08f) return rouge;
            if (rr < 0.16f) return jaune;
            if (rr < petal) return Color.Lerp(bleu, new Color(0.35f, 0.5f, 0.85f), (rr - 0.16f) * 3f);
            if (rr < petal + 0.025f) return vert;
            float sc = Mathf.Abs(Mathf.Sin(u * 60f + v * 40f));
            return sc < 0.08f ? vert : ocre;
        }

        // Darbouka verte (photo 53) : résille géométrique claire sur fond vert
        static Color VertePx(float u, float v)
        {
            float a = Mathf.Abs(Mathf.Sin((u * 10f + v * 6f) * Mathf.PI)), b = Mathf.Abs(Mathf.Sin((u * 10f - v * 6f) * Mathf.PI));
            float n = F(u, v, 8, 3, 71);
            Color fond = Color.Lerp(new Color(0.18f, 0.45f, 0.22f), new Color(0.32f, 0.58f, 0.3f), n);
            return (a < 0.12f || b < 0.12f) ? new Color(0.78f, 0.84f, 0.7f) : fond;
        }

        // Chêne verni à fil droit (harmoniums des panoramas) : veines fines et peu contrastées, sur 1 m
        static Color BoisFilPx(float u, float v)
        {
            float w = F(u, v, 2, 3, 91);
            float fil = Mathf.Abs(Mathf.Sin((u * 40f + w * 1.5f) * Mathf.PI));
            float n = F(u * 6f, v * 0.5f, 4, 3, 93);
            float g = 0.9f + 0.12f * (n - 0.5f) - (1f - TexMusee.SS(0f, 0.25f, fil)) * 0.12f;
            return new Color(g, g, g);
        }

        static Color CuirPx(float u, float v)
        {
            float n = F(u, v, 8, 5, 81), w = Mathf.Abs(Mathf.Sin((u * 9f + F(u, v, 4, 3, 83) * 3f) * Mathf.PI));
            Color c = Color.Lerp(new Color(0.5f, 0.3f, 0.16f), new Color(0.3f, 0.17f, 0.08f), n);
            return w < 0.1f ? c * 0.7f : c;
        }

        static Color BangaPx(float u, float v)
        {
            float n = F(u, v, 6, 5, 91), wear = F(u, v, 16, 3, 93);
            Color c = Color.Lerp(new Color(0.42f, 0.62f, 0.78f), new Color(0.3f, 0.48f, 0.66f), n);
            return wear > 0.68f ? Color.Lerp(c, new Color(0.75f, 0.72f, 0.62f), 0.7f) : c;
        }

        static Color DoundfaPx(float u, float v)
        {
            float cu = u * 9f, cv = v * 5f;
            int i = Mathf.FloorToInt(cu), j = Mathf.FloorToInt(cv);
            float ox = TexMusee.Hash(i % 9, j % 5, 3) * 0.4f + 0.3f, oy = TexMusee.Hash(i % 9, j % 5, 4) * 0.4f + 0.3f;
            float d = Mathf.Sqrt((cu - i - ox) * (cu - i - ox) + (cv - j - oy) * (cv - j - oy) * 0.6f);
            float blob = 0.17f + 0.07f * (F(u, v, 16, 3, 95) - 0.5f);
            return d < blob ? new Color(0.9f, 0.9f, 0.88f) : new Color(0.06f, 0.06f, 0.06f) * (0.8f + 0.4f * F(u, v, 8, 3, 97));
        }

        static Color SanglePx(float u, float v)
        {
            int s = (int)(u * 8f);
            return s % 2 == 0 ? new Color(0.82f, 0.45f, 0.42f) : new Color(0.93f, 0.9f, 0.85f);
        }

        // une octave (7 touches blanches) par motif de 16,45 cm, filets gris entre les touches
        static Color ClavierPx(float u, float v)
        {
            float k = u * 7f - Mathf.Floor(u * 7f);
            return k < 0.04f ? new Color(0.45f, 0.43f, 0.4f) : new Color(0.93f, 0.91f, 0.84f);
        }
    }

    /// <summary>
    /// Instruments du musée, un prefab par instrument dans Assets/Prefabs/Instruments (maillages dans Meshes/).
    /// Cotes : celles des fiches du CMAM quand elles existent (voir MUSEE_HYPOTHESES.md pour les autres).
    /// Repère commun : origine au pied de l'instrument, face avant (table, cordes, touches) vers -Z local.
    /// </summary>
    public static class PropsInstruments
    {
        public const string Folder = "Assets/Prefabs/Instruments";
        public const string MeshFolder = Folder + "/Meshes";

        static readonly Dictionary<string, GameObject> made = new Dictionary<string, GameObject>();
        static string current = "";

        public static void Begin() => made.Clear();

        // ================================================================== Prefabs
        /// <summary>Construit (une fois par génération) et enregistre le prefab, puis en place une instance.</summary>
        public static GameObject Place(string name, System.Action<Transform> build, Transform parent, Vector3 pos, Vector3 euler, float scale = 1f)
        {
            if (!made.TryGetValue(name, out var prefab) || prefab == null)
            {
                BuildKit.EnsureFolder(MeshFolder);
                current = name;
                var root = new GameObject(name) { isStatic = true };
                build(root.transform);
                prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{Folder}/{name}.prefab");
                Object.DestroyImmediate(root);
                made[name] = prefab;
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = euler;
            go.transform.localScale = Vector3.one * scale;
            return go;
        }

        /// <summary>Enregistre le maillage dans Meshes/ (le GUID est conservé d'une génération à l'autre).</summary>
        static Mesh Save(Mesh m)
        {
            if (AssetDatabase.Contains(m)) return m;   // maillage déjà enregistré, réutilisé dans le même prefab
            string path = $"{MeshFolder}/{current}_{m.name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null) { AssetDatabase.CreateAsset(m, path); return m; }
            EditorUtility.CopySerialized(m, existing);
            Object.DestroyImmediate(m);
            return existing;
        }

        static GameObject Mo(string name, Transform p, Mesh mesh, Material mat, Vector3 pos = default, Vector3 euler = default, Vector3? scale = null)
        {
            var go = new GameObject(name) { isStatic = true };
            go.transform.SetParent(p, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = euler;
            go.transform.localScale = scale ?? Vector3.one;
            go.AddComponent<MeshFilter>().sharedMesh = Save(mesh);
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        // ================================================================== Primitives
        static GameObject B(string n, Transform p, Vector3 pos, Vector3 size, Material m, Vector3 euler = default)
            => BuildKit.BoxE(n, p, pos, size, m, euler, false);
        static GameObject C(string n, Transform p, Vector3 pos, float r, float h, Material m, Vector3 euler = default)
            => BuildKit.Cyl(n, p, pos, r, h, m, euler, false);
        static GameObject S(string n, Transform p, Vector3 pos, Vector3 size, Material m)
            => BuildKit.Sph(n, p, pos, size, m, false);

        /// <summary>Corde (ou tige) droite entre deux points, section carrée.</summary>
        static void Fil(string n, Transform p, Vector3 a, Vector3 b, float t, Material m)
        {
            var go = B(n, p, (a + b) * 0.5f, new Vector3(t, t, Vector3.Distance(a, b)), m);
            go.transform.localRotation = Quaternion.LookRotation(b - a);
        }

        // ================================================================== Maillages
        /// <summary>Surface de révolution autour de Y. prof = (rayon, hauteur) du bas vers le haut ; a0→a1 en degrés.</summary>
        static Mesh Lathe(string name, Vector2[] prof, int seg = 32, float a0 = 0f, float a1 = 360f)
        {
            int n = prof.Length;
            float ymin = float.MaxValue, ymax = float.MinValue;
            foreach (var q in prof) { ymin = Mathf.Min(ymin, q.y); ymax = Mathf.Max(ymax, q.y); }
            var v = new List<Vector3>(); var nr = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            var n2 = new Vector2[n];
            for (int j = 0; j < n; j++)
            {
                Vector2 tg = prof[Mathf.Min(n - 1, j + 1)] - prof[Mathf.Max(0, j - 1)];
                if (tg.sqrMagnitude < 1e-10f) tg = Vector2.up;
                n2[j] = new Vector2(tg.y, -tg.x).normalized;
            }
            for (int j = 0; j < n; j++)
                for (int k = 0; k <= seg; k++)
                {
                    float a = Mathf.Lerp(a0, a1, k / (float)seg) * Mathf.Deg2Rad;
                    float c = Mathf.Cos(a), s = Mathf.Sin(a);
                    v.Add(new Vector3(prof[j].x * c, prof[j].y, prof[j].x * s));
                    nr.Add(new Vector3(n2[j].x * c, n2[j].y, n2[j].x * s).normalized);
                    uv.Add(new Vector2(k / (float)seg, (prof[j].y - ymin) / Mathf.Max(1e-4f, ymax - ymin)));
                }
            int W = seg + 1;
            for (int j = 0; j < n - 1; j++)
                for (int k = 0; k < seg; k++)
                {
                    int i0 = j * W + k, i1 = i0 + 1, i2 = i0 + W + 1, i3 = i0 + W;
                    Vector3 avg = nr[i0] + nr[i1] + nr[i2] + nr[i3];
                    Vector3 cr = Vector3.Cross(v[i1] - v[i0], v[i2] - v[i0]);
                    if (cr.sqrMagnitude < 1e-14f) cr = Vector3.Cross(v[i2] - v[i0], v[i3] - v[i0]);
                    if (Vector3.Dot(cr, avg) >= 0f) { t.Add(i0); t.Add(i1); t.Add(i2); t.Add(i0); t.Add(i2); t.Add(i3); }
                    else { t.Add(i0); t.Add(i2); t.Add(i1); t.Add(i0); t.Add(i3); t.Add(i2); }
                }
            var m = new Mesh { name = name };
            m.SetVertices(v); m.SetNormals(nr); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateBounds();
            return m;
        }

        /// <summary>Plaque symétrique (contour = demi-largeur w en fonction de y), d'épaisseur th centrée sur z = 0.</summary>
        static Mesh Plaque(string name, Vector2[] prof, float th)
        {
            var v = new List<Vector3>(); var nr = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            void Q(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 nrm)
            {
                int i = v.Count;
                v.Add(a); v.Add(b); v.Add(c); v.Add(d);
                for (int k = 0; k < 4; k++) nr.Add(nrm);
                uv.Add(new Vector2(a.x, a.y)); uv.Add(new Vector2(b.x, b.y)); uv.Add(new Vector2(c.x, c.y)); uv.Add(new Vector2(d.x, d.y));
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), nrm) >= 0f) { t.Add(i); t.Add(i + 1); t.Add(i + 2); t.Add(i); t.Add(i + 2); t.Add(i + 3); }
                else { t.Add(i); t.Add(i + 2); t.Add(i + 1); t.Add(i); t.Add(i + 3); t.Add(i + 2); }
            }
            float h = th * 0.5f;
            int n = prof.Length;
            for (int j = 0; j < n - 1; j++)
            {
                Vector2 p0 = prof[j], p1 = prof[j + 1];
                for (int f = -1; f <= 1; f += 2)
                    Q(new Vector3(-p0.x, p0.y, f * h), new Vector3(p0.x, p0.y, f * h), new Vector3(p1.x, p1.y, f * h), new Vector3(-p1.x, p1.y, f * h), new Vector3(0f, 0f, f));
                for (int sd = -1; sd <= 1; sd += 2)
                {
                    Vector3 a = new Vector3(sd * p0.x, p0.y, -h), b = new Vector3(sd * p1.x, p1.y, -h);
                    Vector3 e = b - a;
                    Vector3 nrm = new Vector3(sd * e.y, -e.x * sd, 0f).normalized;
                    if (nrm.x * sd < 0f) nrm = -nrm;
                    Q(a, b, b + Vector3.forward * th, a + Vector3.forward * th, nrm);
                }
            }
            Vector2 first = prof[0], last = prof[n - 1];
            if (first.x > 1e-4f) Q(new Vector3(-first.x, first.y, -h), new Vector3(first.x, first.y, -h), new Vector3(first.x, first.y, h), new Vector3(-first.x, first.y, h), Vector3.down);
            if (last.x > 1e-4f) Q(new Vector3(-last.x, last.y, -h), new Vector3(last.x, last.y, -h), new Vector3(last.x, last.y, h), new Vector3(-last.x, last.y, h), Vector3.up);
            var m = new Mesh { name = name };
            m.SetVertices(v); m.SetNormals(nr); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateBounds();
            return m;
        }

        /// <summary>Prisme droit à base polygonale convexe (x, z), de y = 0 à y = h.</summary>
        static Mesh Prisme(string name, Vector2[] poly, float h)
        {
            var v = new List<Vector3>(); var nr = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            int n = poly.Length;
            Vector2 c = Vector2.zero;
            foreach (var q in poly) c += q;
            c /= n;
            for (int f = 0; f < 2; f++)
            {
                float y = f == 0 ? 0f : h;
                Vector3 nrm = f == 0 ? Vector3.down : Vector3.up;
                int ic = v.Count;
                v.Add(new Vector3(c.x, y, c.y)); nr.Add(nrm); uv.Add(c);
                for (int i = 0; i < n; i++) { v.Add(new Vector3(poly[i].x, y, poly[i].y)); nr.Add(nrm); uv.Add(poly[i]); }
                for (int i = 0; i < n; i++)
                {
                    int a = ic + 1 + i, b = ic + 1 + (i + 1) % n;
                    if (Vector3.Dot(Vector3.Cross(v[a] - v[ic], v[b] - v[ic]), nrm) >= 0f) { t.Add(ic); t.Add(a); t.Add(b); }
                    else { t.Add(ic); t.Add(b); t.Add(a); }
                }
            }
            for (int i = 0; i < n; i++)
            {
                Vector2 p0 = poly[i], p1 = poly[(i + 1) % n];
                Vector3 a = new Vector3(p0.x, 0f, p0.y), b = new Vector3(p1.x, 0f, p1.y);
                Vector3 e = b - a;
                Vector3 nrm = new Vector3(e.z, 0f, -e.x).normalized;
                if (Vector3.Dot(nrm, a - new Vector3(c.x, 0f, c.y)) < 0f) nrm = -nrm;
                int k = v.Count;
                v.Add(a); v.Add(b); v.Add(b + Vector3.up * h); v.Add(a + Vector3.up * h);
                for (int q = 0; q < 4; q++) nr.Add(nrm);
                float L = e.magnitude;
                uv.Add(new Vector2(0, 0)); uv.Add(new Vector2(L, 0)); uv.Add(new Vector2(L, h)); uv.Add(new Vector2(0, h));
                if (Vector3.Dot(Vector3.Cross(v[k + 1] - v[k], v[k + 2] - v[k]), nrm) >= 0f) { t.Add(k); t.Add(k + 1); t.Add(k + 2); t.Add(k); t.Add(k + 2); t.Add(k + 3); }
                else { t.Add(k); t.Add(k + 2); t.Add(k + 1); t.Add(k); t.Add(k + 3); t.Add(k + 2); }
            }
            var m = new Mesh { name = name };
            m.SetVertices(v); m.SetNormals(nr); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateBounds();
            return m;
        }

        /// <summary>Tube le long d'une polyligne (rayon r0 au début → r1 à la fin), bouts fermés.</summary>
        static Mesh Tube(string name, Vector3[] pts, float r0, float r1, int seg = 12)
        {
            var v = new List<Vector3>(); var nr = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            int n = pts.Length;
            Vector3 prevN = Vector3.zero;
            float len = 0f;
            for (int i = 0; i < n; i++)
            {
                Vector3 tg = (pts[Mathf.Min(n - 1, i + 1)] - pts[Mathf.Max(0, i - 1)]).normalized;
                Vector3 nn = i == 0 ? Vector3.Cross(tg, Mathf.Abs(tg.y) < 0.9f ? Vector3.up : Vector3.right).normalized
                                    : Vector3.Cross(Vector3.Cross(tg, prevN), tg).normalized;   // transport parallèle
                prevN = nn;
                Vector3 bn = Vector3.Cross(tg, nn);
                if (i > 0) len += Vector3.Distance(pts[i], pts[i - 1]);
                float r = Mathf.Lerp(r0, r1, i / (float)(n - 1));
                for (int k = 0; k <= seg; k++)
                {
                    float a = k / (float)seg * Mathf.PI * 2f;
                    Vector3 d = nn * Mathf.Cos(a) + bn * Mathf.Sin(a);
                    v.Add(pts[i] + d * r); nr.Add(d); uv.Add(new Vector2(k / (float)seg, len));
                }
            }
            int W = seg + 1;
            for (int i = 0; i < n - 1; i++)
                for (int k = 0; k < seg; k++)
                {
                    int i0 = i * W + k, i1 = i0 + 1, i2 = i0 + W + 1, i3 = i0 + W;
                    Vector3 cr = Vector3.Cross(v[i1] - v[i0], v[i2] - v[i0]);
                    if (Vector3.Dot(cr, nr[i0] + nr[i1]) >= 0f) { t.Add(i0); t.Add(i1); t.Add(i2); t.Add(i0); t.Add(i2); t.Add(i3); }
                    else { t.Add(i0); t.Add(i2); t.Add(i1); t.Add(i0); t.Add(i3); t.Add(i2); }
                }
            for (int e = 0; e < 2; e++)
            {
                int ring = e == 0 ? 0 : n - 1;
                Vector3 tg = e == 0 ? (pts[0] - pts[1]).normalized : (pts[n - 1] - pts[n - 2]).normalized;
                int ic = v.Count;
                v.Add(pts[ring]); nr.Add(tg); uv.Add(new Vector2(0.5f, 0.5f));
                for (int k = 0; k < seg; k++)
                {
                    int a = ring * W + k, b = ring * W + k + 1;
                    if (Vector3.Dot(Vector3.Cross(v[a] - v[ic], v[b] - v[ic]), tg) >= 0f) { t.Add(ic); t.Add(a); t.Add(b); }
                    else { t.Add(ic); t.Add(b); t.Add(a); }
                }
            }
            var m = new Mesh { name = name };
            m.SetVertices(v); m.SetNormals(nr); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateBounds();
            return m;
        }

        static Vector3[] Arc(Vector3 center, float radius, float a0, float a1, int n, float z = 0f)
        {
            var p = new Vector3[n + 1];
            for (int i = 0; i <= n; i++)
            {
                float a = Mathf.Lerp(a0, a1, i / (float)n) * Mathf.Deg2Rad;
                p[i] = center + new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, z);
            }
            return p;
        }

        static Vector2[] Scale(Vector2[] p, float sx, float sy)
        {
            var r = new Vector2[p.Length];
            for (int i = 0; i < p.Length; i++) r[i] = new Vector2(p[i].x * sx, p[i].y * sy);
            return r;
        }

        static Vector2[] Slice(Vector2[] p, float y0, float y1)
        {
            var l = new List<Vector2>();
            for (int i = 0; i < p.Length; i++)
            {
                if (p[i].y >= y0 && p[i].y <= y1) l.Add(p[i]);
                if (i < p.Length - 1)
                    foreach (float yc in new[] { y0, y1 })
                        if ((p[i].y - yc) * (p[i + 1].y - yc) < 0f)
                            l.Add(Vector2.Lerp(p[i], p[i + 1], (yc - p[i].y) / (p[i + 1].y - p[i].y)));
            }
            l.Sort((a, b) => a.y.CompareTo(b.y));
            return l.ToArray();
        }

        // ================================================================== CORDES PINCÉES ET FROTTÉES
        /// <summary>
        /// Qanun turki (fiche CMAM) : trapèze à angle droit côté chevalet, grande base 102 cm, 75 cordes groupées par 3,
        /// chevilles le long du côté oblique, peaux sous le chevalet, rosaces, bandeau de nacre. Posé à plat, grande base vers -Z.
        /// </summary>
        public static void Qanun(Transform r, float L = 1.02f, int choeurs = 25, bool peaux = true)
        {
            float D = 0.4f * L / 1.02f, S = 0.42f * L / 1.02f, H = 0.055f;
            var poly = new[] { new Vector2(0f, 0f), new Vector2(L, 0f), new Vector2(L, D), new Vector2(L - S, D) };
            Mo("Caisse", r, Prisme("Caisse", poly, H), Pal.InstrNoyer, new Vector3(-L * 0.5f, 0f, -D * 0.5f));
            var top = new Vector2[4];
            Vector2 cen = new Vector2(L * 0.6f, D * 0.5f);
            for (int i = 0; i < 4; i++) top[i] = cen + (poly[i] - cen) * 0.96f;
            Mo("Table", r, Prisme("Table", top, 0.004f), Pal.InstrTable, new Vector3(-L * 0.5f, H, -D * 0.5f));
            Transform o = BuildKit.Group("Repere", r, new Vector3(-L * 0.5f, 0f, -D * 0.5f));
            // bandeau de nacre sur le chant avant (grande base)
            B("Bandeau_Nacre", o, new Vector3(L * 0.5f, H * 0.5f, -0.002f), new Vector3(L * 0.98f, H * 0.6f, 0.004f), Pal.Nacre);
            if (peaux)
                for (int i = 0; i < 5; i++)
                    B("Peau_" + i, o, new Vector3(L - 0.11f, H + 0.005f, 0.03f + (i + 0.5f) * (D - 0.06f) / 5f), new Vector3(0.17f, 0.003f, (D - 0.06f) / 5f - 0.006f), Pal.InstrPeau);
            C("Rosace_1", o, new Vector3(L * 0.5f, H + 0.005f, D * 0.5f), 0.05f, 0.003f, Pal.Nacre);
            C("Rosace_1_Centre", o, new Vector3(L * 0.5f, H + 0.006f, D * 0.5f), 0.035f, 0.003f, Pal.InstrBoisSombre);
            C("Rosace_2", o, new Vector3(L * 0.7f, H + 0.005f, D * 0.3f), 0.025f, 0.003f, Pal.Nacre);
            C("Rosace_3", o, new Vector3(L * 0.7f, H + 0.005f, D * 0.72f), 0.025f, 0.003f, Pal.Nacre);
            B("Chevalet", o, new Vector3(L - 0.1f, H + 0.018f, D * 0.5f), new Vector3(0.012f, 0.03f, D - 0.04f), Pal.InstrNoyer);
            B("Cordier", o, new Vector3(L - 0.012f, H + 0.01f, D * 0.5f), new Vector3(0.02f, 0.02f, D - 0.02f), Pal.InstrBoisSombre);
            float slope = (L - S) / D;
            for (int c = 0; c < choeurs; c++)
            {
                float zc = 0.03f + c * (D - 0.06f) / (choeurs - 1);
                float xl = slope * zc + 0.07f;
                for (int s = -1; s <= 1; s++)
                {
                    float z = zc + s * 0.0028f;
                    Fil("Corde", o, new Vector3(L - 0.012f, H + 0.021f, z), new Vector3(xl, H + 0.012f, z), 0.0011f, Pal.InstrCordeBoyau);
                    C("Cheville", o, new Vector3(xl - 0.02f - (s + 1) * 0.011f, H + 0.02f, z), 0.0045f, 0.04f, Pal.InstrEbene);
                }
                B("Mandal", o, new Vector3(xl + 0.01f, H + 0.007f, zc), new Vector3(0.025f, 0.004f, 0.008f), Pal.InstrLaiton);
            }
        }

        /// <summary>Monocorde (sonomètre) de la fiche CMAM : planche à deux sillets, quatre cordes, chevilles à un bout (longueur estimée 1,10 m).</summary>
        public static void Monocorde(Transform r)
        {
            float L = 1.1f;
            B("Planche", r, new Vector3(0f, 0.035f, 0f), new Vector3(L, 0.025f, 0.11f), Pal.InstrNoyer);
            for (int s = -1; s <= 1; s += 2)
            {
                B("Pied", r, new Vector3(s * (L * 0.5f - 0.06f), 0.011f, 0f), new Vector3(0.04f, 0.022f, 0.1f), Pal.InstrNoyer);
                B("Sillet", r, new Vector3(s * (L * 0.5f - 0.05f), 0.07f, 0f), new Vector3(0.018f, 0.045f, 0.09f), Pal.InstrBoisSombre);
                B("Sillet_Haut", r, new Vector3(s * (L * 0.5f - 0.05f), 0.095f, 0f), new Vector3(0.03f, 0.012f, 0.09f), Pal.InstrBoisSombre, new Vector3(0f, 0f, 45f));
            }
            B("Echelle", r, new Vector3(0f, 0.049f, 0.04f), new Vector3(L - 0.2f, 0.002f, 0.018f), Pal.InstrIvoire);
            for (int i = 0; i < 4; i++)
            {
                float z = -0.03f + i * 0.02f;
                Fil("Corde", r, new Vector3(-L * 0.5f + 0.03f, 0.08f, z), new Vector3(L * 0.5f - 0.02f, 0.06f, z), 0.0012f, Pal.InstrCorde);
                C("Cheville", r, new Vector3(L * 0.5f - 0.025f, 0.07f, z), 0.005f, 0.06f, Pal.InstrEbene);
            }
        }

        /// <summary>
        /// Rbâb (fiche CMAM, 34 cm) : caisse en bateau taillée dans la masse, parchemin en bas, plaque de cuivre gravée et ciselée
        /// en haut, cheviller renversé à deux chevilles ; archet en arc de roseau et mèche de crin. Debout, table vers -Z.
        /// </summary>
        public static void Rbab(Transform r)
        {
            var prof = new[] { new Vector2(0.012f, 0f), new Vector2(0.04f, 0.02f), new Vector2(0.055f, 0.05f), new Vector2(0.056f, 0.09f),
                               new Vector2(0.048f, 0.13f), new Vector2(0.04f, 0.15f), new Vector2(0.034f, 0.2f), new Vector2(0.026f, 0.25f), new Vector2(0.022f, 0.27f) };
            Mo("Dos", r, Lathe("Dos", prof, 16, 0f, 180f), Pal.InstrNoyer, Vector3.zero, Vector3.zero, new Vector3(1f, 1f, 0.75f));
            Mo("Parchemin", r, Plaque("Parchemin", Slice(prof, 0f, 0.15f), 0.003f), Pal.InstrPeau, new Vector3(0f, 0f, -0.0015f));
            Mo("Plaque_Cuivre", r, Plaque("Plaque_Cuivre", Slice(prof, 0.15f, 0.27f), 0.003f), Pal.CuivreGrave, new Vector3(0f, 0f, -0.0015f));
            C("Rosace_Ajouree", r, new Vector3(0f, 0.2f, -0.004f), 0.018f, 0.002f, Pal.InstrBoisSombre, new Vector3(90f, 0f, 0f));
            C("Rosace_Haute", r, new Vector3(0f, 0.245f, -0.004f), 0.01f, 0.002f, Pal.InstrBoisSombre, new Vector3(90f, 0f, 0f));
            var chev = BuildKit.Group("Cheviller", r, new Vector3(0f, 0.27f, 0f), new Vector3(-35f, 0f, 0f));
            B("Cheviller_Bloc", chev, new Vector3(0f, 0.035f, 0.01f), new Vector3(0.034f, 0.07f, 0.022f), Pal.InstrNoyer);
            for (int i = 0; i < 2; i++)
            {
                C("Cheville", chev, new Vector3(0f, 0.025f + i * 0.03f, 0.01f), 0.005f, 0.11f, Pal.InstrNoyer, new Vector3(0f, 0f, 90f));
                S("Tete_Cheville", chev, new Vector3((i == 0 ? -1f : 1f) * 0.06f, 0.025f + i * 0.03f, 0.01f), new Vector3(0.025f, 0.016f, 0.016f), Pal.InstrNoyer);
            }
            B("Chevalet", r, new Vector3(0f, 0.06f, -0.007f), new Vector3(0.03f, 0.006f, 0.01f), Pal.InstrNoyer);
            for (int s = -1; s <= 1; s += 2)
                Fil("Corde", r, new Vector3(s * 0.006f, 0.005f, -0.004f), new Vector3(s * 0.006f, 0.28f, -0.012f), 0.0012f, Pal.InstrCordeBoyau);
            // archet : arc de roseau recourbé et mèche de crin tendue, posé à côté
            var archet = new Vector3[13];
            for (int i = 0; i < archet.Length; i++)
            {
                float a = Mathf.Lerp(-48f, 48f, i / (float)(archet.Length - 1)) * Mathf.Deg2Rad;
                archet[i] = new Vector3(0.09f + Mathf.Cos(a) * 0.08f, 0.17f + Mathf.Sin(a) * 0.24f, 0.02f);
            }
            Mo("Archet_Roseau", r, Tube("Archet", archet, 0.004f, 0.004f, 8), Pal.InstrRoseau);
            Fil("Archet_Crin", r, archet[0] + Vector3.left * 0.002f, archet[archet.Length - 1] + Vector3.left * 0.002f, 0.003f, Pal.InstrCrin);
        }

        /// <summary>
        /// Viole d'amour (fiche CMAM, 82 cm, 7 cordes mélodiques et 7 sympathiques) ou violon (amour = false, 59 cm, cote usuelle).
        /// Debout, table vers -Z, bouton à y = 0.
        /// </summary>
        public static void Viole(Transform r, bool amour)
        {
            float Lb = amour ? 0.40f : 0.356f, ribs = amour ? 0.042f : 0.033f;
            float total = amour ? 0.82f : 0.59f;
            Vector2[] f = amour
                ? new[] { new Vector2(0.05f, 0f), new Vector2(0.17f, 0.03f), new Vector2(0.225f, 0.08f), new Vector2(0.235f, 0.15f), new Vector2(0.22f, 0.25f),
                          new Vector2(0.17f, 0.33f), new Vector2(0.135f, 0.4f), new Vector2(0.135f, 0.47f), new Vector2(0.17f, 0.53f), new Vector2(0.19f, 0.62f),
                          new Vector2(0.175f, 0.72f), new Vector2(0.13f, 0.82f), new Vector2(0.07f, 0.92f), new Vector2(0.035f, 1f) }
                : new[] { new Vector2(0.05f, 0f), new Vector2(0.17f, 0.03f), new Vector2(0.225f, 0.08f), new Vector2(0.235f, 0.15f), new Vector2(0.22f, 0.25f),
                          new Vector2(0.17f, 0.33f), new Vector2(0.135f, 0.4f), new Vector2(0.135f, 0.47f), new Vector2(0.17f, 0.53f), new Vector2(0.195f, 0.62f),
                          new Vector2(0.19f, 0.72f), new Vector2(0.16f, 0.82f), new Vector2(0.1f, 0.92f), new Vector2(0.03f, 1f) };
            var prof = Scale(f, Lb, Lb);
            Mo("Caisse", r, Plaque("Caisse", prof, ribs), Pal.InstrBoisVernis);
            float zf = -ribs * 0.5f;
            for (int s = -1; s <= 1; s += 2)
                B("Ouie", r, new Vector3(s * 0.085f * Lb / 0.4f, Lb * 0.5f, zf - 0.001f), new Vector3(0.005f, Lb * 0.18f, 0.002f), Pal.InstrEbene, new Vector3(0f, 0f, s * 8f));
            float neck = amour ? 0.2f : 0.13f, box = total - Lb - neck;
            B("Manche", r, new Vector3(0f, Lb + neck * 0.5f, 0f), new Vector3(0.026f, neck, 0.022f), Pal.InstrBoisVernis);
            B("Touche", r, new Vector3(0f, Lb + neck * 0.5f - 0.05f, zf - 0.008f), new Vector3(0.036f, neck + 0.1f, 0.006f), Pal.InstrEbene);
            B("Cordier", r, new Vector3(0f, Lb * 0.12f, zf - 0.01f), new Vector3(0.04f, Lb * 0.22f, 0.006f), Pal.InstrEbene);
            B("Chevalet", r, new Vector3(0f, Lb * 0.44f, zf - 0.015f), new Vector3(0.05f, 0.004f, 0.03f), Pal.InstrTableClaire);
            var ch = BuildKit.Group("Cheviller", r, new Vector3(0f, Lb + neck, 0f), new Vector3(8f, 0f, 0f));
            B("Cheviller_Bloc", ch, new Vector3(0f, box * 0.45f, 0.004f), new Vector3(0.024f, box * 0.9f, 0.026f), Pal.InstrBoisVernis);
            int pegs = amour ? 14 : 4;
            for (int i = 0; i < pegs; i++)
            {
                float y = 0.02f + (i / 2) * (box * 0.78f / Mathf.Max(1, pegs / 2 - 1 + (amour ? 0 : 1)));
                float s = i % 2 == 0 ? -1f : 1f;
                C("Cheville", ch, new Vector3(s * 0.025f, y, 0.004f), 0.004f, 0.045f, Pal.InstrEbene, new Vector3(0f, 0f, 90f));
                B("Tete_Cheville", ch, new Vector3(s * 0.05f, y, 0.004f), new Vector3(0.008f, 0.018f, 0.014f), Pal.InstrEbene);
            }
            if (amour)
            {
                S("Tete_Sculptee", ch, new Vector3(0f, box * 0.97f, 0.006f), new Vector3(0.034f, 0.044f, 0.034f), Pal.InstrBoisVernis);
                C("Medaillon", ch, new Vector3(0f, box * 0.97f, -0.012f), 0.014f, 0.003f, Pal.InstrIvoire, new Vector3(90f, 0f, 0f));
            }
            else
                C("Volute", ch, new Vector3(0f, box * 0.97f, 0.004f), 0.018f, 0.024f, Pal.InstrBoisVernis, new Vector3(0f, 0f, 90f));
            int melo = amour ? 7 : 4;
            for (int i = 0; i < melo; i++)
            {
                float x = (i - (melo - 1) * 0.5f) * (amour ? 0.0055f : 0.007f);
                Fil("Corde", r, new Vector3(x, Lb * 0.18f, zf - 0.014f), new Vector3(x * 0.6f, Lb + neck, zf - 0.013f), 0.0009f, Pal.InstrCorde);
                if (amour)   // cordes sympathiques, sous la touche
                    Fil("Corde_Sympathique", r, new Vector3(x * 0.8f, Lb * 0.05f, zf - 0.004f), new Vector3(x * 0.5f, Lb + neck, zf + 0.002f), 0.0007f, Pal.InstrCorde);
            }
        }

        /// <summary>Oud (non fiché : proportions usuelles, 80 cm) ; luth = variante claire à cheviller plus renversé. Table vers -Z.</summary>
        public static void Oud(Transform r, bool luth = false)
        {
            var prof = new[] { new Vector2(0.06f, 0f), new Vector2(0.12f, 0.03f), new Vector2(0.16f, 0.08f), new Vector2(0.18f, 0.14f), new Vector2(0.185f, 0.2f),
                               new Vector2(0.178f, 0.26f), new Vector2(0.16f, 0.32f), new Vector2(0.13f, 0.38f), new Vector2(0.095f, 0.43f), new Vector2(0.06f, 0.47f), new Vector2(0.035f, 0.5f) };
            if (luth) prof = Scale(prof, 0.88f, 0.86f);
            float Lb = luth ? 0.43f : 0.5f;
            var bowl = new Vector2[prof.Length + 2];
            bowl[0] = new Vector2(0f, -0.005f);
            for (int i = 0; i < prof.Length; i++) bowl[i + 1] = prof[i];
            bowl[bowl.Length - 1] = new Vector2(0f, Lb + 0.005f);
            Mo("Dos_Cotes", r, Lathe("Dos", bowl, 24, 0f, 180f), luth ? Pal.InstrCotesLuth : Pal.InstrCotesOud, Vector3.zero, Vector3.zero, new Vector3(1f, 1f, luth ? 0.85f : 1f));
            Mo("Table", r, Plaque("Table", prof, 0.004f), luth ? Pal.InstrTableClaire : Pal.InstrTable, new Vector3(0f, 0f, -0.002f));
            float zf = -0.005f;
            C("Rosace", r, new Vector3(0f, Lb * 0.6f, zf), 0.045f * Lb / 0.5f, 0.002f, Pal.InstrBoisSombre, new Vector3(90f, 0f, 0f));
            if (!luth)
                for (int s = -1; s <= 1; s += 2)
                    C("Petite_Rosace", r, new Vector3(s * 0.075f, 0.36f, zf), 0.02f, 0.002f, Pal.InstrBoisSombre, new Vector3(90f, 0f, 0f));
            B("Plaque_Raqma", r, new Vector3(0f, Lb * 0.36f, zf), new Vector3(0.1f, 0.09f, 0.002f), Pal.InstrEbene);
            B("Chevalet", r, new Vector3(0f, Lb * 0.16f, zf - 0.004f), new Vector3(0.14f * Lb / 0.5f, 0.012f, 0.008f), Pal.InstrEbene);
            float neck = luth ? 0.17f : 0.19f;
            B("Manche", r, new Vector3(0f, Lb + neck * 0.5f, 0.012f), new Vector3(0.042f, neck, 0.03f), Pal.InstrNoyer);
            B("Touche", r, new Vector3(0f, Lb + neck * 0.5f - 0.03f, -0.004f), new Vector3(0.044f, neck + 0.06f, 0.005f), Pal.InstrEbene);
            var ch = BuildKit.Group("Cheviller", r, new Vector3(0f, Lb + neck, 0f), new Vector3(luth ? 80f : 55f, 0f, 0f));
            B("Cheviller_Bloc", ch, new Vector3(0f, 0.1f, 0.01f), new Vector3(0.04f, 0.2f, 0.03f), Pal.InstrNoyer);
            int pegs = luth ? 8 : 11;
            for (int i = 0; i < pegs; i++)
            {
                float s = i % 2 == 0 ? -1f : 1f;
                C("Cheville", ch, new Vector3(s * 0.03f, 0.03f + (i / 2) * 0.03f, 0.01f), 0.004f, 0.05f, Pal.InstrEbene, new Vector3(0f, 0f, 90f));
            }
            int strings = luth ? 8 : 11;
            for (int i = 0; i < strings; i++)
            {
                float x = (i - (strings - 1) * 0.5f) * 0.0055f;
                Fil("Corde", r, new Vector3(x * 1.6f, Lb * 0.16f, zf - 0.008f), new Vector3(x, Lb + neck, -0.009f), 0.0008f, Pal.InstrCordeBoyau);
            }
        }

        /// <summary>
        /// Guembri (fiche CMAM, années 50, 109 cm) : caisse ronde en bois peinte en vert, peau fine décorée au henné,
        /// manche-bâton, deux cordes, sonnaille de métal insérée à travers les cordes. Debout, peau vers -Z.
        /// </summary>
        public static void Guembri(Transform r)
        {
            float R = 0.13f, depth = 0.16f, total = 1.09f;
            C("Caisse_Verte", r, new Vector3(0f, R, depth * 0.5f), R, depth, Pal.InstrVertGuembri, new Vector3(90f, 0f, 0f));
            C("Peau_Henne", r, new Vector3(0f, R, -0.002f), R + 0.004f, 0.004f, Pal.InstrPeauHenne, new Vector3(-90f, 0f, 0f));
            for (int i = 0; i < 18; i++)
            {
                float a = i / 18f * Mathf.PI * 2f;
                S("Pompon_Rouge", r, new Vector3(Mathf.Cos(a) * (R + 0.008f), R + Mathf.Sin(a) * (R + 0.008f), 0.006f), Vector3.one * 0.018f, Pal.InstrRougePompon);
            }
            C("Manche_Baton", r, new Vector3(0f, (total + 0.05f) * 0.5f, 0.02f), 0.014f, total - 0.05f, Pal.InstrRoseau);
            C("Ruban_Jaune", r, new Vector3(0f, 2f * R + 0.05f, 0.02f), 0.016f, 0.08f, Pal.InstrJauneRuban);
            for (int i = 0; i < 2; i++)
            {
                C("Anneau_Accord", r, new Vector3(0f, 0.86f + i * 0.06f, 0.02f), 0.018f, 0.012f, Pal.InstrCuir);
                Fil("Corde", r, new Vector3((i - 0.5f) * 0.012f, 0.04f, -0.008f), new Vector3((i - 0.5f) * 0.006f, 0.86f + i * 0.06f, 0.005f), 0.0012f, Pal.InstrCordeBoyau);
            }
            // sonnaille : plaque de métal en demi-cercle à anneaux, entre les cordes, sur la peau
            var son = BuildKit.Group("Sonnaille", r, new Vector3(0f, R * 0.85f, -0.012f), new Vector3(90f, 0f, 0f));
            C("Plaque", son, Vector3.zero, 0.045f, 0.002f, Pal.InstrArgent);
            for (int i = 0; i < 7; i++)
            {
                float a = Mathf.Lerp(200f, 340f, i / 6f) * Mathf.Deg2Rad;
                C("Anneau", son, new Vector3(Mathf.Cos(a) * 0.045f, 0.003f, Mathf.Sin(a) * 0.045f), 0.008f, 0.002f, Pal.InstrArgent);
            }
        }

        /// <summary>
        /// Dongombri (fiche CMAM, 55,5 cm, collection du baron) : caisse sculptée dans le bois, manche de 5 tiges d'arbre
        /// recourbées, 5 cordes en feuilles d'alfa. Posé à plat, caisse vers -X.
        /// </summary>
        public static void Dongombri(Transform r)
        {
            float L = 0.22f, W = 0.14f, H = 0.08f;
            Transform c = BuildKit.Group("Caisse", r, new Vector3(-0.17f, 0f, 0f));
            B("Fond", c, new Vector3(0f, 0.008f, 0f), new Vector3(L, 0.016f, W), Pal.InstrBoisSombre);
            for (int s = -1; s <= 1; s += 2)
                B("Flanc", c, new Vector3(0f, H * 0.5f, s * (W * 0.5f - 0.01f)), new Vector3(L, H, 0.02f), Pal.InstrBoisSombre);
            B("Table_Sculptee", c, new Vector3(0.02f, H - 0.008f, 0f), new Vector3(L - 0.04f, 0.016f, W), Pal.InstrBoisSombre);
            C("Bout_Arrondi", c, new Vector3(L * 0.5f - 0.02f, H - 0.008f, 0f), W * 0.5f, 0.016f, Pal.InstrBoisSombre);
            B("Arriere", c, new Vector3(L * 0.5f, H * 0.5f, 0f), new Vector3(0.02f, H, W), Pal.InstrBoisSombre);
            B("Cordier", c, new Vector3(-0.02f, H + 0.006f, 0f), new Vector3(0.02f, 0.01f, W * 0.7f), Pal.InstrBoisSombre);
            for (int i = 0; i < 5; i++)
            {
                float z = (i - 2) * 0.018f;
                var pts = Arc(new Vector3(-0.17f + L * 0.4f, 0.4f, z), 0.38f, -95f + i * 1.5f, -25f + i * 3f, 10, 0f);
                for (int k = 0; k < pts.Length; k++) pts[k].z = z;
                Mo("Tige_" + i, r, Tube("Tige_" + i, pts, 0.007f, 0.005f, 8), Pal.InstrBoisSombre);
                Fil("Corde_Alfa", r, new Vector3(-0.19f, H + 0.012f, z * 0.5f), pts[pts.Length - 1] + Vector3.down * 0.005f, 0.0018f, Pal.InstrAlfa);
            }
        }

        // ================================================================== PERCUSSIONS
        static readonly Vector2[] ProfHadharya =
        {
            new Vector2(0f, 0f), new Vector2(0.072f, 0f), new Vector2(0.076f, 0.015f), new Vector2(0.068f, 0.04f), new Vector2(0.055f, 0.1f),
            new Vector2(0.05f, 0.16f), new Vector2(0.056f, 0.2f), new Vector2(0.08f, 0.24f), new Vector2(0.115f, 0.28f), new Vector2(0.135f, 0.32f),
            new Vector2(0.138f, 0.36f), new Vector2(0.13f, 0.395f), new Vector2(0.12f, 0.41f), new Vector2(0.118f, 0.415f), new Vector2(0f, 0.415f)
        };

        /// <summary>
        /// Darbouka : hadharya (fiche CMAM, 1937, 42 cm, terre cuite émaillée à décor floral gravé, peau de chèvre) ou
        /// verte à résille (photo 53, hauteur supposée 40 cm). Debout, peau en haut.
        /// </summary>
        public static void Darbouka(Transform r, bool verte = false)
        {
            var prof = verte ? Scale(ProfHadharya, 1.05f, 0.95f) : ProfHadharya;
            float top = prof[prof.Length - 1].y, rp = prof[prof.Length - 2].x;
            Mo("Corps", r, Lathe("Corps", prof, 40), verte ? Pal.InstrCeramiqueVerte : Pal.InstrHadharya);
            C("Peau", r, new Vector3(0f, top + 0.002f, 0f), rp + 0.004f, 0.004f, Pal.InstrPeau);
            C("Peau_Rebord", r, new Vector3(0f, top - 0.008f, 0f), rp + 0.006f, 0.018f, Pal.InstrPeau);
        }

        /// <summary>Petite darbouka de terre cuite (non fichée, 22 cm). Debout.</summary>
        public static void PetiteDarbouka(Transform r)
        {
            var prof = Scale(ProfHadharya, 0.6f, 0.53f);
            Mo("Corps", r, Lathe("Corps", prof, 28), Pal.InstrTerreCuite);
            float top = prof[prof.Length - 1].y, rp = prof[prof.Length - 2].x;
            C("Peau", r, new Vector3(0f, top + 0.002f, 0f), rp + 0.003f, 0.004f, Pal.InstrPeau);
        }

        /// <summary>Bendir ou tar (non fichés) : cadre de bois cintré, peau tendue ; le tar a des paires de cymbalettes. À plat, peau en haut.</summary>
        public static void TambourSurCadre(Transform r, float diam, float depth, bool cymbalettes)
        {
            float R = diam * 0.5f;
            var ring = new[] { new Vector2(R - 0.008f, 0f), new Vector2(R, 0f), new Vector2(R, depth), new Vector2(R - 0.008f, depth), new Vector2(R - 0.008f, 0f) };
            Mo("Cadre", r, Lathe("Cadre", ring, 40), Pal.InstrNoyer);
            C("Peau", r, new Vector3(0f, depth + 0.001f, 0f), R + 0.001f, 0.003f, Pal.InstrPeau);
            if (!cymbalettes) return;
            for (int i = 0; i < 5; i++)
            {
                float a = i / 5f * Mathf.PI * 2f;
                for (int k = -1; k <= 1; k += 2)
                    C("Cymbalette", r, new Vector3(Mathf.Cos(a) * R, depth * 0.5f + k * 0.006f, Mathf.Sin(a) * R), 0.024f, 0.002f, Pal.InstrLaiton,
                      new Vector3(0f, -a * Mathf.Rad2Deg, 90f));
            }
        }

        /// <summary>Tambour à deux peaux lacées, axe horizontal (X). Banga (fiche : Ø 44 cm, bleu), doundfa (fiche : Ø 35, long. 70, noir à points blancs) ou tbal (non fiché).</summary>
        public static void TambourLace(Transform r, float diam, float L, Material corps, bool croise, bool sangle, bool baguette, bool poignees)
        {
            float R = diam * 0.5f;
            var axe = BuildKit.Group("Axe", r, new Vector3(0f, R + 0.01f, 0f), new Vector3(0f, 0f, 90f));   // Y local du groupe = X monde
            C("Fut", axe, Vector3.zero, R, L, corps);
            for (int s = -1; s <= 1; s += 2)
            {
                C("Peau", axe, new Vector3(0f, s * (L * 0.5f + 0.002f), 0f), R + 0.004f, 0.004f, Pal.InstrPeau);
                var cer = new[] { new Vector2(R + 0.002f, -0.012f), new Vector2(R + 0.014f, -0.012f), new Vector2(R + 0.014f, 0.012f), new Vector2(R + 0.002f, 0.012f), new Vector2(R + 0.002f, -0.012f) };
                Mo("Cercle_" + (s < 0 ? "G" : "D"), axe, Lathe("Cercle", cer, 32), Pal.InstrBoisSombre, new Vector3(0f, s * (L * 0.5f - 0.01f), 0f));
            }
            int n = 10;
            for (int i = 0; i < n; i++)
            {
                float a0 = i / (float)n * Mathf.PI * 2f, a1 = (i + 0.5f) / n * Mathf.PI * 2f, a2 = (i + 1f) / n * Mathf.PI * 2f;
                Vector3 P(float a, float y) => new Vector3(Mathf.Cos(a) * (R + 0.016f), y, Mathf.Sin(a) * (R + 0.016f));
                float yb = -L * 0.5f + 0.01f, yt = L * 0.5f - 0.01f;
                if (croise)
                {
                    Fil("Lacet", axe, P(a0, yb), P(a2 + 0.6f, yt), 0.005f, Pal.InstrCordage);
                    Fil("Lacet", axe, P(a2, yb), P(a0 - 0.6f, yt), 0.005f, Pal.InstrCordage);
                }
                else
                {
                    Fil("Lacet", axe, P(a0, yb), P(a1, yt), 0.005f, Pal.InstrCordage);
                    Fil("Lacet", axe, P(a1, yt), P(a2, yb), 0.005f, Pal.InstrCordage);
                }
            }
            if (sangle)
            {
                var pts = Arc(new Vector3(0f, R + 0.01f, 0f), R + 0.08f, 200f, 340f, 10);
                for (int i = 0; i < pts.Length; i++) pts[i] = new Vector3(pts[i].x * 0.6f, R + 0.01f - (pts[i].y - R - 0.01f), R * 0.6f);
                Mo("Sangle", r, Tube("Sangle", pts, 0.012f, 0.012f, 6), Pal.InstrSangle);
            }
            if (baguette)
            {
                var pts = new[] { new Vector3(-L * 0.6f, 2f * R + 0.03f, -0.05f), new Vector3(0f, 2f * R + 0.05f, 0.02f), new Vector3(L * 0.7f, 2f * R - 0.02f, 0.08f) };
                Mo("Baguette", r, Tube("Baguette", pts, 0.008f, 0.006f, 8), Pal.InstrRoseau);
            }
            if (poignees)
                for (int s = -1; s <= 1; s += 2)
                {
                    var pts = Arc(Vector3.zero, 0.05f, 0f, 180f, 8);
                    for (int i = 0; i < pts.Length; i++) pts[i] = new Vector3(s * L * 0.22f + pts[i].x, 2f * R + 0.01f + pts[i].y, 0f);
                    Mo("Poignee_" + (s < 0 ? "G" : "D"), r, Tube("Poignee_" + (s < 0 ? "G" : "D"), pts, 0.008f, 0.008f, 6), Pal.InstrCuir);
                }
        }

        /// <summary>Naqqarat (non fichés) : paire de petites timbales de terre cuite à peau lacée.</summary>
        public static void Naqqarat(Transform r)
        {
            var bowl = new[] { new Vector2(0f, 0f), new Vector2(0.04f, 0.005f), new Vector2(0.08f, 0.035f), new Vector2(0.095f, 0.075f), new Vector2(0.092f, 0.1f), new Vector2(0f, 0.1f) };
            for (int s = -1; s <= 1; s += 2)
            {
                Mo("Timbale", r, Lathe("Timbale", bowl, 28), Pal.InstrTerreCuite, new Vector3(s * 0.1f, 0f, 0f));
                C("Peau", r, new Vector3(s * 0.1f, 0.102f, 0f), 0.095f, 0.004f, Pal.InstrPeau);
            }
            Fil("Lien", r, new Vector3(-0.02f, 0.05f, 0f), new Vector3(0.02f, 0.05f, 0f), 0.008f, Pal.InstrCordage);
        }

        // ================================================================== VENTS ET CUIVRES
        /// <summary>
        /// Mezoued (fiche CMAM, années 60, long. 64 cm) : soufflet en sac de peau de chèvre, chalumeau double à pavillons,
        /// gland noir, porte-vent. Posé à plat, chalumeau vers +X.
        /// </summary>
        public static void Mezoued(Transform r)
        {
            S("Sac_Peau", r, new Vector3(-0.08f, 0.13f, 0f), new Vector3(0.42f, 0.25f, 0.28f), Pal.InstrCuir);
            S("Col", r, new Vector3(0.14f, 0.1f, 0f), new Vector3(0.1f, 0.08f, 0.08f), Pal.InstrCuir);
            for (int s = -1; s <= 1; s += 2)
            {
                C("Patte", r, new Vector3(0.0f, 0.22f, s * 0.08f), 0.015f, 0.07f, Pal.InstrCuir, new Vector3(s * 30f, 0f, 0f));
                C("Chalumeau", r, new Vector3(0.28f, 0.07f, s * 0.009f), 0.008f, 0.2f, Pal.InstrRoseau, new Vector3(0f, 0f, 90f));
                for (int h = 0; h < 5; h++)
                    C("Trou", r, new Vector3(0.22f + h * 0.03f, 0.078f, s * 0.009f), 0.0025f, 0.002f, Pal.InstrEbene);
                var corne = new[] { new Vector2(0.008f, 0f), new Vector2(0.014f, 0.03f), new Vector2(0.025f, 0.06f), new Vector2(0.038f, 0.075f), new Vector2(0.033f, 0.075f), new Vector2(0.006f, 0f) };
                Mo("Pavillon_Corne", r, Lathe("Pavillon", corne, 20), Pal.InstrCorne, new Vector3(0.38f, 0.07f, s * 0.012f), new Vector3(0f, 0f, -90f));
            }
            C("Gland_Noir", r, new Vector3(0.47f, 0.035f, 0f), 0.012f, 0.06f, Pal.InstrCorne);
            C("Porte_Vent", r, new Vector3(-0.05f, 0.3f, 0f), 0.006f, 0.2f, Pal.InstrRoseau, new Vector3(0f, 0f, -25f));
        }

        /// <summary>
        /// Saxophone ténor (fiche CMAM : Couesnon et Cie, long. 82 cm, gravé « el-Islamia ») : corps conique, culasse en U,
        /// pavillon évasé, bocal et bec ; argenté (photo de la fiche). laiton = second saxophone de la vitrine (non fiché). Debout, clés vers -Z.
        /// </summary>
        public static void Saxophone(Transform r, bool laiton = false)
        {
            var m = laiton ? Pal.InstrLaiton : Pal.InstrArgent;
            var body = new List<Vector3> { new Vector3(0f, 0.7f, 0f), new Vector3(0f, 0.55f, 0f), new Vector3(0f, 0.4f, 0f), new Vector3(0f, 0.25f, 0f), new Vector3(0f, 0.18f, 0f) };
            body.AddRange(Arc(new Vector3(0.07f, 0.18f, 0f), 0.07f, 180f, 360f, 10));
            body.RemoveAt(5);
            Mo("Corps", r, Tube("Corps", body.ToArray(), 0.02f, 0.05f, 18), m);
            var bell = new[] { new Vector2(0.05f, 0f), new Vector2(0.055f, 0.1f), new Vector2(0.065f, 0.18f), new Vector2(0.085f, 0.235f), new Vector2(0.095f, 0.245f),
                               new Vector2(0.09f, 0.245f), new Vector2(0.078f, 0.23f), new Vector2(0.05f, 0.16f), new Vector2(0.045f, 0f) };
            Mo("Pavillon", r, Lathe("Pavillon", bell, 28), m, new Vector3(0.14f, 0.18f, 0f), new Vector3(0f, 0f, 8f));
            var neck = new[] { new Vector3(0f, 0.69f, 0f), new Vector3(0f, 0.75f, 0f), new Vector3(0.02f, 0.79f, 0f), new Vector3(0.06f, 0.81f, 0f), new Vector3(0.1f, 0.805f, 0f) };
            Mo("Bocal", r, Tube("Bocal", neck, 0.016f, 0.01f, 12), m);
            C("Bec", r, new Vector3(0.13f, 0.8f, 0f), 0.011f, 0.06f, Pal.InstrEbene, new Vector3(0f, 0f, 95f));
            for (int i = 0; i < 16; i++)
            {
                float y = 0.66f - i * 0.03f;
                float rr = Mathf.Lerp(0.02f, 0.05f, (0.7f - y) / 0.52f);
                C("Cle", r, new Vector3(0f, y, -rr - 0.004f), 0.011f + i * 0.0004f, 0.004f, m, new Vector3(90f, 0f, 0f));
            }
            Fil("Tringle", r, new Vector3(0.025f, 0.66f, -0.02f), new Vector3(0.05f, 0.2f, -0.04f), 0.003f, m);
            Fil("Tringle", r, new Vector3(-0.025f, 0.6f, -0.02f), new Vector3(-0.05f, 0.25f, -0.03f), 0.003f, m);
        }

        /// <summary>Nay ou fifre (non fichés) : tube de roseau à nœuds, 6 trous devant et 1 derrière. Couché le long de X.</summary>
        public static void Nay(Transform r, float L, float rad, Material mat)
        {
            var t = BuildKit.Group("Tube", r, new Vector3(0f, rad, 0f), new Vector3(0f, 0f, 90f));
            C("Roseau", t, Vector3.zero, rad, L, mat);
            for (int i = 0; i < 3; i++)
                C("Noeud", t, new Vector3(0f, -L * 0.3f + i * L * 0.3f, 0f), rad * 1.08f, 0.006f, mat);
            for (int i = 0; i < 6; i++)
                C("Trou", t, new Vector3(0f, -L * 0.35f + i * L * 0.06f, -rad), rad * 0.3f, 0.002f, Pal.InstrEbene, new Vector3(90f, 0f, 0f));
        }

        /// <summary>Trompette (non fichée, ≈ 50 cm) : boucle de tube, trois pistons, pavillon. Couchée, pavillon vers +X.</summary>
        public static void Trompette(Transform r)
        {
            var loop = new List<Vector3> { new Vector3(-0.22f, 0.05f, 0f), new Vector3(0.0f, 0.05f, 0f) };
            loop.AddRange(Arc(new Vector3(0.0f, 0.095f, 0f), 0.045f, -90f, 90f, 8));
            loop.Add(new Vector3(-0.12f, 0.14f, 0f));
            loop.AddRange(Arc(new Vector3(-0.12f, 0.095f, 0f), 0.045f, 90f, 270f, 8));
            loop.Add(new Vector3(0.1f, 0.05f, 0.0f));
            Mo("Tube", r, Tube("Tube", loop.ToArray(), 0.006f, 0.008f, 10), Pal.InstrLaiton);
            var bell = new[] { new Vector2(0.008f, 0f), new Vector2(0.012f, 0.06f), new Vector2(0.025f, 0.1f), new Vector2(0.06f, 0.12f), new Vector2(0.056f, 0.12f), new Vector2(0.006f, 0f) };
            Mo("Pavillon", r, Lathe("Pavillon", bell, 24), Pal.InstrLaiton, new Vector3(0.1f, 0.05f, 0f), new Vector3(0f, 0f, -90f));
            for (int i = 0; i < 3; i++)
                C("Piston", r, new Vector3(-0.06f + i * 0.025f, 0.095f, 0f), 0.009f, 0.09f, Pal.InstrLaiton);
            C("Embouchure", r, new Vector3(-0.24f, 0.05f, 0f), 0.009f, 0.04f, Pal.InstrArgent, new Vector3(0f, 0f, 90f));
        }

        /// <summary>Tuba ou euphonium (non fiché, ≈ 75 cm) : spirale de tube, pistons, grand pavillon vers le haut. Debout.</summary>
        public static void Tuba(Transform r)
        {
            var coil = new List<Vector3>();
            for (int i = 0; i <= 40; i++)
            {
                float a = i / 40f * Mathf.PI * 3.2f;
                float rr = 0.16f - i * 0.0012f;
                coil.Add(new Vector3(Mathf.Cos(a) * rr * 0.6f, 0.3f + Mathf.Sin(a) * rr, i * 0.0015f - 0.03f));
            }
            Mo("Spirale", r, Tube("Spirale", coil.ToArray(), 0.03f, 0.015f, 12), Pal.InstrLaiton);
            var bell = new[] { new Vector2(0.04f, 0f), new Vector2(0.05f, 0.15f), new Vector2(0.08f, 0.26f), new Vector2(0.16f, 0.32f), new Vector2(0.155f, 0.32f), new Vector2(0.035f, 0f) };
            Mo("Pavillon", r, Lathe("Pavillon", bell, 32), Pal.InstrLaiton, new Vector3(0.09f, 0.42f, 0f));
            for (int i = 0; i < 4; i++)
                C("Piston", r, new Vector3(-0.08f + i * 0.035f, 0.32f, -0.12f), 0.012f, 0.13f, Pal.InstrLaiton);
            var stand = new[] { new Vector3(0.09f, 0.42f, 0f), new Vector3(0.05f, 0.2f, 0f), new Vector3(0f, 0.05f, 0f), new Vector3(-0.05f, 0.05f, 0f) };
            Mo("Culasse", r, Tube("Culasse", stand, 0.04f, 0.03f, 12), Pal.InstrLaiton);
        }

        // ================================================================== CLAVIERS (salle Elwafi)
        static void Clavier(Transform p, Vector3 center, float width, float depth = 0.15f)
        {
            var touches = MeshKit.CubeMesh(new Vector3(width, 0.02f, depth));
            touches.name = "Touches_Blanches";
            Mo("Touches_Blanches", p, touches, Pal.InstrClavier, center);
            int oct = Mathf.FloorToInt(width / 0.1645f);
            float x0 = center.x - width * 0.5f;
            float[] pos = { 1f, 2f, 4f, 5f, 6f };
            for (int o = 0; o < oct; o++)
                foreach (float k in pos)
                    B("Touche_Noire", p, new Vector3(x0 + (o * 7 + k) * 0.1645f / 7f, center.y + 0.016f, center.z + depth * 0.18f), new Vector3(0.012f, 0.014f, depth * 0.6f), Pal.InstrEbene);
        }

        /// <summary>Piano droit noir (non fiché, cotes usuelles 1,45 × 0,60 × 1,25 m), cylindre fermé. Face vers -Z.</summary>
        public static void PianoDroit(Transform r)
        {
            B("Caisse", r, new Vector3(0f, 0.68f, 0.06f), new Vector3(1.45f, 1.25f, 0.48f), Pal.InstrPianoNoir).AddComponent<BoxCollider>();
            B("Socle", r, new Vector3(0f, 0.04f, 0f), new Vector3(1.45f, 0.08f, 0.6f), Pal.InstrPianoNoir);
            B("Tablette_Clavier", r, new Vector3(0f, 0.7f, -0.2f), new Vector3(1.45f, 0.06f, 0.3f), Pal.InstrPianoNoir);
            B("Cylindre", r, new Vector3(0f, 0.8f, -0.24f), new Vector3(1.3f, 0.14f, 0.22f), Pal.InstrPianoNoir, new Vector3(-20f, 0f, 0f));
            B("Pupitre", r, new Vector3(0f, 1.0f, -0.2f), new Vector3(0.9f, 0.18f, 0.02f), Pal.InstrPianoNoir, new Vector3(-12f, 0f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                B("Joue", r, new Vector3(s * 0.7f, 0.82f, -0.22f), new Vector3(0.05f, 0.26f, 0.34f), Pal.InstrPianoNoir);
                B("Console", r, new Vector3(s * 0.66f, 0.35f, -0.3f), new Vector3(0.06f, 0.62f, 0.07f), Pal.InstrPianoNoir);
            }
            for (int i = -1; i <= 1; i++)
                B("Pedale", r, new Vector3(i * 0.06f, 0.09f, -0.33f), new Vector3(0.03f, 0.012f, 0.1f), Pal.InstrLaiton);
            // façade à panneaux moulurés (haut et bas) et charnières de laiton du couvercle
            Panneau(r, new Vector3(-0.33f, 1.08f, -0.175f), 0.5f, 0.3f, Pal.InstrPianoNoir);
            Panneau(r, new Vector3(0.33f, 1.08f, -0.175f), 0.5f, 0.3f, Pal.InstrPianoNoir);
            Panneau(r, new Vector3(0f, 0.38f, -0.175f), 1.1f, 0.4f, Pal.InstrPianoNoir);
            B("Couvercle", r, new Vector3(0f, 1.315f, 0.06f), new Vector3(1.47f, 0.025f, 0.5f), Pal.InstrPianoNoir);
            for (int s = -1; s <= 1; s += 2)
                B("Charniere", r, new Vector3(s * 0.45f, 1.33f, 0.1f), new Vector3(0.06f, 0.006f, 0.02f), Pal.InstrLaiton);
        }

        /// <summary>Panneau mouluré : cadre saillant de 4 baguettes autour d'un champ plat, sur une face tournée vers -Z.</summary>
        static void Panneau(Transform r, Vector3 c, float w, float h, Material m)
        {
            const float e = 0.022f, d = 0.012f;
            B("Moulure_H", r, c + new Vector3(0f, h * 0.5f, -d * 0.5f), new Vector3(w, e, d), m);
            B("Moulure_B", r, c + new Vector3(0f, -h * 0.5f, -d * 0.5f), new Vector3(w, e, d), m);
            B("Moulure_G", r, c + new Vector3(-w * 0.5f, 0f, -d * 0.5f), new Vector3(e, h, d), m);
            B("Moulure_D", r, c + new Vector3(w * 0.5f, 0f, -d * 0.5f), new Vector3(e, h, d), m);
            B("Champ", r, c + new Vector3(0f, 0f, -0.004f), new Vector3(w - 0.08f, h - 0.08f, 0.008f), m);
        }

        /// <summary>
        /// Harmonium à colonnes tournées (non fiché : cotes usuelles 1,15 × 0,55 m, clavier à 0,78 m) avec tirants à pastilles
        /// d'ivoire, pupitre, pédales-soufflets à tapis. haut = rehausse de pupitre. Face vers -Z.
        /// </summary>
        public static void Harmonium(Transform r, bool haut)
        {
            var m = Pal.InstrBoisHarmonium;
            var caisse = B("Caisse", r, new Vector3(0f, 0.38f, 0.05f), new Vector3(1.12f, 0.76f, 0.45f), m);
            caisse.AddComponent<BoxCollider>();
            // colonnes tournées en balustre (panorama pano33 : colonnettes à bulbes aux angles avant)
            var balustre = Save(Lathe("Colonne_Tournee", new[] {
                new Vector2(0.035f, 0f), new Vector2(0.035f, 0.04f), new Vector2(0.026f, 0.06f), new Vector2(0.03f, 0.1f),
                new Vector2(0.045f, 0.2f), new Vector2(0.04f, 0.27f), new Vector2(0.022f, 0.33f), new Vector2(0.03f, 0.36f),
                new Vector2(0.02f, 0.4f), new Vector2(0.034f, 0.47f), new Vector2(0.024f, 0.54f), new Vector2(0.036f, 0.58f), new Vector2(0.036f, 0.62f) }, 16));
            var console = Save(Plaque("Console", new[] { new Vector2(0.02f, 0f), new Vector2(0.03f, 0.04f), new Vector2(0.06f, 0.1f), new Vector2(0.09f, 0.13f), new Vector2(0.09f, 0.16f) }, 0.03f));
            for (int s = -1; s <= 1; s += 2)
            {
                Mo("Colonne_Tournee", r, balustre, m, new Vector3(s * 0.5f, 0.11f, -0.2f));
                B("Joue", r, new Vector3(s * 0.55f, 0.88f, -0.05f), new Vector3(0.04f, 0.24f, 0.45f), m);
                // console chantournée sous le clavier
                Mo("Console", r, console, m, new Vector3(s * 0.5f, 0.6f, -0.12f), new Vector3(0f, 90f, 0f));
            }
            Panneau(r, new Vector3(0f, 0.42f, -0.175f), 0.7f, 0.36f, m);
            B("Tablette", r, new Vector3(0f, 0.765f, -0.12f), new Vector3(1.12f, 0.03f, 0.3f), m);
            Clavier(r, new Vector3(0f, 0.79f, -0.17f), 0.82f);
            B("Barre_Tirants", r, new Vector3(0f, 0.9f, -0.04f), new Vector3(1.04f, 0.1f, 0.06f), m);
            // tirants de registres en deux groupes de 6 (panorama : boutons blancs de part et d'autre d'un registre central)
            for (int i = 0; i < 12; i++)
            {
                float x = (i < 6 ? -0.44f : 0.12f) + (i % 6) * 0.064f;
                C("Tirant", r, new Vector3(x, 0.9f, -0.08f), 0.016f, 0.03f, m, new Vector3(90f, 0f, 0f));
                C("Pastille_Ivoire", r, new Vector3(x, 0.9f, -0.097f), 0.014f, 0.004f, Pal.InstrIvoire, new Vector3(90f, 0f, 0f));
            }
            C("Tirant_Central", r, new Vector3(0f, 0.9f, -0.08f), 0.02f, 0.03f, m, new Vector3(90f, 0f, 0f));
            C("Pastille_Centrale", r, new Vector3(0f, 0.9f, -0.097f), 0.018f, 0.004f, Pal.InstrIvoire, new Vector3(90f, 0f, 0f));
            B("Pupitre", r, new Vector3(0f, 1.08f, 0.04f), new Vector3(0.9f, 0.26f, 0.025f), m, new Vector3(-10f, 0f, 0f));
            B("Rebord_Pupitre", r, new Vector3(0f, 0.96f, 0.01f), new Vector3(0.9f, 0.02f, 0.05f), m);
            for (int s = -1; s <= 1; s += 2)
                B("Equerre_Pupitre", r, new Vector3(s * 0.3f, 1.08f, 0.03f), new Vector3(0.012f, 0.3f, 0.012f), Pal.InstrLaiton, new Vector3(-10f, 0f, 0f));
            B("Fronton", r, new Vector3(0f, 1.0f, 0.24f), new Vector3(1.16f, haut ? 0.48f : 0.3f, 0.04f), m);
            if (haut) B("Corniche", r, new Vector3(0f, haut ? 1.26f : 1.16f, 0.22f), new Vector3(1.2f, 0.05f, 0.1f), m);
            for (int s = -1; s <= 1; s += 2)
            {
                B("Pedale_Soufflet", r, new Vector3(s * 0.16f, 0.1f, -0.25f), new Vector3(0.2f, 0.03f, 0.3f), m, new Vector3(25f, 0f, 0f));
                B("Tapis_Pedale", r, new Vector3(s * 0.16f, 0.118f, -0.25f), new Vector3(0.16f, 0.005f, 0.26f), Pal.InstrTapisPedale, new Vector3(25f, 0f, 0f));
            }
            for (int s = -1; s <= 1; s += 2)
                B("Genouillere", r, new Vector3(s * 0.25f, 0.62f, -0.18f), new Vector3(0.08f, 0.12f, 0.03f), m);
        }

        /// <summary>
        /// Harmonium à tulipes blanches (photo 53) : deux coffres de bois brun ornés chacun d'une grande tulipe blanche,
        /// boîtier à clavier posé dessus, ferrures de laiton. Cotes estimées sur la photo. Face vers -Z.
        /// </summary>
        public static void HarmoniumTulipes(Transform r)
        {
            var m = Pal.InstrBoisHarmonium;
            var g1 = B("Coffre_Gauche", r, new Vector3(-0.24f, 0.31f, 0f), new Vector3(0.3f, 0.62f, 0.34f), m);
            var g2 = B("Coffre_Droit", r, new Vector3(0.14f, 0.35f, 0f), new Vector3(0.44f, 0.7f, 0.36f), m);
            g1.AddComponent<BoxCollider>(); g2.AddComponent<BoxCollider>();
            B("Boitier_Clavier", r, new Vector3(-0.12f, 0.73f, 0f), new Vector3(0.74f, 0.2f, 0.34f), m);
            Clavier(r, new Vector3(-0.12f, 0.835f, -0.03f), 0.62f, 0.12f);
            for (int i = 0; i < 3; i++)
                C("Bouton", r, new Vector3(-0.2f + i * 0.06f, 0.72f, -0.175f), 0.009f, 0.004f, Pal.InstrIvoire, new Vector3(90f, 0f, 0f));
            B("Ferrure", r, new Vector3(-0.24f, 0.6f, -0.172f), new Vector3(0.08f, 0.015f, 0.004f), Pal.InstrLaiton);
            B("Ferrure", r, new Vector3(0.14f, 0.68f, -0.182f), new Vector3(0.08f, 0.015f, 0.004f), Pal.InstrLaiton);
            Tulipe(r, new Vector3(-0.24f, 0.08f, -0.172f), 0.34f);
            Tulipe(r, new Vector3(0.14f, 0.1f, -0.182f), 0.44f);
        }

        // tulipe incrustée : deux pétales latéraux en amande et un pétale central, sur une tige
        static void Tulipe(Transform p, Vector3 basePos, float h)
        {
            var petale = new[] { new Vector2(0f, 0f), new Vector2(0.05f, 0.12f), new Vector2(0.065f, 0.3f), new Vector2(0.05f, 0.5f), new Vector2(0.02f, 0.68f), new Vector2(0f, 0.75f) };
            var pp = Scale(petale, h, h);
            for (int s = -1; s <= 1; s += 2)
                Mo("Petale", p, Plaque("Petale", pp, 0.004f), Pal.InstrTulipe, basePos + new Vector3(s * h * 0.06f, h * 0.2f, 0f), new Vector3(0f, 0f, -s * 22f));
            Mo("Petale_Central", p, Plaque("Petale_Central", Scale(pp, 0.55f, 0.75f), 0.004f), Pal.InstrTulipe, basePos + new Vector3(0f, h * 0.22f, -0.001f));
            B("Tige", p, basePos + new Vector3(0f, h * 0.12f, 0f), new Vector3(0.012f, h * 0.24f, 0.004f), Pal.InstrTulipe);
        }

        /// <summary>Harmonium à flancs orange (panorama de la salle Elwafi, non fiché) : meuble-pupitre à couvercle incliné. Face vers -Z.</summary>
        public static void HarmoniumOrange(Transform r)
        {
            var m = Pal.InstrBoisHarmonium;
            var c = B("Caisse", r, new Vector3(0f, 0.48f, 0f), new Vector3(0.48f, 0.96f, 0.42f), m);
            c.AddComponent<BoxCollider>();
            for (int s = -1; s <= 1; s += 2)
                B("Flanc_Orange", r, new Vector3(s * 0.242f, 0.45f, 0f), new Vector3(0.006f, 0.82f, 0.36f), Pal.InstrOrange);
            B("Couvercle", r, new Vector3(0f, 1.0f, -0.03f), new Vector3(0.5f, 0.03f, 0.46f), m, new Vector3(-18f, 0f, 0f));
            B("Plinthe", r, new Vector3(0f, 0.04f, 0f), new Vector3(0.52f, 0.08f, 0.46f), m);
        }

        /// <summary>Petit harmonium de table sur tréteau en X (panorama de la salle Elwafi, non fiché). Face vers -Z.</summary>
        public static void HarmoniumTreteau(Transform r)
        {
            var m = Pal.InstrBoisHarmonium;
            for (int s = -1; s <= 1; s += 2)
            {
                B("Pied_X1", r, new Vector3(s * 0.24f, 0.36f, 0f), new Vector3(0.04f, 0.78f, 0.04f), m, new Vector3(28f, 0f, 0f));
                B("Pied_X2", r, new Vector3(s * 0.24f, 0.36f, 0f), new Vector3(0.04f, 0.78f, 0.04f), m, new Vector3(-28f, 0f, 0f));
            }
            B("Traverse", r, new Vector3(0f, 0.36f, 0f), new Vector3(0.52f, 0.04f, 0.04f), m);
            var c = B("Boitier", r, new Vector3(0f, 0.82f, 0f), new Vector3(0.66f, 0.22f, 0.34f), m);
            c.AddComponent<BoxCollider>();
            Clavier(r, new Vector3(0f, 0.94f, -0.05f), 0.5f, 0.12f);
            B("Couvercle_Ouvert", r, new Vector3(0f, 1.06f, 0.16f), new Vector3(0.66f, 0.24f, 0.02f), m, new Vector3(-12f, 0f, 0f));
        }

        // ================================================================== DIVERS (îlot de la salle Snoussi, non fichés)
        public static void Bol(Transform r)
        {
            var p = new[] { new Vector2(0f, 0f), new Vector2(0.05f, 0f), new Vector2(0.09f, 0.03f), new Vector2(0.1f, 0.06f), new Vector2(0.092f, 0.062f), new Vector2(0.082f, 0.035f), new Vector2(0f, 0.012f) };
            Mo("Bol", r, Lathe("Bol", p, 28), Pal.InstrNoyer);
        }

        public static void Gourde(Transform r)
        {
            var p = new[] { new Vector2(0f, 0f), new Vector2(0.06f, 0.01f), new Vector2(0.085f, 0.06f), new Vector2(0.08f, 0.12f), new Vector2(0.045f, 0.17f),
                            new Vector2(0.05f, 0.21f), new Vector2(0.065f, 0.26f), new Vector2(0.05f, 0.31f), new Vector2(0.015f, 0.34f), new Vector2(0f, 0.345f) };
            Mo("Gourde", r, Lathe("Gourde", p, 28), Pal.InstrVertGourde);
        }

        /// <summary>Buste sculpté dans une niche encadrée (panorama de la salle Snoussi ; personnage non identifié).</summary>
        public static void Buste(Transform r)
        {
            B("Socle", r, new Vector3(0f, 0.04f, 0f), new Vector3(0.2f, 0.08f, 0.16f), Pal.InstrPlatre);
            S("Epaules", r, new Vector3(0f, 0.16f, 0f), new Vector3(0.36f, 0.18f, 0.2f), Pal.InstrPlatre);
            C("Cou", r, new Vector3(0f, 0.27f, 0f), 0.045f, 0.08f, Pal.InstrPlatre);
            S("Tete", r, new Vector3(0f, 0.36f, -0.005f), new Vector3(0.15f, 0.2f, 0.17f), Pal.InstrPlatre);
        }
    }
}
