using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Troisième découverte — « À travers les yeux du Baron ».
    /// Dispositif scénographique dans le jardin du palais : chevalet ancien en bois,
    /// reproduction de l'œuvre de Rodolphe d'Erlanger, lumière chaude douce,
    /// et présentation via le système unifié de feuilles historiques flottantes (Prototype).
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class BaronEaselDiscovery : MonoBehaviour, IInteractable
    {
        [Header("Approche & Audio")]
        public float triggerRadius = 8.0f;
        public float fadeSpeed     = 2.2f;
        public CulturalEntryData notebookEntry;

        [Header("Voice-over — À travers les yeux du Baron")]
        [Tooltip("Narration masculine en derja tunisienne (chargée depuis Resources/Audio/Narration_Baron_Peintre_Derja si vide).")]
        public AudioClip easelNarrationClip;
        [Range(0.20f, 0.30f)] public float ambientSoloVolume   = 0.22f;
        [Range(0.04f, 0.08f)] public float ambientDuckedVolume = 0.05f;
        [Range(0.85f, 1.00f)] public float narrationVolume     = 0.95f;
        public float narrationDelayOnOpen = 0.35f;

        const string NarrationPlayedKey = "decouverte_03_baron_peintre_narration_played";

        Transform playerTransform;
        float     promptAlpha;
        bool      isReadingEasel;

        Light       easelWarmLight;
        AudioSource easelAudio;

        GUIStyle quoteStyle;
        GUIStyle decoStyle;

        DiscoveryDocumentSet documentSet;

        void Start()
        {
            var fp = FindAnyObjectByType<FirstPersonController>();
            if (fp != null) playerTransform = fp.transform;

            BuildEasel3D();
            BuildDocumentSet();
            SetupAudio();
        }

        void SetupAudio()
        {
            easelAudio = gameObject.AddComponent<AudioSource>();
            easelAudio.clip         = TunisianAudioService.GetFacadeAmbientOudLoopClip();
            easelAudio.loop         = true;
            easelAudio.playOnAwake  = false;
            easelAudio.spatialBlend = 0.85f;
            easelAudio.minDistance  = 2.5f;
            easelAudio.maxDistance  = 14.0f;
            easelAudio.volume       = 0f;
            easelAudio.Play();
        }

        void BuildDocumentSet()
        {
            documentSet = new DiscoveryDocumentSet
            {
                discoveryId      = "decouverte_03_baron_peintre",
                collectionHeader = "ENNEJMA EZZAHRA · ARCHIVES ARTISTIQUES",
                closingPrompt    = "Poursuivre votre promenade",
                culturalEntry    = notebookEntry,
                sheets = new List<HistoricalSheetSpec>
                {
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Principal,
                        sheetNumber  = "03",
                        title        = "À travers les yeux du Baron",
                        subtitle     = "La passion de la peinture et le regard d'un artiste sur Sidi Bou Saïd",
                        bodyText     =
                            "<b>Derrière l'homme qui fit naître Ennejma Ezzahra se cachait également un artiste.</b>\n\n" +
                            "Rodolphe d'Erlanger était passionné par la peinture. Son regard était particulièrement sensible aux paysages, aux couleurs et à la lumière de la Tunisie.\n\n" +
                            "Sidi Bou Saïd et ses environs occupaient une place essentielle dans son univers artistique. Devant cette toile, prenez un instant pour découvrir ce lieu à travers son regard.",
                        annotation   = "« Les maisons blanches, les ouvertures bleues et la lumière méditerranéenne... »"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType      = HistoricalDocumentType.Illustree,
                        sheetNumber       = "03-A",
                        title             = "Le Phare et le cimetière marin de Sidi Bou Saïd",
                        imageResourcePath = "Textures/Tableau_Baron_SidiBouSaid",
                        imageCaption      = "Artiste : Rodolphe d'Erlanger",
                        bodyText          = "Vue lumineuse du promontoire de Sidi Bou Saïd, de son phare blanc et du golfe de Tunis baignés par la clarté méditerranéenne.",
                        bottomMention     = "Reproduction d'une œuvre de Rodolphe d'Erlanger — présentation scénographique réalisée pour cette expérience."
                    },
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Manuscrite,
                        sheetNumber  = "03-B",
                        title        = "Le Baron, peintre",
                        subtitle     = "Une vocation artistique",
                        bodyText     = "Avant même de bâtir Ennejma Ezzahra, Rodolphe d'Erlanger consacrait de longues heures à la peinture de chevalet.\n\nSon atelier au sein du palais conserve aujourd'hui de nombreuses toiles témoignant de cette sensibilité artistique.",
                        annotation   = "Note d'archive — Atelier d'Ennejma Ezzahra"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Manuscrite,
                        sheetNumber  = "03-C",
                        title        = "La lumière et les paysages tunisiens",
                        subtitle     = "Plein air méditerranéen",
                        bodyText     = "Au contact de la lumière de Sidi Bou Saïd, sa palette s'éclaircit.\n\nIl cherche à capter la vibration du soleil sur les façades chaulées de blanc, les ombres bleues et l'horizon du golfe de Tunis.",
                        annotation   = "Observation chromatique — Sidi Bou Saïd"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType  = HistoricalDocumentType.Chronologique,
                        sheetNumber   = "03-D",
                        dateHighlight = "1915",
                        title         = "L'art comme mémoire d'un lieu",
                        bodyText      = "En peignant Sidi Bou Saïd et en contribuant à la protection de son architecture blanche et bleue (décret de 1915), le Baron a inscrit l'âme de ce village dans la mémoire artistique.",
                        annotation    = "Préservation du patrimoine architectural de Sidi Bou Saïd"
                    }
                }
            };
        }

        void Update()
        {
            bool shouldShowPrompt = false;
            float dist = 999f;

            if (playerTransform != null)
            {
                dist = Vector3.Distance(playerTransform.position, transform.position);
                if (!FloatingDocumentPresenter.IsOpen)
                    shouldShowPrompt = dist <= triggerRadius;
            }

            float targetAlpha = shouldShowPrompt ? 1f : 0f;
            promptAlpha = Mathf.MoveTowards(promptAlpha, targetAlpha, Time.deltaTime * fadeSpeed);

            if (easelWarmLight != null)
            {
                float targetLight = FloatingDocumentPresenter.IsOpen
                    ? 2.4f
                    : Mathf.SmoothStep(0.35f, 1.5f, Mathf.InverseLerp(triggerRadius + 4f, 2.5f, dist));
                easelWarmLight.intensity = Mathf.MoveTowards(easelWarmLight.intensity, targetLight, Time.deltaTime * 2.0f);
            }

            if (easelAudio != null)
            {
                bool speaking = TunisianAudioService.Instance != null && TunisianAudioService.Instance.IsNarrationPlaying;
                float targetVol = speaking ? 0.04f : (FloatingDocumentPresenter.IsOpen ? 0.12f : (dist <= triggerRadius ? 0.08f : 0f));
                easelAudio.volume = Mathf.MoveTowards(easelAudio.volume, targetVol, Time.deltaTime * 0.25f);
            }
        }

        public string GetInteractionPrompt() => "";

        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (FloatingDocumentPresenter.IsOpen) return;
            isReadingEasel = true;
            GameState.Ensure().cluesFound.Add("decouverte_03_baron_peintre");
            FloatingDocumentPresenter.Ensure().Open(documentSet, () =>
            {
                isReadingEasel = false;
                GameState.Ensure().cluesFound.Add("decouverte_03_baron_peintre");
            });

            if (GameState.Ensure().cluesFound.Add(NarrationPlayedKey))
            {
                var audioService = TunisianAudioService.Ensure();
                if (!audioService.IsNarrationPlaying)
                    audioService.StartCoroutine(PlayEaselNarrationDelayed(audioService));
            }
        }

        IEnumerator PlayEaselNarrationDelayed(TunisianAudioService audioService)
        {
            if (narrationDelayOnOpen > 0f)
                yield return new WaitForSeconds(narrationDelayOnOpen);

            AudioClip clip = easelNarrationClip != null
                ? easelNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Baron_Peintre_Derja");

            if (clip != null)
            {
                audioService.PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
        }

        void ReplayEaselNarration()
        {
            AudioClip clip = easelNarrationClip != null
                ? easelNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Baron_Peintre_Derja");

            if (clip != null)
            {
                TunisianAudioService.Ensure().PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
        }

        void OnGUI()
        {
            if (isReadingEasel && FloatingDocumentPresenter.IsOpen)
            {
                if (decoStyle == null)
                {
                    decoStyle = new GUIStyle(GUI.skin.label)
                    {
                        fontSize  = 15,
                        richText  = true,
                        alignment = TextAnchor.MiddleCenter
                    };
                }

                if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.R)
                {
                    ReplayEaselNarration();
                    Event.current.Use();
                }

                float rw = 340f;
                float rx = (Screen.width - rw) * 0.5f;
                GUI.Label(new Rect(rx, Screen.height - 46f, rw, 28f),
                    "<color=#E8C76A>[R]</color> <color=#F7F0E2>Réécouter la narration</color>", decoStyle);
                return;
            }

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
                "<color=#F7F0E2>« La beauté de ce village ne s'est pas seulement contemplée... elle s'est aussi dessinée sur une toile. »</color>", quoteStyle);

            GUI.color = oldCol;
        }

        void BuildEasel3D()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var woodMat = new Material(urpLit) { color = new Color(0.22f, 0.13f, 0.07f) };
            if (woodMat.HasProperty("_Smoothness")) woodMat.SetFloat("_Smoothness", 0.22f);

            var goldMat = new Material(urpLit) { color = new Color(0.72f, 0.56f, 0.24f) };
            if (goldMat.HasProperty("_Metallic"))   goldMat.SetFloat("_Metallic", 0.72f);
            if (goldMat.HasProperty("_Smoothness")) goldMat.SetFloat("_Smoothness", 0.40f);

            CreateWoodBar("Pied_Avant_G", new Vector3(-0.34f, 0.82f, -0.14f), new Vector3(0.045f, 1.72f, 0.045f), new Vector3(10f, 0f, -12f), woodMat);
            CreateWoodBar("Pied_Avant_D", new Vector3( 0.34f, 0.82f, -0.14f), new Vector3(0.045f, 1.72f, 0.045f), new Vector3(10f, 0f,  12f), woodMat);
            CreateWoodBar("Pied_Arriere", new Vector3( 0.00f, 0.78f,  0.34f), new Vector3(0.045f, 1.68f, 0.045f), new Vector3(-22f, 0f, 0f),  woodMat);
            CreateWoodBar("Mat_Central",  new Vector3(0f, 1.08f, -0.05f), new Vector3(0.05f, 1.80f, 0.04f), new Vector3(10f, 0f, 0f), woodMat);
            CreateWoodBar("Tablette",     new Vector3(0f, 0.96f, -0.18f), new Vector3(0.86f, 0.04f, 0.08f), new Vector3(10f, 0f, 0f), woodMat);

            var canvasPivot = new GameObject("Tableau_Sur_Chevalet");
            canvasPivot.transform.SetParent(transform, false);
            canvasPivot.transform.localPosition = new Vector3(0f, 1.28f, -0.135f);
            canvasPivot.transform.localRotation = Quaternion.Euler(10f, 0f, 0f);

            var frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
            frame.name = "Cadre_Tableau";
            frame.transform.SetParent(canvasPivot.transform, false);
            frame.transform.localScale = new Vector3(0.84f, 0.62f, 0.032f);
            frame.GetComponent<MeshRenderer>().material = goldMat;
            Object.Destroy(frame.GetComponent<BoxCollider>());

            var painting = GameObject.CreatePrimitive(PrimitiveType.Quad);
            painting.name = "Toile_Peinture";
            painting.transform.SetParent(canvasPivot.transform, false);
            painting.transform.localPosition = new Vector3(0f, 0f, -0.018f);
            painting.transform.localScale    = new Vector3(0.76f, 0.54f, 1f);
            var artMat = new Material(urpLit) { color = Color.white };
            var tex = Resources.Load<Texture2D>("Textures/Tableau_Baron_SidiBouSaid");
            if (tex != null) artMat.mainTexture = tex;
            if (artMat.HasProperty("_Smoothness")) artMat.SetFloat("_Smoothness", 0.14f);
            painting.GetComponent<MeshRenderer>().material = artMat;
            Object.Destroy(painting.GetComponent<MeshCollider>());

            var lGo = new GameObject("Lumiere_Chevalet_Baron");
            lGo.transform.SetParent(transform, false);
            lGo.transform.localPosition = new Vector3(0f, 1.75f, -0.75f);
            easelWarmLight = lGo.AddComponent<Light>();
            easelWarmLight.type      = LightType.Point;
            easelWarmLight.color     = new Color(1.0f, 0.86f, 0.58f);
            easelWarmLight.range     = 4.5f;
            easelWarmLight.intensity = 0.35f;
            easelWarmLight.shadows   = LightShadows.None;
        }

        void CreateWoodBar(string barName, Vector3 pos, Vector3 scale, Vector3 euler, Material mat)
        {
            var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.name = barName;
            bar.transform.SetParent(transform, false);
            bar.transform.localPosition    = pos;
            bar.transform.localScale       = scale;
            bar.transform.localEulerAngles = euler;
            bar.GetComponent<MeshRenderer>().material = mat;
            Object.Destroy(bar.GetComponent<BoxCollider>());
        }
    }
}
