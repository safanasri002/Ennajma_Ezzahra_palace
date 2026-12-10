using System.Collections;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Coffret en bois de cèdre et laiton contenant la véritable clé 3D du palais Ennejma Ezzahra.
    /// S'ouvre lorsque le défi « Les cinq mémoires du Baron » est résolu.
    /// </summary>
    public class FinalKeyCoffret : MonoBehaviour, IInteractable
    {
        [Header("Récompense")]
        public ItemData keyItem;
        public CulturalEntryData notebookEntry;
        /// <summary>Distance du visiteur au coffret (lue par la stèle voisine).</summary>
        public static float PlayerDistance = float.MaxValue;

        public float triggerRadius = 3.8f;

        private Transform playerTransform;
        private Transform lidPivot;
        private GameObject keyVisual3D;
        private Light keyGlowLight;

        private bool isUnlocked;
        private bool lidOpened;
        private bool keyCollected;

        private float promptAlpha;
        private float toastTimer;
        private string toastMessage = "";
        private GUIStyle quoteStyle;
        private GUIStyle decoStyle;

        void Start()
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;

            BuildCoffretAndKey3D();

            if (GameState.Ensure().hasSecretKey)
            {
                isUnlocked = true;
                lidOpened = true;
                keyCollected = true;
                if (lidPivot != null) lidPivot.localRotation = Quaternion.Euler(-108f, 0f, 0f);
                if (keyVisual3D != null) keyVisual3D.SetActive(false);
            }
            else if (GameState.Ensure().unlockedPuzzles.Contains("cinq_memoires_baron"))
            {
                isUnlocked = true;
                lidOpened = true;
                if (lidPivot != null) lidPivot.localRotation = Quaternion.Euler(-108f, 0f, 0f);
            }
        }

        public void UnlockCoffret()
        {
            if (isUnlocked) return;
            isUnlocked = true;
            if (!lidOpened)
                StartCoroutine(AnimateLidOpen());
        }

        IEnumerator AnimateLidOpen()
        {
            lidOpened = true;
            TunisianAudioService.PlayDoorUnlockSound();

            Quaternion startRot = lidPivot != null ? lidPivot.localRotation : Quaternion.identity;
            Quaternion endRot = Quaternion.Euler(-108f, 0f, 0f);
            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime * 1.6f;
                float smooth = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
                if (lidPivot != null)
                    lidPivot.localRotation = Quaternion.Slerp(startRot, endRot, smooth);
                yield return null;
            }
        }

        void Update()
        {
            if (toastTimer > 0f) toastTimer -= Time.deltaTime;

            bool shouldShow = false;
            if (playerTransform != null && !FloatingDocumentPresenter.IsOpen && !BaronMemoriesChallengeUI.IsOpen)
            {
                float dist = Vector3.Distance(playerTransform.position, transform.position);
                PlayerDistance = keyCollected ? float.MaxValue : dist;
                // La stèle est à 1,4 m : une seule légende à la fois, celle de l'objet le plus proche
                shouldShow = dist <= triggerRadius && !keyCollected && dist < FinalChallengePedestal.PlayerDistance;
            }

            promptAlpha = Mathf.MoveTowards(promptAlpha, shouldShow ? 1f : 0f, Time.deltaTime * 2.2f);

            if (keyVisual3D != null && isUnlocked && !keyCollected)
            {
                keyVisual3D.transform.localPosition = new Vector3(0f, 0.89f + Mathf.Sin(Time.time * 2.2f) * 0.012f, 0f);
                keyVisual3D.transform.Rotate(Vector3.up, 28f * Time.deltaTime, Space.Self);
            }

            if (keyGlowLight != null)
            {
                float target = (isUnlocked && !keyCollected) ? 1.85f : 0f;
                keyGlowLight.intensity = Mathf.MoveTowards(keyGlowLight.intensity, target, Time.deltaTime * 3f);
            }
        }

        public string GetInteractionPrompt() => "";

        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen && !BaronMemoriesChallengeUI.IsOpen && !keyCollected;

        public void Interact(PlayerInteractor interactor)
        {
            if (FloatingDocumentPresenter.IsOpen || BaronMemoriesChallengeUI.IsOpen) return;

            if (!isUnlocked)
            {
                toastMessage = "« Ce coffret scellé attend que les cinq mémoires du Baron soient réunies. »";
                toastTimer = 4.2f;
                return;
            }

            if (keyCollected) return;

            keyCollected = true;
            if (keyVisual3D != null) keyVisual3D.SetActive(false);

            GameState.Ensure().hasSecretKey = true;

            if (keyItem != null && !InventoryManager.Ensure().HasItem(keyItem.id))
                InventoryManager.Ensure().AddItem(keyItem);

            if (CulturalNotebook.Instance != null && notebookEntry != null)
                CulturalNotebook.Instance.UnlockEntry(notebookEntry);

            TunisianAudioService.PlayItemDiscoverySound();

            toastMessage = "« Vous avez obtenu la clé du palais Ennejma Ezzahra. »";
            toastTimer = 6.0f;
        }

        void OnGUI()
        {
            if (FloatingDocumentPresenter.IsOpen || BaronMemoriesChallengeUI.IsOpen) return;
            EnsureStyles();

            if (toastTimer > 0f)
            {
                float w = Mathf.Min(760f, Screen.width - 80f);
                float x = (Screen.width - w) * 0.5f;
                float y = Screen.height * 0.22f;
                GUI.Label(new Rect(x, y, w, 64f), $"<color=#F7E2A6>{toastMessage}</color>", quoteStyle);
            }

            if (promptAlpha <= 0.01f || keyCollected) return;

            float pw = Mathf.Min(760f, Screen.width - 80f);
            float px = (Screen.width - pw) * 0.5f;
            float baseY = Screen.height - 135f;

            var oldCol = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, promptAlpha);

            GUI.Label(new Rect(px, baseY - 24f, pw, 24f),
                "<color=#D9B356>────────  ✦  ────────</color>", decoStyle);

            string text = isUnlocked
                ? "« Le coffret est ouvert : une clé en laiton repose sur le velours. »"
                : "« Un coffret de cèdre scellé repose près des marches du palais. »";

            GUI.Label(new Rect(px, baseY, pw, 58f), $"<color=#F7F0E2>{text}</color>", quoteStyle);
            GUI.color = oldCol;
        }

        void EnsureStyles()
        {
            if (quoteStyle != null) return;
            quoteStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 19,
                fontStyle = FontStyle.Italic,
                richText  = true,
                wordWrap  = true,
                alignment = TextAnchor.MiddleCenter
            };
            decoStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 15,
                richText  = true,
                alignment = TextAnchor.MiddleCenter
            };
        }

        void BuildCoffretAndKey3D()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            var stoneMat = new Material(urpLit) { color = new Color(0.82f, 0.76f, 0.65f) };
            var cedarMat = new Material(urpLit) { color = new Color(0.28f, 0.14f, 0.08f) };
            if (cedarMat.HasProperty("_Smoothness")) cedarMat.SetFloat("_Smoothness", 0.32f);

            var velvetMat = new Material(urpLit) { color = new Color(0.42f, 0.09f, 0.11f) };

            var brassMat = new Material(urpLit) { color = new Color(0.84f, 0.66f, 0.25f) };
            if (brassMat.HasProperty("_Metallic"))   brassMat.SetFloat("_Metallic", 0.85f);
            if (brassMat.HasProperty("_Smoothness")) brassMat.SetFloat("_Smoothness", 0.65f);

            // Petit socle en pierre pour le coffret
            CreatePart("Socle_Coffret", PrimitiveType.Cube, new Vector3(0f, 0.36f, 0f), new Vector3(0.56f, 0.72f, 0.44f), Vector3.zero, stoneMat, transform);

            // Base du coffret en cèdre
            CreatePart("Coffret_Base",   PrimitiveType.Cube, new Vector3(0f, 0.80f, 0f), new Vector3(0.44f, 0.16f, 0.30f), Vector3.zero, cedarMat, transform);
            CreatePart("Coffret_Velours",PrimitiveType.Cube, new Vector3(0f, 0.85f, 0f), new Vector3(0.38f, 0.06f, 0.24f), Vector3.zero, velvetMat, transform);
            CreatePart("Coffret_Serrure",PrimitiveType.Cube, new Vector3(0f, 0.84f, -0.155f), new Vector3(0.08f, 0.07f, 0.018f), Vector3.zero, brassMat, transform);

            // Couvercle articulé
            var pivotGo = new GameObject("Couvercle_Pivot");
            pivotGo.transform.SetParent(transform, false);
            pivotGo.transform.localPosition = new Vector3(0f, 0.88f, 0.15f);
            lidPivot = pivotGo.transform;

            CreatePart("Coffret_Couvercle", PrimitiveType.Cube, new Vector3(0f, 0.035f, -0.15f), new Vector3(0.45f, 0.07f, 0.31f), Vector3.zero, cedarMat, lidPivot);
            CreatePart("Coffret_Ornement",  PrimitiveType.Cube, new Vector3(0f, 0.074f, -0.15f), new Vector3(0.24f, 0.01f, 0.14f), Vector3.zero, brassMat, lidPivot);

            // Véritable clé 3D en laiton à l'intérieur
            keyVisual3D = new GameObject("Cle_Palais_3D");
            keyVisual3D.transform.SetParent(transform, false);
            keyVisual3D.transform.localPosition = new Vector3(0f, 0.89f, 0f);
            keyVisual3D.transform.localEulerAngles = new Vector3(0f, 25f, 0f);

            // Anneau de la clé
            CreatePart("Cle_Anneau", PrimitiveType.Cylinder, new Vector3(-0.08f, 0f, 0f), new Vector3(0.075f, 0.010f, 0.075f), Vector3.zero, brassMat, keyVisual3D.transform);
            // Tige
            CreatePart("Cle_Tige",   PrimitiveType.Cylinder, new Vector3(0.02f, 0f, 0f), new Vector3(0.016f, 0.095f, 0.016f), new Vector3(0f, 0f, 90f), brassMat, keyVisual3D.transform);
            // Collier
            CreatePart("Cle_Collier",PrimitiveType.Cylinder, new Vector3(-0.04f, 0f, 0f), new Vector3(0.026f, 0.012f, 0.026f), new Vector3(0f, 0f, 90f), brassMat, keyVisual3D.transform);
            // Panneton / dents
            CreatePart("Cle_Panneton_1", PrimitiveType.Cube, new Vector3(0.09f, 0f, -0.020f), new Vector3(0.018f, 0.010f, 0.035f), Vector3.zero, brassMat, keyVisual3D.transform);
            CreatePart("Cle_Panneton_2", PrimitiveType.Cube, new Vector3(0.11f, 0f, -0.016f), new Vector3(0.012f, 0.010f, 0.028f), Vector3.zero, brassMat, keyVisual3D.transform);

            var lightGo = new GameObject("Lumiere_Cle_Coffret");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 1.35f, 0f);
            keyGlowLight = lightGo.AddComponent<Light>();
            keyGlowLight.type      = LightType.Point;
            keyGlowLight.color     = new Color(1.0f, 0.84f, 0.42f);
            keyGlowLight.range     = 3.5f;
            keyGlowLight.intensity = 0f;

            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.65f, 0f);
            col.size   = new Vector3(0.8f, 1.2f, 0.8f);
        }

        static GameObject CreatePart(string name, PrimitiveType type, Vector3 localPos, Vector3 localScale, Vector3 localEuler, Material mat, Transform parent)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            go.transform.localEulerAngles = localEuler;
            var r = go.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;
            var c = go.GetComponent<Collider>();
            if (c != null) Destroy(c);
            return go;
        }
    }
}
