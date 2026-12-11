using System.Collections;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Porte verrouillée par une serrure traditionnelle d'Ennejma Ezzahra.
    /// Exige une clé spécifique (Miftah) pour s'ouvrir et débloquer la pièce suivante.
    /// </summary>
    public class LockedDoor : MonoBehaviour, IInteractable
    {
        [Header("Identification")]
        public string doorID = "porte_principale";
        public ItemData requiredKey;

        [Header("Découverte culturelle associée")]
        public CulturalEntryData unlockNotebookEntry;

        [Header("Messages")]
        public string lockedHintFR = "Cette porte en bois de caroubier sculpté est scellée par un verrou andalou. Il vous faut le Miftah al-Kadhal (مفتاح الكذال).";
        public string lockedHintAR = "هذا الباب الأثري مغلق بقفل أندلسي أصيل. يجب العثور على مفتاح الكذال.";

        [Header("Animation")]
        public Transform doorHinge;
        public Vector3 openRotationEuler = new Vector3(0f, -85f, 0f);
        public float openDuration = 1.6f;

        [Header("Audio")]
        public AudioClip unlockSound;

        public bool isUnlocked { get; private set; }
        bool isOpening;
        float showHintUntil;
        string activeHint;
        const string MarqueVerrou = "§verrou";

        GUIStyle hintStyle;

        void Awake()
        {
            if (doorHinge == null) doorHinge = transform;
        }

        public string GetInteractionPrompt()
        {
            if (isUnlocked || isOpening) return "";

            bool hasKey = requiredKey == null || (InventoryManager.Instance != null && InventoryManager.Instance.HasItem(requiredKey));
            if (hasKey)
            {
                string keyName = requiredKey != null ? requiredKey.nameFR : "la clé";
                return $"[E] Déverrouiller avec {keyName} (افتح الباب)";
            }
            return "[E] Examiner le verrou andalou (افحص القفل)";
        }

        public bool CanInteract() => !isUnlocked && !isOpening;

        public void Interact(PlayerInteractor interactor)
        {
            bool hasKey = requiredKey == null || (InventoryManager.Instance != null && InventoryManager.Instance.HasItem(requiredKey));

            if (hasKey)
            {
                UnlockAndOpen();
            }
            else
            {
                // Affiche l'indice culturel
                activeHint = MarqueVerrou;   // composé à l'affichage (paragraphe arabe coupé à la largeur du cadre)
                showHintUntil = Time.time + 5.5f;
            }
        }

        public void UnlockAndOpen()
        {
            if (isUnlocked || isOpening) return;
            isUnlocked = true;
            isOpening = true;

            // Audio authentique
            TunisianAudioService.PlayDoorUnlockSound(unlockSound);

            // Débloquer la fiche du carnet si associée
            if (unlockNotebookEntry != null && CulturalNotebook.Instance != null)
            {
                CulturalNotebook.Instance.UnlockEntry(unlockNotebookEntry);
            }

            StartCoroutine(AnimateOpen());
        }

        IEnumerator AnimateOpen()
        {
            Quaternion startRot = doorHinge.localRotation;
            Quaternion endRot = startRot * Quaternion.Euler(openRotationEuler);
            float elapsed = 0f;

            while (elapsed < openDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / openDuration);
                doorHinge.localRotation = Quaternion.Slerp(startRot, endRot, t);
                yield return null;
            }

            doorHinge.localRotation = endRot;
            isOpening = false;
        }

        void OnGUI()
        {
            if (Time.time > showHintUntil || string.IsNullOrEmpty(activeHint)) return;

            if (hintStyle == null)
            {
                hintStyle = new GUIStyle(GUI.skin.box)
                {
                    fontSize = 16,
                    richText = true,
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = true,
                    padding = new RectOffset(20, 20, 14, 14)
                };
                hintStyle.normal.textColor = Color.white;
            }

            float w = Mathf.Min(700f, Screen.width - 40f);
            string texte = activeHint == MarqueVerrou
                ? $"<b><size=18>Verrou Andalou - {TexteArabe.Affiche("قفل أندلسي")}</size></b>\n{TexteArabe.Affiche(lockedHintFR)}\n" +
                  $"<color=#F0D080>{TexteArabe.Paragraphe(lockedHintAR, hintStyle, w - hintStyle.padding.horizontal - 8f)}</color>"
                : TexteArabe.Affiche(activeHint);
            float h = hintStyle.CalcHeight(new GUIContent(texte), w) + 12f;
            float x = (Screen.width - w) * 0.5f;
            float y = Screen.height - h - 40f;

            var oldBg = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.12f, 0.22f, 0.35f, 0.95f);
            GUI.Box(new Rect(x, y, w, h), texte, hintStyle);
            GUI.backgroundColor = oldBg;
        }
    }
}
