using System.Collections;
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

        [Header("Narration finale — Les cinq mémoires du Baron")]
        public AudioClip transitionAudio1Clip;
        public AudioClip introAudio2Clip;
        [Range(0.20f, 0.30f)] public float ambientSoloVolume   = 0.22f;
        [Range(0.04f, 0.08f)] public float ambientDuckedVolume = 0.05f;
        [Range(0.85f, 1.00f)] public float narrationVolume     = 0.95f;
        public bool showSubtitles = true;

        const string FinalSequencePlayedKey = "final_challenge_intro_sequence_played";

        enum FinalSequenceStage { None, WaitingPriorAudio, PlayingAudio1, PlayingAudio2, Completed }

        struct SubtitleSegment
        {
            public float start;
            public float end;
            public string text;
        }

        static readonly SubtitleSegment[] Audio1Subtitles =
        {
            new SubtitleSegment { start = 0.0f, end = 5.4f,  text = "Vous avez découvert les récits de ce lieu, contemplé sa beauté et percé certains de ses secrets." },
            new SubtitleSegment { start = 5.4f, end = 10.8f, text = "Mais avez-vous rassemblé assez de souvenirs pour résoudre l'énigme finale ?" }
        };

        static readonly SubtitleSegment[] Audio2Subtitles =
        {
            new SubtitleSegment { start = 0.0f,  end = 3.6f,  text = "Vous voici parvenus à la dernière étape du voyage..." },
            new SubtitleSegment { start = 3.6f,  end = 11.8f, text = "De la façade à la mer, du tableau aux détails architecturaux, jusqu'aux plantes du jardin... chaque découverte vous a laissé un souvenir." },
            new SubtitleSegment { start = 11.8f, end = 16.5f, text = "Il est maintenant temps de relier ces histoires entre elles." },
            new SubtitleSegment { start = 16.5f, end = 23.8f, text = "Cinq questions vous attendent... et toutes les réponses se cachent dans ce que vous avez découvert auparavant." },
            new SubtitleSegment { start = 23.8f, end = 29.0f, text = "Concentrez-vous bien... car le dernier secret vous attend encore." }
        };

        private FinalSequenceStage sequenceStage = FinalSequenceStage.None;
        private bool sequenceStarted;

        private Transform playerTransform;
        private float promptAlpha;
        private float noticeTimer;
        private string noticeMessage = "";
        private GUIStyle quoteStyle;
        private GUIStyle decoStyle;
        private GUIStyle subtitleStyle;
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
                float targetIntensity = (sequenceStage == FinalSequenceStage.PlayingAudio2)
                    ? 2.8f
                    : (dist <= triggerRadius ? 1.8f : (ready ? 1.1f : 0.7f));
                pedestalLight.intensity = Mathf.MoveTowards(pedestalLight.intensity, targetIntensity, Time.deltaTime * 1.8f);
            }

            // Déclenchement automatique une seule fois dès que les 5 découvertes sont validées et la fiche fermée
            if (!sequenceStarted
                && CountFoundDiscoveries() >= RequiredDiscoveries.Length
                && !FloatingDocumentPresenter.IsOpen
                && !BaronMemoriesChallengeUI.IsOpen
                && !GameState.Ensure().unlockedPuzzles.Contains(FinalSequencePlayedKey))
            {
                sequenceStarted = true;
                StartCoroutine(RunFinalNarrativeSequence());
            }
        }

        IEnumerator RunFinalNarrativeSequence()
        {
            sequenceStage = FinalSequenceStage.WaitingPriorAudio;
            var audioService = TunisianAudioService.Ensure();

            // Éviter tout chevauchement avec la narration du 5e indice (ou d'un autre indice)
            while (audioService.IsNarrationPlaying || FloatingDocumentPresenter.IsOpen)
            {
                yield return null;
            }

            yield return new WaitForSeconds(0.8f);

            // Mémoriser immédiatement dans GameState pour empêcher toute répétition
            GameState.Ensure().unlockedPuzzles.Add(FinalSequencePlayedKey);

            // Audio 1 — Phrase de transition
            AudioClip clip1 = transitionAudio1Clip != null
                ? transitionAudio1Clip
                : Resources.Load<AudioClip>("Audio/Narration_Defi_Transition_Derja");

            if (clip1 != null)
            {
                sequenceStage = FinalSequenceStage.PlayingAudio1;
                audioService.PlayNarrationWithDucking(clip1, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
                yield return null;
                while (audioService.IsNarrationPlaying)
                    yield return null;
            }

            yield return new WaitForSeconds(0.55f);

            // Audio 2 — Introduction du défi final
            AudioClip clip2 = introAudio2Clip != null
                ? introAudio2Clip
                : Resources.Load<AudioClip>("Audio/Narration_Defi_Intro_Derja");

            if (clip2 != null)
            {
                sequenceStage = FinalSequenceStage.PlayingAudio2;
                audioService.PlayNarrationWithDucking(clip2, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
                yield return null;
                while (audioService.IsNarrationPlaying)
                    yield return null;
            }

            sequenceStage = FinalSequenceStage.Completed;

            // Ouvrir le défi « Les cinq mémoires du Baron » uniquement après la fin de l'Audio 2
            if (!BaronMemoriesChallengeUI.IsOpen && !FloatingDocumentPresenter.IsOpen)
            {
                OpenChallengeUI();
            }
        }

        void OpenChallengeUI()
        {
            BaronMemoriesChallengeUI.Ensure().Open(() =>
            {
                if (linkedCoffret != null)
                    linkedCoffret.UnlockCoffret();
            });
        }

        public string GetInteractionPrompt() => "";

        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen && !BaronMemoriesChallengeUI.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (FloatingDocumentPresenter.IsOpen || BaronMemoriesChallengeUI.IsOpen) return;

            if (sequenceStage == FinalSequenceStage.PlayingAudio1 || sequenceStage == FinalSequenceStage.PlayingAudio2)
            {
                noticeMessage = "« Écoutez le dernier message du Baron avant d'ouvrir l'épreuve... »";
                noticeTimer = 3.0f;
                return;
            }

            int count = CountFoundDiscoveries();
            if (count < RequiredDiscoveries.Length)
            {
                noticeMessage =
                    $"« Cinq mémoires composent le seuil d'Ennejma Ezzahra ({count} / {RequiredDiscoveries.Length} découvertes réunies). " +
                    "Explorez encore le palais et ses jardins avant de relever l'épreuve du Baron. »";
                noticeTimer = 5.5f;
                return;
            }

            OpenChallengeUI();
        }

        void OnGUI()
        {
            if (FloatingDocumentPresenter.IsOpen || BaronMemoriesChallengeUI.IsOpen) return;

            EnsureStyles();

            // Sous-titres français synchronisés pendant Audio 1 et Audio 2
            if (showSubtitles && (sequenceStage == FinalSequenceStage.PlayingAudio1 || sequenceStage == FinalSequenceStage.PlayingAudio2))
            {
                float t = TunisianAudioService.Instance != null ? TunisianAudioService.Instance.NarrationTime : -1f;
                if (t >= 0f)
                {
                    var cues = sequenceStage == FinalSequenceStage.PlayingAudio1 ? Audio1Subtitles : Audio2Subtitles;
                    string subtitleLine = null;
                    for (int i = 0; i < cues.Length; i++)
                    {
                        if (t >= cues[i].start && t <= cues[i].end)
                        {
                            subtitleLine = cues[i].text;
                            break;
                        }
                    }

                    if (!string.IsNullOrEmpty(subtitleLine))
                    {
                        float sw = Mathf.Min(780f, Screen.width - 80f);
                        float sh = subtitleStyle.CalcHeight(new GUIContent(subtitleLine), sw) + 12f;
                        GUI.Box(new Rect((Screen.width - sw) * 0.5f, Screen.height - sh - 32f, sw, sh), subtitleLine, subtitleStyle);
                        return;
                    }
                }
            }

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
            subtitleStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize  = 18,
                wordWrap  = true,
                richText  = true,
                alignment = TextAnchor.MiddleCenter,
                padding   = new RectOffset(22, 22, 10, 10)
            };
            subtitleStyle.normal.textColor = new Color(0.98f, 0.95f, 0.88f);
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
