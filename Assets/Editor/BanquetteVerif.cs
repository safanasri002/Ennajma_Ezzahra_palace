using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Vérification dimensionnelle de la banquette de la chambre bleue (scène 3) :
    /// enfoncement dans l'assise, contact accoudoirs/dossier, traversin perpendiculaire,
    /// zone libre centrale. Peut être lancé en batch avec captures.
    /// </summary>
    public static class BanquetteVerif
    {
        const float YE = 3.92f;

        [MenuItem("Ennejma/Outils/Vérif banquette Z2B3", priority = 111)]
        public static void VerifyMenu() => Verify();

        public static void BuildVerifyCapture()
        {
            Scene03_EtageBuilder.Build();
            bool ok = Verify();
            CaptureTool.Capture(Scene03_EtageBuilder.ScenePath, "z2banquette", Poses);
            if (Application.isBatchMode && !ok) EditorApplication.Exit(1);
        }

        public static readonly CaptureTool.Pose[] Poses =
        {
            new CaptureTool.Pose("44_face", new Vector3(-38.06f, YE + 1.05f, 82.35f), new Vector3(-6f, 0f, 0f)),
            new CaptureTool.Pose("45_trois_quart", new Vector3(-37.35f, YE + 0.95f, 82.55f), new Vector3(-10f, -30f, 0f)),
            new CaptureTool.Pose("46_traversin", new Vector3(-38.72f, YE + 0.90f, 82.72f), new Vector3(-14f, 24f, 0f)),
            new CaptureTool.Pose("47_plaid", new Vector3(-37.12f, YE + 0.88f, 82.98f), new Vector3(-16f, -14f, 0f)),
        };

        static readonly string[] WoodPrefixes =
        {
            "Banquette_Pied_", "Banquette_Traverse_", "Banquette_Tenon_", "Banquette_Sommier",
            "Banquette_Accoudoir_", "Banquette_Crosse_", "Banquette_Dossier_",
            "Banquette_Balustre_", "Banquette_Montant_Dos"
        };

        public static bool Verify()
        {
            var benchGo = GameObject.Find("Banquette_Bois");
            if (benchGo == null)
            {
                Debug.LogError("[Z2B3] Groupe Banquette_Bois introuvable.");
                return false;
            }

            var bench = benchGo.transform;
            var matelas = FindPart(bench, "Banquette_Matelas");
            var trav = FindPart(bench, "Banquette_Traversin");
            var coussinA = FindPart(bench, "Banquette_Coussin_A_Creme");
            var coussinB = FindPart(bench, "Banquette_Coussin_B_Terracotta");
            var coussinC = FindPart(bench, "Banquette_Coussin_C_Moutarde");
            var plaid = FindPart(bench, "Banquette_Plaid_Droit");
            var plaidBase = FindPart(bench, "Banquette_Plaid_Base");
            var plaidDrape = FindPart(bench, "Banquette_Plaid_Retombe");

            if (matelas == null || trav == null || coussinA == null || coussinB == null ||
                coussinC == null || plaid == null || plaidBase == null || plaidDrape == null)
            {
                Debug.LogError("[Z2B3] Élément de banquette manquant.");
                return false;
            }

            bool ok = true;
            var log = new StringBuilder();
            log.AppendLine("[Z2B3] ---- mesures banquette (repère local, m) ----");

            var matVerts = LocalVerts(bench, matelas);
            float yAssise = Ext(matVerts, 1, true);
            log.AppendLine($"[Z2B3] assise y={yAssise:F4} (matelas)");

            var travB = LocalBounds(bench, trav);
            var aB = LocalBounds(bench, coussinA);
            var bB = LocalBounds(bench, coussinB);
            var cB = LocalBounds(bench, coussinC);

            float sinkTrav = (yAssise - travB.min.y) * 100f;
            float sinkA = (yAssise - aB.min.y) * 100f;
            float sinkB = (yAssise - bB.min.y) * 100f;
            float sinkC = (yAssise - cB.min.y) * 100f;
            log.AppendLine($"[Z2B3] enfoncement cm : traversin={sinkTrav:F2} A={sinkA:F2} B={sinkB:F2} C={sinkC:F2}");
            ok &= InRange(sinkTrav, 0.7f, 2.5f, "enfoncement traversin", log);
            ok &= InRange(sinkA, 0.7f, 2.5f, "enfoncement coussin A", log);
            ok &= InRange(sinkB, 0.7f, 2.5f, "enfoncement coussin B", log);
            ok &= InRange(sinkC, 0.7f, 2.5f, "enfoncement coussin C", log);

            Vector3 travAxis = bench.InverseTransformDirection(trav.TransformDirection(Vector3.forward)).normalized;
            float travAngle = Vector3.Angle(travAxis, Vector3.forward);
            log.AppendLine($"[Z2B3] axe traversin={travAxis} angle/Z={travAngle:F2}°");
            ok &= InRange(travAngle, 0f, 6f, "axe traversin", log);

            float gapTrav = (travB.min.x - (-0.800f)) * 100f;
            float gapA = (aB.min.x - travB.max.x) * 100f;
            float gapC = (0.800f - cB.max.x) * 100f;
            log.AppendLine($"[Z2B3] jeu cm : accoudoir G={gapTrav:F2} traversin-A={gapA:F2} accoudoir D={gapC:F2}");
            ok &= InRange(gapTrav, 0f, 1.2f, "jeu accoudoir G", log);
            ok &= InRange(gapA, 8f, 12f, "jeu traversin-A", log);
            ok &= InRange(gapC, 0f, 1.2f, "jeu accoudoir D", log);

            float backA = MaxZBelowVerts(LocalVerts(bench, coussinA), 0.906f);
            float backC = MaxZBelowVerts(LocalVerts(bench, coussinC), 0.906f);
            float backGapA = (0.315f - backA) * 1000f;
            float backGapC = (0.315f - backC) * 1000f;
            log.AppendLine($"[Z2B3] jeu dossier mm : A={backGapA:F1} C={backGapC:F1}");
            ok &= InRange(backGapA, 0f, 15f, "jeu dossier A", log);
            ok &= InRange(backGapC, 0f, 15f, "jeu dossier C", log);

            float baseBottom = LocalBounds(bench, plaidBase).min.y;
            float lisseTop = 0.640f + 0.055f * 0.5f;
            float baseJeu = (baseBottom - lisseTop) * 1000f;
            float drapeMin = LocalBounds(bench, plaidDrape).min.y;
            log.AppendLine($"[Z2B3] plaid : base bas={baseBottom:F4} (lisse {lisseTop:F4}, jeu {baseJeu:F1} mm) " +
                           $"retombe min y={drapeMin:F4} assise={yAssise:F4}");
            ok &= InRange(baseJeu, -2f, 2f, "pose base plaid sur lisse", log);
            ok &= InRange((drapeMin - yAssise) * 100f, -2f, 1f, "contact retombée plaid", log);

            int badWood = CountWoodHits(bench, log);
            ok &= badWood == 0;

            float leftFront, rightFront;
            float free = FrontFreeWidth(bench, trav, coussinA, coussinB, coussinC, plaidDrape, out leftFront, out rightFront);
            log.AppendLine($"[Z2B3] zone libre avant : x {leftFront:F3} -> {rightFront:F3} = {free * 100f:F1} cm");
            ok &= InRange(free, 0.40f, 2f, "zone libre centrale", log);

            log.AppendLine($"[Z2B3] VERIF {(ok ? "OK" : "ECHEC")}");
            if (ok) Debug.Log(log.ToString());
            else Debug.LogError(log.ToString());
            return ok;
        }

        static Transform FindPart(Transform bench, string name)
        {
            foreach (var t in bench.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        static Vector3[] LocalVerts(Transform bench, Transform t)
        {
            var mf = t.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return new Vector3[0];
            Matrix4x4 m = bench.worldToLocalMatrix * t.localToWorldMatrix;
            var vs = mf.sharedMesh.vertices;
            for (int i = 0; i < vs.Length; i++) vs[i] = m.MultiplyPoint3x4(vs[i]);
            return vs;
        }

        static Bounds LocalBounds(Transform bench, Transform t)
        {
            var vs = LocalVerts(bench, t);
            var b = new Bounds(vs.Length > 0 ? vs[0] : Vector3.zero, Vector3.zero);
            for (int i = 1; i < vs.Length; i++) b.Encapsulate(vs[i]);
            return b;
        }

        static float Ext(Vector3[] vs, int axis, bool max)
        {
            float v = max ? float.NegativeInfinity : float.PositiveInfinity;
            for (int i = 0; i < vs.Length; i++)
            {
                float c = axis == 0 ? vs[i].x : axis == 1 ? vs[i].y : vs[i].z;
                if (max ? c > v : c < v) v = c;
            }
            return v;
        }

        static float MaxZBelowVerts(Vector3[] vs, float yLimit)
        {
            float z = float.NegativeInfinity;
            for (int i = 0; i < vs.Length; i++)
                if (vs[i].y < yLimit && vs[i].z > z) z = vs[i].z;
            return z;
        }

        static int CountWoodHits(Transform bench, StringBuilder log)
        {
            var wood = new List<Bounds>();
            var woodNames = new List<string>();
            foreach (var r in bench.GetComponentsInChildren<MeshRenderer>(true))
            {
                bool isWood = false;
                foreach (var p in WoodPrefixes)
                    if (r.name.StartsWith(p)) { isWood = true; break; }
                if (!isWood) continue;
                var b = LocalBounds(bench, r.transform);
                b.Expand(-0.004f);
                wood.Add(b);
                woodNames.Add(r.name);
            }

            var fabric = new[]
            {
                FindPart(bench, "Banquette_Traversin"),
                FindPart(bench, "Banquette_Coussin_A_Creme"),
                FindPart(bench, "Banquette_Coussin_B_Terracotta"),
                FindPart(bench, "Banquette_Coussin_C_Moutarde"),
                FindPart(bench, "Banquette_Plaid_Droit")
            };

            int hits = 0;
            foreach (var f in fabric)
            {
                if (f == null) continue;
                foreach (var mf in f.GetComponentsInChildren<MeshFilter>(true))
                {
                    var vs = LocalVerts(bench, mf.transform);
                    for (int i = 0; i < vs.Length; i++)
                    {
                        if (i % 7 != 0) continue;
                        for (int k = 0; k < wood.Count; k++)
                            if (wood[k].Contains(vs[i]))
                            {
                                if (hits < 8)
                                    log.AppendLine($"[Z2B3] croisement : {mf.name} sommet {i} dans {woodNames[k]}");
                                hits++;
                                break;
                            }
                    }
                }
            }
            log.AppendLine($"[Z2B3] sommets tissu dans le bois : {hits}");
            return hits;
        }

        static float FrontFreeWidth(Transform bench, Transform trav, Transform a, Transform b, Transform c,
                                    Transform plaidDrape, out float leftFront, out float rightFront)
        {
            const float zLimit = -0.05f;
            leftFront = float.NegativeInfinity;
            rightFront = float.PositiveInfinity;

            foreach (var t in new[] { trav, a, b })
            {
                var vs = LocalVerts(bench, t);
                for (int i = 0; i < vs.Length; i++)
                    if (vs[i].z < zLimit && vs[i].x > leftFront) leftFront = vs[i].x;
            }
            foreach (var t in new[] { c, plaidDrape })
            {
                var vs = LocalVerts(bench, t);
                for (int i = 0; i < vs.Length; i++)
                    if (vs[i].z < zLimit && vs[i].x < rightFront) rightFront = vs[i].x;
            }
            if (float.IsNaN(rightFront) || float.IsInfinity(rightFront)) rightFront = 0.800f;
            if (float.IsNaN(leftFront) || float.IsInfinity(leftFront)) leftFront = -0.800f;
            return rightFront - leftFront;
        }

        static bool InRange(float v, float lo, float hi, string label, StringBuilder log)
        {
            bool ok = v >= lo && v <= hi;
            if (!ok) log.AppendLine($"[Z2B3] HORS PLAGE {label} = {v:F3} (attendu {lo:F2}..{hi:F2})");
            return ok;
        }
    }
}
