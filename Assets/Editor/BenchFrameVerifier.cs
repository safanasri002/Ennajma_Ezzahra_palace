using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Vérifie la charpente bois de la banquette (scène 3) : assise inchangée,
    /// balustres identiques et réguliers, tenons dans les lisses, matériaux non noirs,
    /// aucune pièce bois traversant matelas, coussins ou plaid.
    /// Capture face, 3/4 et gros plan accoudoir.
    /// </summary>
    public static class BenchFrameVerifier
    {
        const float YE = 3.92f;
        const float SeatTopExpected = 0.5353f;

        [MenuItem("Ennejma/Outils/Vérif charpente banc Z2B3", priority = 112)]
        public static void VerifyMenu() => Verify();

        public static void BuildVerifyCapture()
        {
            Scene03_EtageBuilder.Build();
            bool ok = Verify();
            CaptureTool.Capture(Scene03_EtageBuilder.ScenePath, "bancbois", Poses);
            if (Application.isBatchMode && !ok) EditorApplication.Exit(1);
        }

        public static readonly CaptureTool.Pose[] Poses =
        {
            new CaptureTool.Pose("01_face", new Vector3(-38.06f, YE + 1.02f, 82.28f), new Vector3(-5f, 0f, 0f)),
            new CaptureTool.Pose("02_trois_quart", new Vector3(-37.28f, YE + 0.94f, 82.52f), new Vector3(-9f, -31f, 0f)),
            new CaptureTool.Pose("03_accoudoir", new Vector3(-39.42f, YE + 0.96f, 82.90f), new Vector3(-21f, 43f, 0f)),
        };

        public static bool Verify()
        {
            var benchGo = GameObject.Find("Banquette_Bois");
            if (benchGo == null)
            {
                Debug.LogError("[BANC] Groupe Banquette_Bois introuvable.");
                return false;
            }
            var bench = benchGo.transform;
            bool ok = true;
            var log = new StringBuilder();
            log.AppendLine("[BANC] ---- vérification charpente bois ----");

            var frame = FindPart(bench, "Frame");
            if (frame == null)
            {
                Debug.LogError("[BANC] Hiérarchie Frame manquante.");
                return false;
            }
            ok &= CheckChild(frame, "Legs", log);
            ok &= CheckChild(frame, "Rails", log);
            ok &= CheckChild(frame, "Armrests", log);
            ok &= CheckChild(frame, "Backrest", log);

            var matelas = FindPart(bench, "Banquette_Matelas");
            var coussinA = FindPart(bench, "Banquette_Coussin_A_Creme");
            var coussinB = FindPart(bench, "Banquette_Coussin_B_Terracotta");
            var coussinC = FindPart(bench, "Banquette_Coussin_C_Moutarde");
            var trav = FindPart(bench, "Banquette_Traversin");
            var plaid = FindPart(bench, "Banquette_Plaid_Droit");
            if (matelas == null || coussinA == null || coussinB == null || coussinC == null ||
                trav == null || plaid == null)
            {
                Debug.LogError("[BANC] Matelas / coussins / plaid introuvables.");
                return false;
            }

            // ---- matelas : position et hauteur d'assise inchangées
            var seatTop = LocalBounds(bench, matelas).max.y;
            Vector3 mp = matelas.localPosition;
            log.AppendLine($"[BANC] matelas pos={mp.x:F4},{mp.y:F4},{mp.z:F4} assise top={seatTop:F4}");
            ok &= InRange((seatTop - SeatTopExpected) * 1000f, -2f, 2f, "hauteur assise (mm)", log);
            ok &= InRange(mp.y, 0.4175f, 0.4185f, "position matelas y", log);
            ok &= InRange(mp.z, -0.0205f, -0.0195f, "position matelas z", log);

            // ---- sommier sous le matelas
            var sommier = FindPart(bench, "Banc_Sommier");
            if (sommier == null)
            {
                log.AppendLine("[BANC] HORS PLAGE sommier manquant");
                ok = false;
            }
            else
            {
                var sb = LocalBounds(bench, sommier);
                var mb = LocalBounds(bench, matelas);
                float supportGap = (mb.min.y - sb.max.y) * 1000f;
                log.AppendLine($"[BANC] sommier top={sb.max.y:F4} matelas bas={mb.min.y:F4} jeu={supportGap:F1} mm");
                ok &= InRange(supportGap, -0.5f, 5f, "contact sommier/matelas", log);
            }

            // ---- traverses : section 4 x 6 cm, dessus à 0.290
            string[] railNames = { "Banc_Traverse_Avant", "Banc_Traverse_Arriere", "Banc_Traverse_G",
                                   "Banc_Traverse_D", "Banc_Traverse_Centrale" };
            foreach (var rn in railNames)
            {
                var r = FindPart(bench, rn);
                if (r == null) { log.AppendLine("[BANC] HORS PLAGE traverse manquante : " + rn); ok = false; continue; }
                var b = LocalBounds(bench, r);
                float top = b.max.y;
                float small = Mathf.Min(b.size.x, b.size.z);
                log.AppendLine($"[BANC] {rn} section {b.size.x:F3}x{b.size.y:F3}x{b.size.z:F3} top={top:F3}");
                ok &= InRange((top - 0.290f) * 1000f, -1f, 1f, rn + " top", log);
                ok &= InRange(b.size.y, 0.056f, 0.064f, rn + " hauteur", log);
                ok &= InRange(small, 0.036f, 0.044f, rn + " épaisseur", log);
            }

            // ---- pieds et montants arrière
            int legTours = CountPrefix(frame, "Banc_Pied_", "_Tour");
            int socles = CountPrefix(frame, "Banc_Pied_", "_Socle");
            int colonnes = CountPrefix(frame, "Banc_Pied_", "_Colonne");
            log.AppendLine($"[BANC] pieds={legTours} socles={socles} colonnes arrière={colonnes}");
            ok &= legTours == 4;
            ok &= socles == 4;
            ok &= colonnes == 2;

            // ---- accoudoirs : 2 lisses, 2 volutes, 4 montants, 2 consoles
            int lisses = CountPrefix(frame, "Banc_Bras_", "_Lisse");
            int volutes = CountPrefix(frame, "Banc_Bras_", "_Volute");
            int montants = CountPrefix(frame, "Banc_Bras_", "_Montant_");
            int consoles = CountPrefix(frame, "Banc_Bras_", "_Console");
            log.AppendLine($"[BANC] accoudoirs : lisses={lisses} volutes={volutes} montants={montants} consoles={consoles}");
            ok &= lisses == 2;
            ok &= volutes == 2;
            ok &= montants == 4;
            ok &= consoles == 2;

            // ---- balustres : 10 identiques, régulièrement espacés, tenons dans les lisses
            var balusters = new List<Transform>();
            foreach (var t in frame.GetComponentsInChildren<Transform>(true))
                if (t.name.StartsWith("Banc_Balustre_")) balusters.Add(t);
            balusters.Sort((a, b) => a.localPosition.x.CompareTo(b.localPosition.x));
            log.AppendLine($"[BANC] balustres={balusters.Count}");
            ok &= InRange(balusters.Count, 9, 11, "nombre de balustres", log);

            if (balusters.Count >= 2)
            {
                Mesh shared = null;
                bool sameMesh = true;
                for (int i = 0; i < balusters.Count; i++)
                {
                    var mf = balusters[i].GetComponent<MeshFilter>();
                    if (mf == null) { sameMesh = false; break; }
                    if (shared == null) shared = mf.sharedMesh;
                    else if (mf.sharedMesh != shared) sameMesh = false;
                }
                log.AppendLine($"[BANC] maillage identique={sameMesh} " +
                               $"diamètre={LocalBounds(bench, balusters[0]).size.x:F3}");
                ok &= sameMesh;
                ok &= InRange(LocalBounds(bench, balusters[0]).size.x, 0.024f, 0.026f, "diamètre balustre", log);

                float minStep = float.MaxValue, maxStep = float.MinValue;
                for (int i = 1; i < balusters.Count; i++)
                {
                    float d = balusters[i].localPosition.x - balusters[i - 1].localPosition.x;
                    minStep = Mathf.Min(minStep, d);
                    maxStep = Mathf.Max(maxStep, d);
                }
                float asym = (balusters[0].localPosition.x + balusters[balusters.Count - 1].localPosition.x) * 0.5f;
                log.AppendLine($"[BANC] écartement min={minStep:F4} max={maxStep:F4} centre={asym:F4}");
                ok &= InRange((maxStep - minStep) * 1000f, 0f, 0.1f, "régularité écartement", log);
                ok &= InRange(Mathf.Abs(asym), 0f, 0.002f, "centrage balustres", log);

                var lowRail = FindPart(bench, "Banc_Dossier_Lisse_Basse");
                var highRail = FindPart(bench, "Banc_Dossier_Lisse_Haute");
                if (lowRail != null && highRail != null)
                {
                    var lb = LocalBounds(bench, lowRail);
                    var hb = LocalBounds(bench, highRail);
                    bool tenonsOk = true;
                    for (int i = 0; i < balusters.Count; i++)
                    {
                        var bb = LocalBounds(bench, balusters[i]);
                        bool bot = bb.min.y >= lb.min.y + 0.002f && bb.min.y <= lb.max.y - 0.005f;
                        bool top = bb.max.y >= hb.min.y + 0.005f && bb.max.y <= hb.max.y - 0.002f;
                        if (!bot || !top) tenonsOk = false;
                    }
                    log.AppendLine($"[BANC] tenons 1 cm dans lisses basse [{lb.min.y:F3},{lb.max.y:F3}] " +
                                   $"haute [{hb.min.y:F3},{hb.max.y:F3}] : {(tenonsOk ? "OK" : "ECHEC")}");
                    ok &= tenonsOk;
                }
                else
                {
                    log.AppendLine("[BANC] HORS PLAGE lisses dossier manquantes");
                    ok = false;
                }
            }

            // ---- matériaux : noyer non noir, satiné 0.4, veinage + normal
            var mats = new Dictionary<Material, int>();
            foreach (var mr in frame.GetComponentsInChildren<MeshRenderer>(true))
                foreach (var m in mr.sharedMaterials)
                    if (m != null && m.name.StartsWith("Z2B3_Banc_Noyer_"))
                        mats[m] = mats.TryGetValue(m, out var n) ? n + 1 : 1;
            log.AppendLine($"[BANC] matériaux noyer utilisés={mats.Count}");
            ok &= mats.Count >= 3;

            var tints = new List<Color>();
            foreach (var kv in mats)
            {
                var m = kv.Key;
                float smooth = m.HasProperty("_Smoothness") ? m.GetFloat("_Smoothness") : -1f;
                float metal = m.HasProperty("_Metallic") ? m.GetFloat("_Metallic") : -1f;
                bool hasAlb = m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") != null;
                bool hasNrm = m.HasProperty("_BumpMap") && m.GetTexture("_BumpMap") != null;
                Color c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.color;
                float lum = c.r * 0.2126f + c.g * 0.7152f + c.b * 0.0722f;
                log.AppendLine($"[BANC] {m.name} rgb=({c.r:F3},{c.g:F3},{c.b:F3}) lum={lum:F3} " +
                               $"smooth={smooth:F2} metal={metal:F2} albedo={hasAlb} normal={hasNrm} pièces={kv.Value}");
                ok &= InRange(smooth, 0.38f, 0.42f, m.name + " smoothness", log);
                ok &= InRange(metal, -0.01f, 0.01f, m.name + " metallic", log);
                ok &= hasAlb && hasNrm;
                ok &= InRange(lum, 0.10f, 0.60f, m.name + " teinte non noire", log);
                ok &= c.r > c.g && c.g > c.b;
                tints.Add(c);
            }
            int distinct = 0;
            for (int i = 0; i < tints.Count; i++)
            {
                bool seen = false;
                for (int j = 0; j < i; j++)
                    if (Vector4.Distance(tints[j], tints[i]) < 0.002f) { seen = true; break; }
                if (!seen) distinct++;
            }
            log.AppendLine($"[BANC] teintes distinctes={distinct}");
            ok &= distinct >= 3;

            // ---- aucune pièce bois dans matelas / coussins / plaid
            var forbidden = new List<SliceSet>();
            forbidden.Add(new SliceSet(bench, matelas));
            forbidden.Add(new SliceSet(bench, coussinA));
            forbidden.Add(new SliceSet(bench, coussinB));
            forbidden.Add(new SliceSet(bench, coussinC));
            forbidden.Add(new SliceSet(bench, trav));
            foreach (var mf in plaid.GetComponentsInChildren<MeshFilter>(true))
                forbidden.Add(new SliceSet(bench, mf.transform));

            int hits = 0;
            foreach (var mf in frame.GetComponentsInChildren<MeshFilter>(true))
            {
                var vs = LocalVerts(bench, mf.transform);
                for (int i = 0; i < vs.Length; i++)
                    for (int k = 0; k < forbidden.Count; k++)
                        if (forbidden[k].Contains(vs[i]))
                        {
                            if (hits < 8)
                                log.AppendLine($"[BANC] croisement : {mf.name} sommet {i} " +
                                               $"({vs[i].x:F3},{vs[i].y:F3},{vs[i].z:F3}) dans {forbidden[k].name}");
                            hits++;
                            break;
                        }
            }
            log.AppendLine($"[BANC] sommets bois dans matelas/coussins/plaid : {hits}");
            ok &= hits == 0;

            log.AppendLine($"[BANC] VERIF {(ok ? "OK" : "ECHEC")}");
            if (ok) Debug.Log(log.ToString());
            else Debug.LogError(log.ToString());
            return ok;
        }

        sealed class SliceSet
        {
            const float Bin = 0.01f;
            public readonly string name;
            readonly Dictionary<int, Bounds> slices = new Dictionary<int, Bounds>();

            public SliceSet(Transform bench, Transform t)
            {
                name = t.name;
                foreach (var p in LocalVerts(bench, t))
                {
                    int k = Mathf.FloorToInt(p.y / Bin);
                    if (slices.TryGetValue(k, out var b)) b.Encapsulate(p);
                    else slices[k] = new Bounds(p, Vector3.zero);
                }
            }

            public bool Contains(Vector3 p)
            {
                int k = Mathf.FloorToInt(p.y / Bin);
                for (int j = k - 1; j <= k + 1; j++)
                    if (slices.TryGetValue(j, out var b)
                        && p.x >= b.min.x - 0.001f && p.x <= b.max.x + 0.001f
                        && p.z >= b.min.z - 0.001f && p.z <= b.max.z + 0.001f
                        && p.y >= b.min.y - 0.0002f && p.y <= b.max.y + 0.0002f)
                        return true;
                return false;
            }
        }

        static bool CheckChild(Transform frame, string name, StringBuilder log)
        {
            var t = FindPart(frame, name);
            bool ok = t != null;
            if (!ok) log.AppendLine("[BANC] HORS PLAGE groupe manquant : " + name);
            return ok;
        }

        static int CountPrefix(Transform root, string prefix, string suffix)
        {
            int n = 0;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name.StartsWith(prefix) && t.name.Contains(suffix)) n++;
            return n;
        }

        static Transform FindPart(Transform root, string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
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

        static bool InRange(float v, float lo, float hi, string label, StringBuilder log)
        {
            bool ok = v >= lo && v <= hi;
            if (!ok) log.AppendLine($"[BANC] HORS PLAGE {label} = {v:F3} (attendu {lo:F2}..{hi:F2})");
            return ok;
        }
    }
}
