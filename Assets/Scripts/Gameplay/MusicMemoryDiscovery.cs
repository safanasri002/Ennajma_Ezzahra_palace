using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Unique découverte interactive du Hall d'entrée (02_Hall_Entree) :
    /// « La mémoire des mélodies ».
    /// Pupitre en bois sombre et laiton présentant un manuscrit musical ancien ouvert,
    /// réutilisant IInteractable / PlayerInteractor et FloatingDocumentPresenter.
    /// </summary>
    public class MusicMemoryDiscovery : MonoBehaviour, IInteractable
    {
        public const string DiscoveryKey       = "decouverte_hall_memoire_melodies";
        public const string NarrationPlayedKey = "decouverte_hall_memoire_melodies_narration_played";

        [Header("Paramètres d'approche")]
        public float triggerRadius = 4.2f;
        public float fadeSpeed     = 2.2f;

        [Header("Narration (Derja tunisienne)")]
        [Tooltip("Charge automatiquement Audio/Narration_Registre_Visiteurs_Derja depuis Resources si laissé vide.")]
        public AudioClip narrationClip;
        public float narrationDelayOnOpen = 0.20f;
        [Range(0f, 1f)] public float ambientSoloVolume   = 0.25f;
        [Range(0f, 1f)] public float ambientDuckedVolume = 0.05f;
        [Range(0f, 1f)] public float narrationVolume     = 1.0f;

        private Transform            playerTransform;
        private DiscoveryDocumentSet documentSet;
        private Transform            manuscriptPivot;
        private Light                lecternWarmLight;
        private float                promptAlpha;
        private float                openAnimFactor;
        private bool                 isReadingThis;
        private bool                 narrationLaunchPending;
        private GUIStyle             quoteStyle;
        private GUIStyle             decoStyle;

        void Reset()
        {
            if (narrationClip == null)
                narrationClip = Resources.Load<AudioClip>("Audio/Narration_Registre_Visiteurs_Derja");
        }

        void OnValidate()
        {
            if (narrationClip == null)
                narrationClip = Resources.Load<AudioClip>("Audio/Narration_Registre_Visiteurs_Derja");
        }

        void Start()
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;

            BuildDocumentSet();
            BuildLecternAndManuscript3D();
        }

        void BuildDocumentSet()
        {
            documentSet = new DiscoveryDocumentSet
            {
                discoveryId      = DiscoveryKey,
                collectionHeader = "HALL D'ENTRÉE  ·  LA MÉMOIRE DES MÉLODIES",
                sheets           = new List<HistoricalSheetSpec>
                {
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Principal,
                        sheetNumber  = "06",
                        title        = "La mémoire des mélodies",
                        subtitle     = "L'univers musical de Rodolphe d'Erlanger",
                        bodyText     =
                            "Derrière l'architecture et la peinture se révèle une autre dimension de l'univers de Rodolphe d'Erlanger : sa passion pour la musique arabe.\n\n" +
                            "Le Baron ne s'est pas contenté d'apprécier les traditions musicales. Il leur a consacré un important travail d'étude et de documentation.\n\n" +
                            "Il s'est notamment intéressé aux caractéristiques des traditions musicales arabes, à leurs modes et à leur richesse mélodique.\n\n" +
                            "Son travail témoigne d'un intérêt profond pour la connaissance et la préservation de ce patrimoine musical.\n\n" +
                            "Ce document vous invite à découvrir une nouvelle facette de son univers : celle des mélodies, des rythmes et des traditions qui seront au cœur de votre prochaine exploration.",
                        annotation   = "« Manuscrit d'étude — traditions, modes et mémoires sonores »"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Manuscrite,
                        sheetNumber  = "06-A",
                        title        = "Vers les futures salles",
                        subtitle     = "Au seuil de l'univers musical",
                        bodyText     =
                            "L'histoire ne s'arrête pas à ces quelques pages. Plus loin, d'autres traces de cet univers musical vous attendent.",
                        annotation   = "La suite de la visite vous mènera bientôt vers les résonances et les instruments du palais."
                    }
                }
            };
        }

        void Update()
        {
            bool shouldShow = false;
            float dist = 999f;

            if (playerTransform != null)
            {
                dist = Vector3.Distance(playerTransform.position, transform.position);
                if (!FloatingDocumentPresenter.IsOpen)
                    shouldShow = dist <= triggerRadius;
            }

            float targetAlpha = shouldShow ? 1f : 0f;
            promptAlpha = Mathf.MoveTowards(promptAlpha, targetAlpha, Time.deltaTime * fadeSpeed);

            // Animation élégante et légère du manuscrit lors de la consultation
            float targetOpen = isReadingThis && FloatingDocumentPresenter.IsOpen ? 1f : 0f;
            openAnimFactor = Mathf.MoveTowards(openAnimFactor, targetOpen, Time.deltaTime * 3.2f);
            if (manuscriptPivot != null)
            {
                manuscriptPivot.localPosition = new Vector3(0f, 1.07f + openAnimFactor * 0.035f, 0.01f);
                manuscriptPivot.localEulerAngles = new Vector3(-24f + openAnimFactor * 7f, 0f, 0f);
            }

            if (lecternWarmLight != null)
            {
                float targetLight = (isReadingThis && FloatingDocumentPresenter.IsOpen)
                    ? 1.75f
                    : Mathf.SmoothStep(0.45f, 1.25f, Mathf.InverseLerp(triggerRadius + 3.5f, 1.8f, dist));
                lecternWarmLight.intensity = Mathf.MoveTowards(lecternWarmLight.intensity, targetLight, Time.deltaTime * 2.0f);
            }
        }

        public string GetInteractionPrompt() => "Consulter « La mémoire des mélodies »";

        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (FloatingDocumentPresenter.IsOpen || isReadingThis) return;

            isReadingThis = true;
            GameState.Ensure().cluesFound.Add(DiscoveryKey);
            TunisianAudioService.PlayBookOpenSound();

            FloatingDocumentPresenter.Ensure().Open(documentSet, () =>
            {
                isReadingThis = false;
                GameState.Ensure().cluesFound.Add(DiscoveryKey);
            });

            TriggerNarrationOnOpen();
        }

        void TriggerNarrationOnOpen()
        {
            var audioService = TunisianAudioService.Ensure();
            if (audioService.IsNarrationPlaying || narrationLaunchPending) return;

            if (GameState.Ensure().cluesFound.Add(NarrationPlayedKey))
            {
                narrationLaunchPending = true;
                audioService.StartCoroutine(PlayNarrationDelayed(audioService));
            }
        }

        IEnumerator PlayNarrationDelayed(TunisianAudioService audioService)
        {
            if (narrationDelayOnOpen > 0f)
                yield return new WaitForSeconds(narrationDelayOnOpen);

            narrationLaunchPending = false;
            if (audioService == null || audioService.IsNarrationPlaying) yield break;

            AudioClip clip = narrationClip != null
                ? narrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Registre_Visiteurs_Derja");

            if (clip != null)
            {
                Debug.Log($"[Ennejma] Lecture narration du livre d'entrée : {clip.name} ({clip.length:F2}s)");
                audioService.PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
            else
            {
                Debug.LogWarning("[Ennejma] AudioClip introuvable : Audio/Narration_Registre_Visiteurs_Derja");
            }
        }

        void OnGUI()
        {
            if (promptAlpha <= 0.01f || FloatingDocumentPresenter.IsOpen) return;

            if (quoteStyle == null)
            {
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

            float w = Mathf.Min(780f, Screen.width - 80f);
            float x = (Screen.width - w) * 0.5f;
            float baseY = Screen.height - 135f;

            var oldCol = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, promptAlpha);

            GUI.Label(new Rect(x, baseY - 24f, w, 24f),
                "<color=#D9B356>────────  ✦  ────────</color>", decoStyle);

            GUI.Label(new Rect(x, baseY, w, 58f),
                "<color=#F7F0E2>« Certaines demeures gardent le souvenir des pierres... d'autres résonnent encore de leurs mélodies. »</color>",
                quoteStyle);

            GUI.color = oldCol;
        }

        void BuildLecternAndManuscript3D()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            // Bois sombre inspiré du cèdre / noyer
            var darkWoodMat = new Material(urpLit) { color = new Color(0.20f, 0.12f, 0.07f) };
            if (darkWoodMat.HasProperty("_Smoothness")) darkWoodMat.SetFloat("_Smoothness", 0.24f);

            // Laiton patiné discret
            var brassMat = new Material(urpLit) { color = new Color(0.72f, 0.56f, 0.24f) };
            if (brassMat.HasProperty("_Metallic"))   brassMat.SetFloat("_Metallic", 0.72f);
            if (brassMat.HasProperty("_Smoothness")) brassMat.SetFloat("_Smoothness", 0.42f);

            // Reliure cuir sombre et pages ivoire vieilli avec portées musicales à l'encre sépia
            var leatherMat = new Material(urpLit) { color = new Color(0.28f, 0.14f, 0.09f) };
            var pageMat    = new Material(urpLit) { color = new Color(0.95f, 0.90f, 0.78f) };
            pageMat.mainTexture = CreateMusicalManuscriptTexture();

            // Socle, fût et plateau incliné du pupitre
            CreatePart("Socle_Base",     PrimitiveType.Cube, new Vector3(0f, 0.04f, 0f),  new Vector3(0.54f, 0.08f, 0.44f), Vector3.zero, darkWoodMat, transform);
            CreatePart("Socle_Moulure",  PrimitiveType.Cube, new Vector3(0f, 0.09f, 0f),  new Vector3(0.42f, 0.04f, 0.34f), Vector3.zero, brassMat,    transform);
            CreatePart("Colonne_Bois",   PrimitiveType.Cube, new Vector3(0f, 0.56f, 0f),  new Vector3(0.14f, 0.90f, 0.14f), Vector3.zero, darkWoodMat, transform);
            CreatePart("Collier_Laiton", PrimitiveType.Cube, new Vector3(0f, 0.96f, 0f),  new Vector3(0.18f, 0.03f, 0.18f), Vector3.zero, brassMat,    transform);
            CreatePart("Plateau_Pupitre",PrimitiveType.Cube, new Vector3(0f, 1.03f, 0f),  new Vector3(0.66f, 0.035f, 0.46f), new Vector3(-24f, 0f, 0f), darkWoodMat, transform);
            CreatePart("Rebord_Bas",     PrimitiveType.Cube, new Vector3(0f, 0.94f, -0.20f), new Vector3(0.64f, 0.035f, 0.025f), new Vector3(-24f, 0f, 0f), brassMat, transform);

            // Manuscrit musical ancien ouvert
            var msGo = new GameObject("Manuscrit_Musical_Ouvert");
            msGo.transform.SetParent(transform, false);
            msGo.transform.localPosition = new Vector3(0f, 1.07f, 0.01f);
            msGo.transform.localEulerAngles = new Vector3(-24f, 0f, 0f);
            manuscriptPivot = msGo.transform;

            CreatePart("Reliure_G", PrimitiveType.Cube, new Vector3(-0.14f, 0.005f, 0f), new Vector3(0.28f, 0.012f, 0.34f), new Vector3(0f, 0f, -5f), leatherMat, manuscriptPivot);
            CreatePart("Reliure_D", PrimitiveType.Cube, new Vector3( 0.14f, 0.005f, 0f), new Vector3(0.28f, 0.012f, 0.34f), new Vector3(0f, 0f,  5f), leatherMat, manuscriptPivot);
            CreatePart("Page_G",    PrimitiveType.Cube, new Vector3(-0.135f, 0.016f, 0f), new Vector3(0.26f, 0.012f, 0.32f), new Vector3(0f, 0f, -5f), pageMat, manuscriptPivot);
            CreatePart("Page_D",    PrimitiveType.Cube, new Vector3( 0.135f, 0.016f, 0f), new Vector3(0.26f, 0.012f, 0.32f), new Vector3(0f, 0f,  5f), pageMat, manuscriptPivot);

            // Éclairage doux et chaleureux centré uniquement sur le manuscrit
            var lightGo = new GameObject("Lumiere_Manuscrit_Musique");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 1.85f, -0.22f);
            lecternWarmLight = lightGo.AddComponent<Light>();
            lecternWarmLight.type      = LightType.Point;
            lecternWarmLight.color     = new Color(1.0f, 0.87f, 0.62f);
            lecternWarmLight.range     = 4.8f;
            lecternWarmLight.intensity = 0.85f;

            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.68f, 0f);
            col.size   = new Vector3(0.95f, 1.45f, 0.85f);
        }

        Texture2D CreateMusicalManuscriptTexture()
        {
            const int W = 256, H = 320;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var cols = new Color[W * H];

            Color ivory  = new Color(0.94f, 0.89f, 0.76f);
            Color aged   = new Color(0.86f, 0.78f, 0.63f);
            Color sepia  = new Color(0.30f, 0.19f, 0.11f);
            Color gold   = new Color(0.64f, 0.46f, 0.19f);

            for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                // Bords légèrement patinés
                float edgeX = Mathf.Min(x, W - 1 - x) / 24f;
                float edgeY = Mathf.Min(y, H - 1 - y) / 24f;
                float edgeT = Mathf.Clamp01(Mathf.Min(edgeX, edgeY));
                Color c = Color.Lerp(aged, ivory, edgeT);

                // Cadre décoratif doré / sépia
                if ((x == 16 || x == W - 17) && y >= 18 && y <= H - 19) c = gold;
                if ((y == 18 || y == H - 19) && x >= 16 && x <= W - 17) c = gold;

                // Titre calligraphique stylisé en haut de la page
                if (y >= H - 48 && y <= H - 45 && x >= 56 && x <= W - 56) c = sepia;

                // 5 portées musicales (chacune de 5 lignes horizontales)
                for (int staff = 0; staff < 5; staff++)
                {
                    int baseStaffY = 48 + staff * 44;
                    for (int line = 0; line < 5; line++)
                    {
                        if (y == baseStaffY + line * 4 && x >= 28 && x <= W - 28)
                            c = sepia;
                    }

                    // Barres de mesure verticales
                    if ((x == 28 || x == 104 || x == 176 || x == W - 28) && y >= baseStaffY && y <= baseStaffY + 16)
                        c = sepia;
                }

                cols[y * W + x] = c;
            }

            // Quelques notes et hampes à l'encre sépia sur les portées
            int[] noteXs = { 46, 66, 86, 120, 142, 160, 192, 212 };
            for (int staff = 0; staff < 5; staff++)
            {
                int baseStaffY = 48 + staff * 44;
                for (int n = 0; n < noteXs.Length; n++)
                {
                    int nx = noteXs[n];
                    int ny = baseStaffY + ((staff * 3 + n * 2) % 5) * 4;
                    for (int dy = -2; dy <= 2; dy++)
                    for (int dx = -3; dx <= 3; dx++)
                    {
                        if (dx * dx + dy * dy <= 7)
                        {
                            int px = nx + dx, py = ny + dy;
                            if (px >= 0 && px < W && py >= 0 && py < H)
                                cols[py * W + px] = sepia;
                        }
                    }
                    // Hampe
                    for (int sy = 0; sy < 13; sy++)
                    {
                        int py = ny + sy;
                        if (py < H && nx + 2 < W)
                            cols[py * W + (nx + 2)] = sepia;
                    }
                }
            }

            tex.SetPixels(cols);
            tex.Apply();
            return tex;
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
