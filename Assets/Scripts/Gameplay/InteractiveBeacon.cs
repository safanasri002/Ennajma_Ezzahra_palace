using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Balise visuelle andalouse au-dessus des points d'intérêt pour guider le regard du joueur dans le domaine.
    /// Affiche une lueur dorée et une étiquette de distance visible à travers l'allée et les terrasses.
    /// </summary>
    public class InteractiveBeacon : MonoBehaviour
    {
        public string labelFR = "Point d'intérêt";
        public string labelAR = "موقع مهم";
        public int activeAtQuestStep = -1; // -1 = toujours actif
        public float verticalOffset = 1.6f;
        public Color beaconColor = new Color(0.95f, 0.78f, 0.28f);

        Transform playerTransform;
        Camera mainCam;
        GUIStyle labelStyle;

        void Start()
        {
            var p = FindAnyObjectByType<FirstPersonController>();
            if (p != null) playerTransform = p.transform;
            mainCam = Camera.main;

            CreateHalo();
        }

        void CreateHalo()
        {
            // Petit halo lumineux au-dessus de l'objet
            var lightGo = new GameObject("BeaconLight");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localPosition = new Vector3(0f, verticalOffset, 0f);

            var l = lightGo.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = beaconColor;
            l.range = 3.5f;
            l.intensity = 1.2f;
        }

        void OnGUI()
        {
            if (mainCam == null) mainCam = Camera.main;
            if (mainCam == null || playerTransform == null) return;

            // Vérifier si cette balise correspond à l'étape de quête en cours
            var quest = QuestJournalHUD.Instance;
            if (quest != null && activeAtQuestStep >= 0 && quest.currentStepIndex != activeAtQuestStep)
            {
                return;
            }

            Vector3 worldPos = transform.position + new Vector3(0f, verticalOffset + 0.3f, 0f);
            float dist = Vector3.Distance(playerTransform.position, worldPos);

            // Visible seulement entre 4 et 70 mètres
            if (dist < 3.5f || dist > 70f) return;

            // Vérifier si dans le champ de vision (en avant de la caméra)
            Vector3 screenPos = mainCam.WorldToScreenPoint(worldPos);
            if (screenPos.z <= 0f) return;

            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(GUI.skin.box)
                {
                    fontSize = 12,
                    richText = true,
                    alignment = TextAnchor.MiddleCenter,
                    padding = new RectOffset(8, 8, 4, 4)
                };
                labelStyle.normal.textColor = Color.white;
            }

            string text = $"<b><color=#F5D061>✧ {labelFR}</color></b> ({Mathf.RoundToInt(dist)} m)";
            float w = labelStyle.CalcSize(new GUIContent(text)).x + 12f;
            float h = 26f;

            float x = screenPos.x - w * 0.5f;
            float y = Screen.height - screenPos.y - h * 0.5f;

            var oldBg = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.08f, 0.16f, 0.28f, 0.85f);
            GUI.Box(new Rect(x, y, w, h), text, labelStyle);
            GUI.backgroundColor = oldBg;
        }
    }
}
