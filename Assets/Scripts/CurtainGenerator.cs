using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Voilage de fenêtre généré par maillage : deux panneaux froncés (grille 200 x 80),
    /// plis verticaux par somme de sinusoïdes, amplitude croissante vers le bas,
    /// bruit de Perlin pour casser la régularité, ourlet ondulé.
    /// Les paramètres sont exposés dans l'Inspector ; "Regénérer" reconstruit le maillage.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class CurtainGenerator : MonoBehaviour
    {
        [Header("Dimensions (m)")]
        public float height = 2.890f;
        public float panelWidthLeft = 1.020f;
        public float panelWidthRight = 1.020f;
        public float overlap = 0.120f;

        [Header("Plis")]
        [Range(3f, 16f)] public float foldsPerMeter = 7.6f;
        [Range(0f, 0.12f)] public float amplitudeTop = 0.042f;
        [Range(0f, 0.14f)] public float amplitudeBottom = 0.060f;
        [Range(0f, 1f)] public float harmonic = 0.30f;
        [Range(0f, 0.05f)] public float noiseAmount = 0.014f;
        public float seed = 17.31f;

        [Header("Maillage")]
        [Range(60, 320)] public int widthSegments = 200;
        [Range(40, 160)] public int heightSegments = 80;

        [Header("Brise (Play mode)")]
        public bool breeze = true;
        [Range(0f, 0.06f)] public float breezeAmplitude = 0.022f;
        [Range(0f, 1f)] public float breezeSpeed = 0.20f;

        [Header("Rendu")]
        public Material curtainMaterial;

        const string PanelLeftName = "Panel_Left";
        const string PanelRightName = "Panel_Right";

        Vector3[] baseLeft, baseRight;

        void OnEnable()
        {
            if (Application.isPlaying) Ensure();
        }

        /// <summary>Construit (ou reconstruit) les deux panneaux.</summary>
        public void Build()
        {
            // les deux panneaux se chevauchent de "overlap" au centre
            BuildPanel(PanelLeftName, -(panelWidthLeft - overlap * 0.5f), 0.0f);
            BuildPanel(PanelRightName, -overlap * 0.5f, 1.9f);
        }

        void BuildPanel(string panelName, float z0, float phaseShift)
        {
            var go = transform.Find(panelName);
            if (go == null)
            {
                var ngo = new GameObject(panelName);
                ngo.transform.SetParent(transform, false);
                go = ngo.transform;
            }
            go.localPosition = Vector3.zero;
            go.localRotation = Quaternion.identity;

            float width = panelName == PanelLeftName ? panelWidthLeft : panelWidthRight;
            float phase = seed + phaseShift;

            int W = widthSegments, Hh = heightSegments;
            var verts = new Vector3[(W + 1) * (Hh + 1)];
            var uvs = new Vector2[verts.Length];
            var tris = new int[W * Hh * 6];

            for (int j = 0; j <= Hh; j++)
            {
                float vT = j / (float)Hh;                 // 0 = bas, 1 = haut
                float y = vT * height;
                float amp = Mathf.Lerp(amplitudeBottom, amplitudeTop, vT);

                for (int i = 0; i <= W; i++)
                {
                    float u = i / (float)W;
                    float z = z0 + u * width;

                    // phase des plis : plus serrés en haut (fréquence légèrement plus haute)
                    float ph = Mathf.PI * 2f * foldsPerMeter * (z - z0) + phase;

                    float dx = amp * Mathf.Sin(ph)
                             + harmonic * amp * Mathf.Sin(2.3f * ph + 1.7f)
                             + 0.18f * amp * Mathf.Sin(0.5f * ph + 0.6f) * (1f - vT);

                    dx += (Mathf.PerlinNoise(seed * 0.31f + u * 6.5f, seed * 1.7f + vT * 4.2f) - 0.5f)
                          * noiseAmount * 2f;

                    // ourlet : le bas ondule légèrement
                    if (vT < 0.05f)
                    {
                        float k = 1f - vT / 0.05f;
                        y += Mathf.Sin(ph * 1.25f) * 0.010f * k;
                        dx += Mathf.Sin(ph * 0.8f + 2.1f) * 0.006f * k;
                    }

                    verts[j * (W + 1) + i] = new Vector3(dx, y, z);
                    uvs[j * (W + 1) + i] = new Vector2(u * width / 0.35f, y / 0.35f);
                }
            }

            int t = 0;
            for (int j = 0; j < Hh; j++)
                for (int i = 0; i < W; i++)
                {
                    int a = j * (W + 1) + i;
                    int b = a + 1;
                    int c = a + W + 1;
                    int d = c + 1;
                    tris[t++] = a; tris[t++] = c; tris[t++] = b;
                    tris[t++] = b; tris[t++] = c; tris[t++] = d;
                }

            var mesh = new Mesh { name = "Voilage_" + panelName };
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var mf = go.GetComponent<MeshFilter>();
            if (mf == null) mf = go.gameObject.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;

            var mr = go.GetComponent<MeshRenderer>();
            if (mr == null) mr = go.gameObject.AddComponent<MeshRenderer>();
            mr.sharedMaterial = curtainMaterial;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;

            if (panelName == PanelLeftName) baseLeft = verts;
            else baseRight = verts;

            mesh.UploadMeshData(false);
        }

        void Ensure()
        {
            if (transform.Find(PanelLeftName) == null) Build();
        }

        void Update()
        {
            if (!Application.isPlaying || !breeze) return;
            Animate(baseLeft, PanelLeftName, 0f);
            Animate(baseRight, PanelRightName, 1.9f);
        }

        void Animate(Vector3[] src, string panelName, float phase)
        {
            if (src == null) return;
            var tr = transform.Find(panelName);
            if (tr == null) return;
            var mf = tr.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return;

            var m = mf.sharedMesh;
            var v = m.vertices;
            int W = widthSegments, Hh = heightSegments;
            float time = Time.time * breezeSpeed * Mathf.PI * 2f;

            for (int j = 0; j <= Hh && j * (W + 1) < v.Length; j++)
            {
                float vT = j / (float)Hh;
                float weight = Mathf.Pow(1f - vT, 1.7f);          // le haut reste fixe
                for (int i = 0; i <= W; i++)
                {
                    int idx = j * (W + 1) + i;
                    float zz = src[idx].z;
                    v[idx] = src[idx] + Vector3.right *
                             (Mathf.Sin(time + zz * 4.2f + phase) * breezeAmplitude * weight);
                }
            }
            m.vertices = v;
            m.RecalculateNormals();
        }

        [ContextMenu("Regénérer le voilage")]
        void RebuildFromInspector() => Build();
    }
}
