using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Pupitre / stèle du défi final « Les cinq mémoires du Baron », placé près des marches du palais.
    /// Vérifie que les 5 découvertes extérieures ont été trouvées avant d'ouvrir l'épreuve.
    /// </summary>
    public class FinalChallengePedestal : MonoBehaviour, IInteractable
    {
        public static readonly string[] RequiredDiscoveries =
        {
            "decouverte_01_facade",
            "decouverte_02_panorama_mer",
            "decouverte_03_baron_peintre",
            "decouverte_04_pierres_bleues",
            "decouverte_05_parfums_jardin"
        };

        [Header("Paramètres")]
        public float triggerRadius = 4.2f;
        public float fadeSpeed     = 2.2f;
        public FinalKeyCoffret linkedCoffret;

        /// <summary>Distance du visiteur à la stèle (lue par le coffret voisin pour ne pas superposer les légendes).</summary>
        public static float PlayerDistance = float.MaxValue;

        private Transform playerTransform;
        private float promptAlpha;
        private float noticeTimer;
        private string noticeMessage = "";
        private GUIStyle quoteStyle;
        private GUIStyle decoStyle;
        private Light pedestalLight;

        void Start()
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;

            BuildPedestal3D();
        }

        public static int CountFoundDiscoveries()
        {
            var found = GameState.Ensure().cluesFound;
            int count = 0;
            foreach (string id in RequiredDiscoveries)
            {
                if (found.Contains(id)) count++;
            }
            return count;
        }

        void Update()
        {
            if (noticeTimer > 0f) noticeTimer -= Time.deltaTime;

            bool shouldShow = false;
            float dist = 999f;

            if (playerTransform != null)
            {
                dist = Vector3.Distance(playerTransform.position, transform.position);
                PlayerDistance = dist;
                if (!FloatingDocumentPresenter.IsOpen && !BaronMemoriesChallengeUI.IsOpen)
                    shouldShow = dist <= triggerRadius && dist <= FinalKeyCoffret.PlayerDistance;
            }

            float targetAlpha = shouldShow ? 1f : 0f;
            promptAlpha = Mathf.MoveTowards(promptAlpha, targetAlpha, Time.deltaTime * fadeSpeed);

            if (pedestalLight != null)
            {
                bool ready = CountFoundDiscoveries() >= RequiredDiscoveries.Length;
                pedestalLight.color = ready ? new Color(1.0f, 0.85f, 0.45f) : new Color(0.65f, 0.78f, 0.95f);
                pedestalLight.intensity = Mathf.MoveTowards(pedestalLight.intensity,
                    dist <= triggerRadius ? 1.8f : 0.7f, Time.deltaTime * 2f);
            }
        }

        public string GetInteractionPrompt() => "";

        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen && !BaronMemoriesChallengeUI.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (FloatingDocumentPresenter.IsOpen || BaronMemoriesChallengeUI.IsOpen) return;

            int count = CountFoundDiscoveries();
            if (count < RequiredDiscoveries.Length)
            {
                noticeMessage =
                    $"« Cinq mémoires composent le seuil d'Ennejma Ezzahra ({count} / {RequiredDiscoveries.Length} découvertes réunies). " +
                    "Explorez encore le palais et ses jardins avant de relever l'épreuve du Baron. »";
                noticeTimer = 5.5f;
                return;
            }

            BaronMemoriesChallengeUI.Ensure().Open(() =>
            {
                if (linkedCoffret != null)
                    linkedCoffret.UnlockCoffret();
            });
        }

        void OnGUI()
        {
            if (FloatingDocumentPresenter.IsOpen || BaronMemoriesChallengeUI.IsOpen) return;

            EnsureStyles();

            if (noticeTimer > 0f)
            {
                float w = Mathf.Min(780f, Screen.width - 80f);
                float x = (Screen.width - w) * 0.5f;
                float y = Screen.height * 0.22f;
                GUI.Label(new Rect(x, y, w, 72f), $"<color=#F7E2A6>{noticeMessage}</color>", quoteStyle);
            }

            if (promptAlpha <= 0.01f) return;

            float pw = Mathf.Min(780f, Screen.width - 80f);
            float px = (Screen.width - pw) * 0.5f;
            float baseY = Screen.height - 135f;

            var oldCol = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, promptAlpha);

            GUI.Label(new Rect(px, baseY - 24f, pw, 24f),
                "<color=#D9B356>────────  ✦  ────────</color>", decoStyle);

            int foundCount = CountFoundDiscoveries();
            string line = foundCount >= RequiredDiscoveries.Length
                ? "« Les cinq découvertes sont réunies. Approchez-vous pour répondre aux cinq mémoires du Baron. »"
                : $"« Cinq mémoires veillent devant le seuil du palais ({foundCount} / {RequiredDiscoveries.Length} découvertes). »";

            GUI.Label(new Rect(px, baseY, pw, 58f), $"<color=#F7F0E2>{line}</color>", quoteStyle);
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

        void BuildPedestal3D()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            var stoneMat = new Material(urpLit) { color = new Color(0.84f, 0.78f, 0.67f) };
            if (stoneMat.HasProperty("_Smoothness")) stoneMat.SetFloat("_Smoothness", 0.22f);

            var woodMat = new Material(urpLit) { color = new Color(0.24f, 0.14f, 0.08f) };
            var brassMat = new Material(urpLit) { color = new Color(0.76f, 0.59f, 0.24f) };
            if (brassMat.HasProperty("_Metallic"))   brassMat.SetFloat("_Metallic", 0.75f);
            if (brassMat.HasProperty("_Smoothness")) brassMat.SetFloat("_Smoothness", 0.48f);

            var parchmentMat = new Material(urpLit) { color = new Color(0.95f, 0.90f, 0.78f) };

            CreatePart("Socle_Pierre",   PrimitiveType.Cube, new Vector3(0f, 0.08f, 0f), new Vector3(0.72f, 0.16f, 0.72f), Vector3.zero, stoneMat);
            CreatePart("Colonne_Pierre", PrimitiveType.Cube, new Vector3(0f, 0.56f, 0f), new Vector3(0.42f, 0.84f, 0.42f), Vector3.zero, stoneMat);
            CreatePart("Chapiteau",      PrimitiveType.Cube, new Vector3(0f, 1.00f, 0f), new Vector3(0.62f, 0.08f, 0.52f), Vector3.zero, stoneMat);
            CreatePart("Cadre_Laiton",   PrimitiveType.Cube, new Vector3(0f, 1.06f, 0f), new Vector3(0.56f, 0.03f, 0.44f), new Vector3(-20f, 0f, 0f), brassMat);
            CreatePart("Tablette_Bois",  PrimitiveType.Cube, new Vector3(0f, 1.07f, 0f), new Vector3(0.52f, 0.03f, 0.40f), new Vector3(-20f, 0f, 0f), woodMat);
            CreatePart("Parchemin_Sceau",PrimitiveType.Cube, new Vector3(0f, 1.09f, 0f), new Vector3(0.44f, 0.01f, 0.32f), new Vector3(-20f, 0f, 0f), parchmentMat);

            var lightGo = new GameObject("Lumiere_Stele_Finale");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 1.95f, -0.25f);
            pedestalLight = lightGo.AddComponent<Light>();
            pedestalLight.type      = LightType.Point;
            pedestalLight.range     = 6.5f;
            pedestalLight.intensity = 0.8f;

            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.65f, 0f);
            col.size   = new Vector3(1.1f, 1.4f, 1.1f);
        }

        GameObject CreatePart(string name, PrimitiveType type, Vector3 localPos, Vector3 localScale, Vector3 localEuler, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(transform, false);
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
