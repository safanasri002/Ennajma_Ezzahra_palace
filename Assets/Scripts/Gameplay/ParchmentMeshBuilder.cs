using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Générateur procédural de géométrie 3D pour le parchemin historique et le sceau de cire.
    /// Crée un mesh courbé avec épaisseur physique réelle, plis d'époque, bords irréguliers
    /// et un sceau en relief arborant l'Étoile à huit branches.
    /// </summary>
    public static class ParchmentMeshBuilder
    {
        /// <summary>
        /// Crée un mesh 3D de parchemin courbé avec épaisseur réelle (recto, verso et tranches).
        /// </summary>
        public static Mesh CreateCurvedParchmentMesh(float width = 0.33f, float height = 0.467f, float thickness = 0.0018f, float archDepth = 0.015f)
        {
            var mesh = new Mesh();
            mesh.name = "Parchment_3D_Curved";

            const int nx = 24;
            const int ny = 32;
            int numVertsPerFace = (nx + 1) * (ny + 1);

            var vertices = new Vector3[numVertsPerFace * 2 + ((nx + ny) * 2) * 4];
            var normals = new Vector3[vertices.Length];
            var uvs = new Vector2[vertices.Length];

            // 1. Calcul des sommets de la face avant (Recto)
            for (int iy = 0; iy <= ny; iy++)
            {
                float v = (float)iy / ny;
                for (int ix = 0; ix <= nx; ix++)
                {
                    float u = (float)ix / nx;
                    int idx = iy * (nx + 1) + ix;

                    float x = (u - 0.5f) * width;
                    float y = (v - 0.5f) * height;

                    // Bords irréguliers naturels (dentelure du papier découpé à la main)
                    if (ix == 0 || ix == nx)
                    {
                        float wave = Mathf.Sin(v * 45f) * 0.0016f + Mathf.Cos(v * 90f) * 0.0008f;
                        x += (ix == 0 ? wave : -wave);
                    }
                    if (iy == 0 || iy == ny)
                    {
                        float wave = Mathf.Sin(u * 45f) * 0.0016f + Mathf.Cos(u * 90f) * 0.0008f;
                        y += (iy == 0 ? wave : -wave);
                    }

                    // Courbure naturelle du papier tenu en main (voûte cylindrique douce)
                    float arch = Mathf.Sin(u * Mathf.PI) * archDepth;

                    // Courbure longitudinale subtile
                    float vertArch = Mathf.Sin(v * Mathf.PI) * (archDepth * 0.33f);

                    // Plis d'époque (lettre pliée en tiers à l'horizontale et en deux à la verticale)
                    float foldH1 = Mathf.Exp(-Mathf.Pow((v - 0.33f) * 45f, 2f)) * 0.0028f;
                    float foldH2 = -Mathf.Exp(-Mathf.Pow((v - 0.67f) * 45f, 2f)) * 0.0025f;
                    float foldV = Mathf.Exp(-Mathf.Pow((u - 0.50f) * 40f, 2f)) * 0.0028f;

                    // Micro-froissures organiques du parchemin
                    float micro = Mathf.Sin(u * 28f + v * 22f) * 0.0006f + Mathf.Cos(u * 44f - v * 32f) * 0.0004f;

                    // Légère ondulation des coins inférieurs
                    float cornerLift = 0f;
                    if (v < 0.22f)
                    {
                        float fy = (0.22f - v) / 0.22f;
                        if (u < 0.20f) cornerLift = ((0.20f - u) / 0.20f) * fy * 0.004f;
                        else if (u > 0.80f) cornerLift = ((u - 0.80f) / 0.20f) * fy * 0.004f;
                    }

                    float zFront = -arch - vertArch + foldH1 + foldH2 + foldV + micro + cornerLift;

                    vertices[idx] = new Vector3(x, y, zFront);
                    uvs[idx] = new Vector2(u, v);
                }
            }

            // 2. Calcul des sommets de la face arrière (Verso avec épaisseur)
            int backOffset = numVertsPerFace;
            for (int iy = 0; iy <= ny; iy++)
            {
                for (int ix = 0; ix <= nx; ix++)
                {
                    int frontIdx = iy * (nx + 1) + ix;
                    int backIdx = backOffset + frontIdx;

                    Vector3 fv = vertices[frontIdx];
                    vertices[backIdx] = new Vector3(fv.x, fv.y, fv.z - thickness);
                    uvs[backIdx] = new Vector2(1f - uvs[frontIdx].x, uvs[frontIdx].y);
                }
            }

            // 3. Triangles pour le Recto et le Verso
            int numQuads = nx * ny;
            int numTris = (numQuads * 2 * 2) + ((nx + ny) * 2 * 2);
            var triangles = new int[numTris * 3];
            int t = 0;

            // Recto (horaire)
            for (int iy = 0; iy < ny; iy++)
            {
                for (int ix = 0; ix < nx; ix++)
                {
                    int v0 = iy * (nx + 1) + ix;
                    int v1 = v0 + 1;
                    int v2 = (iy + 1) * (nx + 1) + ix;
                    int v3 = v2 + 1;

                    triangles[t++] = v0;
                    triangles[t++] = v2;
                    triangles[t++] = v1;

                    triangles[t++] = v1;
                    triangles[t++] = v2;
                    triangles[t++] = v3;
                }
            }

            // Verso (anti-horaire pour normale inversée)
            for (int iy = 0; iy < ny; iy++)
            {
                for (int ix = 0; ix < nx; ix++)
                {
                    int v0 = backOffset + (iy * (nx + 1) + ix);
                    int v1 = v0 + 1;
                    int v2 = backOffset + ((iy + 1) * (nx + 1) + ix);
                    int v3 = v2 + 1;

                    triangles[t++] = v0;
                    triangles[t++] = v1;
                    triangles[t++] = v2;

                    triangles[t++] = v1;
                    triangles[t++] = v3;
                    triangles[t++] = v2;
                }
            }

            // 4. Tranches périmétriques (relient recto et verso pour l'épaisseur physique)
            int edgeVertIdx = backOffset * 2;

            // Bord bas (iy = 0)
            for (int ix = 0; ix < nx; ix++)
            {
                int f0 = ix;
                int f1 = ix + 1;
                int b0 = backOffset + f0;
                int b1 = backOffset + f1;

                triangles[t++] = f0;
                triangles[t++] = f1;
                triangles[t++] = b0;

                triangles[t++] = f1;
                triangles[t++] = b1;
                triangles[t++] = b0;
            }

            // Bord haut (iy = ny)
            int topRow = ny * (nx + 1);
            for (int ix = 0; ix < nx; ix++)
            {
                int f0 = topRow + ix;
                int f1 = topRow + ix + 1;
                int b0 = backOffset + f0;
                int b1 = backOffset + f1;

                triangles[t++] = f0;
                triangles[t++] = b0;
                triangles[t++] = f1;

                triangles[t++] = f1;
                triangles[t++] = b0;
                triangles[t++] = b1;
            }

            // Bord gauche (ix = 0)
            for (int iy = 0; iy < ny; iy++)
            {
                int f0 = iy * (nx + 1);
                int f1 = (iy + 1) * (nx + 1);
                int b0 = backOffset + f0;
                int b1 = backOffset + f1;

                triangles[t++] = f0;
                triangles[t++] = b0;
                triangles[t++] = f1;

                triangles[t++] = f1;
                triangles[t++] = b0;
                triangles[t++] = b1;
            }

            // Bord droit (ix = nx)
            for (int iy = 0; iy < ny; iy++)
            {
                int f0 = iy * (nx + 1) + nx;
                int f1 = (iy + 1) * (nx + 1) + nx;
                int b0 = backOffset + f0;
                int b1 = backOffset + f1;

                triangles[t++] = f0;
                triangles[t++] = f1;
                triangles[t++] = b0;

                triangles[t++] = f1;
                triangles[t++] = b1;
                triangles[t++] = b0;
            }

            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();

            return mesh;
        }

        /// <summary>
        /// Crée un mesh 3D de sceau de cire avec bordure coulée irrégulière et Étoile à huit branches en relief.
        /// </summary>
        public static Mesh CreateWaxSealMesh(float radius = 0.022f, float height = 0.0035f)
        {
            var mesh = new Mesh();
            mesh.name = "WaxSeal_3D_Star";

            const int segments = 32;
            int numVerts = 1 + segments * 4 + 16 + 1; // Centre, bord extérieur, bord intérieur, matrice, étoile, centre étoile
            var verts = new System.Collections.Generic.List<Vector3>();
            var norms = new System.Collections.Generic.List<Vector3>();
            var tris = new System.Collections.Generic.List<int>();

            // Centre de la base inférieure (z = 0)
            int centerBottom = verts.Count;
            verts.Add(new Vector3(0f, 0f, 0f));

            // Anneau extérieur inférieur
            int ringBottomStart = verts.Count;
            for (int i = 0; i < segments; i++)
            {
                float angle = (float)i / segments * Mathf.PI * 2f;
                float rPerturb = radius * (1f + Mathf.Sin(angle * 5f) * 0.04f + Mathf.Cos(angle * 7f) * 0.03f);
                verts.Add(new Vector3(Mathf.Cos(angle) * rPerturb, Mathf.Sin(angle) * rPerturb, 0f));
            }

            // Triangles base inférieure
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                tris.Add(centerBottom);
                tris.Add(ringBottomStart + i);
                tris.Add(ringBottomStart + next);
            }

            // Anneau supérieur extérieur (bourrelet de cire)
            int ringTopStart = verts.Count;
            for (int i = 0; i < segments; i++)
            {
                float angle = (float)i / segments * Mathf.PI * 2f;
                float rPerturb = radius * (0.97f + Mathf.Sin(angle * 5f) * 0.04f);
                verts.Add(new Vector3(Mathf.Cos(angle) * rPerturb, Mathf.Sin(angle) * rPerturb, height));
            }

            // Flanc extérieur
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                int b0 = ringBottomStart + i;
                int b1 = ringBottomStart + next;
                int t0 = ringTopStart + i;
                int t1 = ringTopStart + next;

                tris.Add(b0);
                tris.Add(t0);
                tris.Add(b1);

                tris.Add(b1);
                tris.Add(t0);
                tris.Add(t1);
            }

            // Anneau intérieur (creux de la matrice du sceau)
            float innerR = radius * 0.72f;
            int ringInnerStart = verts.Count;
            for (int i = 0; i < segments; i++)
            {
                float angle = (float)i / segments * Mathf.PI * 2f;
                verts.Add(new Vector3(Mathf.Cos(angle) * innerR, Mathf.Sin(angle) * innerR, height * 0.55f));
            }

            // Bourrelet supérieur (chanfrein entre extérieur et intérieur)
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                int o0 = ringTopStart + i;
                int o1 = ringTopStart + next;
                int in0 = ringInnerStart + i;
                int in1 = ringInnerStart + next;

                tris.Add(o0);
                tris.Add(o1);
                tris.Add(in0);

                tris.Add(o1);
                tris.Add(in1);
                tris.Add(in0);
            }

            // Centre de la matrice (fond plat)
            int centerMatrix = verts.Count;
            verts.Add(new Vector3(0f, 0f, height * 0.55f));

            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                tris.Add(centerMatrix);
                tris.Add(ringInnerStart + next);
                tris.Add(ringInnerStart + i);
            }

            // Étoile à huit branches en relief au centre
            int starCenter = verts.Count;
            verts.Add(new Vector3(0f, 0f, height * 0.95f));

            int starPointsStart = verts.Count;
            const int numStarPoints = 16;
            float rStarOuter = radius * 0.52f;
            float rStarInner = radius * 0.24f;

            for (int i = 0; i < numStarPoints; i++)
            {
                float angle = (float)i / numStarPoints * Mathf.PI * 2f;
                float r = (i % 2 == 0) ? rStarOuter : rStarInner;
                float z = (i % 2 == 0) ? height * 0.90f : height * 0.70f;
                verts.Add(new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r, z));
            }

            // Facettes de l'étoile
            for (int i = 0; i < numStarPoints; i++)
            {
                int next = (i + 1) % numStarPoints;
                tris.Add(starCenter);
                tris.Add(starPointsStart + i);
                tris.Add(starPointsStart + next);
            }

            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();

            return mesh;
        }

        /// <summary>
        /// Matériau pour le parchemin avec texture haute définition et bords découpés.
        /// </summary>
        public static Material CreateParchmentMaterial(Texture2D texture)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            var mat = new Material(shader);
            mat.name = "Mat_Parchment_Historical";
            mat.color = Color.white;

            if (texture != null)
            {
                mat.mainTexture = texture;
            }

            // Découpe nette des bords selon la transparence de la texture
            if (mat.HasProperty("_AlphaClip")) mat.SetFloat("_AlphaClip", 1f);
            if (mat.HasProperty("_Cutoff")) mat.SetFloat("_Cutoff", 0.05f);
            mat.EnableKeyword("_ALPHATEST_ON");

            // Rendu double-face pour voir le parchemin sous tous les angles
            if (mat.HasProperty("_Cull")) mat.SetFloat("_Cull", 0f);

            // Aspect papier mat historique
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.12f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.12f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.0f);

            return mat;
        }

        /// <summary>
        /// Matériau pour le sceau de cire bordeaux avec éclat cireux authentique.
        /// </summary>
        public static Material CreateWaxSealMaterial()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            var mat = new Material(shader);
            mat.name = "Mat_Burgundy_WaxSeal";
            // Bordeaux profond historique
            mat.color = new Color(0.36f, 0.05f, 0.08f);

            // Éclat cireux doux
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.75f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.75f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.0f);

            return mat;
        }
    }
}
