using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Élément d'architecture ou objet à examiner dans le décor (Chevalet, Fontaine, Zellige, Stuc).
    /// </summary>
    public class InspectableObject : MonoBehaviour, IInteractable
    {
        [Header("Textes bilingues")]
        public string promptText = "[E] Examiner la vasque en marbre";
        public string titleFR = "La Fontaine de Marbre";
        public string titleAR = "نافورة المرمر الأندلسية";

        [TextArea(3, 6)]
        public string observationFR = "Une vasque octogonale sculptée dans le marbre blanc de Carrare, ornée de carreaux de zellige vert et bleu. Le clapotis de l'eau apportait une fraîcheur bienvenue sous le soleil de Sidi Bou Saïd.";
        [TextArea(3, 6)]
        public string observationAR = "فسقية ثمانية الأضلاع منحوتة من المرمر الأبيض الصافي، مزينة بمربعات الزليج الأخضر والأزرق، ينساب منها الماء عازفاً نغمة أندلسية عذبة.";

        [Header("Invitation poétique (optionnelle, remplace le bandeau technique)")]
        public string poeticTitle;
        [TextArea(2, 4)]
        public string poeticSubtitle;

        public bool HasPoeticPrompt => !string.IsNullOrEmpty(poeticTitle);

        [Header("Récompenses associées")]
        public ItemData rewardItem;
        public CulturalEntryData unlockNotebookEntry;
        public bool launchesZelligePuzzle;
        public System.Action onInspectionOpened;

        bool isInspecting;
        int openedAtFrame = -1;
        Vector2 scrollPos;
        GUIStyle dialogStyle;
        GUIStyle titleStyle;
        FirstPersonController playerController;

        public string GetInteractionPrompt() => promptText;
        public bool CanInteract() => !isInspecting;

        public void Interact(PlayerInteractor interactor)
        {
            if (launchesZelligePuzzle)
            {
                ZelligePuzzleModal.Instance?.OpenPuzzle();
                return;
            }

            isInspecting = true;
            openedAtFrame = Time.frameCount;
            scrollPos = Vector2.zero;
            playerController = interactor.GetComponent<FirstPersonController>();
            if (playerController != null)
            {
                playerController.canMove = false;
                playerController.canLook = false;
                playerController.SetCursorLocked(false);
            }

            // Débloquer le carnet ou donner l'objet au premier examen
            if (unlockNotebookEntry != null)
            {
                CulturalNotebook.Ensure().UnlockEntry(unlockNotebookEntry);
            }
            if (rewardItem != null && !InventoryManager.Ensure().HasItem(rewardItem))
            {
                InventoryManager.Ensure().AddItem(rewardItem);
            }

            onInspectionOpened?.Invoke();
        }

        public void CloseInspection()
        {
            isInspecting = false;
            if (playerController != null)
            {
                playerController.canMove = true;
                playerController.canLook = true;
                playerController.SetCursorLocked(true);
            }
        }

        void Update()
        {
            if (isInspecting && Time.frameCount > openedAtFrame && (InputBridge.EscapePressed() || InputBridge.InteractPressed()))
            {
                CloseInspection();
            }
        }

        void OnGUI()
        {
            if (!isInspecting) return;

            float w = Mathf.Min(780f, Screen.width - 40f);
            float h = Mathf.Min(560f, Screen.height - 40f);
            float x = (Screen.width - w) * 0.5f;
            float y = (Screen.height - h) * 0.5f;

            // Cadre ornemental andalou avec les vraies textures
            AndalusianTheme.DrawAndalusianBox(new Rect(x, y, w, h), titleFR, titleAR);

            GUILayout.BeginArea(new Rect(x + 28, y + 65, w - 56, h - 85));

            scrollPos = GUILayout.BeginScrollView(scrollPos);

            // Textes d'observation sur papier parchemin
            GUILayout.Label($"<size=15><color=#2C1E12>{observationFR}</color></size>", new GUIStyle(GUI.skin.label) { wordWrap = true, richText = true, fontSize = 15 });
            GUILayout.Space(12);
            // Arabe : lettres liées, de droite à gauche, coupé à la largeur réelle
            TexteArabe.Label(observationAR, new GUIStyle(GUI.skin.label) { fontSize = 14, normal = { textColor = new Color(0.07f, 0.2f, 0.14f) } });

            GUILayout.EndScrollView();

            GUILayout.Space(8);

            if (GUILayout.Button("Fermer l'examen [Échap / E]", GUILayout.Height(36)))
            {
                CloseInspection();
            }

            GUILayout.EndArea();
        }
    }
}
