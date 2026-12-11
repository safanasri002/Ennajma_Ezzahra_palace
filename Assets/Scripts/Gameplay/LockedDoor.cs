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

        Light doorHighlightLight;
        GUIStyle hintStyle;

        void Awake()
        {
            if (doorHinge == null) doorHinge = transform;
            SetupDoorHighlightLight();
        }

        void SetupDoorHighlightLight()
        {
            var go = new GameObject("Lumiere_Doree_Porte");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 0.1f, -1.6f);
            doorHighlightLight = go.AddComponent<Light>();
            doorHighlightLight.type = LightType.Point;
            doorHighlightLight.color = new Color(1.0f, 0.84f, 0.42f);
            doorHighlightLight.range = 6.5f;
            doorHighlightLight.intensity = 0f;
        }

        bool HasPalaceKey()
        {
            if (!GameState.Ensure().hasSecretKey) return false;
            if (requiredKey == null) return true;
            return InventoryManager.Instance != null && InventoryManager.Instance.HasItem(requiredKey);
        }

        void Update()
        {
            if (doorHighlightLight != null)
            {
                bool highlight = HasPalaceKey() && !isUnlocked && !isOpening;
                float target = highlight ? (1.65f + Mathf.Sin(Time.time * 2.4f) * 0.35f) : 0f;
                doorHighlightLight.intensity = Mathf.MoveTowards(doorHighlightLight.intensity, target, Time.deltaTime * 2.0f);
            }
        }

        public string GetInteractionPrompt()
        {
            if (isUnlocked || isOpening) return "";

            if (HasPalaceKey())
            {
                string keyName = requiredKey != null ? requiredKey.nameFR : "la clé du palais";
                return $"Déverrouiller la porte avec {keyName}";
            }
            return "Examiner la porte du palais";
        }

        public bool CanInteract() => !isUnlocked && !isOpening;

        public void Interact(PlayerInteractor interactor)
        {
            if (HasPalaceKey())
            {
                UnlockAndOpen();
            }
            else
            {
                // Affiche l'indice culturel
                activeHint = $"<b><size=18>Porte d'Ennejma Ezzahra</size></b>\n{lockedHintFR}\n<color=#F0D080>{lockedHintAR}</color>";
                showHintUntil = Time.time + 5.5f;
            }
        }

        public void UnlockAndOpen()
        {
            if (isUnlocked || isOpening) return;
            isUnlocked = true;
            isOpening = true;
            GameState.Ensure().keyUsed = true;

            // Débloquer la fiche du carnet si associée
            if (unlockNotebookEntry != null && CulturalNotebook.Instance != null)
            {
                CulturalNotebook.Instance.UnlockEntry(unlockNotebookEntry);
            }

            StartCoroutine(AnimateKeyAndOpenDoor());
        }

        IEnumerator AnimateKeyAndOpenDoor()
        {
            // 1. Insertion et rotation de la clé 3D arabo-andalouse devant la serrure
            GameObject keyObj = FinalKeyCoffret.BuildAndalusianKey3D("Cle_Insertion_Porte", transform, new Vector3(0.32f, -0.08f, -0.72f), 1.35f);
            keyObj.transform.localEulerAngles = new Vector3(0f, -90f, 0f);

            Vector3 startKeyPos = new Vector3(0.32f, -0.08f, -0.72f);
            Vector3 insertedPos = new Vector3(0.32f, -0.08f, -0.32f);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 2.0f;
                keyObj.transform.localPosition = Vector3.Lerp(startKeyPos, insertedPos, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t)));
                yield return null;
            }

            // Rotation de la clé + son du verrou ancien
            TunisianAudioService.PlayDoorUnlockSound(unlockSound);
            Quaternion startKeyRot = keyObj.transform.localRotation;
            Quaternion turnedKeyRot = startKeyRot * Quaternion.Euler(90f, 0f, 0f);
            t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 2.2f;
                keyObj.transform.localRotation = Quaternion.Slerp(startKeyRot, turnedKeyRot, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t)));
                yield return null;
            }

            yield return new WaitForSeconds(0.15f);
            Destroy(keyObj);

            // 2. Ouverture progressive de la porte du palais
            TunisianAudioService.PlayNotebookUnlockSound();
            Quaternion startRot = doorHinge.localRotation;
            Quaternion endRot = startRot * Quaternion.Euler(openRotationEuler);
            float elapsed = 0f;
            bool transitionStarted = false;

            while (elapsed < openDuration)
            {
                elapsed += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / openDuration));
                doorHinge.localRotation = Quaternion.Slerp(startRot, endRot, u);

                if (!transitionStarted && u >= 0.62f && doorID == "porte_principale_ennejma" && Application.CanStreamedLevelBeLoaded("02_Hall_Entree"))
                {
                    transitionStarted = true;
                    ScreenFader.Instance.LoadScene("02_Hall_Entree", "FromExterior", 1.1f);
                }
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
            float h = hintStyle.CalcHeight(new GUIContent(activeHint), w) + 12f;
            float x = (Screen.width - w) * 0.5f;
            float y = Screen.height - h - 40f;

            var oldBg = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.12f, 0.22f, 0.35f, 0.95f);
            GUI.Box(new Rect(x, y, w, h), activeHint, hintStyle);
            GUI.backgroundColor = oldBg;
        }
    }
}
