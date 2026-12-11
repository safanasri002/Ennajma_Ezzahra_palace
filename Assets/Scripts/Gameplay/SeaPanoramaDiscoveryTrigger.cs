using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Point de découverte poétique devant le panorama de Sidi Bou Saïd et la Méditerranée.
    /// À l'approche de la balustrade Est de l'Esplanade :
    ///  - diffuse progressivement une ambiance sonore maritime naturelle (vagues et notes discrètes) ;
    ///  - affiche progressivement le message poétique sans instruction technique ;
    ///  - ouvre la fiche éditoriale « Là où le regard rencontre la mer » via PlayerInteractor.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SeaPanoramaDiscoveryTrigger : MonoBehaviour, IInteractable
    {
        [Header("Zones de distance (mètres)")]
        public float outerSeaAudioRadius = 18.0f;
        public float triggerRadius       = 10.0f;
        public float innerPeakRadius     = 4.5f;
        public float fadeSpeed           = 2.0f;

        [Header("Audio maritime")]
        public float maxSeaVolume = 0.26f;

        [Header("Voice-over — Là où le regard rencontre la mer")]
        [Tooltip("Narration masculine en derja tunisienne (chargée depuis Resources/Audio/Narration_Panorama_Mer_Derja si vide).")]
        public AudioClip seaNarrationClip;
        [Range(0.20f, 0.30f)] public float ambientSoloVolume   = 0.22f;
        [Range(0.04f, 0.08f)] public float ambientDuckedVolume = 0.05f;
        [Range(0.85f, 1.00f)] public float narrationVolume     = 0.95f;
        public float narrationDelayOnOpen = 0.35f;

        const string NarrationPlayedKey = "decouverte_02_panorama_mer_narration_played";

        [Header("Fiche associée")]
        public CulturalEntryData notebookEntry;

        Transform playerTransform;
        float     promptAlpha;
        float     seaFactor;
        bool      isReadingPanorama;

        AudioSource seaAudio;

        GUIStyle titleStyle;
        GUIStyle bodyStyle;
        GUIStyle ornamentStyle;

        DiscoveryDocumentSet documentSet;

        void Start()
        {
            var fp = FindAnyObjectByType<FirstPersonController>();
            if (fp != null) playerTransform = fp.transform;

            BuildDocumentSet();

            seaAudio = gameObject.AddComponent<AudioSource>();
            seaAudio.clip         = TunisianAudioService.GetMediterraneanSeaAmbientClip();
            seaAudio.loop         = true;
            seaAudio.playOnAwake  = false;
            seaAudio.spatialBlend = 0.85f;
            seaAudio.minDistance  = 3.0f;
            seaAudio.maxDistance  = 20.0f;
            seaAudio.volume       = 0f;
            seaAudio.Play();
        }

        void BuildDocumentSet()
        {
            documentSet = new DiscoveryDocumentSet
            {
                discoveryId      = "decouverte_02_panorama_mer",
                collectionHeader = "ENNEJMA EZZAHRA · CARNET DE VOYAGE",
                closingPrompt    = "Poursuivre votre promenade",
                culturalEntry    = notebookEntry,
                sheets = new List<HistoricalSheetSpec>
                {
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Principal,
                        sheetNumber  = "02",
                        title        = "Là où le regard rencontre la mer",
                        subtitle     = "Sidi Bou Saïd, entre terre et Méditerranée",
                        bodyText     =
                            "Au début du XXe siècle, Rodolphe d'Erlanger choisit Sidi Bou Saïd comme lieu de résidence.\n\n" +
                            "Ici, le regard se perd entre les maisons blanches et bleues, les ruelles du village et l'immensité de la Méditerranée.\n\n" +
                            "En contrebas du palais, les jardins descendent vers la mer, prolongeant la demeure dans un paysage où la nature et l'architecture se rencontrent.",
                        annotation   = "« Le regard s'est posé sur la mer... mais l'histoire du Baron ne fait que commencer. »"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType      = HistoricalDocumentType.Illustree,
                        sheetNumber       = "02-A",
                        title             = "Sidi Bou Saïd et la Méditerranée",
                        imageResourcePath = "Textures/Photo_Panorama_SidiBouSaid_Mer",
                        imageCaption      = "Sidi Bou Saïd, le vieux port et le golfe de Tunis",
                        bodyText          = "Le panorama qui s'offre à vous permet de mieux comprendre le lien entre le palais, son environnement et l'identité de ce village méditerranéen.",
                        bottomMention     = "Illustration d'ambiance — Sidi Bou Saïd et la Méditerranée"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType  = HistoricalDocumentType.Chronologique,
                        sheetNumber   = "02-B",
                        dateHighlight = "1911",
                        title         = "Installation à Sidi Bou Saïd",
                        bodyText      = "En 1911, Rodolphe d'Erlanger s'installe à Sidi Bou Saïd. Entre 1912 et 1922, il y fait ériger le palais Ennejma Ezzahra face au golfe de Tunis.",
                        annotation    = "Repères : 1911 (installation) · 1912–1922 (construction)"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Manuscrite,
                        sheetNumber  = "02-C",
                        title        = "Préserver l'âme du village",
                        subtitle     = "Harmonie blanche et bleue",
                        bodyText     = "L'attachement du Baron à ce lieu ne s'arrête pas à sa beauté.\n\nIl s'intéresse également à la préservation de l'architecture traditionnelle de Sidi Bou Saïd, contribuant à protéger le caractère singulier du village.",
                        annotation   = "Carnet de voyage — Sidi Bou Saïd"
                    }
                }
            };
        }

        void Update()
        {
            float targetSea = 0f;
            bool shouldShow = false;

            if (playerTransform != null)
            {
                float dist = Vector3.Distance(playerTransform.position, transform.position);
                float rawT = Mathf.InverseLerp(outerSeaAudioRadius, innerPeakRadius, dist);
                targetSea = Mathf.SmoothStep(0f, 1f, rawT);

                if (!FloatingDocumentPresenter.IsOpen && !SeaPanoramaSheetUI.IsOpen && !FacadeDiscoverySheetUI.IsOpen)
                    shouldShow = dist <= triggerRadius;
            }

            if (FloatingDocumentPresenter.IsOpen || SeaPanoramaSheetUI.IsOpen)
                targetSea *= 0.45f;

            seaFactor = Mathf.MoveTowards(seaFactor, targetSea, Time.deltaTime * 0.85f);

            if (seaAudio != null)
            {
                float targetVol = seaFactor * maxSeaVolume;
                seaAudio.volume = Mathf.MoveTowards(seaAudio.volume, targetVol, Time.deltaTime * 0.35f);
            }

            float targetAlpha = shouldShow ? 1f : 0f;
            promptAlpha = Mathf.MoveTowards(promptAlpha, targetAlpha, Time.deltaTime * fadeSpeed);
        }

        public string GetInteractionPrompt() => "";

        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen && !SeaPanoramaSheetUI.IsOpen && !FacadeDiscoverySheetUI.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (FloatingDocumentPresenter.IsOpen || SeaPanoramaSheetUI.IsOpen) return;
            isReadingPanorama = true;
            GameState.Ensure().cluesFound.Add("decouverte_02_panorama_mer");
            FloatingDocumentPresenter.Ensure().Open(documentSet, () =>
            {
                isReadingPanorama = false;
                GameState.Ensure().cluesFound.Add("decouverte_02_panorama_mer");
            });

            if (GameState.Ensure().cluesFound.Add(NarrationPlayedKey))
            {
                var audioService = TunisianAudioService.Ensure();
                if (!audioService.IsNarrationPlaying)
                    audioService.StartCoroutine(PlaySeaNarrationDelayed(audioService));
            }
        }

        IEnumerator PlaySeaNarrationDelayed(TunisianAudioService audioService)
        {
            if (narrationDelayOnOpen > 0f)
                yield return new WaitForSeconds(narrationDelayOnOpen);

            AudioClip clip = seaNarrationClip != null
                ? seaNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Panorama_Mer_Derja");

            if (clip != null)
            {
                audioService.PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
        }

        void ReplaySeaNarration()
        {
            AudioClip clip = seaNarrationClip != null
                ? seaNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Panorama_Mer_Derja");

            if (clip != null)
            {
                TunisianAudioService.Ensure().PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
        }

        void OnGUI()
        {
            if (isReadingPanorama && FloatingDocumentPresenter.IsOpen)
            {
                EnsureStyles();
                if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.R)
                {
                    ReplaySeaNarration();
                    Event.current.Use();
                }

                float rw = 340f;
                float rx = (Screen.width - rw) * 0.5f;
                GUI.Label(new Rect(rx, Screen.height - 46f, rw, 28f),
                    "<color=#E8C76A>[R]</color> <color=#F7F0E2>Réécouter la narration</color>", ornamentStyle);
                return;
            }

            if (promptAlpha <= 0.01f || FloatingDocumentPresenter.IsOpen || SeaPanoramaSheetUI.IsOpen || FacadeDiscoverySheetUI.IsOpen) return;

            EnsureStyles();

            float w = Mathf.Min(760f, Screen.width - 80f);
            float x = (Screen.width - w) * 0.5f;
            float baseY = Screen.height - 140f;

            var oldCol = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, promptAlpha);

            GUI.Label(new Rect(x, baseY - 22f, w, 24f),
                "<color=#D9B356>────────  ✦  ────────</color>", ornamentStyle);

            GUI.Label(new Rect(x, baseY, w, 34f),
                "<color=#E8C76A>Au-delà de ces murs, une autre histoire se dessine...</color>", titleStyle);

            GUI.Label(new Rect(x, baseY + 36f, w, 46f),
                "<color=#F7F0E2>Entre les ruelles de Sidi Bou Saïd et l'immensité de la Méditerranée,\ndécouvrez le paysage qui entoure le rêve du Baron.</color>", bodyStyle);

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

            ornamentStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 15,
                richText  = true,
                alignment = TextAnchor.MiddleCenter
            };
        }
    }
}
