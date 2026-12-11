using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ennejma
{
    /// <summary>
    /// Indice interactif « La mélodie oubliée » dans 08_Musee_Instruments :
    /// 1. Manuscrit musical ancien posé sur Meuble_Bois (lueur d'approche, ouverture manuelle).
    /// 2. Lecture du message mystérieux et diffusion d'une mélodie de 4 notes distinctes.
    /// 3. Reproduction de la séquence sur 4 instruments réels du musée (Qanun, Viole d'amour, Darbouka, Guembri).
    /// 4. Ouverture progressive d'un coffret ancien révélant « رسالة من موسيقي القصر » et emplacement prêt pour la voix off en derja.
    /// </summary>
    public class ForgottenMelodyDiscovery : MonoBehaviour, IInteractable
    {
        public const string DiscoveryKey                = "decouverte_musee_melodie_oubliee";
        public const string ManuscriptOpenedKey         = "decouverte_musee_melodie_manuscrit_ouvert";
        public const string ManuscriptNarrationKey      = "decouverte_musee_melodie_intro_narration_jouee";
        public const string PuzzleSolvedKey             = "decouverte_musee_melodie_resolue";
        public const string LetterCollectedKey          = "decouverte_musee_lettre_musicien_decouverte";
        public const string NarrationPlayedKey          = "decouverte_musee_lettre_narration_jouee";

        public enum InstrumentKind
        {
            Qanun,
            VioleAmour,
            Darbouka,
            Guembri
        }

        private static readonly InstrumentKind[] TargetSequence =
        {
            InstrumentKind.Qanun,
            InstrumentKind.VioleAmour,
            InstrumentKind.Darbouka,
            InstrumentKind.Guembri
        };

        [Header("Narration du manuscrit & récompense (Derja tunisienne)")]
        [Tooltip("Narration d'ouverture du manuscrit (Audio/Narration_Melodie_Oubliee_Intro_Derja).")]
        public AudioClip manuscriptIntroNarrationClip;
        [Tooltip("Narration de la lettre du musicien (Audio/Narration_Lettre_Musicien_Derja).")]
        public AudioClip musicianNarrationClip;
        [Range(0f, 1f)] public float ambientSoloVolume   = 0.25f;
        [Range(0f, 1f)] public float ambientDuckedVolume = 0.05f;
        [Range(0f, 1f)] public float narrationVolume     = 1.0f;

        [Header("Paramètres d'approche")]
        public float triggerRadius = 3.8f;

        private Transform playerTransform;
        private Light     manuscriptGlowLight;
        private Transform coffretLidPivot;
        private Transform floatingLetterTransform;
        private Light     coffretGlowLight;
        private ForgottenMelodyLetter rewardLetter;

        private DiscoveryDocumentSet manuscriptDocumentSet;
        private readonly List<InstrumentKind> playerAttempt = new List<InstrumentKind>();
        private readonly Dictionary<InstrumentKind, AudioClip> instrumentClips = new Dictionary<InstrumentKind, AudioClip>();

        private bool   puzzleActive;
        private bool   isSolved;
        private bool   isPlayingMelody;
        private bool   isReadingManuscript;
        private string statusBannerText = "";
        private float  statusBannerUntil;
        private float  letterFloatPhase;

        private GUIStyle bannerStyle;
        private GUIStyle replayHintStyle;

        // ========================================================= BOOTSTRAP SCENE 08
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
            if (scene.name != MuseeGameplay.SceneMusee) return;
            EnsureInScene();
        }

        public static void EnsureInScene()
        {
            if (SceneManager.GetActiveScene().name != MuseeGameplay.SceneMusee) return;
            if (FindAnyObjectByType<ForgottenMelodyDiscovery>() != null) return;

            // Poser le manuscrit bien centré sur le côté gauche de Meuble_Bois (largeur 0.60m)
            Vector3 manuscriptPos = new Vector3(8.00f, 0.962f, 3.71f);
            var meuble = GameObject.Find("Meuble_Bois");
            if (meuble != null)
            {
                manuscriptPos = meuble.transform.position + new Vector3(-0.15f, 0.962f, -0.02f);
            }

            var go = new GameObject("Manuscrit_Melodie_Oubliee");
            go.transform.position = manuscriptPos;
            go.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            go.AddComponent<ForgottenMelodyDiscovery>();
        }

        // ========================================================= INITIALISATION
        void Start()
        {
            var fp = FindAnyObjectByType<FirstPersonController>();
            if (fp != null)
            {
                playerTransform = fp.transform;
                if (fp.GetComponent<PlayerInteractor>() == null)
                    fp.gameObject.AddComponent<PlayerInteractor>();
            }
            else
            {
                var p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) playerTransform = p.transform;
            }

            TunisianAudioService.Ensure();
            BuildInstrumentClips();
            BuildManuscriptVisuals();
            BuildManuscriptDocument();
            AttachToExistingInstruments();
            BuildRewardCoffretAndLetter();
            RestorePersistedState();
        }

        void BuildInstrumentClips()
        {
            instrumentClips[InstrumentKind.Qanun]      = SynthesizeQanunNote(293.66f, 1.35f);     // Ré4 cristallin
            instrumentClips[InstrumentKind.VioleAmour] = SynthesizeBowedNote(369.99f, 1.30f);     // Fa#4 chantant
            instrumentClips[InstrumentKind.Darbouka]   = SynthesizeDarboukaHit(115.0f, 0.75f);    // Doum-Tak percussif
            instrumentClips[InstrumentKind.Guembri]    = SynthesizeGuembriNote(146.83f, 1.40f);   // Ré3 grave boisé
        }

        void BuildManuscriptVisuals()
        {
            var urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            var parchmentMat = new Material(urpLit) { color = new Color(0.91f, 0.84f, 0.68f) };
            var goldMat      = new Material(urpLit) { color = new Color(0.76f, 0.58f, 0.22f) };
            var inkMat       = new Material(urpLit) { color = new Color(0.24f, 0.16f, 0.10f) };

            var baseSheet = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseSheet.name = "Feuillet_Ancien";
            Destroy(baseSheet.GetComponent<Collider>());
            baseSheet.transform.SetParent(transform, false);
            baseSheet.transform.localScale = new Vector3(0.32f, 0.012f, 0.24f);
            baseSheet.GetComponent<Renderer>().sharedMaterial = parchmentMat;

            // Petites portées musicales calligraphiées pour l'authenticité visuelle
            for (int i = 0; i < 3; i++)
            {
                var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
                line.name = $"Ligne_Portee_{i}";
                Destroy(line.GetComponent<Collider>());
                line.transform.SetParent(transform, false);
                line.transform.localPosition = new Vector3(0f, 0.008f, 0.05f - i * 0.045f);
                line.transform.localScale = new Vector3(0.22f, 0.002f, 0.008f);
                line.GetComponent<Renderer>().sharedMaterial = inkMat;
            }

            var seal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            seal.name = "Enluminure_Sceau";
            Destroy(seal.GetComponent<Collider>());
            seal.transform.SetParent(transform, false);
            seal.transform.localPosition = new Vector3(0.09f, 0.009f, -0.06f);
            seal.transform.localScale = new Vector3(0.045f, 0.004f, 0.045f);
            seal.GetComponent<Renderer>().sharedMaterial = goldMat;

            var glowGo = new GameObject("Manuscrit_Lueur");
            glowGo.transform.SetParent(transform, false);
            glowGo.transform.localPosition = new Vector3(0f, 0.24f, 0f);
            manuscriptGlowLight = glowGo.AddComponent<Light>();
            manuscriptGlowLight.type = LightType.Point;
            manuscriptGlowLight.color = new Color(1.0f, 0.85f, 0.48f);
            manuscriptGlowLight.range = 1.8f;
            manuscriptGlowLight.intensity = 0f;

            var col = gameObject.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 0.18f, 0f);
            col.size = new Vector3(0.55f, 0.45f, 0.50f);
        }

        void BuildManuscriptDocument()
        {
            manuscriptDocumentSet = new DiscoveryDocumentSet
            {
                discoveryId      = DiscoveryKey,
                collectionHeader = "MUSÉE DES INSTRUMENTS  ·  LA MÉLODIE OUBLIÉE",
                sheets           = new List<HistoricalSheetSpec>
                {
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Principal,
                        sheetNumber  = "09",
                        title        = "La mélodie oubliée",
                        subtitle     = "Partition ancienne du palais Ennejma Ezzahra",
                        bodyText     =
                            "« بعض الألحان لا تُنسى... لكنها تنتظر من يعيد إليها الحياة. أنصت جيدًا، واحفظ ترتيب النغمات، ثم دع الآلات تروي ما أخفاه الزمن. »\n\n" +
                            "Certaines mélodies ne s'effacent jamais ; elles attendent qu'une oreille attentive leur redonne vie.\n\n" +
                            "Écoutez les quatre voix du musée — du Qanun cristallin jusqu'aux profondeurs du Guembri — puis faites résonner les instruments dans le même ordre.",
                        annotation   = "Les instruments de la salle répondront à votre appel dans l'ordre exact de la mélodie."
                    }
                }
            };
        }

        void AttachToExistingInstruments()
        {
            AttachInstrument("Info_Qanun turki",       InstrumentKind.Qanun,      "Qanun turki");
            AttachInstrument("Info_Viole d'amour",     InstrumentKind.VioleAmour, "Viole d'amour");
            AttachInstrument("Info_Darbouka hadharya", InstrumentKind.Darbouka,   "Darbouka hadharya");
            AttachInstrument("Info_Guembri",           InstrumentKind.Guembri,    "Guembri");
        }

        void AttachInstrument(string objectName, InstrumentKind kind, string displayName)
        {
            var go = GameObject.Find(objectName);
            if (go == null)
            {
                Debug.LogWarning($"[Ennejma] Instrument introuvable dans 08_Musee_Instruments : {objectName}");
                return;
            }

            var comp = go.GetComponent<ForgottenMelodyInstrument>();
            if (comp == null) comp = go.AddComponent<ForgottenMelodyInstrument>();
            comp.Configure(this, kind, displayName);
        }

        void BuildRewardCoffretAndLetter()
        {
            var urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var woodMat  = new Material(urpLit) { color = new Color(0.24f, 0.13f, 0.07f) };
            var brassMat = new Material(urpLit) { color = new Color(0.82f, 0.65f, 0.24f) };
            var paperMat = new Material(urpLit) { color = new Color(0.95f, 0.89f, 0.74f) };

            // Coffret ancien posé sur Meuble_Bois (côté droit du dessus)
            Vector3 coffretPos = new Vector3(8.31f, 0.962f, 3.71f);
            var meuble = GameObject.Find("Meuble_Bois");
            if (meuble != null)
            {
                coffretPos = meuble.transform.position + new Vector3(0.16f, 0.962f, -0.02f);
            }

            var coffretGo = new GameObject("Coffret_Musicien_Palais");
            coffretGo.transform.position = coffretPos;
            coffretGo.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Coffret_Base";
            Destroy(body.GetComponent<Collider>());
            body.transform.SetParent(coffretGo.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.045f, 0f);
            body.transform.localScale = new Vector3(0.28f, 0.09f, 0.20f);
            body.GetComponent<Renderer>().sharedMaterial = woodMat;

            var trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trim.name = "Coffret_Fermoir";
            Destroy(trim.GetComponent<Collider>());
            trim.transform.SetParent(coffretGo.transform, false);
            trim.transform.localPosition = new Vector3(0f, 0.082f, 0.102f);
            trim.transform.localScale = new Vector3(0.05f, 0.025f, 0.012f);
            trim.GetComponent<Renderer>().sharedMaterial = brassMat;

            var lidPivotGo = new GameObject("Coffret_Couvercle_Pivot");
            lidPivotGo.transform.SetParent(coffretGo.transform, false);
            lidPivotGo.transform.localPosition = new Vector3(0f, 0.09f, -0.10f);
            coffretLidPivot = lidPivotGo.transform;

            var lid = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lid.name = "Coffret_Couvercle";
            Destroy(lid.GetComponent<Collider>());
            lid.transform.SetParent(coffretLidPivot, false);
            lid.transform.localPosition = new Vector3(0f, 0.015f, 0.10f);
            lid.transform.localScale = new Vector3(0.28f, 0.03f, 0.20f);
            lid.GetComponent<Renderer>().sharedMaterial = woodMat;

            var glowGo = new GameObject("Coffret_Lueur_Doree");
            glowGo.transform.SetParent(coffretGo.transform, false);
            glowGo.transform.localPosition = new Vector3(0f, 0.22f, 0f);
            coffretGlowLight = glowGo.AddComponent<Light>();
            coffretGlowLight.type = LightType.Point;
            coffretGlowLight.color = new Color(1.0f, 0.86f, 0.45f);
            coffretGlowLight.range = 1.9f;
            coffretGlowLight.intensity = 0f;

            // Lettre ancienne révélée à l'intérieur
            var letterGo = new GameObject("Lettre_Musicien_Palais");
            letterGo.transform.SetParent(coffretGo.transform, false);
            letterGo.transform.localPosition = new Vector3(0f, 0.075f, 0f);
            floatingLetterTransform = letterGo.transform;

            var letterMesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
            letterMesh.name = "Feuillet_Lettre";
            Destroy(letterMesh.GetComponent<Collider>());
            letterMesh.transform.SetParent(letterGo.transform, false);
            letterMesh.transform.localScale = new Vector3(0.18f, 0.008f, 0.13f);
            letterMesh.GetComponent<Renderer>().sharedMaterial = paperMat;

            var col = letterGo.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 0.04f, 0f);
            col.size = new Vector3(0.32f, 0.20f, 0.28f);

            rewardLetter = letterGo.AddComponent<ForgottenMelodyLetter>();
            rewardLetter.Configure(this);
            letterGo.SetActive(false);
        }

        void RestorePersistedState()
        {
            var state = GameState.Ensure();
            if (state.cluesFound.Contains(PuzzleSolvedKey))
            {
                isSolved = true;
                puzzleActive = false;
                if (coffretLidPivot != null) coffretLidPivot.localRotation = Quaternion.Euler(-106f, 0f, 0f);
                if (coffretGlowLight != null) coffretGlowLight.intensity = state.cluesFound.Contains(LetterCollectedKey) ? 0.35f : 1.35f;
                if (rewardLetter != null)
                {
                    rewardLetter.gameObject.SetActive(true);
                    rewardLetter.SetUnlocked(true);
                    if (floatingLetterTransform != null)
                        floatingLetterTransform.localPosition = new Vector3(0f, 0.17f, 0f);
                }
            }
            else if (state.cluesFound.Contains(ManuscriptOpenedKey))
            {
                puzzleActive = true;
            }
        }

        // ========================================================= INTERACTION MANUSCRIT
        public string GetInteractionPrompt()
        {
            if (isSolved) return "Relire le manuscrit musical";
            return puzzleActive
                ? "Consulter le manuscrit et réécouter la mélodie"
                : "Ouvrir le manuscrit musical ancien";
        }

        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (!CanInteract()) return;

            Debug.Log("[Ennejma] Ouverture de Manuscrit_Melodie_Oubliee.");
            isReadingManuscript = true;
            GameState.Ensure().cluesFound.Add(ManuscriptOpenedKey);
            TunisianAudioService.PlayBookOpenSound();

            FloatingDocumentPresenter.Ensure().Open(manuscriptDocumentSet, () =>
            {
                isReadingManuscript = false;
                if (!isSolved)
                {
                    puzzleActive = true;
                }
            });

            if (!isSolved && !isPlayingMelody)
            {
                bool playIntroNarration = GameState.Ensure().cluesFound.Add(ManuscriptNarrationKey);
                StartCoroutine(PlayTargetMelodyRoutine(playIntroNarration));
            }
        }

        IEnumerator PlayTargetMelodyRoutine(bool playIntroNarration = false)
        {
            if (isPlayingMelody) yield break;
            isPlayingMelody = true;

            var audioService = TunisianAudioService.Ensure();
            audioService.BeginExternalDuck();

            yield return new WaitForSeconds(0.30f);

            if (playIntroNarration && !audioService.IsNarrationPlaying)
            {
                AudioClip introClip = manuscriptIntroNarrationClip != null
                    ? manuscriptIntroNarrationClip
                    : Resources.Load<AudioClip>("Audio/Narration_Melodie_Oubliee_Intro_Derja");

                if (introClip != null)
                {
                    audioService.PlayNarrationWithDucking(introClip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
                    while (audioService.IsNarrationPlaying)
                    {
                        yield return null;
                    }
                    yield return new WaitForSeconds(0.45f);
                }
            }

            for (int i = 0; i < TargetSequence.Length; i++)
            {
                if (instrumentClips.TryGetValue(TargetSequence[i], out var clip) && clip != null)
                {
                    TunisianAudioService.PlayItemDiscoverySound(clip);
                }
                yield return new WaitForSeconds(0.95f);
            }

            audioService.EndExternalDuck();
            isPlayingMelody = false;

            if (!isSolved)
            {
                ShowStatusBanner("Écoutez bien l'ordre des quatre instruments, puis reproduisez la mélodie dans le musée.", 5.5f);
            }
        }

        // ========================================================= ACTIVATION DES INSTRUMENTS
        public bool IsPuzzleReadyForInstruments => puzzleActive && !isSolved && !isPlayingMelody && !FloatingDocumentPresenter.IsOpen;

        public void RegisterInstrumentActivation(InstrumentKind kind, string displayName)
        {
            if (instrumentClips.TryGetValue(kind, out var clip) && clip != null)
            {
                TunisianAudioService.PlayItemDiscoverySound(clip);
            }

            if (!puzzleActive || isSolved || isPlayingMelody) return;

            playerAttempt.Add(kind);
            ShowStatusBanner($"{displayName}  ({playerAttempt.Count}/{TargetSequence.Length})", 2.4f);

            if (playerAttempt.Count < TargetSequence.Length) return;

            bool matches = true;
            for (int i = 0; i < TargetSequence.Length; i++)
            {
                if (playerAttempt[i] != TargetSequence[i])
                {
                    matches = false;
                    break;
                }
            }

            playerAttempt.Clear();

            if (matches)
            {
                isSolved = true;
                puzzleActive = false;
                GameState.Ensure().cluesFound.Add(PuzzleSolvedKey);
                ShowStatusBanner("أحسنت! الأوتار فتحت ذاكرة القصر…", 5.0f);
                TunisianAudioService.PlayNotebookUnlockSound();
                StartCoroutine(RevealCoffretRoutine());
            }
            else
            {
                ShowStatusBanner("النغمات موش في ترتيبهم الصحيح... أنصت للموسيقى مرّة أخرى وحاول من جديد.", 6.0f);
            }
        }

        IEnumerator RevealCoffretRoutine()
        {
            TunisianAudioService.PlayDoorUnlockSound();

            if (rewardLetter != null)
            {
                rewardLetter.gameObject.SetActive(true);
            }

            float duration = 1.65f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));

                if (coffretLidPivot != null)
                {
                    coffretLidPivot.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -106f, t), 0f, 0f);
                }
                if (coffretGlowLight != null)
                {
                    coffretGlowLight.intensity = Mathf.Lerp(0f, 1.45f, t);
                }
                if (floatingLetterTransform != null)
                {
                    floatingLetterTransform.localPosition = Vector3.Lerp(
                        new Vector3(0f, 0.075f, 0f),
                        new Vector3(0f, 0.17f, 0f),
                        t);
                }
                yield return null;
            }

            if (rewardLetter != null)
            {
                rewardLetter.SetUnlocked(true);
            }
        }

        public void TriggerRewardNarrationOnce()
        {
            var state = GameState.Ensure();
            if (!state.cluesFound.Add(NarrationPlayedKey)) return;

            AudioClip clip = musicianNarrationClip != null
                ? musicianNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Lettre_Musicien_Derja");

            if (clip != null)
            {
                TunisianAudioService.Ensure().PlayNarrationWithDucking(
                    clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
            else
            {
                Debug.Log("[Ennejma] Emplacement prêt pour la voix off : Audio/Narration_Lettre_Musicien_Derja.");
            }
        }

        void ShowStatusBanner(string message, float duration)
        {
            statusBannerText = message;
            statusBannerUntil = Time.time + duration;
        }

        void Update()
        {
            if (manuscriptGlowLight != null)
            {
                bool attract = !isSolved && !FloatingDocumentPresenter.IsOpen && playerTransform != null
                    && Vector3.Distance(playerTransform.position, transform.position) <= triggerRadius;

                float target = attract ? 0.9f + Mathf.Sin(Time.time * 2.3f) * 0.35f : 0f;
                manuscriptGlowLight.intensity = Mathf.MoveTowards(manuscriptGlowLight.intensity, target, Time.deltaTime * 2.5f);
            }

            if (isSolved && floatingLetterTransform != null && rewardLetter != null && rewardLetter.gameObject.activeSelf)
            {
                letterFloatPhase += Time.deltaTime * 1.8f;
                floatingLetterTransform.localPosition = new Vector3(0f, 0.17f + Mathf.Sin(letterFloatPhase) * 0.014f, 0f);
            }
        }

        void OnGUI()
        {
            if ((isReadingManuscript || (puzzleActive && !isSolved)) && !isPlayingMelody)
            {
                if (replayHintStyle == null)
                {
                    replayHintStyle = new GUIStyle(GUI.skin.label)
                    {
                        fontSize = 15,
                        richText = true,
                        alignment = TextAnchor.MiddleCenter
                    };
                }

                if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.R)
                {
                    StartCoroutine(PlayTargetMelodyRoutine());
                    Event.current.Use();
                }

                float rw = 360f;
                float rx = (Screen.width - rw) * 0.5f;
                GUI.Label(new Rect(rx, Screen.height - 46f, rw, 28f),
                    "<color=#E8C76A>[R]</color> <color=#F7F0E2>Réécouter la mélodie</color>", replayHintStyle);
            }

            if (!string.IsNullOrEmpty(statusBannerText) && Time.time <= statusBannerUntil && !FloatingDocumentPresenter.IsOpen)
            {
                if (bannerStyle == null)
                {
                    bannerStyle = new GUIStyle(GUI.skin.box)
                    {
                        fontSize = 18,
                        richText = true,
                        wordWrap = true,
                        alignment = TextAnchor.MiddleCenter,
                        padding = new RectOffset(18, 18, 10, 10)
                    };
                    bannerStyle.normal.textColor = new Color(0.98f, 0.94f, 0.84f);
                }

                float bw = Mathf.Min(740f, Screen.width - 80f);
                float bx = (Screen.width - bw) * 0.5f;
                var prev = GUI.backgroundColor;
                GUI.backgroundColor = new Color(0.06f, 0.10f, 0.16f, 0.90f);
                GUI.Box(new Rect(bx, 24f, bw, 58f), statusBannerText, bannerStyle);
                GUI.backgroundColor = prev;
            }
        }

        // ========================================================= SYNTHÈSE DES TIMBRES DES INSTRUMENTS
        static AudioClip SynthesizeQanunNote(float freq, float duration)
        {
            int sr = 44100;
            int n = Mathf.RoundToInt(sr * duration);
            float[] data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Exp(-t * 2.8f);
                float w = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.55f
                        + Mathf.Sin(2f * Mathf.PI * (freq * 1.003f) * t) * 0.30f
                        + Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.32f
                        + Mathf.Sin(2f * Mathf.PI * freq * 3f * t) * 0.18f;
                data[i] = w * env * 0.48f;
            }
            var c = AudioClip.Create("QanunNote", n, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        static AudioClip SynthesizeBowedNote(float freq, float duration)
        {
            int sr = 44100;
            int n = Mathf.RoundToInt(sr * duration);
            float[] data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float attack = Mathf.Clamp01(t / 0.16f);
                float release = Mathf.Exp(-Mathf.Max(0f, t - 0.35f) * 2.2f);
                float vib = 1f + 0.008f * Mathf.Sin(2f * Mathf.PI * 5.2f * t);
                float f = freq * vib;
                float w = Mathf.Sin(2f * Mathf.PI * f * t) * 0.65f
                        + Mathf.Sin(2f * Mathf.PI * f * 2f * t) * 0.22f
                        + Mathf.Sin(2f * Mathf.PI * f * 3f * t) * 0.10f;
                data[i] = w * attack * release * 0.52f;
            }
            var c = AudioClip.Create("VioleAmourNote", n, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        static AudioClip SynthesizeDarboukaHit(float baseFreq, float duration)
        {
            int sr = 44100;
            int n = Mathf.RoundToInt(sr * duration);
            float[] data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float pitchDrop = baseFreq * (1f + 0.65f * Mathf.Exp(-t * 28f));
                float doum = Mathf.Sin(2f * Mathf.PI * pitchDrop * t) * Mathf.Exp(-t * 6.5f) * 0.80f;
                float tak  = (Random.value * 2f - 1f) * Mathf.Exp(-t * 32f) * 0.35f;
                data[i] = Mathf.Clamp(doum + tak, -0.95f, 0.95f);
            }
            var c = AudioClip.Create("DarboukaHit", n, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        static AudioClip SynthesizeGuembriNote(float freq, float duration)
        {
            int sr = 44100;
            int n = Mathf.RoundToInt(sr * duration);
            float[] data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Exp(-t * 3.1f);
                float w = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.78f
                        + Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.25f
                        + Mathf.Sin(2f * Mathf.PI * freq * 0.5f * t) * 0.15f;
                data[i] = w * env * 0.55f;
            }
            var c = AudioClip.Create("GuembriNote", n, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }
    }

    /// <summary>
    /// Composant attaché aux instruments réels du musée pour jouer leur note et retourner un effet lumineux discret.
    /// </summary>
    public class ForgottenMelodyInstrument : MonoBehaviour, IInteractable
    {
        private ForgottenMelodyDiscovery controller;
        private ForgottenMelodyDiscovery.InstrumentKind kind;
        private string displayName;
        private Light  pulseLight;
        private float  pulseTimer;

        public void Configure(ForgottenMelodyDiscovery owner, ForgottenMelodyDiscovery.InstrumentKind instrumentKind, string name)
        {
            controller = owner;
            kind = instrumentKind;
            displayName = name;

            if (pulseLight == null)
            {
                var lGo = new GameObject("Instrument_Lueur");
                lGo.transform.SetParent(transform, false);
                lGo.transform.localPosition = new Vector3(0f, 0.45f, 0f);
                pulseLight = lGo.AddComponent<Light>();
                pulseLight.type = LightType.Point;
                pulseLight.color = new Color(1.0f, 0.82f, 0.42f);
                pulseLight.range = 2.4f;
                pulseLight.intensity = 0f;
            }
        }

        public string GetInteractionPrompt() => $"Faire résonner : {displayName}";

        public bool CanInteract() => controller != null && controller.IsPuzzleReadyForInstruments;

        public void Interact(PlayerInteractor interactor)
        {
            if (controller == null) return;
            pulseTimer = 0.85f;
            controller.RegisterInstrumentActivation(kind, displayName);
        }

        void Update()
        {
            if (pulseLight == null) return;
            if (pulseTimer > 0f)
            {
                pulseTimer -= Time.deltaTime;
                pulseLight.intensity = Mathf.Lerp(0f, 1.6f, Mathf.Clamp01(pulseTimer / 0.85f));
            }
            else
            {
                pulseLight.intensity = 0f;
            }
        }
    }

    /// <summary>
    /// Lettre ancienne révélée dans le coffret du musée après réussite de « La mélodie oubliée ».
    /// </summary>
    public class ForgottenMelodyLetter : MonoBehaviour, IInteractable
    {
        private ForgottenMelodyDiscovery controller;
        private bool isUnlocked;
        private DiscoveryDocumentSet letterDocumentSet;

        public void Configure(ForgottenMelodyDiscovery owner)
        {
            controller = owner;
            BuildLetterDocument();
        }

        public void SetUnlocked(bool unlocked)
        {
            isUnlocked = unlocked;
            if (letterDocumentSet == null) BuildLetterDocument();
        }

        void BuildLetterDocument()
        {
            letterDocumentSet = new DiscoveryDocumentSet
            {
                discoveryId      = ForgottenMelodyDiscovery.DiscoveryKey,
                collectionHeader = "MUSÉE DES INSTRUMENTS  ·  LETTRE DU MUSICIEN DU PALAIS",
                sheets           = new List<HistoricalSheetSpec>
                {
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Manuscrite,
                        sheetNumber  = "09-A",
                        title        = "رسالة من موسيقي القصر — Lettre du musicien du palais",
                        subtitle     = "Mémoire musicale d'Ennejma Ezzahra",
                        bodyText     =
                            "« الموسيقى موش كان أصوات تتسمع... الموسيقى ذاكرة، تحكي على حضارة وعلى ناس خلّاو أثرهم في التاريخ. »\n\n" +
                            "La musique n'est pas faite que de sons que l'on écoute : elle est une mémoire vivante, qui raconte une civilisation et ceux qui y ont laissé leur empreinte.\n\n" +
                            "En réunissant ces quatre voix du palais, vous avez ravivé l'âme sonore d'Ennejma Ezzahra.",
                        annotation   = "« رسالة من موسيقي القصر — Trésor du Musée des Instruments »"
                    }
                }
            };
        }

        public string GetInteractionPrompt() => "Lire « رسالة من موسيقي القصر »";

        public bool CanInteract() => isUnlocked && !FloatingDocumentPresenter.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (!CanInteract()) return;
            if (letterDocumentSet == null) BuildLetterDocument();

            TunisianAudioService.PlayBookOpenSound();
            if (controller != null)
            {
                controller.TriggerRewardNarrationOnce();
            }

            FloatingDocumentPresenter.Ensure().Open(letterDocumentSet, () =>
            {
                var state = GameState.Ensure();
                state.cluesFound.Add(ForgottenMelodyDiscovery.DiscoveryKey);
                if (state.cluesFound.Add(ForgottenMelodyDiscovery.LetterCollectedKey))
                {
                    UnlockNotebookEntry();
                }
            });
        }

        void UnlockNotebookEntry()
        {
            var notebook = CulturalNotebook.Ensure();
            if (notebook.IsEntryUnlocked("musee_melodie_oubliee")) return;

            var entry = ScriptableObject.CreateInstance<CulturalEntryData>();
            entry.entryID = "musee_melodie_oubliee";
            entry.category = CulturalCategory.Musique;
            entry.titleFR = "La mélodie oubliée — Lettre du musicien";
            entry.titleAR = "اللحن المنسي — رسالة من موسيقي القصر";
            entry.subtitleFR = "Mémoire musicale d'Ennejma Ezzahra";
            entry.subtitleAR = "الذاكرة الموسيقية للنجمة الزاهرة";
            entry.historicalTextFR =
                "Au musée des instruments d'Ennejma Ezzahra, le Qanun, la Viole d'amour, la Darbouka et le Guembri rappellent que la musique est une mémoire vivante de la civilisation tunisienne.";
            entry.historicalTextAR =
                "الموسيقى موش كان أصوات تتسمع... الموسيقى ذاكرة، تحكي على حضارة وعلى ناس خلّاو أثرهم في التاريخ.";

            notebook.UnlockEntry(entry);
        }
    }
}
