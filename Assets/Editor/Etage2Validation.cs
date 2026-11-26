using System.Collections.Generic;
using Ennejma;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Ennejma.EditorTools
{
    public static class Etage2Validation
    {
        [MenuItem("Ennejma/Outils/Validation - Scène 3 (Z1)", priority = 103)]
        public static void ValidateZ1Menu() => ValidateZ1(false);

        public static bool ValidateZ1(bool exitOnFailure = true)
        {
            if (SceneManager.GetActiveScene().path != Scene03_EtageBuilder.ScenePath)
                EditorSceneManager.OpenScene(Scene03_EtageBuilder.ScenePath, OpenSceneMode.Single);

            Physics.SyncTransforms();

            var errors = new List<string>();
            var warnings = new List<string>();

            if (GameObject.Find("Marker_Z01") == null)
                errors.Add("Marker_Z01 absent.");

            foreach (var floor in new[] { "Sol_Galerie_Nord", "Sol_Galerie_Sud", "Sol_Passerelle_Est", "Sol_Passerelle_Ouest" })
                CheckFloorBounds(errors, floor);

            var markers = Object.FindObjectsByType<DoorMarker>();
            if (markers.Length < 9)
                errors.Add($"DoorMarker : {markers.Length} trouvés, minimum 9.");
            bool passable = false;
            foreach (var m in markers)
            {
                if (m.width < 1.1f)
                    errors.Add($"DoorMarker_{m.doorId} : largeur {m.width:0.00} m < 1,10 m.");
                if (m.height < 2.4f)
                    errors.Add($"DoorMarker_{m.doorId} : hauteur {m.height:0.00} m < 2,40 m.");
                if (m.passable) passable = true;
            }
            if (!passable)
                errors.Add("DoorMarker : aucun passage marqué passable.");

            foreach (var p in new[]
            {
                new Vector3(-45f, PropsEtage2.YE + 2f, 83.5f),
                new Vector3(-49.3f, PropsEtage2.YE + 2f, 83.5f),
                new Vector3(-53.5f, PropsEtage2.YE + 2f, 83.5f),
                new Vector3(-45f, PropsEtage2.YE + 2f, 72.5f),
                new Vector3(-49.3f, PropsEtage2.YE + 2f, 72.5f),
                new Vector3(-53.5f, PropsEtage2.YE + 2f, 72.5f),
                new Vector3(-44.1f, PropsEtage2.YE + 2f, 76f),
                new Vector3(-44.1f, PropsEtage2.YE + 2f, 78f),
                new Vector3(-44.1f, PropsEtage2.YE + 2f, 80f),
                new Vector3(-54.5f, PropsEtage2.YE + 2f, 76f),
                new Vector3(-54.5f, PropsEtage2.YE + 2f, 78f),
                new Vector3(-54.5f, PropsEtage2.YE + 2f, 80f),
            })
                CheckFloorHit(errors, p);

            CheckVoid(errors);
            CheckRail(errors, "Garde_Nord", new Vector3(-49.3f, PropsEtage2.YE + 0.6f, 82.6f), Vector3.back);
            CheckRail(errors, "Garde_Sud", new Vector3(-49.3f, PropsEtage2.YE + 0.6f, 73.4f), Vector3.forward);
            CheckRail(errors, "Garde_Est", new Vector3(-43.8f, PropsEtage2.YE + 0.6f, 78f), Vector3.left);
            CheckRail(errors, "Garde_Ouest", new Vector3(-54.8f, PropsEtage2.YE + 0.6f, 78f), Vector3.right);

            // ---- Z0 : escalier d'honneur ----
            const int steps = 15;
            const float totalHeight = PropsEtage2.YE - (-1.28f);
            const float rise = totalHeight / (2f * steps);
            const float tread = 0.30f;
            const float width = 1.4f;
            const float palierSize = 1.5f;
            const float x0 = -50.5f;
            float zArrivee = 70.25f;
            const float yBas = -1.28f;
            float zPalier = zArrivee - steps * tread - palierSize * 0.5f;
            float yPalier = PropsEtage2.YE - steps * rise;

            // Raycasts sur les marches de la volée d'arrivée
            for (int i = 0; i < steps; i++)
            {
                float z = zArrivee - (i + 0.5f) * tread;
                float topY = PropsEtage2.YE - i * rise;
                CheckFloorHit(errors, new Vector3(x0, topY + 1f, z), topY);
            }
            // Raycast sur le palier
            CheckFloorHit(errors, new Vector3(x0, yPalier + 1f, zPalier), yPalier);

            // Raycasts sur les marches de la volée de départ
            float xDepartStart = x0 - palierSize * 0.5f;
            for (int i = 0; i < steps; i++)
            {
                float x = xDepartStart - (i + 0.5f) * tread;
                float topY = yPalier - i * rise;
                CheckFloorHit(errors, new Vector3(x, topY + 1f, zPalier), topY);
            }
            // Sol d'arrivée au RDC
            float xDepart = xDepartStart - steps * tread - palierSize * 0.5f;
            CheckFloorHit(errors, new Vector3(xDepart, yBas + 1f, zPalier), yBas);

            // Garde-corps de l'escalier (1,1 m)
            float xDepartFin = xDepartStart - steps * tread;
            CheckRail(errors, "Garde_Arrivee_Ouest", new Vector3(x0 - width * 0.5f + 0.15f, yPalier + rise * steps * 0.5f, 68f), Vector3.left);
            CheckRail(errors, "Garde_Arrivee_Est", new Vector3(x0 + width * 0.5f - 0.15f, yPalier + rise * steps * 0.5f, 68f), Vector3.right);
            CheckRail(errors, "Garde_Depart_Nord", new Vector3((xDepartStart + xDepartFin) * 0.5f, yPalier - rise * steps * 0.5f, zPalier + width * 0.5f - 0.15f), Vector3.forward);
            CheckRail(errors, "Garde_Depart_Sud", new Vector3((xDepartStart + xDepartFin) * 0.5f, yPalier - rise * steps * 0.5f, zPalier - width * 0.5f + 0.15f), Vector3.back);

            bool spawnZ0 = false;
            foreach (var s in Object.FindObjectsByType<SpawnPoint>())
                if (s.spawnId == "Z0_Arrivee") spawnZ0 = true;
            if (!spawnZ0) errors.Add("SpawnPoint Z0_Arrivee absent.");

            // ---- Z8 : vestibule ----
            CheckFloorHit(errors, new Vector3(-44.1f, PropsEtage2.YE + 1f, 68.73f));
            bool spawnZ8 = false;
            foreach (var s in Object.FindObjectsByType<SpawnPoint>())
                if (s.spawnId == "Z8") spawnZ8 = true;
            if (!spawnZ8) errors.Add("SpawnPoint Z8 absent.");
            bool z8Z1 = false, z8Z9 = false;
            foreach (var m in Object.FindObjectsByType<DoorMarker>())
            {
                if (m.doorId == "Z8_Z1" && m.passable) z8Z1 = true;
                if (m.doorId == "Z8_Z9" && m.passable) z8Z9 = true;
            }
            if (!z8Z1) errors.Add("DoorMarker Z8_Z1 (passable) absent.");
            if (!z8Z9) errors.Add("DoorMarker Z8_Z9 (passable) absent.");

            // ---- Z9 : galerie bleue ----
            CheckFloorHit(errors, new Vector3(-44.1f, PropsEtage2.YE + 1f, 55f));
            CheckFloorHit(errors, new Vector3(-44.1f, PropsEtage2.YE + 1f, 63f));
            // Garde-corps côté ouest (cour) et côté est
            CheckRail(errors, "Garde_Z9_Ouest", new Vector3(-44.8f, PropsEtage2.YE + 0.6f, 59f), Vector3.left);
            CheckRail(errors, "Garde_Z9_Est", new Vector3(-43.4f, PropsEtage2.YE + 0.6f, 59f), Vector3.right);
            // Fin sud : arc et suspension
            if (GameObject.Find("Arc_Fin_Sud") == null)
                errors.Add("Arc_Fin_Sud absent.");
            if (GameObject.Find("Suspension_Fin") == null)
                errors.Add("Suspension_Fin absent.");
            bool z9Z8 = false;
            foreach (var m in Object.FindObjectsByType<DoorMarker>())
                if (m.doorId == "Z9_Z8" && m.passable) z9Z8 = true;
            if (!z9Z8) errors.Add("DoorMarker Z9_Z8 (passable) absent.");

            // ---- Z2 : chambre bleue R10 ----
            CheckFloorHit(errors, new Vector3(-42.7f, PropsEtage2.YE + 1f, 80.5f));   // vestibule
            CheckFloorHit(errors, new Vector3(-40.5f, PropsEtage2.YE + 1f, 80.5f));   // chambre
            CheckFloorHit(errors, new Vector3(-42.7f, PropsEtage2.YE + 1f, 82.2f));   // salle de bain
            bool z2Vestibule = false, z2SalleDeBain = false;
            foreach (var m in Object.FindObjectsByType<DoorMarker>())
            {
                if (m.doorId == "Z2_Vestibule" && m.passable) z2Vestibule = true;
                if (m.doorId == "Z2_SalleDeBain" && m.passable) z2SalleDeBain = true;
            }
            if (!z2Vestibule) errors.Add("DoorMarker Z2_Vestibule (passable) absent.");
            if (!z2SalleDeBain) errors.Add("DoorMarker Z2_SalleDeBain (passable) absent.");
            if (GameObject.Find("Panneau_10") == null)
                errors.Add("Panneau_10 absent (n°10 devant la porte Z2).");

            // ---- Z3 : couloir derrière le mashrabiya ----
            CheckFloorHit(errors, new Vector3(-45.6f, PropsEtage2.YE + 1f, 89f));
            bool z3Z4 = false;
            foreach (var m in Object.FindObjectsByType<DoorMarker>())
                if (m.doorId == "Z3_Z4" && m.passable) z3Z4 = true;
            if (!z3Z4) errors.Add("DoorMarker Z3_Z4 (passable) absent.");

            // ---- Z4 : chambre à alcôve ----
            CheckFloorHit(errors, new Vector3(-45.6f, PropsEtage2.YE + 1f, 96f));
            bool z4Zone = false;
            foreach (var m in Object.FindObjectsByType<DoorMarker>())
                if (m.doorId.StartsWith("Z4") && m.passable) z4Zone = true;
            if (!z4Zone) errors.Add("DoorMarker Z4 (passable) absent.");

            // ---- Z6 : atelier peintre ----
            CheckFloorHit(errors, new Vector3(-45f, PropsEtage2.YE + 1f, 95f));
            bool z6Zone = false;
            foreach (var m in Object.FindObjectsByType<DoorMarker>())
                if (m.doorId.StartsWith("Z6") && m.passable) z6Zone = true;
            if (!z6Zone) errors.Add("DoorMarker Z6 (passable) absent.");

            // ---- Z7 : services / bains ----
            CheckFloorHit(errors, new Vector3(-59.3f, PropsEtage2.YE + 1f, 78f));
            bool z7Zone = false;
            foreach (var m in Object.FindObjectsByType<DoorMarker>())
                if (m.doorId.StartsWith("Z7") && m.passable) z7Zone = true;
            if (!z7Zone) errors.Add("DoorMarker Z7 (passable) absent.");

            // ---- Z10 : attente ----
            CheckFloorHit(errors, new Vector3(-40.9f, PropsEtage2.YE + 1f, PropsEtage2.Z10CenterZ));

            // ---- Z11 : exposition instruments ----
            CheckFloorHit(errors, new Vector3(-32.5f, PropsEtage2.YE + 1f, PropsEtage2.Z10CenterZ));
            bool z11Zone = false;
            foreach (var m in Object.FindObjectsByType<DoorMarker>())
                if (m.doorId.StartsWith("Z11") && m.passable) z11Zone = true;
            if (!z11Zone) errors.Add("DoorMarker Z11 (passable) absent.");

            // ---- Z12 : grande chambre dorée ----
            CheckFloorHit(errors, new Vector3(-40.45f, PropsEtage2.YE + 1f, PropsEtage2.Z12CenterZ));
            bool z12Zone = false;
            foreach (var m in Object.FindObjectsByType<DoorMarker>())
                if (m.doorId.StartsWith("Z12") && m.passable) z12Zone = true;
            if (!z12Zone) errors.Add("DoorMarker Z12 (passable) absent.");

            // ---- Couloir Z1 -> Z12 ----
            CheckFloorHit(errors, new Vector3(-26f, PropsEtage2.YE + 1f, PropsEtage2.Z9South - 2.0f));
            bool couloirZ1 = false, couloirZ12 = false;
            foreach (var m in Object.FindObjectsByType<DoorMarker>())
            {
                if (m.doorId == "Z1_Couloir" && m.passable) couloirZ1 = true;
                if (m.doorId == "Couloir_Z12" && m.passable) couloirZ12 = true;
            }
            if (!couloirZ1) errors.Add("DoorMarker Z1_Couloir (passable) absent.");
            if (!couloirZ12) errors.Add("DoorMarker Couloir_Z12 (passable) absent.");

            bool spawnCouloir = false;
            foreach (var s in Object.FindObjectsByType<SpawnPoint>())
                if (s.spawnId == "Spawn_Couloir_Z1_Z12") spawnCouloir = true;
            if (!spawnCouloir) errors.Add("SpawnPoint Spawn_Couloir_Z1_Z12 absent.");

            bool spawn = false;
            foreach (var s in Object.FindObjectsByType<SpawnPoint>())
                if (s.spawnId == "FromHall") spawn = true;
            if (!spawn) errors.Add("SpawnPoint FromHall absent.");

            bool transition = false;
            foreach (var t in Object.FindObjectsByType<SceneTransition>())
                if (t.targetScene == "02_Hall_Entree" && t.targetSpawnId == "FromEtage") transition = true;
            if (!transition) errors.Add("SceneTransition vers 02_Hall_Entree/FromEtage absente.");

            try
            {
                if (NavMesh.CalculateTriangulation().vertices.Length == 0)
                    warnings.Add("Aucun NavMesh cuit : les PNJ ne pourront pas circuler.");
            }
            catch
            {
                warnings.Add("NavMesh indisponible : les PNJ ne pourront pas circuler.");
            }

            foreach (var w in warnings) Debug.LogWarning("[Z1] " + w);
            foreach (var e in errors) Debug.LogError("[Z1] " + e);

            bool ok = errors.Count == 0;
            if (ok) Debug.Log("[Z1] Validation OK : sols, garde-corps, marqueurs et transitions conformes.");

            // Debug inspect view of Pose 2
            var p2Pos = new Vector3(-50.5f, PropsEtage2.YE + 1.65f, 70.5f);
            var p2Rot = Quaternion.Euler(10f, 45f, 0f);
            var p2Fwd = p2Rot * Vector3.forward;
            if (Physics.Raycast(p2Pos, p2Fwd, out var p2Hit, 100f))
            {
                Debug.Log($"[POSE2_HIT] Hit object: {p2Hit.collider.name}, Parent: {p2Hit.collider.transform.parent?.name}, pos: {p2Hit.point}");
            }
            else
            {
                Debug.LogWarning("[POSE2_HIT] Raycast HIT NOTHING! Looking straight out into empty space!");
            }

            if (exitOnFailure && !ok)
                EditorApplication.Exit(1);
            return ok;
        }

        static void CheckFloorBounds(List<string> errors, string name)
        {
            var go = GameObject.Find(name);
            if (go == null)
            {
                errors.Add($"{name} absent.");
                return;
            }
            var r = go.GetComponent<Renderer>();
            if (r == null)
            {
                errors.Add($"{name} sans Renderer.");
                return;
            }
            var b = r.bounds;
            if (b.min.x < -55.6f || b.max.x > -43f || b.min.z < 69.7f || b.max.z > 86.3f)
                errors.Add($"{name} hors emprise : x {b.min.x:0.00}..{b.max.x:0.00}, z {b.min.z:0.00}..{b.max.z:0.00}.");
        }

        static void CheckFloorHit(List<string> errors, Vector3 start, float expectedY = PropsEtage2.YE)
        {
            if (!Physics.Raycast(start, Vector3.down, out var hit, 4f, ~0, QueryTriggerInteraction.Ignore))
            {
                errors.Add($"Sol absent sous {start}.");
                return;
            }
            if (Mathf.Abs(hit.point.y - expectedY) > 0.15f)
                errors.Add($"Sol incorrect sous {start} : y={hit.point.y:0.00} (attendu {expectedY:0.00}).");
        }

        static void CheckVoid(List<string> errors)
        {
            if (!Physics.Raycast(new Vector3(-49.3f, PropsEtage2.YE + 1f, 78f), Vector3.down, out var hit, 20f, ~0, QueryTriggerInteraction.Ignore))
            {
                errors.Add("Le vide central ne laisse voir aucun sol bas.");
                return;
            }
            if (hit.point.y > PropsEtage2.YE - 0.5f)
                errors.Add($"Le vide central est obturé à y={hit.point.y:0.00}.");
        }

        static void CheckRail(List<string> errors, string name, Vector3 start, Vector3 dir)
        {
            if (!Physics.Raycast(start, dir, out var hit, 1.5f, ~0, QueryTriggerInteraction.Ignore))
            {
                errors.Add($"{name} : garde-corps sans collision.");
                return;
            }
            if (hit.distance > 1f)
                errors.Add($"{name} : garde-corps trop éloigné ({hit.distance:0.00} m).");
        }
    }
}
