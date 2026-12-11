using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Quatrième découverte — « La mémoire des pierres bleues ».
    /// Pupitre scénographique en bois ancien présentant un carnet d'observation architectural
    /// consacré à l'identité traditionnelle de Sidi Bou Saïd (portes bleues, ouvertures, façades).
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class BlueStonesDiscovery : MonoBehaviour, IInteractable
    {
        public const string DiscoveryKey = "decouverte_04_pierres_bleues";

        [Header("Approche")]
        public float triggerRadius = 8.5f;
        public float fadeSpeed     = 2.2f;
        public CulturalEntryData notebookEntry;

        [Header("Voice-over — La mémoire des pierres bleues")]
        [Tooltip("Narration masculine en derja tunisienne (chargée depuis Resources/Audio/Narration_Pierres_Bleues_Derja si vide).")]
        public AudioClip blueStonesNarrationClip;
        [Range(0.20f, 0.30f)] public float ambientSoloVolume   = 0.22f;
        [Range(0.04f, 0.08f)] public float ambientDuckedVolume = 0.05f;
        [Range(0.85f, 1.00f)] public float narrationVolume     = 0.95f;
        public float narrationDelayOnOpen = 0.35f;

        const string NarrationPlayedKey = "decouverte_04_pierres_bleues_narration_played";

        Transform playerTransform;
        float     promptAlpha;
        bool      isReadingBlueStones;

        GUIStyle quoteStyle;
        GUIStyle decoStyle;

        DiscoveryDocumentSet documentSet;

        void Start()
        {
            var fp = FindAnyObjectByType<FirstPersonController>();
            if (fp != null) playerTransform = fp.transform;

            BuildLecternAndSketchbook3D();
            BuildDocumentSet();
        }

        void BuildDocumentSet()
        {
            documentSet = new DiscoveryDocumentSet
            {
                discoveryId      = DiscoveryKey,
                collectionHeader = "ENNEJMA EZZAHRA · ARCHIVES DU VILLAGE",
                closingPrompt    = "Poursuivre votre promenade",
                culturalEntry    = notebookEntry,
                sheets = new List<HistoricalSheetSpec>
                {
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Principal,
                        sheetNumber  = "04",
                        title        = "La mémoire des pierres bleues",
                        subtitle     = "L'identité architecturale traditionnelle de Sidi Bou Saïd",
                        bodyText     =
                            "À Sidi Bou Saïd, la beauté ne tient pas seulement à l'harmonie des couleurs. Elle réside aussi dans une architecture qui a su conserver son caractère au fil du temps.\n\n" +
                            "Au début du XXe siècle, Rodolphe d'Erlanger s'intéresse profondément aux traditions artistiques et architecturales tunisiennes. Attaché au charme de Sidi Bou Saïd, il contribue à la sensibilisation à la préservation de son identité architecturale traditionnelle.",
                        annotation   = "« Les maisons blanches, les portes bleues, les ouvertures et les détails décoratifs composent un langage architectural reconnaissable. »"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType      = HistoricalDocumentType.Illustree,
                        sheetNumber       = "04-A",
                        title             = "Les portes cloutées de Sidi Bou Saïd",
                        imageResourcePath = "Textures/Photo_Porte_Bleue_Fer",
                        imageCaption      = "Porte traditionnelle bleue ornée de clous en fer forgé",
                        bodyText          = "Les portes bleues cloutées et leurs encadrements sculptés forment l'une des signatures visuelles les plus emblématiques du village.",
                        bottomMention     = "Observation architecturale — Sidi Bou Saïd"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType      = HistoricalDocumentType.Illustree,
                        sheetNumber       = "04-B",
                        title             = "Ouvertures, treillis et ornements",
                        imageResourcePath = "Textures/Photo_Stuc_Treillis",
                        imageCaption      = "Motifs géométriques et treillis traditionnels",
                        bodyText          = "Préserver ces éléments, c'est préserver bien plus que des façades : c'est garder vivante la mémoire d'un lieu.",
                        bottomMention     = "Carnet d'architecture scénographique — conçu pour cette expérience"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Manuscrite,
                        sheetNumber  = "04-C",
                        title        = "Mémoire collective d'un village",
                        subtitle     = "Au-delà des murs du palais",
                        bodyText     = "Prenez le temps d'observer ces détails.\n\nIls racontent une histoire qui dépasse les murs du palais et rappellent que le patrimoine architectural d'un village est une mémoire partagée.",
                        annotation   = "Note d'observation — Identité de Sidi Bou Saïd"
                    }
                }
            };
        }

        void Update()
        {
            bool shouldShow = false;
            if (playerTransform != null && !FloatingDocumentPresenter.IsOpen)
            {
                float dist = Vector3.Distance(playerTransform.position, transform.position);
                shouldShow = dist <= triggerRadius;
            }

            promptAlpha = Mathf.MoveTowards(promptAlpha, shouldShow ? 1f : 0f, Time.deltaTime * fadeSpeed);
        }

        public string GetInteractionPrompt() => "";
        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (FloatingDocumentPresenter.IsOpen) return;
            isReadingBlueStones = true;
            GameState.Ensure().cluesFound.Add(DiscoveryKey);
            FloatingDocumentPresenter.Ensure().Open(documentSet, () =>
            {
                isReadingBlueStones = false;
                GameState.Ensure().cluesFound.Add(DiscoveryKey);
            });

            if (GameState.Ensure().cluesFound.Add(NarrationPlayedKey))
            {
                var audioService = TunisianAudioService.Ensure();
                if (!audioService.IsNarrationPlaying)
                    audioService.StartCoroutine(PlayBlueStonesNarrationDelayed(audioService));
            }
        }

        IEnumerator PlayBlueStonesNarrationDelayed(TunisianAudioService audioService)
        {
            if (narrationDelayOnOpen > 0f)
                yield return new WaitForSeconds(narrationDelayOnOpen);

            AudioClip clip = blueStonesNarrationClip != null
                ? blueStonesNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Pierres_Bleues_Derja");

            if (clip != null)
            {
                audioService.PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
        }

        void ReplayBlueStonesNarration()
        {
            AudioClip clip = blueStonesNarrationClip != null
                ? blueStonesNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Pierres_Bleues_Derja");

            if (clip != null)
            {
                TunisianAudioService.Ensure().PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
        }

        void OnGUI()
        {
            if (isReadingBlueStones && FloatingDocumentPresenter.IsOpen)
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
                    ReplayBlueStonesNarration();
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
                "<color=#F7F0E2>« Un village ne se reconnaît pas seulement à ses maisons... mais aussi à ce qu'il choisit de préserver. »</color>", quoteStyle);

            GUI.color = oldCol;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  PUPITRE EN BOIS ANCIEN & CARNET D'ARCHITECTURE OUVERT
        // ─────────────────────────────────────────────────────────────────────

        void BuildLecternAndSketchbook3D()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var woodMat = new Material(urpLit) { color = new Color(0.20f, 0.12f, 0.06f) };
            if (woodMat.HasProperty("_Smoothness")) woodMat.SetFloat("_Smoothness", 0.22f);

            // Socle, colonne et plateau incliné discrets
            CreatePart("Socle",   new Vector3(0f, 0.03f, 0f), new Vector3(0.42f, 0.06f, 0.34f), Vector3.zero, woodMat);
            CreatePart("Colonne", new Vector3(0f, 0.50f, 0f), new Vector3(0.09f, 0.92f, 0.09f), Vector3.zero, woodMat);
            CreatePart("Plateau", new Vector3(0f, 0.98f, 0f), new Vector3(0.56f, 0.03f, 0.42f), new Vector3(-24f, 0f, 0f), woodMat);

            // Carnet d'architecture ouvert (2 ailes en papier ivoire avec esquisses à l'encre sépia)
            var bookPivot = new GameObject("Carnet_Architecture_Ouvert");
            bookPivot.transform.SetParent(transform, false);
            bookPivot.transform.localPosition    = new Vector3(0f, 1.015f, 0f);
            bookPivot.transform.localEulerAngles = new Vector3(-24f, 0f, 0f);

            var sketchMat = new Material(urpLit) { color = Color.white };
            sketchMat.mainTexture = CreateArchitecturalSketchTexture(512, 360);
            if (sketchMat.HasProperty("_Smoothness")) sketchMat.SetFloat("_Smoothness", 0.06f);

            var leftPage = GameObject.CreatePrimitive(PrimitiveType.Quad);
            leftPage.name = "Esquisse_Gauche";
            leftPage.transform.SetParent(bookPivot.transform, false);
            leftPage.transform.localPosition    = new Vector3(-0.11f, 0.01f, 0f);
            leftPage.transform.localEulerAngles = new Vector3(90f, 0f, -8f);
            leftPage.transform.localScale       = new Vector3(0.22f, 0.30f, 1f);
            leftPage.GetComponent<MeshRenderer>().material = sketchMat;
            Object.Destroy(leftPage.GetComponent<MeshCollider>());

            var rightPage = GameObject.CreatePrimitive(PrimitiveType.Quad);
            rightPage.name = "Esquisse_Droite";
            rightPage.transform.SetParent(bookPivot.transform, false);
            rightPage.transform.localPosition    = new Vector3(0.11f, 0.01f, 0f);
            rightPage.transform.localEulerAngles = new Vector3(90f, 0f, 8f);
            rightPage.transform.localScale       = new Vector3(0.22f, 0.30f, 1f);
            rightPage.GetComponent<MeshRenderer>().material = sketchMat;
            Object.Destroy(rightPage.GetComponent<MeshCollider>());
        }

        void CreatePart(string n, Vector3 pos, Vector3 scale, Vector3 euler, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = n;
            go.transform.SetParent(transform, false);
            go.transform.localPosition    = pos;
            go.transform.localScale       = scale;
            go.transform.localEulerAngles = euler;
            go.GetComponent<MeshRenderer>().material = mat;
            Object.Destroy(go.GetComponent<BoxCollider>());
        }

        /// <summary>Génère des esquisses architecturales à l'encre sépia et touches bleues (portes/arches).</summary>
        static Texture2D CreateArchitecturalSketchTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            Color ivory = new Color(0.95f, 0.91f, 0.82f, 1f);
            Color sepia = new Color(0.28f, 0.17f, 0.09f, 1f);
            Color blue  = new Color(0.14f, 0.36f, 0.58f, 1f);

            for (int y = 0; y < h; y++)
            {
                float v = (float)y / (h - 1);
                for (int x = 0; x < w; x++)
                {
                    float u = (float)x / (w - 1);
                    Color c = ivory;

                    // Cadre fin et grille d'esquisse
                    bool border = u < 0.04f || u > 0.96f || v < 0.04f || v > 0.96f;
                    // Dessin d'une porte cintrée traditionnelle au centre
                    float dx = Mathf.Abs(u - 0.5f);
                    float archDist = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.55f));
                    bool archLine = (archDist > 0.17f && archDist < 0.19f && v >= 0.55f)
                                 || (Mathf.Abs(dx - 0.18f) < 0.01f && v > 0.18f && v < 0.55f)
                                 || (Mathf.Abs(v - 0.18f) < 0.01f && dx < 0.18f);
                    bool doorFill = (dx < 0.165f && v > 0.19f && v < 0.55f) || (archDist < 0.165f && v >= 0.55f);

                    if (border) c = Color.Lerp(c, sepia, 0.55f);
                    if (doorFill) c = Color.Lerp(c, blue, 0.35f);
                    if (archLine) c = sepia;

                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply(true);
            return tex;
        }
    }
}
