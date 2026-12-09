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
        /// Crée un bloc de pages épais et galbé (courbe en aile de mouette depuis la reliure x = 0).
        /// Reproduit l'aspect du livre ouvert avec tranche feuilletée visible sur les bords.
        /// </summary>
        public static Mesh CreatePageWingMesh(bool isRight)
        {
            const int nx = 18;
            const int nz = 10;

            float sign = isRight ? 1f : -1f;
            float w = WingWidth;
            float halfL = BookLength * 0.5f;

            var verts  = new List<Vector3>();
            var uvs    = new List<Vector2>();
            var colors = new List<Color>();
            var tris   = new List<int>();

            // Hauteur de la surface supérieure selon u in [0..1] (0 = reliure, 1 = bord externe)
            float TopY(float u)
            {
                // Plongée douce dans la reliure puis courbe généreuse vers l'extérieur
                float gutterDip = (1f - u) * (1f - u) * 0.008f;
                float arch      = Mathf.Sin(u * Mathf.PI) * 0.013f * (1f - 0.25f * u);
                return PageThick + arch - gutterDip;
            }

            // 1. Face supérieure (surface de lecture ivoire)
            int topStart = verts.Count;
            for (int iz = 0; iz <= nz; iz++)
            {
                float v = (float)iz / nz;
                float z = Mathf.Lerp(-halfL, halfL, v);
                for (int ix = 0; ix <= nx; ix++)
                {
                    float u = (float)ix / nx;
                    float x = u * w * sign;
                    float y = TopY(u);
                    verts.Add(new Vector3(x, y, z));
                    uvs.Add(new Vector2(u, v));
                    // Légère ombre naturelle dans le creux de la reliure
                    float shade = Mathf.Lerp(0.80f, 1.0f, Mathf.SmoothStep(0f, 0.25f, u));
                    colors.Add(new Color(shade, shade * 0.98f, shade * 0.92f, 1f));
                }
            }

            for (int iz = 0; iz < nz; iz++)
            {
                for (int ix = 0; ix < nx; ix++)
                {
                    int i00 = topStart + iz * (nx + 1) + ix;
                    int i10 = i00 + 1;
                    int i01 = i00 + (nx + 1);
                    int i11 = i01 + 1;
                    if (isRight)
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

            // 2. Face inférieure (contre la couverture)
            int botStart = verts.Count;
            verts.Add(new Vector3(0f,       0.0005f, -halfL)); uvs.Add(new Vector2(0, 0)); colors.Add(Color.white);
            verts.Add(new Vector3(w * sign, 0.0005f, -halfL)); uvs.Add(new Vector2(1, 0)); colors.Add(Color.white);
            verts.Add(new Vector3(w * sign, 0.0005f,  halfL)); uvs.Add(new Vector2(1, 1)); colors.Add(Color.white);
            verts.Add(new Vector3(0f,       0.0005f,  halfL)); uvs.Add(new Vector2(0, 1)); colors.Add(Color.white);
            if (isRight)
            {
                tris.Add(botStart); tris.Add(botStart + 1); tris.Add(botStart + 2);
                tris.Add(botStart); tris.Add(botStart + 2); tris.Add(botStart + 3);
            }
            else
            {
                tris.Add(botStart); tris.Add(botStart + 2); tris.Add(botStart + 1);
                tris.Add(botStart); tris.Add(botStart + 3); tris.Add(botStart + 2);
            }

            // 3. Tranches avant (-Z) et arrière (+Z) avec stries de feuillets
            void AddCurvedSide(float zPos, bool frontNormal)
            {
                const int layers = 4;
                int baseIdx = verts.Count;
                for (int iy = 0; iy <= layers; iy++)
                {
                    float fy = (float)iy / layers;
                    for (int ix = 0; ix <= nx; ix++)
                    {
                        float u = (float)ix / nx;
                        float x = u * w * sign;
                        float y = Mathf.Lerp(0.0005f, TopY(u), fy);
                        // Subtile indentation des feuillets entre le bas et le haut
                        float stepOut = Mathf.Sin(fy * Mathf.PI) * 0.002f * sign;
                        verts.Add(new Vector3(x + stepOut, y, zPos));
                        uvs.Add(new Vector2(u, fy));
                        float striation = (iy % 2 == 0) ? 0.88f : 0.76f;
                        colors.Add(new Color(striation, striation * 0.94f, striation * 0.82f, 1f));
                    }
                }

                bool flip = isRight ? !frontNormal : frontNormal;
                for (int iy = 0; iy < layers; iy++)
                {
                    for (int ix = 0; ix < nx; ix++)
                    {
                        int i00 = baseIdx + iy * (nx + 1) + ix;
                        int i10 = i00 + 1;
                        int i01 = i00 + (nx + 1);
                        int i11 = i01 + 1;
                        if (!flip)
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
            }

            AddCurvedSide(-halfL, true);
            AddCurvedSide( halfL, false);

            // 4. Tranche extérieure (x = w * sign)
            float outerTop = TopY(1f);
            AddQuadColor(verts, uvs, colors, tris,
                new Vector3(w * sign, 0.0005f, -halfL),
                new Vector3(w * sign, 0.0005f,  halfL),
                new Vector3(w * sign, outerTop,  halfL),
                new Vector3(w * sign, outerTop, -halfL),
                new Color(0.84f, 0.78f, 0.65f, 1f),
                !isRight);

            var mesh = new Mesh { name = isRight ? "Mesh_PageWing_R" : "Mesh_PageWing_L" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetColors(colors);
            mesh.SetTriangles(tris, 0);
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
            mat.color = new Color(0.95f, 0.90f, 0.78f);
            if (mat.HasProperty("_Metallic"))   mat.SetFloat("_Metallic", 0.0f);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.06f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.06f);
            return mat;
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
