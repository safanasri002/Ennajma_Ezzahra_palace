using System;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Mini-jeu authentique de géométrie arabo-andalouse : l'Étoile de Vénus en Zellige.
    /// Deux anneaux concentriques (Zellige vert et Pierre de Kadhal) doivent être alignés
    /// pour débloquer le mécanisme secret et faire émerger le Miftah al-Kadhal.
    /// </summary>
    public class ZelligePuzzleModal : MonoBehaviour
    {
        public static ZelligePuzzleModal Instance { get; private set; }

        public bool isOpen { get; private set; }
        public bool isSolved { get; private set; }

        public ItemData rewardKey;
        public CulturalEntryData rewardNotebookEntry;

        // Angles de rotation des anneaux (en crans de 45°)
        int outerRingSteps = 3;  // Commence décalé (3 x 45° = 135°)
        int middleRingSteps = 5; // Commence décalé (5 x 45° = 225°)

        const int targetSteps = 0; // Alignement correct à 0°

        FirstPersonController playerController;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void OpenPuzzle()
        {
            if (isSolved) return;

            isOpen = true;
            if (playerController == null) playerController = FindAnyObjectByType<FirstPersonController>();
            if (playerController != null)
            {
                playerController.canMove = false;
                playerController.canLook = false;
                playerController.SetCursorLocked(false);
            }
        }

        public void ClosePuzzle()
        {
            isOpen = false;
            if (playerController == null) playerController = FindAnyObjectByType<FirstPersonController>();
            if (playerController != null)
            {
                playerController.canMove = true;
                playerController.canLook = true;
                playerController.SetCursorLocked(true);
            }
        }

        void Update()
        {
            if (isOpen && InputBridge.EscapePressed())
            {
                ClosePuzzle();
            }
        }

        void OnGUI()
        {
            if (!isOpen) return;

            float w = Mathf.Min(680f, Screen.width - 40f);
            float h = Mathf.Min(580f, Screen.height - 40f);
            float x = (Screen.width - w) * 0.5f;
            float y = (Screen.height - h) * 0.5f;

            AndalusianTheme.DrawAndalusianBox(
                new Rect(x, y, w, h),
                "LE CADRAN DE VÉNUS & DU ZELLIGE ANDALOU",
                "لغز نجمة الزهرة والزليج الأندلسي — قصر النجمة الزاهرة");

            GUILayout.BeginArea(new Rect(x + 24, y + 55, w - 48, h - 75));

            GUILayout.Label(
                "<size=14><i>Alignez les branches de l'Étoile de Vénus (Khatim Sulayman) avec les motifs de zellige vert émeraude " +
                "pour faire tourner le verrou hydraulique de la vasque.</i></size>",
                new GUIStyle(GUI.skin.label) { wordWrap = true, richText = true });
            GUILayout.Space(8);

            // REPRÉSENTATION VISUELLE DU CADRAN GÉOMÉTRIQUE
            DrawZelligeDial();

            GUILayout.Space(12);

            if (!isSolved)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button($"↺ Pivoter l'anneau de Zellige (+45°)\n<size=11>Angle : {outerRingSteps * 45}°</size>", GUILayout.Height(46)))
                {
                    outerRingSteps = (outerRingSteps + 1) % 8;
                    TunisianAudioService.PlayDoorUnlockSound(); // Bruit mécanique
                    CheckSolution();
                }

                GUILayout.Space(10);

                if (GUILayout.Button($"↻ Pivoter l'étoile de Kadhal (+45°)\n<size=11>Angle : {middleRingSteps * 45}°</size>", GUILayout.Height(46)))
                {
                    middleRingSteps = (middleRingSteps + 1) % 8;
                    TunisianAudioService.PlayDoorUnlockSound(); // Bruit mécanique
                    CheckSolution();
                }
                GUILayout.EndHorizontal();

                GUILayout.Space(12);

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("⏩ Résoudre l'énigme (Démo Professeur)", GUILayout.Height(34)))
                {
                    outerRingSteps = targetSteps;
                    middleRingSteps = targetSteps;
                    CheckSolution();
                }

                GUILayout.Space(10);

                if (GUILayout.Button("Fermer l'énigme [Échap]", GUILayout.Height(34)))
                {
                    ClosePuzzle();
                }
                GUILayout.EndHorizontal();
            }
            else
            {
                // Message de victoire
                GUI.backgroundColor = new Color(0.1f, 0.45f, 0.25f, 0.95f);
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label(TexteArabe.Affiche(
                    "<b><size=16><color=#F5D061>✧ MÉCANISME ANDALOU RÉSOLU ! ✧</color></size></b>\n" +
                    "<i>Les compartiments secrets de la vasque s'écartent. Le Miftah al-Kadhal en pierre noble émerge de l'eau !</i>\n" +
                    "<color=#CAD5E2>مفتاح الكذال أصبح في حوزتك لفتح باب القصر.</color>"),
                    new GUIStyle(GUI.skin.label) { wordWrap = true, richText = true, alignment = TextAnchor.MiddleCenter });
                GUILayout.EndVertical();

                GUILayout.Space(10);
                if (GUILayout.Button("Prendre la clé et fermer [E / Échap]", GUILayout.Height(40)))
                {
                    ClosePuzzle();
                }
            }

            GUILayout.EndArea();
        }

        void DrawZelligeDial()
        {
            // Dessine un disque géométrique avec les 8 branches
            float size = 200f;
            Rect dialRect = GUILayoutUtility.GetRect(size, size, GUILayout.ExpandWidth(true));
            float cx = dialRect.x + dialRect.width * 0.5f;
            float cy = dialRect.y + dialRect.height * 0.5f;

            // Fond du bassin
            var oldColor = GUI.color;
            GUI.color = new Color(0.04f, 0.28f, 0.36f, 0.95f); // Eau turquoise
            GUI.DrawTexture(new Rect(cx - 95f, cy - 95f, 190f, 190f), Texture2D.whiteTexture);

            // Anneau extérieur de zellige (vert émeraude)
            float outerAngle = outerRingSteps * 45f;
            DrawStarBranches(cx, cy, 85f, outerAngle, AndalusianTheme.VertZellige, 16f);

            // Anneau intermédiaire en pierre de Kadhal (rose doré)
            float midAngle = middleRingSteps * 45f;
            DrawStarBranches(cx, cy, 62f, midAngle, AndalusianTheme.PierreKadhal, 12f);

            // Noyau central de Vénus (or laiton)
            DrawStarBranches(cx, cy, 38f, 0f, AndalusianTheme.OrAndalou, 8f);

            // Centre
            GUI.color = AndalusianTheme.OrAndalou;
            GUI.DrawTexture(new Rect(cx - 10f, cy - 10f, 20f, 20f), Texture2D.whiteTexture);
            GUI.color = oldColor;

            // État d'alignement
            string alignInfo = (outerRingSteps == targetSteps && middleRingSteps == targetSteps)
                ? "<color=#2ECC71><b>Alignement parfait avec l'astre de Vénus !</b></color>"
                : "<color=#CAD5E2>Faites tourner les anneaux pour aligner les 8 pointes avec l'astre central.</color>";

            var style = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                richText = true,
                fontSize = 13
            };
            GUI.Label(new Rect(cx - 180f, cy + 96f, 360f, 24f), alignInfo, style);
        }

        void DrawStarBranches(float cx, float cy, float radius, float baseAngle, Color color, float thickness)
        {
            var oldColor = GUI.color;
            GUI.color = color;

            for (int i = 0; i < 8; i++)
            {
                float a = (baseAngle + i * 45f) * Mathf.Deg2Rad;
                float px = cx + Mathf.Cos(a) * radius;
                float py = cy + Mathf.Sin(a) * radius;
                GUI.DrawTexture(new Rect(px - thickness * 0.5f, py - thickness * 0.5f, thickness, thickness), Texture2D.whiteTexture);
            }
            GUI.color = oldColor;
        }

        void CheckSolution()
        {
            if (outerRingSteps == targetSteps && middleRingSteps == targetSteps)
            {
                isSolved = true;
                TunisianAudioService.PlayNotebookUnlockSound();

                // Récompenser le joueur
                if (rewardKey != null)
                {
                    InventoryManager.Ensure().AddItem(rewardKey);
                }
                if (rewardNotebookEntry != null)
                {
                    CulturalNotebook.Ensure().UnlockEntry(rewardNotebookEntry);
                }

                // Avancer la quête
                QuestJournalHUD.Instance?.CompleteCurrentStep();
            }
        }
    }
}
