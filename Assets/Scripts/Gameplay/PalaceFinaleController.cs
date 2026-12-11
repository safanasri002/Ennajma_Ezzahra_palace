using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ennejma
{
    /// <summary>
    /// Séquence de clôture immersive et cinématographique du Palais Ennejma Ezzahra.
    /// Une fois les découvertes et énigmes intérieures terminées, un point lumineux doré
    /// apparaît au centre de 08_Musee_Instruments (distinct de Meuble_Bois et du coffret).
    /// Lorsque le joueur s'y rend et interagit, la narration finale officielle (نهاية-الرحلة-hamza.wav)
    /// se déclenche une seule fois avec mise en valeur dorée des instruments, particules et message final.
    /// </summary>
    public class PalaceFinaleController : MonoBehaviour, IInteractable
    {
        public const string FinaleTriggeredKey = "finale_cloture_ennejma_jouee";

        // Emplacement central spacieux de 08_Musee_Instruments, entouré des vitrines centrales
        // (Vitrine_Centrale_1, Vitrine_Centrale_2, Vitrine_Ilot_A, Vitrine_Ilot_B), bien distinct de Meuble_Bois (8.15, 0, 3.73).
        static readonly Vector3 MuseumCenterSpot = new Vector3(3.45f, 0.05f, 5.75f);

        [Header("Narration finale officielle (Derja tunisienne)")]
        [Tooltip("Utilise exclusivement Audio/Narration_Cloture_Ennejma_Derja (نهاية-الرحلة-hamza.wav).")]
        public AudioClip officialClosingNarrationClip;
        [Range(0f, 1f)] public float ambientSoloVolume   = 0.24f;
        [Range(0f, 1f)] public float ambientDuckedVolume = 0.04f;
        [Range(0f, 1f)] public float narrationVolume     = 1.0f;

        [Header("Mise en scène et contemplation")]
        public float contemplationPauseAfterNarration = 3.5f;
        public float messageFadeDuration              = 2.0f;
        public float delayBeforeReturnButton          = 3.0f;

        private bool  beaconRevealed;
        private bool  sequenceStarted;
        private bool  sequenceCompleted;
        private float messageAlpha;
        private bool  showReturnButton;
        private bool  returningToMenu;

        private GameObject     beaconVisualRoot;
        private Light          beaconGuideLight;
        private Light          goldenPalaceLight;
        private ParticleSystem goldenMemoryParticles;
        private readonly List<Light> instrumentHighlightLights = new List<Light>();

        private GUIStyle arabicStyle;
        private GUIStyle frenchStyle;
        private GUIStyle buttonStyle;

        static bool hookRegistered;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterSceneHook()
        {
            if (hookRegistered) return;
            hookRegistered = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void EnsureOnInitialScene()
        {
            EnsureInMuseumScene();
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureInMuseumScene();
        }

        static void EnsureInMuseumScene()
        {
            if (SceneManager.GetActiveScene().name != MuseeGameplay.SceneMusee) return;
            if (FindAnyObjectByType<PalaceFinaleController>() != null) return;

            var go = new GameObject("Point_Cloture_Musee");
            go.transform.position = MuseumCenterSpot;
            go.AddComponent<PalaceFinaleController>();
        }

        void Start()
        {
            transform.position = MuseumCenterSpot;

            var col = GetComponent<BoxCollider>();
            if (col == null) col = gameObject.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 0.9f, 0f);
            col.size = new Vector3(2.2f, 2.0f, 2.2f);
            col.enabled = false;

            BuildGuideBeaconVisuals();
        }

        void BuildGuideBeaconVisuals()
        {
            var urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            beaconVisualRoot = new GameObject("Balise_Doree_Cloture");
            beaconVisualRoot.transform.SetParent(transform, false);

            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "Medaillon_Central";
            Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(beaconVisualRoot.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.01f, 0f);
            ring.transform.localScale = new Vector3(1.15f, 0.01f, 1.15f);

            var goldMat = new Material(urpLit) { color = new Color(0.86f, 0.68f, 0.24f) };
            goldMat.EnableKeyword("_EMISSION");
            goldMat.SetColor("_EmissionColor", new Color(0.75f, 0.56f, 0.16f));
            ring.GetComponent<Renderer>().sharedMaterial = goldMat;

            var lightGo = new GameObject("Lumiere_Guide_Cloture");
            lightGo.transform.SetParent(beaconVisualRoot.transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 1.55f, 0f);
            beaconGuideLight = lightGo.AddComponent<Light>();
            beaconGuideLight.type = LightType.Point;
            beaconGuideLight.color = new Color(1.0f, 0.84f, 0.44f);
            beaconGuideLight.range = 6.5f;
            beaconGuideLight.intensity = 1.6f;

            beaconVisualRoot.SetActive(false);
        }

        void Update()
        {
            if (sequenceCompleted) return;

            var state = GameState.Ensure();
            if (state.cluesFound.Contains(FinaleTriggeredKey))
            {
                sequenceCompleted = true;
                return;
            }

            if (!beaconRevealed && !FloatingDocumentPresenter.IsOpen && HasCompletedAllPalaceMilestones(state))
            {
                RevealCentralBeacon();
            }

            if (beaconRevealed && !sequenceStarted && beaconGuideLight != null)
            {
                beaconGuideLight.intensity = 1.45f + Mathf.Sin(Time.time * 2.2f) * 0.45f;
            }
        }

        static bool HasCompletedAllPalaceMilestones(GameState state)
        {
            if (state == null) return false;

            bool hasHallMemo    = state.cluesFound.Contains(MusicMemoryDiscovery.DiscoveryKey);
            bool hasPaletteNote = state.cluesFound.Contains(MysteriousPaletteDiscovery.NoteCollectedKey);
            bool hasMuseumNote  = state.cluesFound.Contains(ForgottenMelodyDiscovery.LetterCollectedKey);

            // Parcours complet multi-scènes : toutes les étapes intérieures accomplies
            if (hasHallMemo && hasPaletteNote && hasMuseumNote) return true;

            // Test direct dans 08_Musee_Instruments : après la fin de l'énigme et la découverte de la lettre
            if (hasMuseumNote && !hasHallMemo && !hasPaletteNote
                && SceneManager.GetActiveScene().name == MuseeGameplay.SceneMusee)
            {
                return true;
            }

            return false;
        }

        void RevealCentralBeacon()
        {
            beaconRevealed = true;
            if (beaconVisualRoot != null) beaconVisualRoot.SetActive(true);

            var col = GetComponent<BoxCollider>();
            if (col != null) col.enabled = true;

            CulturalNotebookUI.Instance?.ShowToast(
                "✨ Une lumière dorée vous invite au centre du musée pour conclure votre visite.",
                5.5f);
            Debug.Log("[Ennejma] Point central de clôture révélé au milieu du musée (3.45, 0.05, 5.75).");
        }

        // ========================================================= INTERACTION AU CENTRE DU MUSÉE
        public string GetInteractionPrompt() => "Contempler le musée et écouter la conclusion du voyage";

        public bool CanInteract() => beaconRevealed && !sequenceStarted && !sequenceCompleted && !FloatingDocumentPresenter.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (!CanInteract()) return;
            StartFinaleSequence();
        }

        public void StartFinaleSequence()
        {
            if (sequenceStarted || sequenceCompleted) return;

            var state = GameState.Ensure();
            if (!state.cluesFound.Add(FinaleTriggeredKey)) return;

            var col = GetComponent<BoxCollider>();
            if (col != null) col.enabled = false;

            Debug.Log("[Ennejma] Déclenchement de la narration finale officielle au centre du musée.");
            sequenceStarted = true;
            StartCoroutine(RunFinaleRoutine());
        }

        IEnumerator RunFinaleRoutine()
        {
            var audioService = TunisianAudioService.Ensure();

            // Attendre si une narration précédente se termine encore
            while (audioService.IsNarrationPlaying)
            {
                yield return null;
            }

            // 1. Ambiance visuelle : adoucissement doux, lumière dorée centrale, mise en valeur des instruments et particules
            StartCoroutine(TransitionGoldenAtmosphereRoutine());

            // 2. Narration finale officielle (نهاية-الرحلة-hamza.wav) une seule fois avec ducking
            AudioClip closingClip = officialClosingNarrationClip != null
                ? officialClosingNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Cloture_Ennejma_Derja");

            if (closingClip != null)
            {
                audioService.PlayNarrationWithDucking(closingClip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
                yield return null;

                while (audioService.IsNarrationPlaying)
                {
                    if (goldenPalaceLight != null)
                    {
                        goldenPalaceLight.intensity = 2.15f + Mathf.Sin(Time.time * 1.4f) * 0.28f;
                    }
                    yield return null;
                }
            }
            else
            {
                Debug.LogWarning("[Ennejma] Narration finale introuvable : Audio/Narration_Cloture_Ennejma_Derja.");
            }

            // 3. Quelques secondes de silence et de contemplation
            yield return new WaitForSeconds(contemplationPauseAfterNarration);

            // 4. Apparition progressive du message final de remerciement
            float elapsed = 0f;
            while (elapsed < messageFadeDuration)
            {
                elapsed += Time.deltaTime;
                messageAlpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / messageFadeDuration));
                yield return null;
            }
            messageAlpha = 1f;

            // 5. Moment de contemplation avant le bouton discret de retour
            yield return new WaitForSeconds(delayBeforeReturnButton);
            showReturnButton = true;

            var fp = FindAnyObjectByType<FirstPersonController>();
            if (fp != null)
            {
                fp.SetCursorLocked(false);
            }

            sequenceCompleted = true;
        }

        IEnumerator TransitionGoldenAtmosphereRoutine()
        {
            Light[] existingLights = FindObjectsByType<Light>(FindObjectsSortMode.None);
            var originalIntensities = new Dictionary<Light, float>(existingLights.Length);
            foreach (var l in existingLights)
            {
                if (l != null && l != beaconGuideLight)
                {
                    originalIntensities[l] = l.intensity;
                }
            }

            Color startAmbient = RenderSettings.ambientLight;
            Color warmAmbient  = Color.Lerp(startAmbient, new Color(0.32f, 0.24f, 0.14f), 0.45f);

            var lightGo = new GameObject("Cloture_Lumiere_Doree_Musee");
            lightGo.transform.position = MuseumCenterSpot + Vector3.up * 2.8f;
            goldenPalaceLight = lightGo.AddComponent<Light>();
            goldenPalaceLight.type = LightType.Point;
            goldenPalaceLight.color = new Color(1.0f, 0.80f, 0.42f);
            goldenPalaceLight.range = 18f;
            goldenPalaceLight.intensity = 0f;

            // Mise en valeur dorée subtile des instruments environnants
            AddInstrumentWarmHighlight("Info_Qanun turki");
            AddInstrumentWarmHighlight("Info_Viole d'amour");
            AddInstrumentWarmHighlight("Info_Darbouka hadharya");
            AddInstrumentWarmHighlight("Info_Guembri");

            SpawnGoldenMemoryParticles(MuseumCenterSpot);

            float fadeTime = 3.8f;
            float t = 0f;
            while (t < fadeTime)
            {
                t += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / fadeTime));

                foreach (var kv in originalIntensities)
                {
                    if (kv.Key != null)
                    {
                        kv.Key.intensity = Mathf.Lerp(kv.Value, kv.Value * 0.62f, u);
                    }
                }

                RenderSettings.ambientLight = Color.Lerp(startAmbient, warmAmbient, u);
                if (goldenPalaceLight != null)
                {
                    goldenPalaceLight.intensity = Mathf.Lerp(0f, 2.20f, u);
                }
                foreach (var il in instrumentHighlightLights)
                {
                    if (il != null) il.intensity = Mathf.Lerp(0f, 1.35f, u);
                }

                yield return null;
            }
        }

        void AddInstrumentWarmHighlight(string instrumentObjName)
        {
            var go = GameObject.Find(instrumentObjName);
            if (go == null) return;

            var hl = new GameObject($"Cloture_Lueur_{instrumentObjName}");
            hl.transform.SetParent(go.transform, false);
            hl.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            var l = hl.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1.0f, 0.82f, 0.42f);
            l.range = 3.2f;
            l.intensity = 0f;
            instrumentHighlightLights.Add(l);
        }

        void SpawnGoldenMemoryParticles(Vector3 center)
        {
            var go = new GameObject("Cloture_Particules_Souvenirs");
            go.transform.position = center + Vector3.up * 1.4f;
            goldenMemoryParticles = go.AddComponent<ParticleSystem>();

            var main = goldenMemoryParticles.main;
            main.loop = true;
            main.maxParticles = 95;
            main.startLifetime = new ParticleSystem.MinMaxCurve(6.0f, 10.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.24f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.075f);
            main.startColor = new Color(1.0f, 0.84f, 0.42f, 0.78f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = goldenMemoryParticles.emission;
            emission.rateOverTime = 14f;

            var shape = goldenMemoryParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(12f, 4.5f, 12f);

            var velocity = goldenMemoryParticles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.y = new ParticleSystem.MinMaxCurve(0.12f, 0.25f);

            var rend = goldenMemoryParticles.GetComponent<ParticleSystemRenderer>();
            if (rend != null)
            {
                var shader = Shader.Find("Particles/Standard Unlit") ?? Shader.Find("Sprites/Default");
                if (shader != null)
                {
                    var mat = new Material(shader);
                    mat.color = new Color(1.0f, 0.86f, 0.48f, 0.85f);
                    rend.material = mat;
                }
            }
        }

        void OnGUI()
        {
            if (messageAlpha <= 0.01f) return;

            EnsureStyles();

            float w = Mathf.Min(820f, Screen.width - 60f);
            float h = showReturnButton ? 265f : 205f;
            float x = (Screen.width - w) * 0.5f;
            float y = Screen.height - h - 42f;

            var prevColor = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, messageAlpha);

            AndalusianTheme.DrawAndalusianParchment(
                new Rect(x, y, w, h),
                "ENNEJMA EZZAHRA",
                "النجمة الزهراء");

            GUI.Label(new Rect(x + 34f, y + 66f, w - 68f, 58f),
                "<color=#2A1B0E><b>« شكراً على زيارتكم... تبقى حكايات النجمة الزهراء حيّة في ذاكرتكم. »</b></color>",
                arabicStyle);

            GUI.Label(new Rect(x + 40f, y + 128f, w - 80f, 54f),
                "<color=#5C3E22><i>« Merci pour votre visite. Que les histoires d'Ennejma Ezzahra restent vivantes dans vos mémoires. »</i></color>",
                frenchStyle);

            if (showReturnButton && !returningToMenu)
            {
                float btnW = 220f;
                float btnH = 42f;
                if (GUI.Button(new Rect(x + (w - btnW) * 0.5f, y + h - 58f, btnW, btnH), "Retour au menu", buttonStyle))
                {
                    ReturnToMainEntry();
                }
            }

            GUI.color = prevColor;
        }

        void ReturnToMainEntry()
        {
            if (returningToMenu) return;
            returningToMenu = true;

            if (ScreenFader.Instance != null)
            {
                ScreenFader.Instance.LoadScene("01_Exterieur", "", 1.4f);
            }
            else
            {
                SceneManager.LoadScene("01_Exterieur");
            }
        }

        void EnsureStyles()
        {
            if (arabicStyle != null) return;

            arabicStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 23,
                richText = true,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter
            };
            frenchStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                richText = true,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter
            };
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold
            };
        }
    }
}
