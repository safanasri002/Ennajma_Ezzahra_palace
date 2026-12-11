using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Générateur procédural 3D pour le Livre Ancien d'Ennejma Ezzahra.
    /// Reproduit fidèlement un ouvrage historique épais à couverture en cuir brun foncé,
    /// reliure centrale, coins en laiton patiné et double bloc de pages ivoire galbées.
    /// </summary>
    public static class AncientBookMeshBuilder
    {
        // Dimensions d'une aile (demi-livre) en mètres Unity
        public const float WingWidth  = 0.195f;  // Largeur d'une page (livre ouvert ≈ 39 cm)
        public const float BookLength = 0.275f;  // Hauteur du livre
        public const float PageThick  = 0.022f;  // Épaisseur d'un demi-bloc de pages
        public const float CoverThick = 0.0055f; // Épaisseur de la couverture en cuir
        public const float CoverMargin = 0.008f; // Débordement de la couverture autour des pages

        /// <summary>
        /// Crée une aile de couverture en cuir (origine sur la charnière centrale x = 0, z centré).
        /// s'étend vers +X si isRight = true, ou vers -X si isRight = false.
        /// </summary>
        public static Mesh CreateCoverWingMesh(bool isRight)
        {
            float sign = isRight ? 1f : -1f;
            float w = (WingWidth + CoverMargin) * sign;
            float halfL = (BookLength + CoverMargin * 2f) * 0.5f;
            float t = CoverThick;

            var verts = new List<Vector3>();
            var uvs   = new List<Vector2>();
            var tris  = new List<int>();

            Vector3 p00 = new Vector3(0f, 0f, -halfL);
            Vector3 p10 = new Vector3(w,  0f, -halfL);
            Vector3 p11 = new Vector3(w,  0f,  halfL);
            Vector3 p01 = new Vector3(0f, 0f,  halfL);

            Vector3 b00 = p00 + Vector3.down * t;
            Vector3 b10 = p10 + Vector3.down * t;
            Vector3 b11 = p11 + Vector3.down * t;
            Vector3 b01 = p01 + Vector3.down * t;

            // Face supérieure (intérieure)
            AddQuad(verts, uvs, tris, p00, p10, p11, p01, !isRight);
            // Face inférieure (extérieure cuir)
            AddQuad(verts, uvs, tris, b00, b10, b11, b01, isRight);
            // Tranche avant (-Z)
            AddQuad(verts, uvs, tris, b00, b10, p10, p00, !isRight);
            // Tranche arrière (+Z)
            AddQuad(verts, uvs, tris, b11, b01, p01, p11, !isRight);
            // Tranche extérieure
            AddQuad(verts, uvs, tris, b10, b11, p11, p10, !isRight);
            // Tranche reliure
            AddQuad(verts, uvs, tris, b01, b00, p00, p01, !isRight);

            var mesh = new Mesh { name = isRight ? "Mesh_CoverWing_R" : "Mesh_CoverWing_L" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>
        /// Hauteur de la surface des pages, u de 0 (reliure) à 1 (bord extérieur), v de 0 (bas) à 1 (haut).
        /// Comme un vrai livre ouvert : la page plonge dans la reliure, remonte vite, puis s'aplatit et
        /// redescend un peu vers le bord ; le papier ancien gondole légèrement. Partagée avec le texte (CourbePage).
        /// </summary>
        public static float PageTopY(float u, float v)
        {
            float montee = 0.022f * (1f - Mathf.Exp(-u * 8f));
            float affaisse = -0.007f * u * u;
            float gondole = 0.00035f * Mathf.Sin(v * Mathf.PI * 3f + u * 5f) * u;
            return PageThick * 0.6f + montee + affaisse + gondole;
        }

        /// <summary>
        /// Bloc de pages : surface de lecture (sous-maillage 0, papier vieilli) et tranches feuilletées
        /// (sous-maillage 1). L'aile s'étend vers +X (droite) ou −X (gauche) depuis la reliure x = 0.
        /// </summary>
        public static Mesh CreatePageWingMesh(bool isRight)
        {
            const int nx = 30;
            const int nz = 16;

            float sign = isRight ? 1f : -1f;
            float w = WingWidth;
            float halfL = BookLength * 0.5f;

            var verts = new List<Vector3>();
            var uvs   = new List<Vector2>();
            var page  = new List<int>();
            var tranche = new List<int>();

            void Quad(List<int> t, int i00, int i10, int i01, int i11, bool flip)
            {
                if (!flip) { t.Add(i00); t.Add(i01); t.Add(i11); t.Add(i00); t.Add(i11); t.Add(i10); }
                else       { t.Add(i00); t.Add(i11); t.Add(i01); t.Add(i00); t.Add(i10); t.Add(i11); }
            }

            // 1. Surface de lecture
            int topStart = verts.Count;
            for (int iz = 0; iz <= nz; iz++)
            {
                float v = (float)iz / nz;
                float z = Mathf.Lerp(-halfL, halfL, v);
                for (int ix = 0; ix <= nx; ix++)
                {
                    // Plus de sommets près de la reliure, où la courbure est forte
                    float u = Mathf.Pow((float)ix / nx, 1.6f);
                    verts.Add(new Vector3(u * w * sign, PageTopY(u, v), z));
                    uvs.Add(new Vector2(u, v));
                }
            }
            for (int iz = 0; iz < nz; iz++)
                for (int ix = 0; ix < nx; ix++)
                {
                    int i00 = topStart + iz * (nx + 1) + ix;
                    Quad(page, i00, i00 + 1, i00 + nx + 1, i00 + nx + 2, !isRight);
                }

            // 2. Face inférieure (contre la couverture)
            int bot = verts.Count;
            verts.Add(new Vector3(0f,       0.0005f, -halfL)); uvs.Add(new Vector2(0, 0));
            verts.Add(new Vector3(w * sign, 0.0005f, -halfL)); uvs.Add(new Vector2(1, 0));
            verts.Add(new Vector3(0f,       0.0005f,  halfL)); uvs.Add(new Vector2(0, 1));
            verts.Add(new Vector3(w * sign, 0.0005f,  halfL)); uvs.Add(new Vector2(1, 1));
            Quad(tranche, bot, bot + 1, bot + 2, bot + 3, isRight);

            // 3. Tranches haute et basse : profil de la page, feuillets en v (texture de tranche)
            void Tranche(float zPos, float vPage, bool front)
            {
                const int couches = 6;
                int b0 = verts.Count;
                for (int iy = 0; iy <= couches; iy++)
                {
                    float fy = (float)iy / couches;
                    for (int ix = 0; ix <= nx; ix++)
                    {
                        float u = Mathf.Pow((float)ix / nx, 1.6f);
                        float y = Mathf.Lerp(0.0005f, PageTopY(u, vPage), fy);
                        // Feuillets légèrement en retrait au milieu du bloc (tranche usée)
                        float z = zPos + (front ? 1f : -1f) * Mathf.Sin(fy * Mathf.PI) * 0.0012f;
                        verts.Add(new Vector3(u * w * sign, y, z));
                        uvs.Add(new Vector2(u, fy));
                    }
                }
                bool flip = isRight ? !front : front;
                for (int iy = 0; iy < couches; iy++)
                    for (int ix = 0; ix < nx; ix++)
                    {
                        int i00 = b0 + iy * (nx + 1) + ix;
                        Quad(tranche, i00, i00 + 1, i00 + nx + 1, i00 + nx + 2, flip);
                    }
            }
            Tranche(-halfL, 0f, true);
            Tranche( halfL, 1f, false);

            // 4. Tranche extérieure (gouttière), qui suit le gondolage du bord
            int ext = verts.Count;
            for (int iz = 0; iz <= nz; iz++)
            {
                float v = (float)iz / nz;
                float z = Mathf.Lerp(-halfL, halfL, v);
                verts.Add(new Vector3(w * sign, 0.0005f, z)); uvs.Add(new Vector2(v, 0f));
                verts.Add(new Vector3(w * sign, PageTopY(1f, v), z)); uvs.Add(new Vector2(v, 1f));
            }
            for (int iz = 0; iz < nz; iz++)
            {
                int i0 = ext + iz * 2;
                Quad(tranche, i0, i0 + 2, i0 + 1, i0 + 3, isRight);
            }

            var mesh = new Mesh { name = isRight ? "Mesh_PageWing_R" : "Mesh_PageWing_L" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.subMeshCount = 2;
            mesh.SetTriangles(page, 0);
            mesh.SetTriangles(tranche, 1);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Crée une feuille ivoire double-face souple pour l'animation de défilement des pages.</summary>
        public static Mesh CreateSingleFlippingPageMesh()
        {
            const int nx = 10;
            float w = WingWidth * 0.96f;
            float halfL = BookLength * 0.48f;

            var verts = new List<Vector3>();
            var uvs   = new List<Vector2>();
            var tris  = new List<int>();

            // Face supérieure (+Y) et face inférieure (-Y) pour être visible des deux côtés pendant le tournage
            for (int side = 0; side < 2; side++)
            {
                float yOff = (side == 0) ? 0.0004f : -0.0004f;
                int b = verts.Count;
                for (int iz = 0; iz <= 1; iz++)
                {
                    float z = (iz == 0) ? -halfL : halfL;
                    for (int ix = 0; ix <= nx; ix++)
                    {
                        float u = (float)ix / nx;
                        float x = u * w;
                        // Légère cambrure naturelle de la feuille
                        float arch = Mathf.Sin(u * Mathf.PI) * 0.008f;
                        verts.Add(new Vector3(x, arch + yOff, z));
                        uvs.Add(new Vector2(u, iz));
                    }
                }
                for (int ix = 0; ix < nx; ix++)
                {
                    int i00 = b + ix;
                    int i10 = i00 + 1;
                    int i01 = i00 + (nx + 1);
                    int i11 = i01 + 1;
                    if (side == 0)
                    {
                        tris.Add(i00); tris.Add(i01); tris.Add(i11);
                        tris.Add(i00); tris.Add(i11); tris.Add(i10);
                    }
                    else
                    {
                        tris.Add(i00); tris.Add(i11); tris.Add(i01);
                        tris.Add(i00); tris.Add(i10); tris.Add(i11);
                    }
                }
            }

            var mesh = new Mesh { name = "Mesh_FlippingPage" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Dos arrondi de la reliure centrale reliant les deux couvertures.</summary>
        public static Mesh CreateSpineCradleMesh()
        {
            const int segs = 10;
            float halfL = (BookLength + CoverMargin * 2f) * 0.5f;
            float radius = CoverThick * 2.2f;

            var verts = new List<Vector3>();
            var uvs   = new List<Vector2>();
            var tris  = new List<int>();

            for (int i = 0; i <= segs; i++)
            {
                float t = (float)i / segs;
                float a = Mathf.PI + Mathf.PI * t; // π → 2π (arc inférieur)
                float x = Mathf.Cos(a) * radius;
                float y = Mathf.Sin(a) * radius * 0.6f - CoverThick * 0.4f;

                verts.Add(new Vector3(x, y, -halfL)); uvs.Add(new Vector2(t, 0f));
                verts.Add(new Vector3(x, y,  halfL)); uvs.Add(new Vector2(t, 1f));
            }

            for (int i = 0; i < segs; i++)
            {
                int b = i * 2;
                tris.Add(b); tris.Add(b + 2); tris.Add(b + 1);
                tris.Add(b + 1); tris.Add(b + 2); tris.Add(b + 3);
            }

            var mesh = new Mesh { name = "Mesh_SpineCradle" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        static void AddQuad(List<Vector3> verts, List<Vector2> uvs, List<int> tris,
            Vector3 a, Vector3 b, Vector3 c, Vector3 d, bool flip)
        {
            int i = verts.Count;
            verts.Add(a); uvs.Add(new Vector2(0f, 0f));
            verts.Add(b); uvs.Add(new Vector2(1f, 0f));
            verts.Add(c); uvs.Add(new Vector2(1f, 1f));
            verts.Add(d); uvs.Add(new Vector2(0f, 1f));
            if (!flip) { tris.Add(i); tris.Add(i + 1); tris.Add(i + 2); tris.Add(i); tris.Add(i + 2); tris.Add(i + 3); }
            else       { tris.Add(i); tris.Add(i + 2); tris.Add(i + 1); tris.Add(i); tris.Add(i + 3); tris.Add(i + 2); }
        }

        static void AddQuadColor(List<Vector3> verts, List<Vector2> uvs, List<Color> cols, List<int> tris,
            Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color col, bool flip)
        {
            int i = verts.Count;
            verts.Add(a); uvs.Add(new Vector2(0f, 0f)); cols.Add(col);
            verts.Add(b); uvs.Add(new Vector2(1f, 0f)); cols.Add(col);
            verts.Add(c); uvs.Add(new Vector2(1f, 1f)); cols.Add(col);
            verts.Add(d); uvs.Add(new Vector2(0f, 1f)); cols.Add(col);
            if (!flip) { tris.Add(i); tris.Add(i + 1); tris.Add(i + 2); tris.Add(i); tris.Add(i + 2); tris.Add(i + 3); }
            else       { tris.Add(i); tris.Add(i + 2); tris.Add(i + 1); tris.Add(i); tris.Add(i + 3); tris.Add(i + 2); }
        }

        public static Material CreateLeatherCoverMaterial()
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(sh) { name = "Mat_AncientBook_Leather" };
            mat.color = new Color(0.20f, 0.11f, 0.06f);
            if (mat.HasProperty("_Metallic"))   mat.SetFloat("_Metallic", 0.0f);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.14f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.14f);
            return mat;
        }

        public static Material CreatePagesMaterial()
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(sh) { name = "Mat_AncientBook_Pages" };
            mat.color = Color.white;
            mat.mainTexture = PaperTexture;
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", PaperTexture);
            if (mat.HasProperty("_Metallic"))   mat.SetFloat("_Metallic", 0.0f);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.05f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.05f);
            return mat;
        }

        /// <summary>Tranche du bloc de pages : feuillets serrés, bord jauni et encrassé.</summary>
        public static Material CreatePageEdgesMaterial()
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(sh) { name = "Mat_AncientBook_Tranche" };
            mat.color = Color.white;
            mat.mainTexture = EdgeTexture;
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", EdgeTexture);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.04f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.04f);
            return mat;
        }

        // ─────────────────────────────────────────────── Textures du papier (générées une fois, partagées)
        static Texture2D paperTexture, edgeTexture;

        static float Hash(int x, int y, int s)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + s * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        static float Lisse(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        /// <summary>
        /// Papier ancien (u = depuis la reliure, v = de bas en haut) : chiffon jauni et marbré, fibres,
        /// bords brunis par les doigts et le temps, rousseurs, ombre de la reliure, cadre réglé
        /// à l'encre rouge (double filet) autour de la justification du texte.
        /// </summary>
        public static Texture2D PaperTexture
        {
            get
            {
                if (paperTexture != null) return paperTexture;
                const int W = 512, H = 720;
                var px = new Color[W * H];
                var encre = new Color(0.52f, 0.17f, 0.09f);
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        float u = (x + 0.5f) / W, v = (y + 0.5f) / H;
                        float m = Mathf.PerlinNoise(u * 3.1f + 11f, v * 4.3f + 7f) * 0.65f + Mathf.PerlinNoise(u * 17f, v * 17f) * 0.35f;
                        var c = Color.Lerp(new Color(0.8f, 0.69f, 0.5f), new Color(0.89f, 0.8f, 0.63f), m);
                        c *= 0.965f + 0.035f * Mathf.PerlinNoise(u * 260f, v * 18f);   // fibres

                        // Bords brunis (extérieur, haut, bas) et reliure assombrie
                        float d = Mathf.Min(1f - u, Mathf.Min(v, 1f - v));
                        float age = (1f - Lisse(0f, 0.11f, d)) * (0.6f + 0.6f * Mathf.PerlinNoise(u * 9f + 3f, v * 9f));
                        c = Color.Lerp(c, new Color(0.62f, 0.46f, 0.26f), Mathf.Clamp01(age) * 0.6f);
                        float g = 1f - Lisse(0f, 0.18f, u);
                        c *= 1f - 0.38f * g * g;

                        // Rousseurs (taches d'oxydation)
                        int cx = Mathf.FloorToInt(u * 26f), cy = Mathf.FloorToInt(v * 36f);
                        for (int i = -1; i <= 1; i++)
                            for (int j = -1; j <= 1; j++)
                            {
                                int gx = cx + i, gy = cy + j;
                                if (Hash(gx, gy, 5) > 0.07f) continue;
                                float sx = (gx + Hash(gx, gy, 6)) / 26f, sy = (gy + Hash(gx, gy, 7)) / 36f;
                                float r = 0.003f + 0.009f * Hash(gx, gy, 8);
                                float dd = Mathf.Sqrt((u - sx) * (u - sx) + (v - sy) * (v - sy) * 0.5f);
                                if (dd < r) c = Color.Lerp(c, new Color(0.66f, 0.47f, 0.27f), 0.45f * (1f - dd / r));
                            }

                        // Cadre réglé : double filet rouge, encre irrégulière
                        float t = 1.6f / W, tv = 1.6f / H;
                        bool dansU = u > 0.105f && u < 0.955f, dansV = v > 0.045f && v < 0.955f;
                        bool filet =
                            (dansV && (Mathf.Abs(u - 0.11f) < t || Mathf.Abs(u - 0.124f) < t * 0.6f || Mathf.Abs(u - 0.95f) < t || Mathf.Abs(u - 0.936f) < t * 0.6f)) ||
                            (dansU && (Mathf.Abs(v - 0.05f) < tv || Mathf.Abs(v - 0.06f) < tv * 0.6f || Mathf.Abs(v - 0.95f) < tv || Mathf.Abs(v - 0.94f) < tv * 0.6f));
                        if (filet && u > 0.106f && u < 0.954f && v > 0.046f && v < 0.954f)
                            c = Color.Lerp(c, encre, 0.55f + 0.3f * Mathf.PerlinNoise(u * 60f, v * 60f));

                        c.a = 1f;
                        px[y * W + x] = c;
                    }
                paperTexture = new Texture2D(W, H, TextureFormat.RGBA32, true) { name = "Papier_Ancien", wrapMode = TextureWrapMode.Clamp, anisoLevel = 8 };
                paperTexture.SetPixels(px);
                paperTexture.Apply(true, true);
                return paperTexture;
            }
        }

        /// <summary>Tranche : feuillets fins (v = épaisseur du bloc), légèrement irréguliers et encrassés.</summary>
        public static Texture2D EdgeTexture
        {
            get
            {
                if (edgeTexture != null) return edgeTexture;
                const int W = 128, H = 256;
                var px = new Color[W * H];
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        float u = (x + 0.5f) / W, v = (y + 0.5f) / H;
                        int f = Mathf.FloorToInt(v * 90f + Mathf.PerlinNoise(u * 6f, 1.3f) * 2f);
                        float k = 0.78f + 0.2f * Hash(f, 0, 9);
                        var c = new Color(0.88f, 0.8f, 0.63f) * k;
                        if (Mathf.Repeat(v * 90f, 1f) < 0.22f) c *= 0.82f;   // interstice entre feuillets
                        c = Color.Lerp(c, new Color(0.58f, 0.44f, 0.27f), 0.35f * Mathf.PerlinNoise(u * 5f + 2f, v * 3f));
                        c.a = 1f;
                        px[y * W + x] = c;
                    }
                edgeTexture = new Texture2D(W, H, TextureFormat.RGBA32, true) { name = "Tranche_Feuillets", anisoLevel = 4 };
                edgeTexture.SetPixels(px);
                edgeTexture.Apply(true, true);
                return edgeTexture;
            }
        }

        public static Material CreateBrassCornerMaterial()
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(sh) { name = "Mat_AncientBook_BrassCorner" };
            mat.color = new Color(0.74f, 0.58f, 0.28f);
            if (mat.HasProperty("_Metallic"))   mat.SetFloat("_Metallic", 0.82f);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.42f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.42f);
            return mat;
        }
    }
}
