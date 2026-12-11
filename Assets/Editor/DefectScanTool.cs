using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Vérification autonome des défauts de la Scène 3, sans Play mode :
    /// 1) ScanCoplanar : détecte computationnellement les paires de surfaces coplanaires
    ///    (vraie cause du z-fighting) parmi toutes les boîtes axis-aligned de la scène.
    /// 2) WalkTour : patrouille caméra dans le couloir du tour de la loge, une capture
    ///    tous les 40 cm à hauteur d'yeux, pour inspection visuelle des défauts.
    /// Méthodes batch : -executeMethod Ennejma.EditorTools.DefectScanTool.ScanCoplanar
    ///            ou   -executeMethod Ennejma.EditorTools.DefectScanTool.WalkTour
    /// </summary>
    public static class DefectScanTool
    {
        const string ScenePath = "Assets/Scenes/03_Etage_Chambres.unity";
        const float Epsilon = 0.005f;      // tolérance coplanarité (5 mm)
        const float MinOverlap = 0.02f;    // chevauchement minimal sur chaque axe (m)
        const int MaxReports = 300;

        // ------------------------------------------------------------------ scan
        [MenuItem("Ennejma/Outils/Scan coplanarités - Scène 3", priority = 210)]
        public static void ScanCoplanarMenu() => ScanCoplanar();

        public static void ScanCoplanar()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var rends = UnityEngine.Object.FindObjectsOfType<Renderer>();
            var list = new System.Collections.Generic.List<Renderer>();
            foreach (var r in rends) if (r.enabled && r.sharedMaterial != null) list.Add(r);
            var cols = list.ToArray();
            int n = cols.Length;
            Debug.Log($"[DefectScan] {n} colliders visibles à analyser");

            var sb = new StringBuilder();
            int reports = 0;
            for (int i = 0; i < n && reports < MaxReports; i++)
            {
                var a = cols[i].bounds;
                for (int j = i + 1; j < n && reports < MaxReports; j++)
                {
                    var b = cols[j].bounds;
                    reports += CheckPair(cols[i], a, cols[j], b, sb);
                }
            }
            Debug.Log(sb.Length == 0
                ? "[DefectScan] Aucune surface coplanaire détectée."
                : $"[DefectScan] {reports} paires coplanaires détectées :\n{sb}");
        }

        static int CheckPair(Renderer ra, Bounds a, Renderer rb, Bounds b, StringBuilder sb)
        {
            // filtres de qualité communs : élimine treillis, balustres, claveaux, barres…
            if (Mathf.Max(a.size.x, a.size.z) < 0.5f && Mathf.Max(b.size.x, b.size.z) < 0.5f) return 0;
            if (a.max.y < 0.9f) return 0; // mobilier du RDC caché sous le plancher étage
            int count = 0;
            if (FaceCheck(a.max.y - b.max.y, Overlap(a.min.x, a.max.x, b.min.x, b.max.x), Overlap(a.min.z, a.max.z, b.min.z, b.max.z)))
                count += Log(sb, "TOP", ra, rb, a, b, Mathf.Abs(a.max.y - b.max.y));
            // faces verticales : x (bandes verticales scintillantes sur les murs)
            if (FaceCheck(a.max.x - b.max.x, Overlap(a.min.y, a.max.y, b.min.y, b.max.y), Overlap(a.min.z, a.max.z, b.min.z, b.max.z)))
                count += Log(sb, "EST", ra, rb, a, b, Mathf.Abs(a.max.x - b.max.x));
            if (FaceCheck(a.min.x - b.min.x, Overlap(a.min.y, a.max.y, b.min.y, b.max.y), Overlap(a.min.z, a.max.z, b.min.z, b.max.z)))
                count += Log(sb, "OUEST", ra, rb, a, b, Mathf.Abs(a.min.x - b.min.x));
            // faces verticales : z
            if (FaceCheck(a.max.z - b.max.z, Overlap(a.min.y, a.max.y, b.min.y, b.max.y), Overlap(a.min.x, a.max.x, b.min.x, b.max.x)))
                count += Log(sb, "NORD", ra, rb, a, b, Mathf.Abs(a.max.z - b.max.z));
            if (FaceCheck(a.min.z - b.min.z, Overlap(a.min.y, a.max.y, b.min.y, b.max.y), Overlap(a.min.x, a.max.x, b.min.x, b.max.x)))
                count += Log(sb, "SUD", ra, rb, a, b, Mathf.Abs(a.min.z - b.min.z));
            return count;
        }

        /// <summary>Coplanarité < Epsilon et chevauchement > 0,2 m sur un axe, > 5 cm sur l'autre.</summary>
        static bool FaceCheck(float delta, float ov1, float ov2)
            => Mathf.Abs(delta) < Epsilon && Mathf.Min(ov1, ov2) > MinOverlap && Mathf.Max(ov1, ov2) > 0.2f;

        static float Overlap(float aMin, float aMax, float bMin, float bMax)
            => Mathf.Min(aMax, bMax) - Mathf.Max(aMin, bMin);

        static int Log(StringBuilder sb, string face, Renderer ra, Renderer rb, Bounds a, Bounds b, float delta)
        {
            if (sb.Length >= MaxReports * 400) return 0; // garde-fou mémoire
            sb.AppendLine($"  [{face}] Δ={delta * 1000f:F1}mm  A={ra.name} y[{a.min.y:F2}..{a.max.y:F2}] x[{a.min.x:F1}..{a.max.x:F1}] z[{a.min.z:F1}..{a.max.z:F1}]  |  B={rb.name} y[{b.min.y:F2}..{b.max.y:F2}] x[{b.min.x:F1}..{b.max.x:F1}] z[{b.min.z:F1}..{b.max.z:F1}]");
            return 1;
        }

        // ------------------------------------------------------------------ zone
        [MenuItem("Ennejma/Outils/Scan objets sol couloir ouest", priority = 212)]
        public static void ScanZoneSol() => ScanZone(new Vector3(-49.3f, 5.2f, 85.75f), new Vector3(7f, 1.4f, 0.4f));

        /// <summary>Liste les objets dont le AABB intersecte la boîte monde centrée sur center, de demi-tailles half.</summary>
        public static void ScanZone(Vector3 center, Vector3 half)
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var sb = new StringBuilder();
            Bounds zone = new Bounds(center, half * 2f);
            Renderer murN = null, murS = null, solO = null;
            foreach (var r in UnityEngine.Object.FindObjectsOfType<Renderer>())
            {
                if (!r.enabled || r.sharedMaterial == null) continue;
                Bounds b = r.bounds;
                if (zone.Intersects(b))
                    sb.AppendLine($"  {r.name}  y[{b.min.y:F4}..{b.max.y:F4}] x[{b.min.x:F2}..{b.max.x:F2}] z[{b.min.z:F2}..{b.max.z:F2}]  mat={r.sharedMaterial.name}");
                if (r.name == "Mur_Bas_N") murN = r;
                if (r.name == "Mur_Bas_S") murS = r;
                if (r.name == "Sol_Z3_Passage_Ouest") solO = r;
            }
            if (murN != null && solO != null)
            {
                var a = murN.bounds; var b = solO.bounds;
                sb.AppendLine($"  TEST Mur_Bas_N vs Sol_Ouest : Δtop={Mathf.Abs(a.max.y - b.max.y) * 1000f:F3}mm  ovX={Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x):F3}  ovZ={Mathf.Min(a.max.z, b.max.z) - Mathf.Max(a.min.z, b.min.z):F3}");
            }
            Debug.Log($"[DefectScan] Objets dans la zone {center} (±{half}) :\n{sb}");
        }

        // ------------------------------------------------------------------ coins de galeries
        [MenuItem("Ennejma/Outils/Vérif coins galeries", priority = 213)]
        public static void VerifyCorners()
        {
            var poses = new (string name, Vector3 pos, Vector3 euler)[]
            {
                ("coin_galerie_nord", new Vector3(-52.5f, 3.92f + 1.6f, 84.6f), new Vector3(2f, -115f, 0f)),
                ("coin_galerie_sud", new Vector3(-52.5f, 3.92f + 1.6f, 71.4f), new Vector3(2f, 115f, 0f)),
                ("porte_double_fond", new Vector3(-59.4f, 3.92f + 1.6f, 79.2f), new Vector3(3f, -137f, 0f)),
                ("couloir_ouest_nord", new Vector3(-59.6f, 3.92f + 1.6f, 77.0f), new Vector3(3f, -160f, 0f)),
                ("atelier_vers_porte", new Vector3(-65.5f, 3.92f + 1.6f, 77.4f), new Vector3(2f, 88f, 0f)),
                ("atelier_porte_proche", new Vector3(-63.6f, 3.92f + 1.6f, 76.6f), new Vector3(2f, 96f, 0f)),
                ("fond_galerie_nord", new Vector3(-49.0f, 3.92f + 1.6f, 82.3f), new Vector3(0f, 0f, 0f)),
                ("fond_galerie_sud", new Vector3(-49.0f, 3.92f + 1.6f, 73.7f), new Vector3(0f, 180f, 0f)),
                ("coin_est_galerie_nord", new Vector3(-48.5f, 3.92f + 1.6f, 83.6f), new Vector3(0f, 50f, 0f)),
                ("coin_est_galerie_sud", new Vector3(-48.5f, 3.92f + 1.6f, 72.4f), new Vector3(0f, 130f, 0f)),
                ("porte_N3_nord", new Vector3(-46.6f, 3.92f + 1.6f, 85.0f), new Vector3(0f, 0f, 0f)),
                ("porte_S3_sud", new Vector3(-46.6f, 3.92f + 1.6f, 70.9f), new Vector3(0f, 180f, 0f)),
                ("couloir_est_nord", new Vector3(-44.6f, 3.92f + 1.6f, 75.0f), new Vector3(0f, 15f, 0f)),
                ("couloir_est_sud", new Vector3(-44.6f, 3.92f + 1.6f, 81.0f), new Vector3(0f, 165f, 0f)),
            };
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Directory.CreateDirectory(Path.Combine("Screenshots", "patrol"));
            var go = new GameObject("Camera_Coin");
            var cam = go.AddComponent<Camera>();
            cam.fieldOfView = 70f; cam.nearClipPlane = 0.05f; cam.farClipPlane = 2500f;
            var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            cam.targetTexture = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            foreach (var p in poses)
            {
                go.transform.SetPositionAndRotation(p.pos, Quaternion.Euler(p.euler));
                cam.Render(); cam.Render();
                var prev = RenderTexture.active; RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
                RenderTexture.active = prev;
                string path = Path.Combine("Screenshots", "patrol", $"verif_{p.name}.png");
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Debug.Log($"[DefectScan] Capture coin : {path}");
            }
            cam.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(tex);
        }

        // ------------------------------------------------------------------ patrouille
        const int W = 1280, H = 720;
        const float Eye = 1.6f, Pitch = 35f, Step = 0.4f;

        [MenuItem("Ennejma/Outils/Patrouille caméra - Tour loge", priority = 211)]
        public static void WalkTourMenu() => WalkTour();

        public static void WalkTour()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            string folder = Path.Combine("Screenshots", "patrol");
            Directory.CreateDirectory(folder);

            // Anneau du couloir du tour de la loge (logé x -58.9..-55.28, z 76..80) :
            // jambe ouest (montée nord), jambe nord (vers l'est), retour.
            var legs = new (Vector3 from, Vector3 to)[]
            {
                (new Vector3(-60.3f, 0f, 74.9f), new Vector3(-60.3f, 0f, 81.3f)),
                (new Vector3(-60.3f, 0f, 80.9f), new Vector3(-55.0f, 0f, 80.9f)),
                (new Vector3(-55.4f, 0f, 80.9f), new Vector3(-55.4f, 0f, 74.9f)),
                (new Vector3(-55.0f, 0f, 71.8f), new Vector3(-44.0f, 0f, 71.8f)),   // galerie sud vers l'est
                (new Vector3(-44.0f, 0f, 84.2f), new Vector3(-55.0f, 0f, 84.2f)),   // galerie nord vers l'ouest
            };

            var go = new GameObject("Camera_Patrol");
            var cam = go.AddComponent<Camera>();
            cam.fieldOfView = 70f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 2500f;
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            cam.targetTexture = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            bool async = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;

            int idx = 0;
            foreach (var (from, to) in legs)
            {
                Vector3 dir = (to - from).normalized;
                float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                float len = Vector3.Distance(from, to);
                for (float d = 0f; d <= len; d += Step)
                {
                    Vector3 p = Vector3.Lerp(from, to, d / len);
                    go.transform.SetPositionAndRotation(
                        new Vector3(p.x, 3.92f + Eye, p.z),
                        Quaternion.Euler(Pitch, yaw, 0f));
                    if (idx == 0) Debug.Log($"[DefectScan] cam pos={go.transform.position} fwd={go.transform.forward} yaw={yaw}");
                    cam.Render();
                    cam.Render();
                    var prev = RenderTexture.active;
                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
                    tex.Apply();
                    RenderTexture.active = prev;
                    string path = Path.Combine(folder, $"tour_{idx:00}_x{p.x:F1}_z{p.z:F1}.png");
                    File.WriteAllBytes(path, tex.EncodeToPNG());
                    idx++;
                }
            }

            ShaderUtil.allowAsyncCompilation = async;
            cam.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(tex);
            Debug.Log($"[DefectScan] Patrouille terminée : {idx} captures dans {folder}");
        }
    }
}
