using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ennejma
{
    /// <summary>
    /// Orchestre l'initialisation de la scène 02_Hall_Entree :
    /// - Garantit PlayerInteractor sur Visiteur (ZQSD + souris intacts)
    /// - Place l'unique pupitre « La mémoire des mélodies » dans la Grande Nef
    /// - Gère la transition sonore intérieure douce et l'emplacement de la narration en derja tunisienne
    /// </summary>
    public class HallEntreeController : MonoBehaviour
    {
        public const string SceneName = "02_Hall_Entree";
        public const string NarrationPlayedKey = "hall_intro_narration_played";

        [System.Serializable]
        public struct SubtitleCue
        {
            public float startTime;
            public float endTime;
            [TextArea(2, 4)] public string textFR;
        }

        [Header("Pupitre « La mémoire des mélodies »")]
        public Vector3 lecternPosition = new Vector3(-46.5f, -1.28f, 75.8f);
        public Vector3 lecternEulerAngles = new Vector3(0f, 65f, 0f);

        [Header("Ambiance sonore intérieure")]
        [Tooltip("Ambiance intérieure douce (optionnelle, laissée vide tant que le fichier final n'est pas fourni).")]
        public AudioClip interiorAmbientClip;
        [Range(0f, 1f)] public float ambientTargetVolume = 0.16f;
        public float ambientFadeInDuration = 2.5f;
        public bool enableSubtleReverb = true;

        [Header("Narration d'entrée (Derja tunisienne)")]
        [Tooltip("Emplacement prêt pour l'enregistrement vocal masculin en derja tunisienne.")]
        public AudioClip derjaNarrationClip;
        public float narrationDelaySeconds = 1.8f;
        [Range(0f, 1f)] public float ambientDuckMultiplier = 0.35f;

        [Header("Sous-titres français synchronisés (optionnels)")]
        public bool showSubtitlesDuringNarration = true;
        public SubtitleCue[] frenchSubtitles;

        private AudioSource ambientSource;
        private AudioSource narrationSource;
        private float currentAmbientScale = 1f;
        private float ambientFadeFactor = 0f;
        private GUIStyle subtitleStyle;

        static bool sceneHookRegistered;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterSceneHook()
        {
            if (sceneHookRegistered) return;
            sceneHookRegistered = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != SceneName) return;

            if (FindAnyObjectByType<HallEntreeController>() == null)
            {
                var go = new GameObject("HallEntreeController");
                go.AddComponent<HallEntreeController>();
            }
        }

        void Start()
        {
            if (SceneManager.GetActiveScene().name != SceneName) return;

            SetupPlayerAndServices();
            SetupUniqueDiscoveryLectern();
            SetupAudioAndNarration();
        }

        void SetupPlayerAndServices()
        {
            var player = FindAnyObjectByType<FirstPersonController>();
            if (player != null && player.GetComponent<PlayerInteractor>() == null)
            {
                player.gameObject.AddComponent<PlayerInteractor>();
            }

            InventoryManager.Ensure();
            CulturalNotebook.Ensure();
            TunisianAudioService.Ensure();

            if (FindAnyObjectByType<CulturalNotebookUI>() == null)
            {
                var uiGo = new GameObject("CulturalNotebookUI");
                uiGo.AddComponent<CulturalNotebookUI>();
            }
        }

        void SetupUniqueDiscoveryLectern()
        {
            if (FindAnyObjectByType<MusicMemoryDiscovery>() != null) return;

            var go = new GameObject("Pupitre_Memoire_Melodies");
            go.transform.position = lecternPosition;
            go.transform.eulerAngles = lecternEulerAngles;
            go.AddComponent<MusicMemoryDiscovery>();
        }

        void SetupAudioAndNarration()
        {
            var ambGo = new GameObject("Hall_Ambiance_Audio");
            ambGo.transform.SetParent(transform, false);
            ambientSource = ambGo.AddComponent<AudioSource>();
            ambientSource.playOnAwake = false;
            ambientSource.loop = true;
            ambientSource.spatialBlend = 0f;
            ambientSource.volume = 0f;

            if (enableSubtleReverb)
            {
                var reverb = ambGo.AddComponent<AudioReverbFilter>();
                reverb.reverbPreset = AudioReverbPreset.Hallway;
                reverb.reverbLevel = -1400f;
                reverb.decayTime = 1.6f;
            }

            if (interiorAmbientClip != null)
            {
                ambientSource.clip = interiorAmbientClip;
                ambientSource.Play();
            }

            var narGo = new GameObject("Hall_Narration_Derja_Audio");
            narGo.transform.SetParent(transform, false);
            narrationSource = narGo.AddComponent<AudioSource>();
            narrationSource.playOnAwake = false;
            narrationSource.loop = false;
            narrationSource.spatialBlend = 0f;

            StartCoroutine(RunIntroSequence());
        }

        IEnumerator RunIntroSequence()
        {
            // Transition sonore douce à l'entrée
            float elapsed = 0f;
            while (elapsed < ambientFadeInDuration)
            {
                elapsed += Time.deltaTime;
                ambientFadeFactor = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / ambientFadeInDuration));
                yield return null;
            }
            ambientFadeFactor = 1f;

            // Laisser le visiteur découvrir visuellement le hall avant toute narration
            float remainingWait = Mathf.Max(0f, narrationDelaySeconds - ambientFadeInDuration);
            if (remainingWait > 0f)
                yield return new WaitForSeconds(remainingWait);

            // Déclenchement unique mémorisé dans GameState
            var state = GameState.Ensure();
            if (state.cluesFound.Contains(NarrationPlayedKey)) yield break;
            if (derjaNarrationClip == null) yield break;

            state.cluesFound.Add(NarrationPlayedKey);
            var audioService = TunisianAudioService.Ensure();
            audioService.BeginExternalDuck();
            narrationSource.clip = derjaNarrationClip;
            narrationSource.Play();

            // Atténuation progressive de l'ambiance pendant la narration
            while (narrationSource != null && narrationSource.isPlaying)
            {
                currentAmbientScale = Mathf.MoveTowards(currentAmbientScale, ambientDuckMultiplier, Time.deltaTime * 1.8f);
                yield return null;
            }

            audioService.EndExternalDuck();

            // Restauration progressive de l'ambiance
            while (!Mathf.Approximately(currentAmbientScale, 1f))
            {
                currentAmbientScale = Mathf.MoveTowards(currentAmbientScale, 1f, Time.deltaTime * 1.2f);
                yield return null;
            }
        }

        void Update()
        {
            if (ambientSource != null && ambientSource.isPlaying)
            {
                ambientSource.volume = ambientTargetVolume * ambientFadeFactor * currentAmbientScale;
            }
        }

        void OnGUI()
        {
            if (!showSubtitlesDuringNarration || narrationSource == null || !narrationSource.isPlaying) return;
            if (frenchSubtitles == null || frenchSubtitles.Length == 0 || FloatingDocumentPresenter.IsOpen) return;

            float t = narrationSource.time;
            string activeLine = null;
            for (int i = 0; i < frenchSubtitles.Length; i++)
            {
                if (t >= frenchSubtitles[i].startTime && t <= frenchSubtitles[i].endTime)
                {
                    activeLine = frenchSubtitles[i].textFR;
                    break;
                }
            }

            if (string.IsNullOrEmpty(activeLine)) return;

            if (subtitleStyle == null)
            {
                subtitleStyle = new GUIStyle(GUI.skin.box)
                {
                    fontSize  = 18,
                    wordWrap  = true,
                    richText  = true,
                    alignment = TextAnchor.MiddleCenter,
                    padding   = new RectOffset(20, 20, 10, 10)
                };
                subtitleStyle.normal.textColor = new Color(0.98f, 0.95f, 0.88f);
            }

            float w = Mathf.Min(760f, Screen.width - 80f);
            float h = subtitleStyle.CalcHeight(new GUIContent(activeLine), w) + 6f;
            GUI.Box(new Rect((Screen.width - w) * 0.5f, Screen.height - h - 36f, w, h), activeLine, subtitleStyle);
        }
    }
}
