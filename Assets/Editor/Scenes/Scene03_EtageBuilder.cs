using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    public static class Scene03_EtageBuilder
    {
        public const string SceneName = "03_Etage_Chambres";
        public const string ScenePath = "Assets/Scenes/03_Etage_Chambres.unity";
        public const string PrevScene = "02_Hall_Entree";

        [MenuItem("Ennejma/Phase 1/Scène 3 - Z1 Galerie", priority = 3)]
        public static void Build()
        {
            var scene = BuildKit.NewScene();
            if (!scene.IsValid()) return;
            BuildKit.BeginBuild(1922);

            BuildKit.SetupInterior(new Color(0.62f, 0.55f, 0.46f), new Color(0.48f, 0.40f, 0.33f), new Color(0.30f, 0.24f, 0.19f), 0.3f);

            var root = new GameObject("=== ETAGE DU PALAIS ===").transform;
            var gameplay = new GameObject("=== GAMEPLAY ===").transform;

            PropsEtage2.BuildZ1(root, gameplay);

            BuildKit.SaveScene(scene, SceneName);
            if (!Application.isBatchMode)
                EditorUtility.DisplayDialog("Ennejma Ezzahra",
                    "Scène 3 - Z1 (galerie-nef) construite avec succès.\n\nAppuyez sur Play pour explorer la galerie haute.", "OK");
        }

        [MenuItem("Ennejma/Outils/Captures - Scène 3 (Z1)", priority = 102)]
        public static void CaptureZ1() => CaptureTool.Capture(ScenePath, "scene03", PropsEtage2.Z1Poses);

        public static void BuildAndCapture()
        {
            Build();
            bool ok = Etage2Validation.ValidateZ1(false);
            CaptureTool.Capture(ScenePath, "scene03", PropsEtage2.Z1Poses);
            if (Application.isBatchMode && !ok) EditorApplication.Exit(1);
        }
    }
}
