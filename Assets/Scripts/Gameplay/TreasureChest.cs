using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Le Coffre aux Trésors secret du Baron d'Erlanger (صندوق كنز النجمة الزاهرة).
    /// Climax de la Chasse au Trésor : s'ouvre avec le Miftah al-Kadhal pour révéler
    /// l'Étoile d'Or d'Ennejma Ezzahra et le Manuscrit de la Musique Arabe.
    /// </summary>
    public class TreasureChest : MonoBehaviour, IInteractable
    {
        [Header("Configuration")]
        public ItemData requiredKey;
        public ItemData treasureItem;
        public CulturalEntryData treasureNotebookEntry;

        [Header("Composants Visuels")]
        public Transform lidTransform;
        public Light treasureLight;
        public GameObject openedTreasureVisual;

        public bool isUnlocked = false;
        bool showVictoryModal = false;

        void Start()
        {
            if (treasureLight != null) treasureLight.enabled = false;
            if (openedTreasureVisual != null) openedTreasureVisual.SetActive(false);
        }

        public bool CanInteract()
        {
            return true;
        }

        public string GetInteractionPrompt()
        {
            if (isUnlocked)
            {
                return "[E] Contempler le Trésor d'Ennejma Ezzahra (معاينة الكنز)";
            }

            bool hasKey = requiredKey != null && InventoryManager.Ensure().HasItem(requiredKey.id);
            if (hasKey)
            {
                return "✨ <b>[E] Ouvrir le Coffre Secret avec le Miftah al-Kadhal !</b> (فتح صندوق الكنز)";
            }
            else
            {
                return "🔒 [E] Coffre Ancien Scellé — Nécessite le Miftah al-Kadhal (صندوق مقفل)";
            }
        }

        public void Interact(PlayerInteractor interactor)
        {
            if (isUnlocked)
            {
                OpenVictoryModal();
                return;
            }

            bool hasKey = requiredKey != null && InventoryManager.Ensure().HasItem(requiredKey.id);
            if (!hasKey)
            {
                // Message d'indice bienveillant
                CulturalNotebookUI.Instance?.ShowToast(
                    "🔒 <b>Ce coffre en bois de cèdre est verrouillé !</b>\n" +
                    "Trouvez d'abord le <b>Miftah al-Kadhal</b> dans la vasque du Jardin Persan.",
                    4.5f);
                TunisianAudioService.PlayDoorUnlockSound();
                return;
            }

            // Déverrouillage réussi du Trésor
            UnlockChest();
        }

        public void UnlockChest()
        {
            isUnlocked = true;

            // Animation du couvercle
            if (lidTransform != null)
            {
                lidTransform.localRotation = Quaternion.Euler(-68f, 0f, 0f);
            }

            // Lumière dorée du trésor
            if (treasureLight != null)
            {
                treasureLight.enabled = true;
                treasureLight.color = new Color(1f, 0.85f, 0.35f);
            }

            if (openedTreasureVisual != null)
            {
                openedTreasureVisual.SetActive(true);
            }

            // Effets sonores de victoire
            TunisianAudioService.PlayDoorUnlockSound();
            TunisianAudioService.PlayNotebookUnlockSound();

            // Ajouter le trésor à l'inventaire
            if (treasureItem != null)
            {
                InventoryManager.Ensure().AddItem(treasureItem);
            }

            // Débloquer l'entrée culturelle ultime
            if (treasureNotebookEntry != null)
            {
                CulturalNotebook.Ensure().UnlockEntry(treasureNotebookEntry);
            }

            // Faire avancer la quête
            QuestJournalHUD.Instance?.CompleteCurrentStep();

            // Ouvrir la célébration du Trésor
            OpenVictoryModal();
        }

        void OpenVictoryModal()
        {
            showVictoryModal = true;
            var player = FindAnyObjectByType<FirstPersonController>();
            if (player != null)
            {
                player.canMove = false;
                player.canLook = false;
                player.SetCursorLocked(false);
            }
        }

        public void CloseVictoryModal()
        {
            showVictoryModal = false;
            var player = FindAnyObjectByType<FirstPersonController>();
            if (player != null)
            {
                player.canMove = true;
                player.canLook = true;
                player.SetCursorLocked(true);
            }
        }

        void Update()
        {
            if (showVictoryModal && InputBridge.EscapePressed())
            {
                CloseVictoryModal();
            }
        }

        void OnGUI()
        {
            if (!showVictoryModal) return;

            float w = Mathf.Min(720f, Screen.width - 40f);
            float h = Mathf.Min(560f, Screen.height - 40f);
            float x = (Screen.width - w) * 0.5f;
            float y = (Screen.height - h) * 0.5f;

            AndalusianTheme.DrawAndalusianParchment(
                new Rect(x, y, w, h),
                "VICTOIRE — LE TRÉSOR D'ENNEJMA EZZAHRA",
                "نصر مبين — العثور على كنز النجمة الزاهرة"
            );

            GUILayout.BeginArea(new Rect(x + 36, y + 68, w - 72, h - 90));

            var styleTitle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                alignment = TextAnchor.MiddleCenter,
                richText = true,
                normal = { textColor = new Color(0.55f, 0.12f, 0.12f) } // Encre vermillon
            };
            GUILayout.Label("<b>✨ FÉLICITATIONS ! VOUS AVEZ TROUVÉ LE TRÉSOR ! ✨</b>", styleTitle);
            GUILayout.Label(TexteArabe.Affiche("<size=16><b><color=#7A5A1A>لقد أتممت رحلة البحث عن الكنز بنجاح باهر!</color></b></size>"), new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, richText = true });
            GUILayout.Space(12);

            var bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                wordWrap = true,
                richText = true,
                normal = { textColor = new Color(0.18f, 0.12f, 0.08f) } // Encre sépia parchemin
            };

            GUILayout.Label(TexteArabe.Affiche(
                "Au fond du coffre en cèdre et nacre, vous découvrez les deux plus précieux trésors du baron Rodolphe d'Erlanger :\n\n" +
                "⭐ <b>L'Étoile d'Or d'Ennejma Ezzahra (نجمة الزهرة الذهبية) :</b> Le médaillon orné de l'étoile à 8 branches représentant la déesse Vénus et la rose des vents de Sidi Bou Saïd.\n\n" +
                "📜 <b>Le Manuscrit Royal de la Musique Arabe :</b> Les partitions et modes originaux du Malouf tunisien codifiés pour préserver la mémoire méditerranéenne."),
                bodyStyle
            );

            GUILayout.Space(14);

            // Encadré académique pour la présentation au professeur
            var boxStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(12, 12, 8, 8),
                normal = { textColor = new Color(0.15f, 0.30f, 0.20f) }
            };
            GUILayout.BeginVertical(boxStyle);
            GUILayout.Label("<b>🎓 Synthèse Académique pour la Démonstration :</b>", bodyStyle);
            GUILayout.Label(
                "• <b>Patrimoine exploré :</b> Architecture arabo-andalouse (Skifa, Arc outrepassé, Pierre de Kadhal, Zellige morisque).\n" +
                "• <b>Culture immatérielle :</b> Tradition du Machmoum de jasmin et sauvegarde du Malouf tunisien (CMAM).\n" +
                "• <b>Statut de la quête :</b> Trésor découvert avec succès. Accès au grand portail déverrouillé !",
                bodyStyle
            );
            GUILayout.EndVertical();

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("Fermer et continuer la visite [Échap]", GUILayout.Height(38)))
            {
                CloseVictoryModal();
            }

            GUILayout.EndArea();
        }
    }
}