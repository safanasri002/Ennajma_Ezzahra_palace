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
        private ParticleSystem goldParticles;

        private bool isUnlocked;
        private bool lidOpened;
        private bool keyCollected;
        private bool isCollecting;
        private float keyRevealProgress;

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
                keyRevealProgress = 1f;
                if (lidPivot != null) lidPivot.localRotation = Quaternion.Euler(-108f, 0f, 0f);
                if (keyVisual3D != null) keyVisual3D.SetActive(false);
            }
            else if (GameState.Ensure().keyRevealed || GameState.Ensure().unlockedPuzzles.Contains("cinq_memoires_baron"))
            {
                isUnlocked = true;
                lidOpened = true;
                keyRevealProgress = 1f;
                GameState.Ensure().keyRevealed = true;
                if (lidPivot != null) lidPivot.localRotation = Quaternion.Euler(-108f, 0f, 0f);
                if (goldParticles != null) goldParticles.Play();
            }
        }

        public void UnlockCoffret()
        {
            if (isUnlocked) return;
            isUnlocked = true;
            GameState.Ensure().keyRevealed = true;
            if (!lidOpened)
                StartCoroutine(AnimateLidOpen());
        }

        IEnumerator AnimateLidOpen()
        {
            lidOpened = true;
            TunisianAudioService.PlayDoorUnlockSound();
            if (goldParticles != null) goldParticles.Play();

            toastMessage = "« Les cinq mémoires sont réunies... La clé d'Ennejma Ezzahra se révèle. Approchez-vous du coffret pour la saisir. »";
            toastTimer = 6.5f;

            Quaternion startRot = lidPivot != null ? lidPivot.localRotation : Quaternion.identity;
            Quaternion endRot = Quaternion.Euler(-108f, 0f, 0f);
            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime * 1.4f;
                float smooth = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
                keyRevealProgress = smooth;
                if (lidPivot != null)
                    lidPivot.localRotation = Quaternion.Slerp(startRot, endRot, smooth);
                yield return null;
            }
            keyRevealProgress = 1f;
            TunisianAudioService.PlayNotebookUnlockSound();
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

            if (keyVisual3D != null && isUnlocked && !keyCollected && !isCollecting)
            {
                float baseH = Mathf.Lerp(0.89f, 1.18f, keyRevealProgress);
                keyVisual3D.transform.localPosition = new Vector3(0f, baseH + Mathf.Sin(Time.time * 2.2f) * 0.018f, 0f);
                keyVisual3D.transform.Rotate(Vector3.up, 34f * Time.deltaTime, Space.Self);
            }

            if (keyGlowLight != null)
            {
                float pulse = (isUnlocked && !keyCollected) ? (2.3f + Mathf.Sin(Time.time * 3.0f) * 0.35f) : 0f;
                keyGlowLight.intensity = Mathf.MoveTowards(keyGlowLight.intensity, pulse, Time.deltaTime * 3.2f);
            }
        }

        public string GetInteractionPrompt()
        {
            if (!isUnlocked || keyCollected || isCollecting) return "";
            return "Saisir la clé d'Ennejma Ezzahra";
        }

        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen && !BaronMemoriesChallengeUI.IsOpen && !keyCollected && !isCollecting;

        public void Interact(PlayerInteractor interactor)
        {
            if (FloatingDocumentPresenter.IsOpen || BaronMemoriesChallengeUI.IsOpen || isCollecting) return;

            if (!isUnlocked)
            {
                toastMessage = "« Ce coffret scellé attend que les cinq mémoires du Baron soient réunies. »";
                toastTimer = 4.2f;
                return;
            }

            if (keyCollected) return;

            StartCoroutine(CollectKeySequence());
        }

        IEnumerator CollectKeySequence()
        {
            isCollecting = true;
            TunisianAudioService.PlayItemDiscoverySound();

            Vector3 startPos = keyVisual3D != null ? keyVisual3D.transform.localPosition : new Vector3(0f, 1.18f, 0f);
            Vector3 targetPos = startPos + new Vector3(0f, 0.42f, -0.22f);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 1.65f;
                float smooth = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
                if (keyVisual3D != null)
                {
                    keyVisual3D.transform.localPosition = Vector3.Lerp(startPos, targetPos, smooth);
                    keyVisual3D.transform.localScale = Vector3.one * Mathf.Lerp(1.65f, 0.25f, smooth);
                    keyVisual3D.transform.Rotate(Vector3.up, 260f * Time.deltaTime, Space.Self);
                }
                yield return null;
            }

            keyCollected = true;
            isCollecting = false;
            if (keyVisual3D != null) keyVisual3D.SetActive(false);
            if (goldParticles != null) goldParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);

            GameState.Ensure().hasSecretKey = true;

            if (keyItem != null && !InventoryManager.Ensure().HasItem(keyItem.id))
                InventoryManager.Ensure().AddItem(keyItem);

            if (CulturalNotebook.Instance != null && notebookEntry != null)
                CulturalNotebook.Instance.UnlockEntry(notebookEntry);

            toastMessage = "« Vous avez récupéré la clé d'Ennejma Ezzahra ! Approchez-vous de la porte du palais pour l'ouvrir. »";
            toastTimer = 6.5f;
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

            // Véritable clé 3D arabo-andalouse travaillée et lumineuse
            keyVisual3D = BuildAndalusianKey3D("Cle_Palais_3D", transform, new Vector3(0f, 0.89f, 0f), 1.65f);
            keyVisual3D.transform.localEulerAngles = new Vector3(0f, 25f, -18f);

            // Particules dorées délicates à la révélation
            var psGo = new GameObject("Particules_Dorees_Coffret");
            psGo.transform.SetParent(transform, false);
            psGo.transform.localPosition = new Vector3(0f, 0.94f, 0f);
            goldParticles = psGo.AddComponent<ParticleSystem>();
            var main = goldParticles.main;
            main.playOnAwake = false;
            main.startLifetime = 2.1f;
            main.startSpeed = 0.22f;
            main.startSize = 0.028f;
            main.startColor = new Color(1.0f, 0.86f, 0.40f, 0.85f);
            main.maxParticles = 32;
            var emission = goldParticles.emission;
            emission.rateOverTime = 11f;
            var shape = goldParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.22f;
            var psRenderer = psGo.GetComponent<ParticleSystemRenderer>();
            if (psRenderer != null)
            {
                var pMat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit") ?? urpLit);
                pMat.color = new Color(1.0f, 0.88f, 0.45f, 1f);
                psRenderer.sharedMaterial = pMat;
            }

            var lightGo = new GameObject("Lumiere_Cle_Coffret");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 1.55f, -0.10f);
            keyGlowLight = lightGo.AddComponent<Light>();
            keyGlowLight.type      = LightType.Point;
            keyGlowLight.color     = new Color(1.0f, 0.84f, 0.42f);
            keyGlowLight.range     = 4.5f;
            keyGlowLight.intensity = 0f;

            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.65f, 0f);
            col.size   = new Vector3(0.8f, 1.2f, 0.8f);
        }

        public static GameObject BuildAndalusianKey3D(string objectName, Transform parent, Vector3 localPos, float scale = 1f)
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var goldMat = new Material(urpLit) { color = new Color(0.90f, 0.72f, 0.26f) };
            if (goldMat.HasProperty("_Metallic"))   goldMat.SetFloat("_Metallic", 0.88f);
            if (goldMat.HasProperty("_Smoothness")) goldMat.SetFloat("_Smoothness", 0.72f);

            var bronzeMat = new Material(urpLit) { color = new Color(0.68f, 0.49f, 0.18f) };
            if (bronzeMat.HasProperty("_Metallic"))   bronzeMat.SetFloat("_Metallic", 0.80f);
            if (bronzeMat.HasProperty("_Smoothness")) bronzeMat.SetFloat("_Smoothness", 0.55f);

            var gemMat = new Material(urpLit) { color = new Color(0.10f, 0.45f, 0.74f) };
            if (gemMat.HasProperty("_Smoothness")) gemMat.SetFloat("_Smoothness", 0.90f);

            var root = new GameObject(objectName);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPos;
            root.transform.localScale = Vector3.one * scale;

            // Anneau arabo-andalou en étoile à 8 branches + gemme bleue centrale
            CreatePart("Cle_Etoile_A", PrimitiveType.Cube, new Vector3(-0.085f, 0f, 0f), new Vector3(0.068f, 0.012f, 0.068f), Vector3.zero, goldMat, root.transform);
            CreatePart("Cle_Etoile_B", PrimitiveType.Cube, new Vector3(-0.085f, 0f, 0f), new Vector3(0.068f, 0.012f, 0.068f), new Vector3(0f, 45f, 0f), goldMat, root.transform);
            CreatePart("Cle_Gemme",    PrimitiveType.Sphere, new Vector3(-0.085f, 0f, 0f), new Vector3(0.026f, 0.018f, 0.026f), Vector3.zero, gemMat, root.transform);

            // Tige et double collier ciselé
            CreatePart("Cle_Tige",      PrimitiveType.Cylinder, new Vector3(0.025f, 0f, 0f), new Vector3(0.017f, 0.105f, 0.017f), new Vector3(0f, 0f, 90f), goldMat, root.transform);
            CreatePart("Cle_Collier_1", PrimitiveType.Cylinder, new Vector3(-0.042f, 0f, 0f), new Vector3(0.030f, 0.012f, 0.030f), new Vector3(0f, 0f, 90f), bronzeMat, root.transform);
            CreatePart("Cle_Collier_2", PrimitiveType.Cylinder, new Vector3( 0.055f, 0f, 0f), new Vector3(0.024f, 0.008f, 0.024f), new Vector3(0f, 0f, 90f), bronzeMat, root.transform);

            // Panneton ouvragé à 3 dents
            CreatePart("Cle_Panneton_1", PrimitiveType.Cube, new Vector3(0.095f, 0f, -0.024f), new Vector3(0.016f, 0.011f, 0.042f), Vector3.zero, goldMat, root.transform);
            CreatePart("Cle_Panneton_2", PrimitiveType.Cube, new Vector3(0.114f, 0f, -0.018f), new Vector3(0.012f, 0.011f, 0.030f), Vector3.zero, bronzeMat, root.transform);
            CreatePart("Cle_Panneton_3", PrimitiveType.Cube, new Vector3(0.128f, 0f, -0.025f), new Vector3(0.010f, 0.011f, 0.044f), Vector3.zero, goldMat, root.transform);

            return root;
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
