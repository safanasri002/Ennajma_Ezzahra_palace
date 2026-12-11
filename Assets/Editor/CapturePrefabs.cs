using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Contrôle qualité des instruments : chaque prefab de Assets/Prefabs/Instruments est rendu seul sur fond gris,
    /// de face et de trois quarts, dans Screenshots/instr_*.png, pour le comparer aux fiches du CMAM.
    /// La scène temporaire n'est pas enregistrée.
    /// </summary>
    public static class CapturePrefabs
    {
        const int W = 900, H = 700;

        [MenuItem("Ennejma/Outils/Captures - Instruments du musée", priority = 108)]
        public static void Capture()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Directory.CreateDirectory(CaptureTool.Folder);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.45f);
            var sun = new GameObject("Lumiere").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.3f;
            sun.transform.rotation = Quaternion.Euler(35f, 25f, 0f);

            var cam = new GameObject("Camera").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.78f, 0.78f, 0.76f);
            cam.fieldOfView = 30f;
            cam.nearClipPlane = 0.01f;
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            cam.targetTexture = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            bool async = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;

            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { PropsInstruments.Folder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                var b = new Bounds(go.transform.position, Vector3.zero);
                foreach (var r in go.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
                float dist = b.extents.magnitude / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 1.05f;
                foreach (var (suffixe, dir) in new[] { ("face", new Vector3(0f, 0.15f, -1f)), ("3q", new Vector3(0.8f, 0.5f, -0.8f)) })
                {
                    cam.transform.position = b.center + dir.normalized * dist;
                    cam.transform.LookAt(b.center);
                    cam.Render(); cam.Render();
                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
                    tex.Apply();
                    RenderTexture.active = null;
                    File.WriteAllBytes(Path.Combine(CaptureTool.Folder, $"instr_{prefab.name}_{suffixe}.png"), tex.EncodeToPNG());
                }
                Debug.Log($"[Ennejma] {prefab.name} : {b.size.x * 100f:0} × {b.size.y * 100f:0} × {b.size.z * 100f:0} cm");
                Object.DestroyImmediate(go);
            }

            ShaderUtil.allowAsyncCompilation = async;
            cam.targetTexture = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }
    }
}
