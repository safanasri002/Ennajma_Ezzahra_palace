using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Point de découverte poétique devant la façade extérieure du Palais Ennejma Ezzahra.
    /// À l'approche du joueur :
    ///  - affiche progressivement un message poétique (sans instruction technique) ;
    ///  - diffuse une ambiance sonore discrète de oud/qanûn spatialisée.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class FacadeDiscoveryTrigger : MonoBehaviour, IInteractable
    {
        [Header("Zones de distance (mètres)")]
        public float outerAtmosphereRadius = 18.5f; // Début de l'ambiance sonore
        public float triggerRadius         = 11.5f; // Apparition du message poétique
        public float innerPeakRadius       = 5.5f;  // Intensité sonore maximale douce
        public float fadeSpeed             = 2.0f;

        [Header("Audio de la façade")]
        public float maxAmbientVolume = 0.22f;

        [Header("Voice-over — Une demeure née d'un rêve")]
        [Tooltip("Narration masculine en derja tunisienne (chargée depuis Resources/Audio/Narration_Facade_Ennejma_Derja si vide).")]
        public AudioClip facadeNarrationClip;
        [Range(0.20f, 0.30f)] public float ambientSoloVolume   = 0.24f;
        [Range(0.04f, 0.08f)] public float ambientDuckedVolume = 0.06f;
        [Range(0.85f, 1.00f)] public float narrationVolume     = 0.95f;
        public float narrationDelayOnOpen = 0.35f;

        const string NarrationPlayedKey = "decouverte_01_facade_narration_played";

        [Header("Fiche associée")]
        public CulturalEntryData notebookEntry;

        Transform playerTransform;
        float     promptAlpha;
        float     atmosphereFactor;
        bool      isReadingFacade;

        AudioSource facadeAudio;

        GUIStyle titleStyle;
        GUIStyle bodyStyle;
        GUIStyle inviteStyle;

        DiscoveryDocumentSet documentSet;

        void Start()
        {
            var fp = FindAnyObjectByType<FirstPersonController>();
            if (fp != null) playerTransform = fp.transform;

            BuildDocumentSet();
            SetupFacadeAudio();
        }

        void BuildDocumentSet()
        {
            documentSet = new DiscoveryDocumentSet
            {
                discoveryId      = "decouverte_01_facade",
                collectionHeader = "ENNEJMA EZZAHRA · ARCHIVES ARCHITECTURALES",
                closingPrompt    = "Poursuivre votre promenade",
                culturalEntry    = notebookEntry,
                sheets = new List<HistoricalSheetSpec>
                {
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Principal,
                        sheetNumber  = "01",
                        title        = "Une demeure née d'un rêve",
                        subtitle     = "Aux portes du palais",
                        bodyText     =
                            "Au début du XXe siècle, un homme tombe sous le charme de Sidi Bou Saïd. Cet homme est le Baron Rodolphe d'Erlanger.\n\n" +
                            "Fasciné par la beauté du lieu et par les traditions artistiques de la région, il entreprend d'y faire construire une demeure qui reflète ses passions.\n\n" +
                            "Entre 1912 et 1922, pierre après pierre, prend forme Ennejma Ezzahra, un palais où se rencontrent élégance tunisienne et inspirations arabo-andalouses.",
                        annotation   = "« Certaines demeures sont construites pour être habitées. D'autres, pour traverser le temps... »"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType      = HistoricalDocumentType.Illustree,
                        sheetNumber       = "01-A",
                        title             = "La Façade Extérieure",
                        imageResourcePath = "Textures/Photo_Facade_Ennejma_Ezzahra",
                        imageCaption      = "Les murs blancs, les ouvertures bleues et les arcades d'Ennejma Ezzahra",
                        bodyText          = "Regardez attentivement sa façade : ses murs immaculés, ses ouvertures bleues et ses ornements racontent déjà une partie de son histoire.",
                        bottomMention     = "Photographie de la galerie extérieure — Sidi Bou Saïd (CC BY-SA 3.0)"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType  = HistoricalDocumentType.Chronologique,
                        sheetNumber   = "01-B",
                        dateHighlight = "1912 — 1922",
                        title         = "Période de construction du palais",
                        bodyText      = "Dix années de création architecturale unissant le savoir-faire des maîtres artisans tunisiens et la vision esthétique du Baron d'Erlanger.",
                        annotation    = "Ennejma Ezzahra — « L'Étoile Resplendissante »"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Manuscrite,
                        sheetNumber  = "01-C",
                        title        = "Un détail à observer",
                        subtitle     = "Aux portes du palais",
                        bodyText     = "Observez les ouvertures bleues, les moucharabiehs et les ornements de la façade.\n\nChaque détail participe à l'identité du palais.",
                        annotation   = "« Le palais a encore bien des histoires à vous confier... »"
                    }
                }
            };
        }

        void SetupFacadeAudio()
        {
            facadeAudio = gameObject.AddComponent<AudioSource>();
            facadeAudio.clip         = TunisianAudioService.GetFacadeAmbientOudLoopClip();
            facadeAudio.loop         = true;
            facadeAudio.playOnAwake  = false;
            facadeAudio.spatialBlend = 0.85f;
            facadeAudio.minDistance  = 3.0f;
            facadeAudio.maxDistance  = 20.0f;
            facadeAudio.volume       = 0f;
            facadeAudio.Play();
        }

        void Update()
        {
            float targetAtmosphere = 0f;
            bool  shouldShowPrompt = false;

            if (playerTransform != null)
            {
                float dist = Vector3.Distance(playerTransform.position, transform.position);

                // Progression continue : 0 au-delà de 18.5m → 1 à 5.5m
                float rawT = Mathf.InverseLerp(outerAtmosphereRadius, innerPeakRadius, dist);
                targetAtmosphere = Mathf.SmoothStep(0f, 1f, rawT);

                if (!FloatingDocumentPresenter.IsOpen && !FacadeDiscoverySheetUI.IsOpen)
                    shouldShowPrompt = dist <= triggerRadius;
            }

            if (FloatingDocumentPresenter.IsOpen || FacadeDiscoverySheetUI.IsOpen)
                targetAtmosphere *= 0.42f;

            atmosphereFactor = Mathf.MoveTowards(atmosphereFactor, targetAtmosphere, Time.deltaTime * 0.85f);

            if (facadeAudio != null)
            {
                float targetVol = atmosphereFactor * maxAmbientVolume;
                facadeAudio.volume = Mathf.MoveTowards(facadeAudio.volume, targetVol, Time.deltaTime * 0.35f);
            }

            float targetAlpha = shouldShowPrompt ? 1f : 0f;
            promptAlpha = Mathf.MoveTowards(promptAlpha, targetAlpha, Time.deltaTime * fadeSpeed);
        }

        // Aucun texte technique de type « Appuyez sur E » ou « Interagir »
        public string GetInteractionPrompt() => "";

        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen && !FacadeDiscoverySheetUI.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (FloatingDocumentPresenter.IsOpen || FacadeDiscoverySheetUI.IsOpen) return;
            isReadingFacade = true;
            GameState.Ensure().cluesFound.Add("decouverte_01_facade");
            FloatingDocumentPresenter.Ensure().Open(documentSet, () =>
            {
                isReadingFacade = false;
                GameState.Ensure().cluesFound.Add("decouverte_01_facade");
            });

            if (GameState.Ensure().cluesFound.Add(NarrationPlayedKey))
            {
                var audioService = TunisianAudioService.Ensure();
                if (!audioService.IsNarrationPlaying)
                    audioService.StartCoroutine(PlayFacadeNarrationDelayed(audioService));
            }
        }

        IEnumerator PlayFacadeNarrationDelayed(TunisianAudioService audioService)
        {
            if (narrationDelayOnOpen > 0f)
                yield return new WaitForSeconds(narrationDelayOnOpen);

            AudioClip clip = facadeNarrationClip != null
                ? facadeNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Facade_Ennejma_Derja");

            if (clip != null)
            {
                audioService.PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
        }

        void ReplayFacadeNarration()
        {
            AudioClip clip = facadeNarrationClip != null
                ? facadeNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Facade_Ennejma_Derja");

            if (clip != null)
            {
                TunisianAudioService.Ensure().PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
        }

        void OnGUI()
        {
            if (isReadingFacade && FloatingDocumentPresenter.IsOpen)
            {
                EnsureStyles();
                if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.R)
                {
                    ReplayFacadeNarration();
                    Event.current.Use();
                }

                float rw = 340f;
                float rx = (Screen.width - rw) * 0.5f;
                GUI.Label(new Rect(rx, Screen.height - 46f, rw, 28f),
                    "<color=#E8C76A>[R]</color> <color=#F7F0E2>Réécouter la narration</color>", inviteStyle);
                return;
            }

            if (promptAlpha <= 0.01f || FloatingDocumentPresenter.IsOpen || FacadeDiscoverySheetUI.IsOpen) return;

            EnsureStyles();

            float w = Mathf.Min(720f, Screen.width - 80f);
            float x = (Screen.width - w) * 0.5f;
            float baseY = Screen.height - 155f;

            var oldCol = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, promptAlpha);

            GUI.Label(new Rect(x, baseY - 22f, w, 24f),
                "<color=#D9B356>────────  ✦  ────────</color>", inviteStyle);

            GUI.Label(new Rect(x, baseY, w, 34f),
                "<color=#E8C76A>Un lieu, mille histoires...</color>", titleStyle);

            GUI.Label(new Rect(x, baseY + 34f, w, 32f),
                "<color=#F7F0E2>Derrière ces murs blancs se cache l'empreinte d'un homme qui rêvait de beauté.</color>", bodyStyle);

            GUI.Label(new Rect(x, baseY + 66f, w, 28f),
                "<color=#DDD0B8><i>Approchez-vous et laissez-vous guider par votre curiosité...</i></color>", inviteStyle);

            GUI.color = oldCol;
        }

        void EnsureStyles()
        {
            if (titleStyle != null) return;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 24,
                fontStyle = FontStyle.Bold,
                richText  = true,
                alignment = TextAnchor.MiddleCenter
            };

            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 17,
                richText  = true,
                alignment = TextAnchor.MiddleCenter
            };

            inviteStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 15,
                richText  = true,
                alignment = TextAnchor.MiddleCenter
            };
        }
    }
}
